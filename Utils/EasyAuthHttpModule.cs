using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Web;
using Newtonsoft.Json;

namespace WebApp_Auth_NET_Groups.Utils
{
    public class EasyAuthHttpModule : IHttpModule
    {
        public void Init(HttpApplication context)
        {
            context.AuthenticateRequest += OnAuthenticateRequest;
        }

        private static void OnAuthenticateRequest(object sender, EventArgs e)
        {
            var application = (HttpApplication)sender;

            // LOCAL DEV: simulate an authenticated user without a live App Service.
            // Set EasyAuth:LocalDevMode to "false" before deploying to Azure.
            bool localDevMode = string.Equals(
                ConfigurationManager.AppSettings["EasyAuth:LocalDevMode"],
                "true", StringComparison.OrdinalIgnoreCase);

            if (localDevMode)
            {
                string userName = ConfigurationManager.AppSettings["EasyAuth:LocalDevUserName"] ?? "dev@localhost";
                string rolesValue = ConfigurationManager.AppSettings["EasyAuth:LocalDevRoles"] ?? string.Empty;
                string[] roles = rolesValue
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(r => r.Trim()).ToArray();

                var devClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, userName),
                    new Claim("preferred_username", userName)
                };
                foreach (string role in roles)
                    devClaims.Add(new Claim(ClaimTypes.Role, role));

                SetPrincipal(application, devClaims, "LocalDev");
                return;
            }

            // AZURE APP SERVICE: decode the X-MS-CLIENT-PRINCIPAL header
            // injected by Easy Auth after the user has been authenticated.
            string principalHeader = application.Request.Headers["X-MS-CLIENT-PRINCIPAL"];
            if (string.IsNullOrEmpty(principalHeader))
                return;

            try
            {
                string json = Encoding.UTF8.GetString(Convert.FromBase64String(principalHeader));
                var payload = JsonConvert.DeserializeObject<EasyAuthPrincipal>(json);
                if (payload?.Claims == null)
                    return;

                var claims = payload.Claims
                    .Select(c => new Claim(c.Type, c.Value))
                    .ToList();

                var preferredUsername = claims.FirstOrDefault(c => c.Type == "preferred_username");
                if (preferredUsername != null && !claims.Any(c => c.Type == ClaimTypes.Name))
                    claims.Add(new Claim(ClaimTypes.Name, preferredUsername.Value));

                foreach (var groupClaim in claims.Where(c => c.Type == "groups").ToList())
                {
                    string friendlyName = GroupHelper.GetFriendlyName(groupClaim.Value);
                    if (!claims.Any(c => c.Type == ClaimTypes.Role && c.Value == friendlyName))
                        claims.Add(new Claim(ClaimTypes.Role, friendlyName));
                }

                SetPrincipal(application, claims, payload.AuthenticationType ?? "EasyAuth");
            }
            catch
            {
                // Unparseable header: leave the request unauthenticated.
            }
        }

        private static void SetPrincipal(HttpApplication application, List<Claim> claims, string authenticationType)
        {
            var identity = new ClaimsIdentity(claims, authenticationType, ClaimTypes.Name, ClaimTypes.Role);
            var principal = new ClaimsPrincipal(identity);
            application.Context.User = principal;
            System.Threading.Thread.CurrentPrincipal = principal;
        }

        public void Dispose() { }

        private class EasyAuthPrincipal
        {
            [JsonProperty("auth_typ")]
            public string AuthenticationType { get; set; }

            [JsonProperty("claims")]
            public List<EasyAuthClaim> Claims { get; set; }
        }

        private class EasyAuthClaim
        {
            [JsonProperty("typ")]
            public string Type { get; set; }

            [JsonProperty("val")]
            public string Value { get; set; }
        }
    }
}