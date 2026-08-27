using BI_REYMON.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace BI_REYMON.Controllers
{

    public class TiendaController : Controller
    {

        public Models.BI_REYMON.BI_REYMONEntities DB = new Models.BI_REYMON.BI_REYMONEntities();

        #region RenderView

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

        #region VentasTienda

        [CheckSessionOut]
        public ActionResult VentasTienda(string co, string fecha)
        {

            try
            {

                DB.Database.CommandTimeout = 600;
                List<decimal> Acumulado = new List<decimal>();
                List<decimal> TotalVenta = new List<decimal>();
                decimal? VentaMes = 0;
                decimal? ProyeccionMes = 0;
                string mesAc = DateTime.Now.ToString("MMMM");

                if (fecha == null)
                    fecha = DateTime.Now.ToString("yyyy");

                var PuntoVenta = " ";

                if (co != null)
                    PuntoVenta = (from p in DB.Gen_PuntosTienda where p.f285_descripcion == co select p.f223_id_co).FirstOrDefault().ToString();
                else
                    PuntoVenta = "055";

                int dia = Convert.ToInt32(DateTime.Now.ToString("dd")) - 1;
                int mes = Convert.ToInt32(DateTime.Now.ToString("MM"));

                string pasado = "";
                string mes1 = "";

                if (dia <= 9)
                    pasado = "0" + dia + "";
                else
                    pasado = dia + "";

                if (mes <= 9)
                    mes1 = "0" + mes + "";
                else
                    mes1 = mes + "";

                //string año = fecha;
                string periodo = fecha + mes1 + pasado;
                int peri = int.Parse(periodo);

                //obtener los años en donde se tienen valores 

                ViewBag.listafecha = fecha;

                //obtener puntos de venta 
                List<string> Puntoventa = (from p in DB.Gen_PuntosTienda select p.f285_descripcion).ToList();
                string title = (from p in DB.Gen_PuntosTienda where p.f223_id_co == PuntoVenta select p.f285_descripcion).FirstOrDefault();

                ViewBag.pv = Puntoventa;
                ViewBag.Centro = title;

                //obtener datos de proyeccion y ventas totales
                List<Models.BI_REYMON.ProyeccionTienda> VentasAño = (from v in DB.ProyeccionTienda
                                                                     where v.RYEAR == fecha && v.CO == PuntoVenta
                                                                     select v).ToList();
                ViewBag.Ventastotales = VentasAño;

                List<decimal?> VentastotalesB = (from v in VentasAño select v.VENTAS).ToList();

                List<decimal?> VentastotalesD = (from v in VentasAño
                                                     //Si es el año actual se cumple los where
                                                 where v.PERIODO >= int.Parse(DateTime.Now.ToString("yyyy") + 01)
                                                 where v.PERIODO <= int.Parse(DateTime.Now.ToString("yyyy") + DateTime.Now.ToString("MM"))
                                                 select v.VENTAS).ToList();

                decimal? VentastotalesA = VentastotalesB.Sum();
                decimal? VentastotalesC = VentastotalesD.Sum();

                List<decimal?> ProyecciontotalB = (from v in VentasAño select v.PRESUPUESTO).ToList();

                List<decimal?> ProyecciontotalD = (from v in VentasAño
                                                       //Si es el año actual se cumple los where
                                                   where v.PERIODO >= int.Parse(DateTime.Now.ToString("yyyy") + 01)
                                                   where v.PERIODO <= int.Parse(DateTime.Now.ToString("yyyy") + DateTime.Now.ToString("MM"))
                                                   select v.PRESUPUESTO).ToList();



                decimal? ProyecciontotalA = ProyecciontotalB.Sum();
                decimal? ProyecciontotalC = ProyecciontotalD.Sum();

                List<string> Months = (from v in VentasAño where v.VENTAS != 0 select v.RMONTH).ToList();

                //Solo meses que han tenido ventas
                List<decimal?> Ventas = (from v in VentasAño where v.VENTAS != 0 select v.VENTAS).ToList();
                List<decimal?> Presupuesto = (from v in VentasAño where v.VENTAS != 0 select v.PRESUPUESTO).ToList();
                ViewBag.ven = Ventas;
                ViewBag.pro = Presupuesto;
                ViewBag.Mo = Months;

                //Envio de datos a la vista Grafico en formato JSON
                base.ViewBag.grafico = RenderViewToString("~/Views/Tienda/RenderView/Grafico.cshtml", ViewBag.ven);
                base.ViewBag.proyeccion = RenderViewToString("~/Views/Tienda/RenderView/Grafico.cshtml", ViewBag.pro);
                base.ViewBag.meses = RenderViewToString("~/Views/Tienda/RenderView/Grafico.cshtml", ViewBag.Mo);
                base.ViewBag.año = RenderViewToString("~/Views/Tienda/RenderView/Grafico.cshtml", ViewBag.listafecha);

                //Cumplimiento del Mes
                VentaMes = (from v in VentasAño
                            where v.RMONTH == mesAc.ToUpper()
                            select v.VENTAS).FirstOrDefault();

                ProyeccionMes = (from v in VentasAño
                                 where v.RMONTH == mesAc.ToUpper()
                                 select v.PRESUPUESTO).FirstOrDefault();


                ViewBag.Cumplimiento = 0;
                if (VentaMes != null && ProyeccionMes != null && VentasAño != null)
                {

                    ViewBag.Cumplimiento = VentaMes != 0 && ProyeccionMes != 0 ? ((VentaMes / ProyeccionMes) * 100) : (0);
                    foreach (var item in VentasAño)
                    {

                        TotalVenta.Add((decimal)item.VENTAS);
                        if (item.PRESUPUESTO != 0)
                        {

                            var cum = (item.VENTAS / item.PRESUPUESTO) * 100;
                            Acumulado.Add((decimal)cum);

                        }
                        else
                            Acumulado.Add(0);

                    }

                }
                else
                {

                    VentaMes = 0;
                    ProyeccionMes = 0;

                }

                //Ventas por punto de venta 
                int inicio = int.Parse(fecha + "01" + "01");
                int fin = int.Parse(fecha + "12" + "31");

                List<Models.BI_REYMON.VentasTienda> VentasxCO = (from p in DB.VentasTienda
                                                                 where p.CO == PuntoVenta && p.FECHA >= inicio && p.FECHA <= fin
                                                                 select p).ToList();

                ViewBag.lista = VentasxCO;
                decimal? total = (from p in VentasxCO select p.TOTALC).ToList().Sum(); ;
                ViewBag.TotalC = total;

                //Ventas del dia anterior
                List<decimal?> Numventa = (from p in VentasxCO
                                           where p.FECHA == peri
                                           select p.TOTALC).ToList();

                if (Numventa == null)
                {

                    ViewBag.VentasNumDiaAnt = 0;
                    ViewBag.VentasDiaAnt = 0;

                }
                else
                {

                    ViewBag.VentasNumDiaAnt = Numventa.Sum();
                    ViewBag.VentasDiaAnt = Numventa.Count();

                }

                ViewBag.TotalAcum = Acumulado.Sum();
                ViewBag.TotalPro = ProyecciontotalA;
                ViewBag.TotalPro2 = ProyecciontotalC;

                ViewBag.TotalVenta = VentastotalesA;
                ViewBag.TotalVenta2 = VentastotalesC;

                ViewBag.VenMes = VentaMes;
                ViewBag.ProyecMes = ProyeccionMes;
                ViewBag.AñoFiltro = fecha;

                return View();

            }
            catch (Exception ex)
            {

                return View(ex);

            }


        }

        #endregion

        #region Analisis Tienda

        [CheckSessionOut]

        public ActionResult AnalisisTienda()
        {
            List<Models.BI_REYMON.Menu> menu = (from f in DB.Menu
                                                where f.Metodo == "AnalisisTienda"
                                                select f).ToList();
            base.ViewBag.me = menu;

            var PunVenta = "055";
            string fechainicial = DateTime.Now.ToString("yyyy") + "01";
            string fechafinal = DateTime.Now.ToString("yyyyMM");

            int fechaini = int.Parse(fechainicial);
            int fechafin = int.Parse(fechafinal);

            DateTime dateTime_temp = new DateTime(int.Parse(fechainicial.Substring(0, 4)), int.Parse(fechainicial.Substring(4, 2)), 1);
            DateTime dateTime_temp2 = new DateTime(int.Parse(fechafinal.Substring(0, 4)), int.Parse(fechafinal.Substring(4, 2)), 1);
            ViewBag.Fecha = dateTime_temp.ToString("MMMMM").ToUpper() + " " + fechainicial.Substring(0, 4) + " - " + dateTime_temp2.ToString("MMMMM").ToUpper() + " " + fechafinal.Substring(0, 4);

            //SP GRAFICOS CIRCULARES
            DB.sp_TempTopVentasTienda(1, fechaini, fechafin, PunVenta, " ", 0);
            List<Models.BI_REYMON.Top_Ventas> top_Ventas = (from s in DB.Top_Ventas select s).ToList();
            ViewBag.top_Ventas = top_Ventas;
            ViewBag.VentasTotales = top_Ventas.Where(x => x.Referencia == "HOMBRE" || x.Referencia == "MUJER" || x.Referencia == "NIÑO" || x.Referencia == "NIÑA" || x.Referencia == "CALCETINES").Sum(x => x.Val);
            //SP GRAFICOS CIRCULARES FINISH


            //SP GRAFICOS LINEALES
            DB.sp_TempTopVentasTienda(3, fechaini, fechafin, PunVenta, "HOMBRE", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaHombre = (from s in DB.Top_Ventas select s).OrderBy(x => x.Referencia).ToList();
            ViewBag.LineaHombre = LineaHombre;

            DB.sp_TempTopVentasTienda(3, fechaini, fechafin, PunVenta, "MUJER", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaMujer = (from s in DB.Top_Ventas select s).OrderBy(x => x.Referencia).ToList();
            ViewBag.LineaMujer = LineaMujer;

            DB.sp_TempTopVentasTienda(3, fechaini, fechafin, PunVenta, "NIÑO", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaNino = (from s in DB.Top_Ventas select s).OrderBy(x => x.Referencia).ToList();
            ViewBag.LineaNino = LineaNino;

            DB.sp_TempTopVentasTienda(3, fechaini, fechafin, PunVenta, "NIÑA", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaNina = (from s in DB.Top_Ventas select s).OrderBy(x => x.Referencia).ToList();
            ViewBag.LineaNina = LineaNina;
            //SP GRAFICOS LINEALES FINISH


            //SP GRAFICOS LINEALES REFE+ VENDIDAS
            DB.sp_TempTopVentasTienda(2, fechaini, fechafin, PunVenta, "HOMBRE", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaRefHombre = (from s in DB.Top_Ventas select s).OrderByDescending(x => x.Val).Take(3).ToList();
            ViewBag.LineaRefHombre = LineaRefHombre;

            DB.sp_TempTopVentasTienda(2, fechaini, fechafin, PunVenta, "MUJER", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaRefMujer = (from s in DB.Top_Ventas select s).OrderByDescending(x => x.Val).Take(3).ToList();
            ViewBag.LineaRefMujer = LineaRefMujer;

            DB.sp_TempTopVentasTienda(2, fechaini, fechafin, PunVenta, "NIÑO", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaRefNino = (from s in DB.Top_Ventas select s).OrderByDescending(x => x.Val).Take(3).ToList();
            ViewBag.LineaRefNino = LineaRefNino;

            DB.sp_TempTopVentasTienda(2, fechaini, fechafin, PunVenta, "NIÑA", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaRefNina = (from s in DB.Top_Ventas select s).OrderByDescending(x => x.Val).Take(3).ToList();
            ViewBag.LineaRefNina = LineaRefNina;
            //SP GRAFICOS LINEALES REFE+ VENDIDAS FINISH


            //SELECT MODAL
            ViewBag.Linea = (from f in DB.SKU
                             orderby f.LINEA
                             group f by f.LINEA into reg
                             select new analisisVenta
                             {
                                 Linea = reg.FirstOrDefault().LINEA
                             }).Distinct().ToList();

            ViewBag.Centro = (from p in DB.Gen_PuntosTienda where p.f223_id_co == PunVenta select p.f285_descripcion).FirstOrDefault();
            List<string> Puntoventa = (from p in DB.Gen_PuntosTienda select p.f285_descripcion).ToList();
            ViewBag.pv = Puntoventa;
            ViewBag.fechainicio = fechaini;
            ViewBag.fechafinal = fechafin;
            //FINISH SELECT MODAL

            //Grafico Circular
            base.ViewBag.Grafica1 = RenderViewToString("~/Views/Tienda/RenderView/GraficosCirculares.cshtml", ViewBag.top_Ventas);

            //Grafico Lineal
            base.ViewBag.GraficaLinea1 = RenderViewToString("~/Views/Tienda/RenderView/GraficoLinealHombre.cshtml", ViewBag.hombre);
            base.ViewBag.GraficaLinea2 = RenderViewToString("~/Views/Tienda/RenderView/GraficoLinealMujer.cshtml", ViewBag.LineaMujer);
            base.ViewBag.GraficaLinea3 = RenderViewToString("~/Views/Tienda/RenderView/GraficoLinealNino.cshtml", ViewBag.LineaNino);
            base.ViewBag.GraficaLinea4 = RenderViewToString("~/Views/Tienda/RenderView/GraficoLinealNina.cshtml", ViewBag.LineaNina);

            //TOTAL
            base.ViewBag.GraficaVentasTotales = RenderViewToString("~/Views/Tienda/RenderView/GraficoVentasTotales.cshtml", ViewBag.VentasTotales);
            return View();
        }

        public JsonResult BuscarAnalisisTienda(string puntoVenta, string fechainicial, string fechafinal, string linea)
        {
            List<Models.BI_REYMON.Menu> menu = (from f in DB.Menu
                                                where f.Metodo == "AnalisisTienda"
                                                select f).ToList();
            base.ViewBag.me = menu;

            var PunVenta = (from p in DB.Gen_PuntosTienda where p.f285_descripcion == puntoVenta select p.f223_id_co).FirstOrDefault();
            int fechaini = (fechainicial != null) ? (int.Parse(fechainicial)) : (int.Parse(DateTime.Now.ToString("yyyy") + "01"));
            int fechafin = (fechainicial != null) ? (int.Parse(fechafinal)) : (int.Parse(DateTime.Now.ToString("yyyyMM")));

            //SP GRAFICOS CIRCULARES
            DB.sp_TempTopVentasTienda(1, fechaini, fechafin, PunVenta, " ", 0);
            List<Models.BI_REYMON.Top_Ventas> top_Ventas = (from s in DB.Top_Ventas select s).ToList();
            ViewBag.top_Ventas = top_Ventas;
            ViewBag.VentasTotales = linea != "" ? (top_Ventas.Where(x => x.Referencia == linea).Select(x => x.Val).FirstOrDefault()) : (top_Ventas.Where(x => x.Referencia == "HOMBRE" || x.Referencia == "MUJER" || x.Referencia == "NIÑO" || x.Referencia == "NIÑA" || x.Referencia == "CALCETINES").Sum(x => x.Val));
            //SP GRAFICOS CIRCULARES FINISH

            //SP GRAFICOS LINEALES
            DB.sp_TempTopVentasTienda(3, fechaini, fechafin, PunVenta, "HOMBRE", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaHombre = (from s in DB.Top_Ventas select s).OrderBy(x => x.Referencia).ToList();
            ViewBag.LineaHombre = LineaHombre;

            DB.sp_TempTopVentasTienda(3, fechaini, fechafin, PunVenta, "MUJER", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaMujer = (from s in DB.Top_Ventas select s).OrderBy(x => x.Referencia).ToList();
            ViewBag.LineaMujer = LineaMujer;

            DB.sp_TempTopVentasTienda(3, fechaini, fechafin, PunVenta, "NIÑO", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaNino = (from s in DB.Top_Ventas select s).OrderBy(x => x.Referencia).ToList();
            ViewBag.LineaNino = LineaNino;

            DB.sp_TempTopVentasTienda(3, fechaini, fechafin, PunVenta, "NIÑA", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaNina = (from s in DB.Top_Ventas select s).OrderBy(x => x.Referencia).ToList();
            ViewBag.LineaNina = LineaNina;
            //SP GRAFICOS LINEALES FINISH

            //SP GRAFICOS LINEALES REFE+ VENDIDAS
            DB.sp_TempTopVentasTienda(2, fechaini, fechafin, PunVenta, "HOMBRE", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaRefHombre = (from s in DB.Top_Ventas select s).OrderByDescending(x => x.Val).Take(3).ToList();
            ViewBag.LineaRefHombre = LineaRefHombre;

            DB.sp_TempTopVentasTienda(2, fechaini, fechafin, PunVenta, "MUJER", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaRefMujer = (from s in DB.Top_Ventas select s).OrderByDescending(x => x.Val).Take(3).ToList();
            ViewBag.LineaRefMujer = LineaRefMujer;

            DB.sp_TempTopVentasTienda(2, fechaini, fechafin, PunVenta, "NIÑO", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaRefNino = (from s in DB.Top_Ventas select s).OrderByDescending(x => x.Val).Take(3).ToList();
            ViewBag.LineaRefNino = LineaRefNino;

            DB.sp_TempTopVentasTienda(2, fechaini, fechafin, PunVenta, "NIÑA", 0);
            List<Models.BI_REYMON.Top_Ventas> LineaRefNina = (from s in DB.Top_Ventas select s).OrderByDescending(x => x.Val).Take(3).ToList();
            ViewBag.LineaRefNina = LineaRefNina;
            //SP GRAFICOS LINEALES REFE+ VENDIDAS FINISH

            DateTime dateTime_temp = new DateTime(int.Parse(fechainicial.Substring(0, 4)), int.Parse(fechainicial.Substring(4, 2)), 1);
            DateTime dateTime_temp2 = new DateTime(int.Parse(fechafinal.Substring(0, 4)), int.Parse(fechafinal.Substring(4, 2)), 1);


            //SELECT MODAL
            ViewBag.Linea = (from f in DB.SKU
                             orderby f.LINEA
                             group f by f.LINEA into reg
                             select new analisisVenta
                             {
                                 Linea = reg.FirstOrDefault().LINEA
                             }).Distinct().ToList();
            ViewBag.Centro = (from p in DB.Gen_PuntosTienda where p.f223_id_co == PunVenta select p.f285_descripcion).FirstOrDefault();
            List<string> Puntoventa = (from p in DB.Gen_PuntosTienda select p.f285_descripcion).ToList();
            ViewBag.pv = Puntoventa;
            ViewBag.fechainicio = fechaini;
            ViewBag.fechafinal = fechafin;
            //FINISH SELECT MODAL

            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                Fechas = dateTime_temp.ToString("MMMMM").ToUpper() + " " + fechainicial.Substring(0, 4) + " - " + dateTime_temp2.ToString("MMMMM").ToUpper() + " " + fechafinal.Substring(0, 4),
                dataDetalle = RenderViewToString("~/Views/Tienda/RenderView/GraficosCirculares.cshtml", ViewBag.top_Ventas),
                GraficLinea1 = RenderViewToString("~/Views/Tienda/RenderView/GraficoLinealHombre.cshtml", ViewBag.hombre),
                GraficLinea2 = RenderViewToString("~/Views/Tienda/RenderView/GraficoLinealMujer.cshtml", ViewBag.LineaMujer),
                GraficLinea3 = RenderViewToString("~/Views/Tienda/RenderView/GraficoLinealNino.cshtml", ViewBag.LineaNino),
                GraficLinea4 = RenderViewToString("~/Views/Tienda/RenderView/GraficoLinealNina.cshtml", ViewBag.LineaNina),
                GraficTotal = RenderViewToString("~/Views/Tienda/RenderView/GraficoVentasTotales.cshtml", ViewBag.VentasTotales),
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;
        }

        #endregion

    }

}
