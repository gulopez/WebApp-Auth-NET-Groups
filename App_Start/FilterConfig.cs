using System.Web;
using System.Web.Mvc;

namespace WebApp_Auth_NET_Groups
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
