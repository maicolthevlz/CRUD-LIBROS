using System;
using System.Data.Entity;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

using Back_End_libros.App_Start;
using Back_End_libros.Data;

namespace Back_End_libros
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();


            // Configuración de Entity Framework
            EntityFrameworkConfig.Register();


            // Fuerza la creación de la base de datos si no existe
            using (var db = new ApplicationDbContext())
            {
                db.Database.Initialize(false);
            }


            // Configuración de Web API
            GlobalConfiguration.Configure(WebApiConfig.Register);


            // Configuración MVC que trae la plantilla
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);


            RouteConfig.RegisterRoutes(RouteTable.Routes);


            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
    }
}