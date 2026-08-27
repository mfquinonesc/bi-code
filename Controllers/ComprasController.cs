using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;

namespace BI_REYMON.Controllers
{
    public class ComprasController : Controller
    {
        public Models.BI_REYMON.BI_REYMONEntities DB = new Models.BI_REYMON.BI_REYMONEntities();
        //public BusquedaController Busqueda = new BusquedaController();

        #region Global
        public string[] Mes = new string[12]
{
        "Enero",
        "Febrero",
        "Marzo",
        "Abril",
        "Mayo",
        "Junio",
        "Julio",
        "Agosto",
        "Septiembre",
        "Octubre",
        "Noviembre",
        "Diciembre"
};
        #endregion

        #region KpiSuministros
        [CheckSessionOut]
        public ActionResult KpiSuministros(string Filtro)
        {
            if (Filtro == null)
            {
                Filtro = DateTime.Now.ToString("yyyy");
            }

            //Consultas para los totales de cada columna 
            List<Models.BI_REYMON.KpiCompras> VentasAño = (from v in DB.KpiCompras
                                                           where v.RYEAR == Filtro
                                                           where v.RMONTH != null
                                                           group v by v.RMONTH into KpiCompras
                                                           select KpiCompras.FirstOrDefault()).OrderBy(x => x.PERIODO).ToList();

            ViewBag.months = VentasAño;
            ViewBag.fe = int.Parse(Filtro);
            return View();
        }
        #endregion

    }
}