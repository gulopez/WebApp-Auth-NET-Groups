using System.Web.Mvc;

namespace WebApp_Auth_NET_Groups.Controllers
{
    /// <summary>
    /// Delegates sign-in and sign-out to Azure App Service Easy Auth endpoints.
    /// No OWIN middleware is involved; Azure handles the OpenID Connect flow.
    /// </summary>
    public class AccountController : Controller
    {
        public ActionResult SignIn()
        {
            // Easy Auth catches unauthenticated requests automatically, but
            // an explicit redirect lets views/buttons trigger login on demand.
            string returnUrl = Request.QueryString["returnUrl"] ?? "/";
            return Redirect("/.auth/login/aad?post_login_redirect_url=" + Server.UrlEncode(returnUrl));
        }

        public ActionResult SignOut()
        {
            string callbackUrl = Url.Action("SignOutCallback", "Account", routeValues: null, protocol: Request.Url.Scheme);
            return Redirect("/.auth/logout?post_logout_redirect_uri=" + Server.UrlEncode(callbackUrl));
        }

        public ActionResult SignOutCallback()
        {
            if (Request.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            return View();
        }
    }
}

