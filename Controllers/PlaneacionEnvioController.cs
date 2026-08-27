using BI_REYMON.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace BI_REYMON.Controllers
{

    public class PlaneacionEnvioController : Controller
    {

        #region Campos Privados

        public Models.BI_REYMON.BI_REYMONEntities DB = new Models.BI_REYMON.BI_REYMONEntities();
        BusquedaController Busqueda = new BusquedaController();

        #endregion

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

        #region Grafica_Cema


        [CheckSessionOut]
        public ActionResult Grafica_Cema()
        {

            #region Menu

            List<Models.BI_REYMON.Menu> menu = DB.Menu.Where(x => x.Metodo == "Grafica_Cema").Select(f => f).ToList();
            ViewBag.me = menu;

            #endregion

            #region Recoleccion De Datos

            DateTime diasRequerimiento = DateTime.Today;
            DB.sp_TempGraficaDespacho(3, int.Parse(diasRequerimiento.ToString("yyyyMM")));

            List<Models.BI_REYMON.GraficaDespacho> ListaMensual = DB.GraficaDespacho
                .Where(x => x.Estado == "Aprobado" || x.Estado == "Comprometido"
                && x.FechaEntrega.Value.Year == diasRequerimiento.Year
                && x.FechaEntrega.Value.Month == diasRequerimiento.Month
                ).ToList();


            List<DatoValorGrafica> GraficaMensual = ListaMensual
                .GroupBy(g => g.FechaEntrega)
                .OrderBy(reg => reg.Key).Select(reg => new DatoValorGrafica
                {

                    DatoFecha = reg.Key,
                    Valor = double.Parse(reg.Sum((Models.BI_REYMON.GraficaDespacho su) => su.CantPed).ToString()),
                    CNT_REM = decimal.Parse(reg.Sum((Models.BI_REYMON.GraficaDespacho su) => su.CantRem).ToString())

                }).ToList();

            #endregion

            #region Graficas

            /*Guardar Fecha "Consultada"*/
            ViewBag.fecha123 = diasRequerimiento;
            ViewBag.NombreMes = UtilTool.obtenerMes(diasRequerimiento).ToUpper();

            /*Grafico*/
            ViewBag.GraficaMensual = GraficaMensual;

            /*Div Totales*/
            ViewBag.TotalUnidades = ListaMensual.Sum((Models.BI_REYMON.GraficaDespacho f) => f.CantPed);
            ViewBag.TotalPedidos = ListaMensual.Count();
            ViewBag.diasMensual = GraficaMensual.Count();

            #endregion

            #region Tabla

            /*Tabla*/
            ViewBag.listaPedidos = ListaMensual;

            #endregion

            ViewBag.renderGraficaMensual = RenderViewToString("~/Views/PlaneacionEnvio/RenderView/GraficaMensual.cshtml", ViewBag.GraficaMensual);
            return View();

        }

        [CheckSessionOut]
        public JsonResult FiltroGraficas()
        {

            #region Menu

            List<Models.BI_REYMON.Menu> menu = DB.Menu.Where(x => x.Metodo == "Grafica_Cema").Select(f => f).ToList();
            ViewBag.me = menu;

            #endregion

            #region Recoleccion De Datos

            DateTime diasRequerimiento = DateTime.Parse(Request.Params["fecha"]);
            DB.sp_TempGraficaDespacho(3, int.Parse(diasRequerimiento.ToString("yyyyMM")));

            List<Models.BI_REYMON.GraficaDespacho> ListaMensual = DB.GraficaDespacho
                .Where(x => x.Estado == "Aprobado" || x.Estado == "Comprometido"
                && x.FechaEntrega.Value.Year == diasRequerimiento.Year
                && x.FechaEntrega.Value.Month == diasRequerimiento.Month
                ).ToList();


            List<DatoValorGrafica> GraficaMensual = ListaMensual
                .GroupBy(g => g.FechaEntrega)
                .OrderBy(reg => reg.Key).Select(reg => new DatoValorGrafica
                {
                    DatoFecha = reg.Key,
                    Valor = double.Parse(reg.Sum((Models.BI_REYMON.GraficaDespacho su) => su.CantPed).ToString()),
                    CNT_REM = decimal.Parse(reg.Sum((Models.BI_REYMON.GraficaDespacho su) => su.CantRem).ToString())
                }).ToList();

            #endregion

            #region Graficas

            /*Guardar Fecha "Consultada"*/
            ViewBag.fecha123 = diasRequerimiento;
            ViewBag.NombreMes = UtilTool.obtenerMes(diasRequerimiento).ToUpper();

            /*Grafico*/
            ViewBag.GraficaMensual = GraficaMensual;

            /*Div Totales*/
            ViewBag.TotalUnidades = ListaMensual.Sum((Models.BI_REYMON.GraficaDespacho f) => f.CantPed);
            ViewBag.TotalPedidos = ListaMensual.Count();
            ViewBag.diasMensual = GraficaMensual.Count();

            #endregion

            #region Tabla

            ViewBag.listaPedidos = DB.GraficaDespacho
                .Where(x => (
                DateTime)x.FechaEntrega <= (DateTime)(DateTime?)diasRequerimiento
                && x.Estado != "Cumplido"
                && x.Estado != "Anulado"
                && x.Estado != "En Elaboración"
                ).OrderBy(x => x.FechaEntrega)
                .ToList();


            (from f in DB.GraficaDespacho
             where (DateTime)f.FechaEntrega <= (DateTime)(DateTime?)diasRequerimiento && f.Estado != "Cumplido" && f.Estado != "Anulado" && f.Estado != "En Elaboración"
             orderby f.FechaEntrega
             select f).ToList();

            #endregion

            string mensual = RenderViewToString("~/Views/PlaneacionEnvio/RenderView/GraficaMensual.cshtml", ViewBag.GraficaMensual);

            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                dataGraficaMensual = mensual,
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;

        }

        /*Mostrar Detalle (Actualizar Tabla) */
        [CheckSessionOut]
        public JsonResult MostrarDetalle()
        {

            string mensual = "";
            DateTime diasRequerimiento = DateTime.Parse(Request.Params["fecha"]);

            List<Models.BI_REYMON.GraficaDespacho> listaMensual = DB.GraficaDespacho
                .Where(f => (f.Estado == "Aprobado" || f.Estado == "Comprometido") &&
                f.FechaEntrega.Value.Year == diasRequerimiento.Year &&
                f.FechaEntrega.Value.Month == diasRequerimiento.Month)
                .ToList();

            List<TablaPedidos> ListaMensual2 = listaMensual.Select(reg =>
            {
                var matchingDespacho = DB.GraficaDespacho.FirstOrDefault(f =>
                    f.Id == reg.Id &&
                    f.FechaEntrega.Value.Year == diasRequerimiento.Year &&
                    f.FechaEntrega.Value.Month == diasRequerimiento.Month);

                return new TablaPedidos
                {
                    Pedido = reg.Pedido,
                    ClienteP = reg.Cliente,
                    Cantidad = matchingDespacho?.CantPed ?? 0,
                    fecha = matchingDespacho?.Fecha ?? DateTime.MinValue,
                    fechaEntrega = matchingDespacho?.FechaEntrega ?? DateTime.MinValue,
                    cnt_WMS = reg.CantRem,
                    cnt_FAC = reg.CantFac,
                    ESTADO = reg.Estado,
                    nombre_punto = reg.Punto ?? "",
                    dias_fac = reg.Dia ?? 0,
                    valor = reg.VrSubtotal,
                    cnt_rem = reg.CantRem,
                    SKU = reg.SKU,
                    EMP = reg.EMP,
                };

            }).ToList();

            ViewBag.GraficaMensual241 = ListaMensual2;
            mensual = this.RenderViewToString("~/Views/PlaneacionEnvio/RenderView/DetalleGraficaRender.cshtml", ViewBag.GraficaMensual241);

            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                dataGraficaMensual = mensual,
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;

        }

        #endregion

    }

}