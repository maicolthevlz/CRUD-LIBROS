using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Back_End_libros
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Habilita CORS para permitir conexiones desde Angular
            config.EnableCors();


            // Habilita rutas usando atributos [Route]
            config.MapHttpAttributeRoutes();


            // Ruta general de la API
            // Ejemplo:
            // GET api/libros
            // GET api/libros/1
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new
                {
                    id = RouteParameter.Optional
                }
            );


            // Configura JSON como formato principal
            config.Formatters.JsonFormatter
                .SupportedMediaTypes
                .Add(
                    new MediaTypeHeaderValue("text/html")
                );
        }
    }
}