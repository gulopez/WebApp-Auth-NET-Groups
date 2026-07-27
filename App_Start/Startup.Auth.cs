using Microsoft.Owin;
using Owin;

namespace WebApp_Auth_NET_Groups
{
    /// <summary>
    /// Authentication is now handled entirely by Azure App Service Easy Auth.
    /// The OWIN OpenIdConnect middleware has been removed.
    /// Sign-in/sign-out is delegated to /.auth/login/aad and /.auth/logout.
    /// Claims are read from the X-MS-CLIENT-PRINCIPAL header by EasyAuthHttpModule.
    /// </summary>
    public partial class Startup
    {
        public void ConfigureAuth(IAppBuilder app)
        {
            // No middleware configuration required for Easy Auth.
        }
    }
}

