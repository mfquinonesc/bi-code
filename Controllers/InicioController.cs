using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace BI_REYMON.Controllers
{
    public class InicioController : Controller
    {
        public Models.BI_REYMON.BI_REYMONEntities Db = new Models.BI_REYMON.BI_REYMONEntities();

        #region Global
        public int OrdenMes(string mes)
        {
            switch (mes)
            {
                case "ENERO":
                    return 1;
                case "FEBRERO":
                    return 2;
                case "MARZO":
                    return 3;
                case "ABRIL":
                    return 4;
                case "MAYO":
                    return 5;
                case "JUNIO":
                    return 6;
                case "JULIO":
                    return 7;
                case "AGOSTO":
                    return 8;
                case "SEPTIEMBRE":
                    return 9;
                case "OCTUBRE":
                    return 10;
                case "NOVIEMBRE":
                    return 11;
                case "DICIEMBRE":
                    return 12;
                default:
                    return 1;
            }
        }

        public string RenderViewToString(string viewName, object model)
        {
            base.ViewData.Model = model;
            using (StringWriter sw = new StringWriter())
            {
                ViewEngineResult viewResult = ViewEngines.Engines.FindPartialView(base.ControllerContext, viewName);
                ViewContext viewContext = new ViewContext(base.ControllerContext, viewResult.View, base.ViewData, base.TempData, sw);
                viewResult.View.Render(viewContext, sw);
                viewResult.ViewEngine.ReleaseView(base.ControllerContext, viewResult.View);
                return sw.GetStringBuilder().ToString();
            }
        }
        #endregion

        #region Index
        [CheckSessionOut]
        public ActionResult Index()
        {
            DateTime fechaActual1 = DateTime.Now;
            DateTime horafechaActual1 = Convert.ToDateTime(fechaActual1);
            DateTime Hora = Convert.ToDateTime("06:00");
            DateTime HoraLimite = Convert.ToDateTime("17:00");
            if (horafechaActual1.Hour < 17)
            {
                int Horas = (int)(fechaActual1 - Hora).TotalHours;
                ViewBag.Horas = Horas;
            }
            else
            {
                int Horas = (int)(HoraLimite - Hora).TotalHours;
                ViewBag.Horas = Horas;
            }

            decimal? ped = default(decimal);
            int hoy = int.Parse(DateTime.Now.AddDays(-1.0).ToString("yyyyMMdd"));
            string hoy2 = DateTime.Now.AddDays(-1.0).ToString("dd/MM");

            int num2;
            for (int i = -1; i > -30; i = num2 - 1)
            {
                hoy = int.Parse(DateTime.Now.AddDays(i).ToString("yyyyMMdd"));
                hoy2 = DateTime.Now.AddDays(i).ToString("dd/MM");
                ped = (from f in Db.ListaPedidos
                       where f.FechaFactura == (int?)hoy && f.Estado != "Anulado"
                       select f).Count();
                decimal? num = ped;
                if (num.GetValueOrDefault() > 0 && num.HasValue)
                {
                    i = -30;
                }
                num2 = i;
            }

            ped = (from f in Db.ListaPedidos
                   where f.FechaFactura == (int?)hoy && f.Estado != "Anulado"
                   select f).Sum((Models.BI_REYMON.ListaPedidos f) => (f.CantPed != 0m) ? f.CantPed : 0m);

            decimal? fac = (from f in Db.ListaPedidos
                            where f.FechaFactura == (int?)hoy && f.Estado != "Anulado"
                            select f).Sum((Models.BI_REYMON.ListaPedidos f) => f.CantFac);

            double? ontime = (from f in Db.ListaPedidos
                              where f.FechaFactura == (int?)hoy && f.Estado != "Anulado"
                              where f.CondicionPago != "Contado"
                              select f).Average((Models.BI_REYMON.ListaPedidos f) => f.OntimeCedi);

            base.ViewBag.ped = ped;
            base.ViewBag.fac = fac;
            base.ViewBag.dia = hoy2;
            base.ViewBag.ontime = ontime;


            return View();
        }

        #endregion

    }
}

