using System.Web.Mvc;
using System.Web.Routing;

namespace StoreAdmin.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalFilters.Filters.Add(new HandleErrorAttribute());
            GlobalFilters.Filters.Add(new AuthorizeAttribute { Roles = "LARKSPAN\\StoreAdmins" });
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}
