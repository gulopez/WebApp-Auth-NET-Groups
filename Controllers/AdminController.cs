using System.Web.Mvc;

namespace WebApp_Auth_NET_Groups.Controllers
{
    [Authorize(Roles = "ADAppTestGroup")]
    public class AdminController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}