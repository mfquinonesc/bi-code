using BI_REYMON.Models;
using BI_REYMON.Utilidades;
using DocumentFormat.OpenXml.Drawing;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using static BI_REYMON.Utilidades.ExporToExcelOXML;

namespace BI_REYMON.Controllers
{

    public class CarteraController : Controller
    {
        public Models.BI_REYMON.BI_REYMONEntities DB = new Models.BI_REYMON.BI_REYMONEntities();

        #region FuncionesDesconocidas
        public List<Objeto> Asesores(string comercial)
        {
            string Si = "Activo";
            List<Objeto> Asesor = (from f in DB.PuntosDeEnvio
                                   where f.estado_cliente == Si && f.estado_punto == Si && f.estado_sucursal == Si
                                   where (comercial != "") ? (f.id_vendedor == comercial) : (comercial == "")
                                   orderby f.vendedor
                                   group f by f.id_vendedor into Vendedor
                                   select new Objeto
                                   {
                                       Id = Vendedor.FirstOrDefault().id_vendedor,
                                       Label = Vendedor.FirstOrDefault().vendedor
                                   }).OrderBy(x => x.Label).ToList();
            return Asesor;
        }
        public List<Zona> Zonas(string id)
        {

            string Si = "Activo";
            List<Zona> zonas = (from f in DB.PuntosDeEnvio
                                where (id != "") ? (f.id_vendedor == id) : (id == "")
                                where f.estado_cliente == Si && f.estado_punto == Si && f.estado_sucursal == Si
                                orderby f.zona
                                group f by f.id_condicion_pago into Pago
                                select new Zona
                                {
                                    IdZona = Pago.FirstOrDefault().id_zona,
                                    NomZona = Pago.FirstOrDefault().zona
                                }).Distinct().ToList();
            return zonas;

        }
        public List<Objeto> Clientes(int? id)
        {
            string Si = "Activo";
            List<Objeto> Cliente = (from c in DB.PuntosDeEnvio
                                    where c.estado_cliente == Si && c.estado_punto == Si && c.estado_sucursal == Si
                                    where (id != 0) ? (c.rowid_cliente == id) : (id == 0)
                                    orderby c.cliente
                                    group c by c.rowid_cliente into reg
                                    orderby reg.FirstOrDefault().cliente
                                    select new Objeto
                                    {
                                        idint = reg.FirstOrDefault().rowid_cliente,
                                        Label = reg.FirstOrDefault().cliente
                                    }).OrderBy(x => x.Label).ToList();
            return Cliente;
        }

        public string SelectVen(string idusu)
        {
            string Si = "Activo";
            List<Zona> Zonas = (from f in DB.PuntosDeEnvio
                                where f.estado_cliente == Si && f.estado_punto == Si && f.estado_sucursal == Si
                                where (idusu != "") ? (f.id_zona == idusu) : (idusu == "")
                                group f by f.id_vendedor into Vendedor
                                orderby Vendedor.FirstOrDefault().vendedor
                                select new Zona
                                {
                                    IdZona = Vendedor.FirstOrDefault().id_vendedor,
                                    NomZona = Vendedor.FirstOrDefault().vendedor
                                }).OrderBy(x => x.NomZona).ToList();
            string result = "<option value=''>Seleccione...</option>";
            foreach (var item in Zonas)
            {
                result = result + "<option value='" + item.IdZona + "'>" + item.NomZona + "</option>";
            }
            return result;



        }
        public string Selectzon(string id)
        {
            string Si = "Activo";
            List<Zona> Zonas = (from f in DB.PuntosDeEnvio
                                where f.estado_cliente == Si && f.estado_punto == Si && f.estado_sucursal == Si
                                where (id != "") ? (f.id_vendedor == id) : (id == "")
                                where f.id_zona != null || f.zona != null
                                orderby f.zona
                                group f by f.id_zona into zona
                                select new Zona
                                {
                                    IdZona = zona.FirstOrDefault().id_zona,
                                    NomZona = zona.FirstOrDefault().zona
                                }).Distinct().ToList();
            string result = "<option value=''>Seleccione...</option>";
            foreach (var item in Zonas)
            {
                result = result + "<option value='" + item.IdZona + "'>" + item.NomZona + "</option>";
            }
            return result;
        }
        public string SelectCliente(string id)
        {
            string Si = "Activo";

            List<Cliente2> Zonas = (from c in DB.PuntosDeEnvio
                                    where c.estado_cliente == Si && c.estado_punto == Si && c.estado_sucursal == Si
                                    where (id != "") ? (c.id_vendedor == id) : (id == "")
                                    orderby c.cliente
                                    group c by c.rowid_cliente into reg
                                    orderby reg.FirstOrDefault().cliente
                                    select new Cliente2
                                    {
                                        idinit = reg.FirstOrDefault().rowid_cliente,
                                        Label = reg.FirstOrDefault().cliente
                                    }).Distinct().ToList();
            string result = "<option value=''>Seleccione...</option>";
            foreach (var item in Zonas)
            {
                result = result + "<option value='" + item.idinit + "'>" + item.Label + "</option>";
            }
            return result;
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
        #endregion

        #region CarteraCliente

        [CheckSessionOut]
        public ActionResult CarteraCliente()
        {
            //Fecha Actualización
            ViewBag.me = MenuFecha.Menu("CarteraCliente");
            var id_ven = TempData["id"];
            var id_zo = TempData["co"];
            ViewBag.id = id_ven;
            string Si = "Activo";
            if (id_ven != null || id_zo != null)
            {
                if (id_zo.ToString() != "Z00" || id_ven.ToString() != "1001")
                {
                    ViewBag.vender = (from f in DB.PuntosDeEnvio
                                      where f.estado_cliente == Si && f.estado_punto == Si && f.estado_sucursal == Si
                                      where f.id_vendedor == id_ven.ToString()
                                      group f by f.vendedor into reg
                                      select reg.FirstOrDefault().vendedor).ToList();
                }
                else
                {
                    id_ven = null;
                    id_zo = null;
                }
            }
            DataSet dataset = new DataSet();
            dataset.Tables.Add(UtilTool.Consultar("SELECT * FROM [BI_REYMON].[dbo].[Inf_CarteraCiente]", ""));
            var empList = dataset.Tables[0].AsEnumerable().Select(r => new Models.BI_REYMON.Inf_CarteraCiente
            {
                RowId = r.Field<int>("RowId"),
                RowIdTercero = r.Field<int>("RowIdTercero"),
                Documento = r.Field<string>("Documento"),
                IdSucursal = r.Field<string>("IdSucursal"),
                Cliente = r.Field<string>("cliente"),
                Sucursal = r.Field<string>("Sucursal"),
                Factura = r.Field<string>("Factura"),
                Obs = r.Field<string>("Obs"),
                FechaFactura = r.Field<DateTime>("FechaFactura"),
                FechaProntoPago = r.Field<DateTime>("FechaProntoPago"),
                FechaVence = r.Field<DateTime>("FechaVence"),
                Dias = r.Field<short>("Dias"),
                Financia = r.Field<int>("Financia"),
                Saldo = r.Field<decimal>("Saldo"),
                IdVendedor = r.Field<string>("IdVendedor"),
                VrVencido = r.Field<decimal?>("VrVencido"),
                IdZona = r.Field<string>("IdZona"),
                IdCobrador = r.Field<string>("IdCobrador"),
            }).ToList();
            List<Models.BI_REYMON.Inf_CarteraCiente> listaGeneralDetalle = new List<Models.BI_REYMON.Inf_CarteraCiente>();
            listaGeneralDetalle = empList.ToList();
            List<listadoCartera> lista = (from f in listaGeneralDetalle
                                          where (id_zo != null) ? (f.IdZona == id_zo.ToString()) : (id_zo == null)
                                          group f by f.RowIdTercero into s
                                          select new listadoCartera
                                          {
                                              razonSocial = s.FirstOrDefault().Cliente,
                                              mercaderis = s.FirstOrDefault().IdVendedor,
                                              valor = s.Sum((Models.BI_REYMON.Inf_CarteraCiente su) => su.Saldo),
                                              valorven = s.Sum((Models.BI_REYMON.Inf_CarteraCiente su) => su.VrVencido),
                                              cantidad = s.ToList().Count(),
                                              listaDetalle = s.OrderByDescending(f => f.Financia).ToList(),
                                              Onservaciones = s.FirstOrDefault().Obs
                                          }).ToList();
            ViewBag.lista = lista;
            ViewBag.RenderListado = this.RenderViewToString("~/Views/Cartera/RenderView/TablaCarteraCliente.cshtml", ViewBag.lista);

            //SELECT COMERCIAL
            ViewBag.clientes = Clientes(0);

            //SELECT VENDEDOR
            ViewBag.Vendedor = Asesores("");

            //SELECT ZONA
            ViewBag.Zona = Zonas("");

            return View();
        }

        [HttpPost]
        public ActionResult CarteraCliente1(string txtNombre, string txtNombre2)
        {
            TempData["id"] = txtNombre;
            TempData["co"] = txtNombre2;
            return RedirectToAction("CarteraCliente");
        }

        [HttpPost]
        public JsonResult filtroCarteraCliente()
        {
            string comercial = base.Request.Params["comercial"];
            string cliente = base.Request.Params["cliente"];
            string zona = base.Request.Params["zona"];
            decimal Z;
            if (Decimal.TryParse(comercial, out Z))
            {
                ViewBag.vender = (from f in DB.PuntosDeEnvio
                                  where f.id_vendedor == comercial
                                  group f by f.vendedor into reg
                                  select reg.FirstOrDefault().vendedor).ToList();
            }
            else
            {
                ViewBag.vender = (from f in DB.PuntosDeEnvio
                                  where f.vendedor == comercial
                                  group f by f.vendedor into reg
                                  select reg.FirstOrDefault().vendedor).ToList();
            }

            DataSet dataset = new DataSet();
            if (comercial != "" && cliente != "" && zona != "")
            {
                dataset.Tables.Add(UtilTool.Consultar("SELECT * FROM [BI_REYMON].[dbo].[Inf_CarteraCiente] where IdVendedor=" + comercial + " and RowIdTercero=" + cliente + " and IdZona='" + zona + "'", ""));
            }
            else if (comercial != "" && cliente != "")
            {
                dataset.Tables.Add(UtilTool.Consultar("SELECT * FROM [BI_REYMON].[dbo].[Inf_CarteraCiente] where IdVendedor=" + comercial + " and RowIdTercero=" + cliente, ""));
            }
            else if (comercial != "" && zona != "")
            {
                dataset.Tables.Add(UtilTool.Consultar("SELECT * FROM [BI_REYMON].[dbo].[Inf_CarteraCiente] where IdVendedor=" + comercial + " and IdZona='" + zona + "'", ""));
            }
            else if (comercial != "")
            {
                dataset.Tables.Add(UtilTool.Consultar("SELECT * FROM [BI_REYMON].[dbo].[Inf_CarteraCiente] where IdVendedor =" + comercial, ""));
            }
            else if (cliente != "")
            {
                dataset.Tables.Add(UtilTool.Consultar("SELECT * FROM [BI_REYMON].[dbo].[Inf_CarteraCiente] where RowIdTercero=" + cliente, ""));
            }
            else if (zona != "")
            {
                dataset.Tables.Add(UtilTool.Consultar("SELECT * FROM [BI_REYMON].[dbo].[Inf_CarteraCiente] where IdZona ='" + zona + "'", ""));
            }
            else
            {
                dataset.Tables.Add(UtilTool.Consultar("SELECT * FROM [BI_REYMON].[dbo].[Inf_CarteraCiente]", ""));
            }

            var empList = dataset.Tables[0].AsEnumerable().Select(r => new Models.BI_REYMON.Inf_CarteraCiente
            {
                RowId = r.Field<int>("RowId"),
                RowIdTercero = r.Field<int>("RowIdTercero"),
                Documento = r.Field<string>("Documento"),
                IdSucursal = r.Field<string>("IdSucursal"),
                Cliente = r.Field<string>("cliente"),
                Sucursal = r.Field<string>("Sucursal"),
                Factura = r.Field<string>("Factura"),
                Obs = r.Field<string>("Obs"),
                FechaFactura = r.Field<DateTime>("FechaFactura"),
                FechaProntoPago = r.Field<DateTime>("FechaProntoPago"),
                FechaVence = r.Field<DateTime>("FechaVence"),
                Dias = r.Field<short>("Dias"),
                Financia = r.Field<int>("Financia"),
                Saldo = r.Field<decimal>("Saldo"),
                IdVendedor = r.Field<string>("IdVendedor"),
                VrVencido = r.Field<decimal?>("VrVencido"),
                IdZona = r.Field<string>("IdZona"),
                IdCobrador = r.Field<string>("IdCobrador"),
            }).ToList();

            List<Models.BI_REYMON.Inf_CarteraCiente> listaGeneralDetalle = DB.Inf_CarteraCiente.ToList();
            listaGeneralDetalle = empList.ToList();

            List<listadoCartera> lista = (from g in listaGeneralDetalle
                                          group g by g.Cliente into s
                                          select new listadoCartera
                                          {
                                              razonSocial = s.FirstOrDefault().Cliente,
                                              mercaderis = s.FirstOrDefault().IdVendedor,
                                              valor = s.Sum((Models.BI_REYMON.Inf_CarteraCiente su) => su.Saldo),
                                              valorven = s.Sum((Models.BI_REYMON.Inf_CarteraCiente su) => su.VrVencido),
                                              cantidad = s.ToList().Count(),
                                              listaDetalle = s.OrderByDescending(f => f.Financia).ToList(),
                                              Onservaciones = s.FirstOrDefault().Obs
                                          }).Distinct().ToList();

            ViewBag.lista = lista;
            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                dataDetalle = RenderViewToString("~/Views/Cartera/RenderView/TablaCarteraCliente.cshtml", ViewBag.lista),
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;
        }

        #endregion

        #region RecaudoZona

        [CheckSessionOut]
        public ActionResult RecaudoZona()
        {


            List<Models.BI_REYMON.Menu> menu = (from f in DB.Menu
                                                where f.Metodo == "RecaudoZona"
                                                select f).ToList();
            base.ViewBag.me = menu;
            base.ViewBag.Asesor = Asesores("");
            base.ViewBag.zona = Zonas("");
            base.ViewBag.Periodo = DateTime.Now.ToString("MMMM").ToUpper();
            base.ViewBag.Year = DateTime.Now.ToString("yyyy");
            int fechafinal = int.Parse(DateTime.Now.ToString("yyyyMM"));
            List<Models.BI_REYMON.RecaudoCartera> RecaudoCartera = DB.RecaudoCartera.Select(x => x).Where(x => x.IdZona != null && x.Periodo == fechafinal).ToList();

            ViewBag.Cartera = RecaudoCartera;
            ViewBag.Contenido = RenderViewToString("~/Views/Cartera/RenderView/Info_RecaudoZona.cshtml", ViewBag.Cartera);

            return View();
        }

        [HttpPost]
        public JsonResult BuscarRecaudoZona(string MesInicial, string Asesor, string Zona)
        {

            List<Models.BI_REYMON.Menu> menu = (from f in DB.Menu
                                                where f.Metodo == "RecaudoZona"
                                                select f).ToList();
            base.ViewBag.me = menu;

            DateTime dateTime_temp = new DateTime(int.Parse(MesInicial.Substring(0, 4)), int.Parse(MesInicial.Substring(4, 2)), 1);
            base.ViewBag.Periodo = dateTime_temp.ToString("MMMMM").ToUpper();
            base.ViewBag.Year = MesInicial.Substring(0, 4);
            int Periodo = int.Parse(MesInicial);
            List<Models.BI_REYMON.RecaudoCartera> RecaudoCartera = (from R in DB.RecaudoCartera
                                                                    where R.IdZona != null
                                                                    where (MesInicial != "0" && MesInicial != "") ? (R.Periodo == Periodo) : (MesInicial == "0")
                                                                    where (Asesor != "0" && Asesor != "") ? (R.IdAsesor == Asesor) : ("" == "")
                                                                    where (Zona != "0" && Zona != "") ? (R.IdZona == Zona) : ("" == "")
                                                                    select R).ToList();
            ViewBag.Cartera = RecaudoCartera;

            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                dataDetalle = RenderViewToString("~/Views/Cartera/RenderView/Info_RecaudoZona.cshtml", ViewBag.Cartera),
                Fechas = dateTime_temp.ToString("MMMMM").ToUpper() + " " + MesInicial.Substring(0, 4),
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;

        }

        [HttpPost]
        public ActionResult RecaudoZona1(string txtNombre, string Zona)
        {
            TempData["Asesor"] = txtNombre;
            TempData["Zona"] = Zona;
            return RedirectToAction("RecaudoZona");
        }
        private string WriteExcelDocumentV3_OXML(DataSet ds, string nombreArchivo)
        {
            
            string finalPath = base.Server.MapPath("/Adjuntos/Excels/");
            
            if (!Directory.Exists(finalPath))
                Directory.CreateDirectory(finalPath);
            
            ExportToExcelOXML.CreateExcelDocument(ds, finalPath + nombreArchivo);
            return "/Adjuntos/Excels/" + nombreArchivo;

        }
        public string ExportarExcel()
        {
            string fechaIniciostrg = Request.Params["fechaInicio"];

            string Year = fechaIniciostrg.Substring(0, 4);
            string MonthF = fechaIniciostrg.Substring(4, 2);

            string fechaint = (Year + MonthF + "01");
            string Fechafin = Year + MonthF + DateTime.Parse(Year + '/' + MonthF + '/' + "01").AddMonths(1).AddDays(-1).ToString("dd");

            DataSet Resultado = new DataSet();
            Resultado.Tables.Add(UtilTool.Consultar("EXEC sp_ExcelRecaudoDetMes '" + fechaint + "', '" + Fechafin + "'", ""));
            Resultado.Tables.Add();

            return WriteExcelDocumentV3_OXML(Resultado, "ReporteDetallado.xlsx");

        }

        public JsonResult RefrescarProyecccion_Cartera()
        {
            string fechaIniciostrg = Request.Params["MesInicial"];
            string _Asesor = ((string)Request.Params["Asesor"] != "0") ? (" AND [IdCobrador]=" + (string)Request.Params["Asesor"] + " ") : ("");
            string _Zona = ((string)Request.Params["Zona"] != "0") ? (" AND [IdZona]='" + (string)Request.Params["Zona"] + "' ") : ("");
            string Year = fechaIniciostrg.Substring(0, 4);
            string Month = fechaIniciostrg.Substring(4, 2);
            string Mensaje = "";
            string dato = "";
            bool estado = true;
            string FechaIni = (Year + Month + "01");
            string FechaFin = Year + Month + DateTime.Now.AddMonths(1).AddDays(-1).ToString("dd");

            UtilTool.Consultar("EXEC sp_RefreshCarteraMes '" + FechaIni + "','" + FechaFin + "'", "");
            //DB.sp_RefreshRecaudoMes();

            try
            {
                Models.BI_REYMON.Recaudo_Zona obj = new Models.BI_REYMON.Recaudo_Zona();
                obj.Nombre_Usuario = ((Models.BI_REYMON.Usuario)Session["curUser"]).Nombre;
                string date1 = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0).ToString("yyyy/MM/dd HH:mm");
                obj.Fecha = DateTime.Parse(date1);
                obj.Usuario_Login = ((Models.BI_REYMON.Usuario)Session["curUser"]).NombreUsuario; ;
                obj.Periodo = DateTime.Now.ToString("yyyyMM");
                DB.Recaudo_Zona.Add(obj);
                DB.SaveChanges();

                DataSet Resultado = new DataSet();
                Resultado.Tables.Add(UtilTool.Consultar("EXEC sp_ExcelCarteraDetMes '" + FechaIni + "','" + FechaFin + "'", ""));
                dato = WriteExcelDocumentV3_OXML(Resultado, "C.xlsx");
                Mensaje = "Actualización Exitosa";

            }
            catch (Exception ex)
            {
                Mensaje = "Error: " + ex.Message.ToString();
                estado = false;
            }
            return Json(new
            {
                dato,
                Mensaje,
                estado
            }, JsonRequestBehavior.AllowGet);
        }

        #endregion

    }

}
