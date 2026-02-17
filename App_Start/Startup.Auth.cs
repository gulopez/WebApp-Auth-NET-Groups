using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OpenIdConnect;
using Owin;
using System;
using System.Configuration;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.Linq;
using WebApp_Auth_NET_Groups.Utils;
using System.Diagnostics;

namespace WebApp_Auth_NET_Groups
{
    public partial class Startup
    {
        private static string clientId = ConfigurationManager.AppSettings["ida:ClientId"];
        private static string aadInstance = EnsureTrailingSlash(ConfigurationManager.AppSettings["ida:AADInstance"]);
        private static string tenantId = ConfigurationManager.AppSettings["ida:TenantId"];
        private static string postLogoutRedirectUri = ConfigurationManager.AppSettings["ida:PostLogoutRedirectUri"];
        private static string authority = aadInstance + tenantId + "/v2.0";

        public void ConfigureAuth(IAppBuilder app)
        {           
            app.SetDefaultSignInAsAuthenticationType(CookieAuthenticationDefaults.AuthenticationType);

            app.UseCookieAuthentication(new CookieAuthenticationOptions());

            app.UseOpenIdConnectAuthentication(
                new OpenIdConnectAuthenticationOptions
                {
                    ClientId = clientId,
                    Authority = authority,
                    PostLogoutRedirectUri = postLogoutRedirectUri,
                    Scope = "openid profile",
                    ResponseType = "id_token",
                    TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        RoleClaimType = ClaimTypes.Role
                    },
                    Notifications = new OpenIdConnectAuthenticationNotifications
                    {
                        SecurityTokenValidated = context =>
                        {
                            var identity = context.AuthenticationTicket.Identity;

                            // Debug: Log all claims
                            Debug.WriteLine("=== ALL CLAIMS BEFORE PROCESSING ===");
                            foreach (var claim in identity.Claims)
                            {
                                Debug.WriteLine($"Type: {claim.Type}, Value: {claim.Value}");
                            }

                            // Add name claim
                            if (identity.FindFirst("preferred_username") != null)
                            {
                                string name = identity.FindFirst("preferred_username").Value;
                                identity.AddClaim(new Claim(ClaimTypes.Name, name));
                            }

                            // Check for both "groups" and "roles" claims
                            var groupClaims = identity.FindAll("groups").ToList();
                            var roleClaims = identity.FindAll("roles").ToList();
                            
                            Debug.WriteLine($"=== FOUND {groupClaims.Count} GROUP CLAIMS ===");
                            Debug.WriteLine($"=== FOUND {roleClaims.Count} ROLE CLAIMS ===");
                            
                            // Process group claims
                            foreach (var groupClaim in groupClaims)
                            {
                                string groupId = groupClaim.Value;
                                string friendlyName = GroupHelper.GetFriendlyName(groupId);
                                
                                Debug.WriteLine($"Group ID: {groupId} -> Friendly Name: {friendlyName}");
                                
                                // Only add if it's not already a role claim
                                if (!identity.HasClaim(ClaimTypes.Role, friendlyName))
                                {
                                    identity.AddClaim(new Claim(ClaimTypes.Role, friendlyName));
                                }
                            }

                            // Debug: Log all role claims after processing
                            Debug.WriteLine("=== ALL ROLE CLAIMS AFTER PROCESSING ===");
                            var allRoleClaims = identity.FindAll(ClaimTypes.Role).ToList();
                            foreach (var roleClaim in allRoleClaims)
                            {
                                Debug.WriteLine($"Role: {roleClaim.Value}");
                            }

                            return Task.FromResult(0);
                        },
                        AuthenticationFailed = context =>
                        {
                            context.HandleResponse();
                            context.Response.Redirect("/?errormessage=" + context.Exception.Message);
                            return Task.FromResult(0);
                        }
                    }
                });
        }

        private static string EnsureTrailingSlash(string value)
        {
            if (value == null)
            {
                value = string.Empty;
            }

            if (!value.EndsWith("/", StringComparison.Ordinal))
            {
                return value + "/";
            }

            return value;
        }
    }
}
