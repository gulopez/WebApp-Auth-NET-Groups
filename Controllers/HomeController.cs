using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Security.Claims;

namespace WebApp_Auth_NET_Groups.Controllers
{
    public class HomeController : Controller
    {
        [Authorize]
        public ActionResult Index()
        {
            return View();
        }

        [Authorize]
        public ActionResult Claims()
        {
            var claimsIdentity = User.Identity as ClaimsIdentity;
            ViewBag.Claims = claimsIdentity?.Claims.ToList();
            return View();
        }

        [Authorize(Roles = "ADAppTestGroup,Managers")]
        public ActionResult Dashboard()
        {
            return View();
        }

        [Authorize(Roles = "Users")]
        public ActionResult UserPage()
        {
            return View();
        }
    }
}