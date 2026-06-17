using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace PortaRosaApp
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Productos", action = "Index", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "RestablecerClave",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Login", action = "RestablecerClave", id = UrlParameter.Optional }
            );
        }
    }
}
