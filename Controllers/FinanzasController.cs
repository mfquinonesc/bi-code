using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace BI_REYMON.Controllers
{
    public class FinanzasController : Controller
    {
        public Models.BI_REYMON.BI_REYMONEntities Db = new Models.BI_REYMON.BI_REYMONEntities();

        #region Global
        [CheckSessionOut]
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

        #region Ventas Totales
        [CheckSessionOut]
        public ActionResult ProyeccionVentas(string Filtro)
        {
            if (Filtro == null)
            {
                Filtro = DateTime.Now.ToString("yyyy");
            }

            //Consultas para los totales de cada columna 
            List<Models.BI_REYMON.VentasTotales> VentasAño = (from v in Db.VentasTotales
                                                              where v.RYEAR == Filtro
                                                              where v.RMONTH != null
                                                              group v by v.RMONTH into ventasTotales
                                                              select ventasTotales.FirstOrDefault()).OrderBy(x => x.PERIODO).ToList();

            ViewBag.ProCT = VentasAño.Select(x => x.PREREYMON).ToList().Sum();
            ViewBag.ConCT = VentasAño.Select(x => x.EJECONSIGNACION).ToList().Sum();
            ViewBag.ExCT = VentasAño.Select(x => x.EJEEXPORT).ToList().Sum();
            ViewBag.FaCT = VentasAño.Select(x => x.EJEREYMON).ToList().Sum();
            ViewBag.DeCT = VentasAño.Select(x => x.EJEDEVTRA).ToList().Sum();
            ViewBag.DesCT = VentasAño.Select(x => x.DESCU).ToList().Sum();
            ViewBag.ProTi = VentasAño.Select(x => x.PRETIENDA).ToList().Sum();
            ViewBag.VentTi = VentasAño.Select(x => x.EJETIENDA).ToList().Sum();
            ViewBag.ProPro = VentasAño.Select(x => x.PREPROYECTOS).ToList().Sum();
            ViewBag.VenPro = VentasAño.Select(x => x.EJEPROYECTOS).ToList().Sum();
            ViewBag.ProOnl = VentasAño.Select(x => x.PREONLINE).ToList().Sum();
            ViewBag.Venpag = VentasAño.Select(x => x.EJEPAGINA).ToList().Sum();
            ViewBag.VenMark = VentasAño.Select(x => x.EJEMARKET).ToList().Sum();
            //Fin de consultas

            ViewBag.Ventastotales = VentasAño;
            ViewBag.fe = int.Parse(Filtro);
            return View();
        }

        #endregion

    }

}

