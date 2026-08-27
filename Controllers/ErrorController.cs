using System.Web.Mvc;

namespace BI_REYMON.Controllers
{
    public class ErrorController : Controller
    {

        [CheckSessionOut]
        public ActionResult error404()
        {
            return View();
        }

        [CheckSessionOut]
        public ActionResult error500(string errorMessage)
        {
            ViewBag.ErrorMessage = errorMessage;
            return View();
        }

        [CheckSessionOut]
        public ActionResult general()
        {
            return View();
        }
    }
}
