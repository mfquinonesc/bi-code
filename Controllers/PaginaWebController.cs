using BI_REYMON.Models;
using BI_REYMON.Utilidades;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace BI_REYMON.Controllers
{
    public class PaginaWebController : Controller
    {
        public Models.BI_REYMON.BI_REYMONEntities DB = new Models.BI_REYMON.BI_REYMONEntities();

        #region FuncionesDesconocidas
        public Devolucion Devolucions(int Periodo)
        {
            int PeriodoIni = int.Parse(Periodo + "01");
            int PeriodoFin = int.Parse(Periodo + DateTime.DaysInMonth(int.Parse(Periodo.ToString().Substring(0, 4)), int.Parse(Periodo.ToString().Substring(4, 2))).ToString());
            DB.sp_TempVentasWeb(PeriodoIni, PeriodoFin);
            List<Models.BI_REYMON.VentasWeb> Lista = DB.VentasWeb.Where(x => x.PERIODO == Periodo && (x.DOCUMENTO.Contains("NEW") || x.DOCUMENTO.Contains("NCW"))).ToList();
            Devolucion devolucion = new Devolucion(Lista.Count(), Math.Abs(Convert.ToDecimal(Lista.Sum(x => x.TOTALC))), Periodo);
            return devolucion;
        }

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

        public int OrderMes(string mes)
        {
            int num;
            for (int i = 0; i < Mes.Length; i = num + 1)
            {
                if (Mes[i].ToUpper() == mes.ToUpper())
                {
                    return i;
                }
                num = i;
            }
            return 0;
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

        #region Dashboard
        [CheckSessionOut]
        public ActionResult IndexWeb(string FiltroFecha)
        {
            List<Models.BI_REYMON.ProyeccionWeb> Proyeccion = new List<Models.BI_REYMON.ProyeccionWeb>();
            string Mes = DateTime.Now.ToString("MMMM").ToUpper();
            string DiaAnterior = DateTime.Now.AddDays(-1).ToString("yyyyMMdd");

            /*VALIDACION DEL PARAMETRO*/
            FiltroFecha = FiltroFecha ?? (DateTime.Now.ToString("yyyy"));

            /*FECHA DE MODIFICACIÓN*/
            ViewBag.me = MenuFecha.Menu("IndexWeb");

            /*DEVOLUCIONES*/
            List<Devolucion> devolucions = new List<Devolucion>();

            /*FALABELLA*/
            List<Falabella> Falabellas = new List<Falabella>();
            for (int mes = 1; mes <= 12; mes++)
            {
                /*CONSULTA FALABELLA*/
                string month = (mes <= 9) ? ("0" + mes) : (mes.ToString());
                int Num = int.Parse(FiltroFecha + month);
                ObjectParameter valor_mes = new ObjectParameter("valor_mes", Num);
                Models.BI_REYMON.sp_TempValorMesFalabella_Result Valor = DB.sp_TempValorMesFalabella(valor_mes).ToList().FirstOrDefault();
                decimal? Cant = (Valor.VALOR_MES != null) ? (Valor.VALOR_MES) : (0);
                Falabella falabella = new Falabella(mes, Cant);
                Falabellas.Add(falabella);

                /*CONSULTA DEVOLUCIONES*/

                devolucions.Add(Devolucions(Num));


            }

            /*LISTADO DE FECHAS PARA FILTRO*/
            List<string> Fechas = DB.ProyeccionWeb.GroupBy(x => x.RYEAR).OrderBy(z => z.FirstOrDefault().RYEAR).Select(c => c.FirstOrDefault().RYEAR).ToList();

            Proyeccion = DB.ProyeccionWeb.Where(x => x.RYEAR == FiltroFecha.Trim()).ToList();
            ViewBag.Proyeccion = Proyeccion;

            List<Proyeccionencabezado> Totales = (from P in Proyeccion
                                                  where P.RMONTH == Mes
                                                  group P by P.RMONTH into Total
                                                  select
                                                  new Proyeccionencabezado
                                                  {
                                                      RMONTH = Total.FirstOrDefault().RMONTH,
                                                      PROWEB = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.PROWEB),
                                                      PROYMERLIB = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.PROMERLIB),
                                                      PROLINIO = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.PROLINIO),
                                                      PRODAFITI = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.PRODAFITI),
                                                      PROEXITO = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.PROEXITO),
                                                      PROFALA = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.PROFALLA),
                                                      PROMAYOR = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.PROMAYOR),
                                                      VENWEB = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.VENWEB),
                                                      VENYMERLIB = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.VENMERLIB),
                                                      VENLINIO = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.VENLINIO),
                                                      VENDAFITI = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.VENDAFITI),
                                                      VENEXITO = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.VENEXITO),
                                                      VENFALA = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.VENFALA),
                                                      VENMAYOR = Total.Sum((Models.BI_REYMON.ProyeccionWeb M) => M.VENMAYOR)

                                                  }).ToList();
            /*Encabezado*/

            /*PRESUPUESTO Y VENTAS MENSUAL */

            ViewBag.totalproyecion = Totales.Sum(X => X.PROWEB + X.PROYMERLIB + X.PROLINIO + X.PRODAFITI + X.PROEXITO + X.PROFALA + X.PROMAYOR);
            //ViewBag.totalventa = Totales.Sum(X => X.VENWEB + X.VENYMERLIB + X.VENLINIO + X.VENDAFITI + X.VENEXITO + X.VENMAYOR) + Falabellas.Where(z => z.Id == int.Parse(DateTime.Now.ToString("MM"))).Select(z => z.Valor).FirstOrDefault();
            ViewBag.totalventa = Totales.Sum(X => X.VENWEB + X.VENYMERLIB + X.VENLINIO + X.VENDAFITI + X.VENEXITO + X.VENMAYOR + X.VENFALA);
            ViewBag.cum = (ViewBag.totalproyecion != 0) ? ((ViewBag.totalventa / ViewBag.totalproyecion) * 100) : (0);

            /*DIA ANTERIOR*/
            DB.sp_TempVentasWeb(int.Parse(DiaAnterior), int.Parse(DiaAnterior));
            ViewBag.valorfactura = DB.VentasWeb.Sum(x => x.TOTALC);
            ViewBag.Ndepedidos = DB.VentasWeb.Select(x => x).ToList().Count();

            ViewBag.CostoTotalInv = 0;
            ViewBag.invecommerce = 0;

            ViewBag.Devoluciones = devolucions;
            ViewBag.ano = FiltroFecha;
            ViewBag.listaaños = Fechas;
            ViewBag.Falabella = Falabellas;

            return View();
        }
        #endregion

        #region Detalle Venta

        [CheckSessionOut]
        public ActionResult Detalle_ventas()
        {

            List<vwventasweb> CO = (from o in DB.VentasWeb
                                    group o by o.CO into reg
                                    select new vwventasweb
                                    {
                                        CO = reg.FirstOrDefault().CO
                                    }).ToList();

            List<vwventasweb> zona = (from z in DB.VentasWeb
                                      group z by z.CO into reg
                                      select new vwventasweb
                                      {
                                          ZONA = reg.FirstOrDefault().CO
                                      }).ToList();

            List<vwventasweb> documento = (from d in DB.VentasWeb
                                           select new vwventasweb
                                           {
                                               DOCUMENTO = d.DOCUMENTO.Replace("-", "").Replace("0", "").Replace("1", "").Replace("2", "").Replace("3", "").Replace("4", "").Replace("5", "").Replace("6", "").Replace("7", "").Replace("8", "").Replace("9", "").Replace(" ", "")
                                           }).ToList();

            List<vwventasweb> documentos2 = (from gr in documento
                                             group gr by gr.DOCUMENTO into reg
                                             select new vwventasweb
                                             {
                                                 DOCUMENTO = reg.FirstOrDefault().DOCUMENTO
                                             }).ToList();

            ViewBag.CO = CO;
            ViewBag.zona = zona;
            ViewBag.documento = documentos2;

            string hoy = DateTime.Now.ToString("yyyyMMdd");
            int final = int.Parse(hoy);

            List<vwventasweb> lista = (from t in DB.VentasWeb
                                       where t.FECHA == final
                                       select new vwventasweb
                                       {
                                           DOCUMENTO = t.DOCUMENTO,
                                           ZONA = t.CO,
                                           CLIENTE = t.CLIENTE,
                                           IDENTIFICACION = t.IDENTIFICACION,
                                           TOTALC = t.TOTALC,
                                           CANT = t.CANT,
                                           FECHA = t.FECHA
                                       }).ToList();

            List<vwventasweb> lista2 = (from t in lista
                                        group t by t.DOCUMENTO into reg
                                        select new vwventasweb
                                        {
                                            DOCUMENTO = reg.FirstOrDefault().DOCUMENTO,
                                            ZONA = reg.FirstOrDefault().ZONA,
                                            ASESOR = reg.FirstOrDefault().ASESOR,
                                            CLIENTE = reg.FirstOrDefault().CLIENTE,
                                            IDENTIFICACION = reg.FirstOrDefault().IDENTIFICACION,
                                            TOTALC = reg.FirstOrDefault().TOTALC,
                                            CANT = reg.FirstOrDefault().CANT,
                                            FECHA = reg.FirstOrDefault().FECHA
                                        }).ToList();

            List<vwventasweb> refe = (from r in lista2.ToList()
                                      select new vwventasweb
                                      {
                                          DOCUMENTO = r.DOCUMENTO,
                                          ZONA = r.ZONA,
                                          ASESOR = r.ASESOR,
                                          CLIENTE = r.CLIENTE,
                                          IDENTIFICACION = r.IDENTIFICACION,
                                          TOTALC = r.TOTALC,
                                          CANT = r.CANT,
                                          FECHA = r.FECHA
                                      }).ToList();

            var data = (from f in refe
                        select new
                        {
                            f.DOCUMENTO,
                            f.ZONA,
                            f.ASESOR,
                            f.CLIENTE,
                            f.IDENTIFICACION,
                            f.TOTALC,
                            f.CANT,
                            f.FECHA
                        }).ToList();

            base.ViewBag.refe = (from reg in data
                                 select new vwventasweb
                                 {
                                     DOCUMENTO = reg.DOCUMENTO,
                                     ZONA = reg.ZONA,
                                     ASESOR = reg.ASESOR,
                                     CLIENTE = reg.CLIENTE,
                                     IDENTIFICACION = reg.IDENTIFICACION,
                                     TOTALC = reg.TOTALC,
                                     CANT = reg.CANT,
                                     FECHA = reg.FECHA
                                 }).ToList();

            ViewBag.lista = lista2;

            return View();
        }

        [CheckSessionOut]
        [HttpPost]
        public ActionResult Detalle_ventas(string COD, string fecha, string fecha2, string tipo)
        {
            int? fechava = Convert.ToInt32(fecha);
            int? fechava2 = Convert.ToInt32(fecha2);
            List<vwventasweb> lista = new List<vwventasweb>();
            DB.sp_TempVentasWeb(fechava, fechava2);
            if (fechava == fechava2 || fechava != fechava2 && tipo != "")
            {
                lista = (from t in DB.VentasWeb
                         where (tipo != "") ? (t.DOCUMENTO.Contains(tipo)) : (tipo == "")
                         select new vwventasweb
                         {

                             DOCUMENTO = t.DOCUMENTO,
                             ZONA = t.CO,
                             CLIENTE = t.CLIENTE,
                             IDENTIFICACION = t.IDENTIFICACION,
                             TOTALC = t.TOTALC,
                             CANT = t.CANT,
                             FECHA = t.FECHA
                         }).ToList();
            }
            if (fechava == fechava2 && tipo == "")
            {
                lista = (from t in DB.VentasWeb
                         where t.FECHA == fechava
                         select new vwventasweb
                         {
                             DOCUMENTO = t.DOCUMENTO,
                             ZONA = t.CO,
                             CLIENTE = t.CLIENTE,
                             IDENTIFICACION = t.IDENTIFICACION,
                             TOTALC = t.TOTALC,
                             CANT = t.CANT,
                             FECHA = t.FECHA
                         }).ToList();
            }
            else
            {
                lista = (from t in DB.VentasWeb
                         where t.FECHA >= fechava && t.FECHA <= fechava2
                         select new vwventasweb
                         {
                             DOCUMENTO = t.DOCUMENTO,
                             ZONA = t.CO,
                             CLIENTE = t.CLIENTE,
                             IDENTIFICACION = t.IDENTIFICACION,
                             TOTALC = t.TOTALC,
                             CANT = t.CANT,
                             FECHA = t.FECHA
                         }).ToList();
            }

            List<vwventasweb> lista2 = (from t in lista
                                        where (COD != "") ? (t.CO == COD) : (COD == "")
                                        group t by t.DOCUMENTO into reg
                                        select new vwventasweb
                                        {
                                            DOCUMENTO = reg.FirstOrDefault().DOCUMENTO,
                                            ZONA = reg.FirstOrDefault().ZONA,
                                            ASESOR = reg.FirstOrDefault().ASESOR,
                                            CLIENTE = reg.FirstOrDefault().CLIENTE,
                                            IDENTIFICACION = reg.FirstOrDefault().IDENTIFICACION,
                                            TOTALC = reg.FirstOrDefault().TOTALC,
                                            CANT = reg.FirstOrDefault().CANT,
                                            FECHA = reg.FirstOrDefault().FECHA
                                        }).ToList();

            List<vwventasweb> refe = (from r in lista2.ToList()
                                      select new vwventasweb
                                      {
                                          DOCUMENTO = r.DOCUMENTO,
                                          ZONA = r.ZONA,
                                          ASESOR = r.ASESOR,
                                          CLIENTE = r.CLIENTE,
                                          IDENTIFICACION = r.IDENTIFICACION,
                                          TOTALC = r.TOTALC,
                                          CANT = r.CANT,
                                          FECHA = r.FECHA
                                      }).ToList();

            var data = (from f in refe
                        select new
                        {
                            f.DOCUMENTO,
                            f.ZONA,
                            f.ASESOR,
                            f.CLIENTE,
                            f.IDENTIFICACION,
                            f.TOTALC,
                            f.CANT
                        }).ToList();

            ViewBag.lista = lista2;
            ViewBag.refe = refe;

            List<vwventasweb> CO = (from o in DB.VentasWeb
                                    group o by o.CO into reg
                                    select new vwventasweb
                                    {
                                        CO = reg.FirstOrDefault().CO
                                    }).ToList();

            List<vwventasweb> zona = (from z in DB.VentasWeb
                                      group z by z.CO into reg
                                      select new vwventasweb
                                      {
                                          ZONA = reg.FirstOrDefault().CO
                                      }).ToList();

            List<vwventasweb> documento = (from d in DB.VentasWeb
                                           select new vwventasweb
                                           {
                                               DOCUMENTO = d.DOCUMENTO.Replace("-", "").Replace("0", "").Replace("1", "").Replace("2", "").Replace("3", "").Replace("4", "").Replace("5", "").Replace("6", "").Replace("7", "").Replace("8", "").Replace("9", "").Replace(" ", "")
                                           }).ToList();

            List<vwventasweb> documentos2 = (from gr in documento
                                             group gr by gr.DOCUMENTO into reg
                                             select new vwventasweb
                                             {
                                                 DOCUMENTO = reg.FirstOrDefault().DOCUMENTO
                                             }).ToList();

            ViewBag.CO = CO;
            ViewBag.zona = zona;
            ViewBag.documento = documentos2;
            ViewBag.fecha = fecha;
            ViewBag.fecha2 = fecha2;

            return View();
        }

        #endregion

    }
}
