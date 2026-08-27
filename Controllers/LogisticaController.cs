using BI_REYMON.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace BI_REYMON.Controllers
{

    public class LogisticaController : Controller
    {

        public Models.BI_REYMON.BI_REYMONEntities DB = new Models.BI_REYMON.BI_REYMONEntities();
        BusquedaController Busqueda = new BusquedaController();

        [CheckSessionOut]
        public string RenderViewToString(string viewName, object model)
        {
            ViewData.Model = model;
            using (StringWriter sw = new StringWriter())
            {

                ViewEngineResult viewResult = ViewEngines.Engines.FindPartialView(ControllerContext, viewName);
                ViewContext viewContext = new ViewContext(ControllerContext, viewResult.View, ViewData, TempData, sw);
                viewResult.View.Render(viewContext, sw);
                viewResult.ViewEngine.ReleaseView(ControllerContext, viewResult.View);
                return sw.GetStringBuilder().ToString();
            }
        }

        #region Planeacion Despacho

        [CheckSessionOut]
        public ActionResult Grafica_Pedido()
        {

            #region Menu
            List<Models.BI_REYMON.Menu> menu = DB.Menu.Where(x => x.Metodo == "Grafica_Pedido").Select(f => f).ToList();
            ViewBag.me = menu;
            #endregion

            #region Recoleccion De Datos

            DateTime diasRequerimiento = DateTime.Today;
            DB.sp_TempGraficaDespacho(1, int.Parse(diasRequerimiento.ToString("yyyyMM")));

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


            List<Models.BI_REYMON.GraficaDespacho> Retenidos = DB.GraficaDespacho
                .Where(x => x.Estado == "Retenido"
                && x.FechaEntrega.Value.Year == diasRequerimiento.Year
                && x.FechaEntrega.Value.Month == diasRequerimiento.Month
                ).ToList();

            List<DatoValorGrafica> GraficaMensual2 = Retenidos
                .GroupBy(g => g.FechaEntrega)
                .OrderBy(reg => reg.Key)
                .Select(reg => new DatoValorGrafica
                {

                    DatoFecha = reg.Key,
                    Dato = UtilTool.obtenerMes(reg.FirstOrDefault().FechaEntrega).ToUpper() + reg.FirstOrDefault().FechaEntrega.Value.Day,
                    Valor = double.Parse(reg.Sum((Models.BI_REYMON.GraficaDespacho su) => su.CantPed).ToString())

                })
                .ToList();

            #endregion

            #region Graficas

            /*Guardar Fecha "Consultada"*/
            ViewBag.fecha123 = diasRequerimiento;
            ViewBag.NombreMes = UtilTool.obtenerMes(diasRequerimiento).ToUpper();

            /*Grafico*/
            ViewBag.GraficaMensual = GraficaMensual;
            ViewBag.GraficaMensual1 = GraficaMensual2;

            /*Div Totales*/
            ViewBag.TotalUnidades = ListaMensual.Sum((Models.BI_REYMON.GraficaDespacho f) => f.CantPed);
            ViewBag.TotalPedidos = ListaMensual.Count();
            ViewBag.diasMensual = GraficaMensual.Count();

            ViewBag.cantidadap = ListaMensual.Count();
            ViewBag.cantidadret = Retenidos.Count();
            ViewBag.TotalValor = ListaMensual.Sum((Models.BI_REYMON.GraficaDespacho f) => f.VrSubtotal);
            #endregion

            #region Tabla

            /*Tabla*/
            ViewBag.listaPedidos = ListaMensual;

            #endregion

            ViewBag.renderGraficaMensual = RenderViewToString("~/Views/Logistica/RenderView/GraficaMensual.cshtml", ViewBag.GraficaMensual);
            return View();

        }

        /**/
        [CheckSessionOut]
        public JsonResult FiltroGraficas()
        {

            #region Menu
            List<Models.BI_REYMON.Menu> menu = DB.Menu.Where(x => x.Metodo == "Grafica_Pedido").Select(f => f).ToList();
            ViewBag.me = menu;
            #endregion

            #region Recoleccion De Datos
            DateTime diasRequerimiento = DateTime.Parse(Request.Params["fecha"]);
            DB.sp_TempGraficaDespacho(1, int.Parse(diasRequerimiento.ToString("yyyyMM")));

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


            List<Models.BI_REYMON.GraficaDespacho> Retenidos = DB.GraficaDespacho
                .Where(x => x.Estado == "Retenido"
                && x.FechaEntrega.Value.Year == diasRequerimiento.Year
                && x.FechaEntrega.Value.Month == diasRequerimiento.Month
                ).ToList();

            List<DatoValorGrafica> GraficaMensual2 = Retenidos
                .GroupBy(g => g.FechaEntrega)
                .OrderBy(reg => reg.Key)
                .Select(reg => new DatoValorGrafica
                {
                    DatoFecha = reg.Key,
                    Dato = UtilTool.obtenerMes(reg.FirstOrDefault().FechaEntrega).ToUpper() + reg.FirstOrDefault().FechaEntrega.Value.Day,
                    Valor = double.Parse(reg.Sum((Models.BI_REYMON.GraficaDespacho su) => su.CantPed).ToString())
                })
                .ToList();
            #endregion

            #region Graficas

            /*Guardar Fecha "Consultada"*/
            ViewBag.fecha123 = diasRequerimiento;
            ViewBag.NombreMes = UtilTool.obtenerMes(diasRequerimiento).ToUpper();

            /*Grafico*/
            ViewBag.GraficaMensual = GraficaMensual;
            ViewBag.GraficaMensual1 = GraficaMensual2;

            /*Div Totales*/
            ViewBag.TotalUnidades = ListaMensual.Sum((Models.BI_REYMON.GraficaDespacho f) => f.CantPed);
            ViewBag.TotalPedidos = ListaMensual.Count();
            ViewBag.diasMensual = GraficaMensual.Count();

            ViewBag.cantidadap = ListaMensual.Count();
            ViewBag.cantidadret = Retenidos.Count();
            ViewBag.TotalValor = ListaMensual.Sum((Models.BI_REYMON.GraficaDespacho f) => f.VrSubtotal);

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

            string mensual = this.RenderViewToString("~/Views/Logistica/RenderView/GraficaMensual.cshtml", ViewBag.GraficaMensual);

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
            int? Opcion = int.Parse(Request.Params["Opcion"]);

            if (Opcion == 1)
            {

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
                        calcli = reg.Calificacion ?? "",
                        nombre_punto = reg.Punto ?? "",
                        dias_fac = reg.Dia ?? 0,
                        valor = reg.VrSubtotal,
                        cnt_rem = reg.CantRem,
                        SKU = reg.SKU,
                        EMP = reg.EMP,
                    };

                }).ToList();

                ViewBag.GraficaMensual241 = ListaMensual2;
                mensual = this.RenderViewToString("~/Views/Logistica/RenderView/DetalleGraficaRender.cshtml", ViewBag.GraficaMensual241);

            }
            else if (Opcion == 2)
            {

                List<Models.BI_REYMON.GraficaDespacho> listaMensual = DB.GraficaDespacho
                    .Where(f => f.Estado == "Retenido" && f.FechaEntrega.Value.Year == diasRequerimiento.Year && f.FechaEntrega.Value.Month == diasRequerimiento.Month)
                    .ToList();

                ViewBag.GraficaMensual2 = listaMensual;
                mensual = this.RenderViewToString("~/Views/Logistica/RenderView/DetallegraficaRetRender.cshtml", ViewBag.GraficaMensual2);

            }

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

        #endregion Grafica_pedido

        #region PedidosContado

        [CheckSessionOut]
        public ActionResult PedContado()
        {
            int DateBegin = int.Parse(DateTime.Now.AddMonths(-1).ToString("yyyyMM") + "01");
            int DateEnd = int.Parse(DateTime.Now.ToString("yyyyMMdd"));

            List<Models.BI_REYMON.Inf_PedidosContado> pedidosContados = (from P in DB.Inf_PedidosContado
                                                                             //where P.Fecha >= DateBegin && P.Fecha <= DateEnd
                                                                             //where P.EstadoRem == "Pte_Pago" || P.EstadoRem == "Pte_Valor"
                                                                         group P by P.RowIdPed into Reg
                                                                         select Reg.FirstOrDefault()).ToList();

            List<pedcontado> estados = (from o in DB.Inf_PedidosContado
                                        group o by o.EstadoRem into r
                                        select new pedcontado
                                        {
                                            Estado = r.FirstOrDefault().EstadoRem
                                        } into o
                                        orderby o.Estado
                                        select o).ToList();
            List<pedcontado> grafica = (from o in pedidosContados
                                        group o by o.TiempoRes into r
                                        select new pedcontado
                                        {
                                            tiem_res = r.FirstOrDefault().TiempoRes,
                                            cantidad = r.Count()
                                        } into o
                                        orderby o.tiem_res
                                        select o).ToList();
            List<pedcontado> Tabla = (from o in pedidosContados
                                      group o by o.RowIdPed into r
                                      select new pedcontado
                                      {
                                          cliente = r.FirstOrDefault().Cliente,
                                          asesor = r.FirstOrDefault().Vendedor,
                                          pvc = r.FirstOrDefault().Pedido,
                                          remision = r.FirstOrDefault().Remision,
                                          valor = r.FirstOrDefault().VrBruto,
                                          fecha_impresion = null,
                                          fecha = r.FirstOrDefault().Fecha,
                                          fecha_rem = r.First().FechaRemision,
                                          tiem_res = r.FirstOrDefault().TiempoRes,
                                          dias_pend = r.FirstOrDefault().DiasDif,
                                          ticket = r.FirstOrDefault().Ticket,
                                          cantidad = r.FirstOrDefault().CantPed,
                                          Estado = r.FirstOrDefault().EstadoRem,
                                          valor_rem = r.FirstOrDefault().VrNetoRem,
                                          rowid = r.FirstOrDefault().RowIdPed,
                                          fecha_factura = r.FirstOrDefault().FechaFactura,
                                          fecha_entrega = r.FirstOrDefault().FechaEntrega,
                                          fecha_pago = r.FirstOrDefault().FechaPago,
                                          usuario_reg = r.FirstOrDefault().UsuarioReg
                                      }).ToList();

            List<Objeto> Asesores = Busqueda.Asesores();
            List<Objeto> Clientes = Busqueda.Clientes();

            ViewBag.tabla = Tabla;
            ViewBag.estados = estados;
            ViewBag.graf = grafica;
            ViewBag.Asesores = Asesores;
            ViewBag.Clientes = Clientes;

            List<Models.BI_REYMON.Menu> menu = (from f in DB.Menu
                                                where f.Metodo == "ListaPedidos"
                                                select f).ToList();
            ViewBag.me = menu;


            return View();
        }

        /*[CheckSessionOut]
        [HttpPost]
        public JsonResult PedContado(string Estado, string Asesor, string Cliente, string DateBegin, string DateEnd )
        {
            int _DateBegin = (!string.IsNullOrEmpty(DateBegin)|| DateBegin!="0") ? (int.Parse(DateBegin)) : (0);
            int _DateEnd = (!string.IsNullOrEmpty(DateEnd) || DateEnd != "0") ? (int.Parse(DateEnd)):(0);
            int _Cliente = (!string.IsNullOrEmpty(Cliente)) ? (int.Parse(Cliente)):(0);

            List<Inf_PedidosContado> pedidosContados = (from P in DB.Inf_PedidosContado
                                                        where P.Fecha >= _DateBegin && P.Fecha <= _DateEnd
                                                        where (Estado != "")?(P.Estado==Estado):(Estado == "")
                                                        where (Asesor != "")?(P.IdVendedor==Asesor):(Asesor == "")
                                                        where (_Cliente != 0)?(P.RowIdCliente==_Cliente):(_Cliente == 0)
                                                        group P by P.RowIdPed into Reg
                                                        select Reg.FirstOrDefault()).ToList();

            List<pedcontado> grafica = (from o in pedidosContados
                                        group o by o.TiempoRes into r
                                        select new pedcontado
                                        {
                                            tiem_res = r.FirstOrDefault().TiempoRes,
                                            cantidad = r.Count()
                                        } into o
                                        orderby o.tiem_res
                                        select o).ToList();
            List<pedcontado> Tabla = (from o in pedidosContados
                                      group o by o.RowIdPed into r
                                      select new pedcontado
                                      {
                                          cliente = r.FirstOrDefault().Cliente,
                                          asesor = r.FirstOrDefault().Vendedor,
                                          pvc = r.FirstOrDefault().Pedido,
                                          remision = r.FirstOrDefault().Remision,
                                          valor = r.FirstOrDefault().VrBruto,
                                          fecha_impresion = r.FirstOrDefault().FechaRemision,
                                          fecha = r.FirstOrDefault().Fecha,
                                          fecha_rem = r.First().FechaRemision,
                                          tiem_res = r.FirstOrDefault().TiempoRes,
                                          dias_pend = r.FirstOrDefault().DiasDif,
                                          ticket = r.FirstOrDefault().Ticket,
                                          cantidad = r.FirstOrDefault().CantPed,
                                          Estado = r.FirstOrDefault().EstadoRem,
                                          valor_rem = r.FirstOrDefault().VrNetoRem,
                                          rowid = r.FirstOrDefault().RowIdPed,
                                          fecha_factura = r.FirstOrDefault().FechaFactura,
                                          fecha_entrega = r.FirstOrDefault().FechaEntrega,
                                          fecha_pago = r.FirstOrDefault().FechaPago,
                                          usuario_reg = r.FirstOrDefault().UsuarioReg
                                      }).ToList();

            ViewBag.graf = grafica;
            string Envio = this.RenderViewToString("~/Views/Logistica/RenderView/PedContadoRender.cshtml", ViewBag.tabla = Tabla);
            

            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                dataDetalle = Envio,
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;

        }*/

        [CheckSessionOut]
        public JsonResult detalle_valor()
        {
            string rowid = Request.Params["doc"];
            int row_id = Convert.ToInt32(rowid);
            List<Models.BI_REYMON.Inf_PedidosContado> lista = (from f in DB.Inf_PedidosContado
                                                               where (decimal)f.RowIdPed == row_id
                                                               select f).ToList();
            List<pedcontado> render2 = (from o in lista
                                        group o by o.RowIdPed into r
                                        select new pedcontado
                                        {
                                            pedido = r.FirstOrDefault().Pedido,
                                            valor = r.FirstOrDefault().VrBrutoRem,
                                            valor_rem = r.FirstOrDefault().VrDtoRem,
                                            cantidad = r.FirstOrDefault().VrReteRem,
                                            dias_pend = r.FirstOrDefault().VrImpRem
                                        }).ToList();

            ViewBag.render = render2;
            string render = this.RenderViewToString("~/Views/Logistica/RenderView/Detalle_valorRender.cshtml", ViewBag.render);
            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                dataDetalle = render,
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;
        }
        #endregion

        #region GrandesSuperficies

        [CheckSessionOut]
        public ActionResult GrandesSuperficies()
        {
            ViewBag.me = DB.Menu.Where(d => d.Metodo == "GrandesSuperficies").ToList();
            return View();
        }

        /*Select PVC or OC*/
        public string SelectOC(string Cliente, int inicio, int fin)
        {
            string result = "<option value=''> Seleccione...</option>";
            int Cliente2 = (Cliente != "") ? int.Parse(Cliente) : 0;
            if (Cliente2 != 0)
            {

                List<FormatoGrandesSP> formatoGrandesSP = (from d in DB.ListaPedidos
                                                           where d.Fecha >= inicio && d.Fecha <= fin && d.RowIdCliente == Cliente2
                                                           select new FormatoGrandesSP
                                                           {
                                                               OC = d.OC,
                                                               CLIENTE = d.Cliente,
                                                               FECHA = d.Fecha
                                                           })
                                                           .GroupBy(F => F.OC)
                                                           .SelectMany(f => f).Distinct()
                                                           .ToList();

                foreach (var item in formatoGrandesSP)
                {
                    result = result + "<option value='" + item.OC.Trim() + "'>" + item.OC.Trim() + "</option>";
                }
            }
            else { }



            return result;

        }
        public string SelectPVCRemisiones(string Cliente, int inicio, int fin)
        {
            string result = "<option value=''>Seleccione...</option>";
            int Cliente2 = (Cliente != "") ? int.Parse(Cliente) : 0;

            if (Cliente2 != 0)
            {

                List<FormatoGrandesSP> formatoGrandesSP = (from d in DB.ListaPedidos
                                                           where d.Fecha >= inicio && d.Fecha <= fin && d.RowIdCliente == Cliente2
                                                           select new FormatoGrandesSP
                                                           {
                                                               PEDIDO = d.Pedido,
                                                               CLIENTE = d.Cliente,
                                                               FECHA = d.Fecha
                                                           })
                                                           .GroupBy(F => F.PEDIDO)
                                                           .SelectMany(f => f)
                                                           .Distinct()
                                                           .ToList();

                foreach (var item in formatoGrandesSP)
                {
                    result = result + "<option value='" + item.PEDIDO.Trim() + "'>" + item.PEDIDO.Trim() + "</option>";
                }
            }
            else { }

            return result;

        }

        /*Poceso Click Buscar*/
        public JsonResult ConsultarDatosPVC(string Cliente, int inicio, int fin, string ValSeleccionado, string Dato)
        {

            int Cliente2 = (Cliente != "") ? int.Parse(Cliente) : 0;
            List<FormatoGrandesSP> lista = new List<FormatoGrandesSP>();

            lista = (from d in DB.PuntosDeEnvio
                     select new FormatoGrandesSP
                     {
                         ROWID_CLIENTE = d.rowid_cliente,
                         CLIENTE = d.cliente,
                         id_sucursal = d.id_sucursal,
                         SUCURSAL = d.sucursal,
                         puntoENvio = d.punto,
                         DIRECCION = d.direccion,
                         ciudad = d.ciudad,
                         depto = d.depto,
                     }).Where(f => /*f.PEDIDO != null && f.PEDIDO != "" && */f.ROWID_CLIENTE == Cliente2)
                      //.GroupBy(f => f.PEDIDO)
                      //.SelectMany(f => f)
                      .Distinct()
                      .ToList();

            ViewBag.lista = lista;
            string render = RenderViewToString("~/Views/Logistica/RenderView/ModalGS.cshtml", ViewBag.lista);

            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                dataDetalle = render,
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;
        }


        #endregion

    }

}
