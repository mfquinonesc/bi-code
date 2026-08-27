using System.Web;
using System.Web.Mvc;

namespace BI_REYMON.Controllers
{
    public class CheckSessionOutAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            string controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName.ToLower();
            HttpSessionStateBase session = filterContext.HttpContext.Session;
            Models.BI_REYMON.Usuario user = (Models.BI_REYMON.Usuario)session["curUser"];
            if (((user == null) && (!session.IsNewSession)) || (session.IsNewSession))
            {
                //send them off to the login page
                var url = new UrlHelper(filterContext.RequestContext);
                var loginUrl = url.Content("~/Cuenta/Login");
                filterContext.HttpContext.Response.Redirect(loginUrl, true);

            }

        }
    }
}
