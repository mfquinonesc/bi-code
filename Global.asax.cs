using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace BI_REYMON
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);

            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        //protected void Application_Error(object sender, EventArgs e)
        //{
        //    Exception exception = Server.GetLastError();
        //    Response.Clear();
        //    RouteData route = new RouteData();
        //    route.Values.Add("controller", "Error");
        //    if (exception != null)
        //    {
        //        HttpException httpException = exception as HttpException;
        //        if (httpException != null)
        //        {
        //            switch (httpException.GetHttpCode())
        //            {
        //                case 404:
        //                    route.Values.Add("action", "error404");
        //                    break;
        //                case 500:
        //                    route.Values.Add("action", "error500");
        //                    // Obtener el mensaje de error
        //                    string errorMessage = exception.Message;
        //                    // Agregar el mensaje de error como par�metro
        //                    route.Values.Add("errorMessage", errorMessage);
        //                    break;
        //                default:
        //                    route.Values.Add("action", "general");
        //                    break;
        //            }
        //        }
        //        else
        //        {
        //            route.Values.Add("action", "error500");
        //            // Obtener el mensaje de error
        //            string errorMessage = exception.Message;
        //            // Agregar el mensaje de error y la l�nea exacta como par�metros
        //            route.Values.Add("errorMessage", errorMessage);
        //        }
        //        Server.ClearError();
        //        Response.TrySkipIisCustomErrors = true;
        //    }
        //    IController errorController = new ErrorController();
        //    errorController.Execute(new RequestContext(new HttpContextWrapper(Context), route));
        //}

    }
}
