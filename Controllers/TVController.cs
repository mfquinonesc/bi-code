using BI_REYMON.Models.BI_REYMON;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace BI_REYMON.Controllers
{

    public class TVController : Controller
    {

        #region Campos Privados

        private BI_REYMONEntities DB = new BI_REYMONEntities();

        #endregion

        #region Global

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

        public string MesString(int month)
        {

            switch (month)
            {

                case 1:
                    return "Enero";
                case 2:
                    return "Febrero";
                case 3:
                    return "Marzo";
                case 4:
                    return "Abril";
                case 5:
                    return "Mayo";
                case 6:
                    return "junio";
                case 7:
                    return "julio";
                case 8:
                    return "Agosto";
                case 9:
                    return "Septiembre";
                case 10:
                    return "Octubre";
                case 11:
                    return "Noviembre";
                case 12:
                    return "Diciembre";
                default:
                    return "Desconocido";

            }

        }

        public string DataSetToJSON(DataSet ds)
        {

            JavaScriptSerializer scriptSerializer1 = new JavaScriptSerializer
            {
                MaxJsonLength = 500000000
            };

            Dictionary<string, object> dictionary = new Dictionary<string, object>();

            foreach (DataTable table in (InternalDataCollectionBase)ds.Tables)
            {

                object[] objArray = new object[table.Rows.Count];

                for (int index = 0; index <= table.Rows.Count - 1; ++index)
                    objArray[index] = (object)table.Rows[index].ItemArray;

                dictionary.Add(table.TableName, (object)objArray);

            }

            return scriptSerializer1.Serialize((object)dictionary);

        }

        public DataTable ConvertToDataTable<DocERPLista>(IEnumerable<DocERPLista> data)
        {

            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(DocERPLista));

            DataTable dataTable = new DataTable();

            foreach (PropertyDescriptor propertyDescriptor in properties)
            {

                DataColumnCollection columns = dataTable.Columns;

                string name = propertyDescriptor.Name;

                Type type = Nullable.GetUnderlyingType(propertyDescriptor.PropertyType) ?? propertyDescriptor.PropertyType;

                columns.Add(name, type);

            }

            foreach (DocERPLista component in data)
            {

                DataRow row = dataTable.NewRow();

                foreach (PropertyDescriptor propertyDescriptor in properties)
                    row[propertyDescriptor.Name] = propertyDescriptor.GetValue(component) ?? DBNull.Value;

                dataTable.Rows.Add(row);

            }

            return dataTable;

        }

        #endregion

        #region TV Show

        public ActionResult TV(int? rowid)
        {
            if (!rowid.HasValue || rowid == 0)
            {
                return View();
            }
            base.ViewBag.Listado = (from reg in (from f in DB.DetalleTVShow
                                                 where f.EncabezadoID == rowid
                                                 orderby f.Secuencia
                                                 select f).ToList()
                                    select new
                                    {
                                        duracion = reg.Duracion,
                                        vista = ((reg.Tipo.Nombre == "Reporte") ? reg.URL : "iframe"),
                                        url = reg.URL,
                                        tipo = reg.Tipo.Nombre,
                                        data = CargarVista(reg.URL)
                                    }).ToArray();
            return View();
        }

        //Comentado
        public string CargarVista(string vista)
        {
            /*if (vista.Contains("EntregaPedidos"))
            {
                DateTime diasRequerimiento = DateTime.Today;
                List<Pedido> listaMensual = (from f in DB.Pedido
                                             where f.EstadoReporte == (bool?)true && f.FechaEntrega.Value.Year == diasRequerimiento.Year && f.Estado != "En Elaboración"
                                             where (DateTime)f.FechaEntrega != null && f.FechaEntrega.Value.Month == diasRequerimiento.Month
                                             select f).ToList();
                IOrderedEnumerable<DatoValorGrafica> graficaMensual = from g in listaMensual
                                                                      group g by g.FechaEntrega into reg
                                                                      select new DatoValorGrafica
                                                                      {
                                                                          Dato = UtilTool.obtenerMes(reg.FirstOrDefault().FechaEntrega).ToUpper() + reg.FirstOrDefault().FechaEntrega.Value.Day,
                                                                          DatoFecha = reg.FirstOrDefault().FechaEntrega,
                                                                          dat = string.Format("{0:dd}", reg.FirstOrDefault().FechaEntrega),
                                                                          Valor = double.Parse(reg.Sum((Pedido su) => su.Cantidad).ToString())
                                                                      } into o
                                                                      orderby o.DatoFecha
                                                                      select o;
                base.ViewBag.NombreMes = UtilTool.obtenerMes(diasRequerimiento).ToUpper();
                base.ViewBag.GraficaMensual = graficaMensual;
                base.ViewBag.diasMensual = graficaMensual.Count();
                base.ViewBag.TotalUnidades = listaMensual.Sum((Pedido f) => f.Cantidad);
                base.ViewBag.TotalPedidos = listaMensual.Count();
                long? suma = 0L;
                foreach (Pedido item2 in listaMensual)
                {
                    suma += item2.Valor;
                }
                base.ViewBag.ValorTotal = suma;
                double? cantTurnosMensual = (double?)listaMensual.Sum((Pedido f) => f.Cantidad) / 19500.0;
                base.ViewBag.EmpacadoresMensual = 18.0 * cantTurnosMensual;
                base.ViewBag.AlistadoresMensual = 6.0 * cantTurnosMensual;
                base.ViewBag.FacturadoresMensual = 3.0 * cantTurnosMensual;
                return base.ViewBag.tablaListado = this.RenderViewToString("~/Views/TV/EntregaPedidos.cshtml", base.ViewBag.GraficaMensual);
            }*/
            /*if (vista.Contains("PlaneacionProduccion"))
            {
                int year = DateTime.Now.Year;
                int month = DateTime.Now.Month;
                string mes2 = "";
                mes2 = ((month >= 10) ? (year.ToString() + month) : (year.ToString() + "0" + month));
                List<sp_ReporteProyeccionReferencia_Result> sp = db.sp_ReporteProyeccionReferencia(mes2, mes2).ToList();
                List<ProyeccionReferenciaAgrupacion> agrupacion = (from f in sp
                                                                   group f by f.descripcion into reg
                                                                   select new ProyeccionReferenciaAgrupacion
                                                                   {
                                                                       agrupacion = reg.First(),
                                                                       lista = reg.ToList()
                                                                   }).ToList();
                base.ViewBag.proyeccion = (from reg in agrupacion.ToList()
                                           select new
                                           {
                                               y = reg.agrupacion.descripcion,
                                               a = reg.lista.Sum((sp_ReporteProyeccionReferencia_Result f) => f.planeacion),
                                               b = reg.lista.Sum((sp_ReporteProyeccionReferencia_Result f) => f.entrega),
                                               c = reg.lista.Sum((sp_ReporteProyeccionReferencia_Result f) => f.venta)
                                           }).ToArray();
                base.ViewBag.planeacion = string.Format(" {0:###,0.}", agrupacion.Sum((ProyeccionReferenciaAgrupacion f) => f.lista.Sum((sp_ReporteProyeccionReferencia_Result t) => t.planeacion)));
                base.ViewBag.entrega = string.Format(" {0:###,0.}", agrupacion.Sum((ProyeccionReferenciaAgrupacion f) => f.lista.Sum((sp_ReporteProyeccionReferencia_Result t) => t.entrega)));
                base.ViewBag.venta = string.Format(" {0:###,0.}", agrupacion.Sum((ProyeccionReferenciaAgrupacion f) => f.lista.Sum((sp_ReporteProyeccionReferencia_Result t) => t.venta)));
                return base.ViewBag.tablaListado = this.RenderViewToString("~/Views/TV/PlaneacionProduccion.cshtml", base.ViewBag.proyeccion);
            }*/
            /*if (vista.Contains("VentasTotales"))
            {
                string anio = DateTime.Now.ToString("yyyy");
                List<VentasTotalesGrafica> List = (from f in DB.Proyeccion
                                                   where f.RYEAR == anio
                                                   select f into reg
                                                   select new VentasTotalesGrafica
                                                   {
                                                       Mes = reg.RMONTH,
                                                       a = reg.EJEREYMON,
                                                       b = reg.EJEMANPOWER + reg.EJEREYMON + reg.EJETIENDA
                                                   }).ToList();
                List<VentasTotalesGrafica> a2 = new List<VentasTotalesGrafica>();
                foreach (VentasTotalesGrafica item in List)
                {
                    item.order = OrdenMes(item.Mes);
                    item.Mes = item.Mes.Substring(0, 3);
                    a2.Add(item);
                }
                a2 = (from f in a2
                      orderby f.order
                      select f).ToList();
                base.ViewBag.proyeccion = (from reg in a2.ToList()
                                           select new
                                           {
                                               y = reg.Mes,
                                               a = reg.a,
                                               b = reg.b
                                           }).ToArray();
                base.ViewBag.reymon = string.Format("$ {0:###,0.}", (from f in DB.Proyeccion
                                                                     where f.RYEAR == anio
                                                                     select f).Sum((Proyeccion f) => f.EJEREYMON));
                base.ViewBag.manpower = string.Format("$ {0:###,0.}", (from f in DB.Proyeccion
                                                                       where f.RYEAR == anio
                                                                       select f).Sum((Proyeccion f) => f.EJEMANPOWER));
                return base.ViewBag.tablaListado = this.RenderViewToString("~/Views/TV/VentasTotales.cshtml", base.ViewBag.manpower);
            }*/
            /*if (vista.Contains("VentasZonas"))
            {
                List<GraficaKPITVShow> listado = new List<GraficaKPITVShow>();
                int num;
                for (int i = 0; i < 6; i = num + 1)
                {
                    string fecha = DateTime.Now.AddDays(-(i * 6)).ToString("yyyy-MM");
                    int[] semana = Semana(DateTime.Now.AddDays(-(i * 6)));
                    int nsemana = semana[0];
                    listado.AddRange(from reg in (from f in DB.KPIComercial
                                                  where f.Fecha == fecha && f.SemanaMes == (int?)nsemana
                                                  select f).ToList()
                                     select new GraficaKPITVShow
                                     {
                                         datosSemana = semana,
                                         fecha = reg.Fecha,
                                         semana = reg.SemanaMes,
                                         proyeccion = reg.Proyectado,
                                         pedido = reg.Pedido,
                                         facturado = reg.Facturado
                                     });
                    num = i;
                }
                listado.Reverse();
                base.ViewBag.datos = (from g in listado
                                      group g by new
                                      {
                                          g.semana,
                                          g.fecha
                                      } into listAprupacion1
                                      select new
                                      {
                                          semana = MesString(listAprupacion1.First().datosSemana[3]) + "  " + listAprupacion1.First().datosSemana[1] + " al " + listAprupacion1.First().datosSemana[2],
                                          proyeccion = listAprupacion1.Sum((GraficaKPITVShow s) => s.proyeccion),
                                          pedido = listAprupacion1.Sum((GraficaKPITVShow s) => s.pedido),
                                          facturado = listAprupacion1.Sum((GraficaKPITVShow s) => s.facturado)
                                      }).ToList();
                base.ViewBag.pedido = string.Format(" {0:###,0.}", listado.Sum((GraficaKPITVShow f) => f.pedido));
                base.ViewBag.proyeccion = string.Format(" {0:###,0.}", listado.Sum((GraficaKPITVShow f) => f.proyeccion));
                base.ViewBag.facturado = string.Format(" {0:###,0.}", listado.Sum((GraficaKPITVShow f) => f.facturado));
                return base.ViewBag.tablaListado = this.RenderViewToString("~/Views/TV/VentasZonas.cshtml", base.ViewBag.facturado);
            }*/
            return "";
        }

        public int[] Semana(DateTime date)
        {
            int day = date.Day;
            if (day <= 7)
            {
                int[] obj = new int[4]
                {
                1,
                1,
                7,
                0
                };
                obj[3] = date.Month;
                return obj;
            }
            if (day <= 14 && day > 7)
            {
                int[] obj2 = new int[4]
                {
                2,
                8,
                14,
                0
                };
                obj2[3] = date.Month;
                return obj2;
            }
            if (day <= 21 && day > 14)
            {
                int[] obj3 = new int[4]
                {
                3,
                15,
                21,
                0
                };
                obj3[3] = date.Month;
                return obj3;
            }
            return new int[4]
            {
            4,
            22,
            DateTime.DaysInMonth(date.Year, date.Month),
            date.Month
            };
        }

        #region ListadoTvShow

        [CheckSessionOut]
        public ActionResult ListadoTVShow()
        {
            base.ViewBag.Listado = DB.EncabezadoTVShow.ToList();
            base.ViewBag.Tabla = this.RenderViewToString("~/Views/TV/RenderView/TablaListadoTVShow.cshtml", base.ViewBag.ListadoTVSHOW);
            return View();
        }

        #endregion

        #region RegistroTV

        [CheckSessionOut]
        public ActionResult RegistroTVShow(int? rowid)
        {
            Models.BI_REYMON.EncabezadoTVShow reg = new Models.BI_REYMON.EncabezadoTVShow();
            if (rowid > 0)
            {
                reg = (from f in DB.EncabezadoTVShow
                       where (int?)f.RowID == rowid
                       select f).FirstOrDefault();
            }
            else
            {
                reg.Rol = new Models.BI_REYMON.Rol();
            }

            base.ViewBag.rol = (from f in DB.Rol
                                where f.Activo == (bool?)true
                                select f).ToList();
            base.ViewBag.tipo = (from f in DB.Tipo
                                 where f.Agrupacion.Nombre == "TipoULR" && f.Agrupacion.Activo == (bool?)true && f.Activo == (bool?)true
                                 select f).ToList();
            base.ViewBag.URL = (from f in DB.Tipo
                                where f.Agrupacion.Nombre == "ReporteURL" && f.Agrupacion.Activo == (bool?)true && f.Activo == (bool?)true
                                select f).ToList();
            base.ViewBag.ListadoTVSHOW = (from f in DB.DetalleTVShow
                                          where (rowid > (int?)0) ? (f.EncabezadoID == rowid) : (f.EncabezadoID == (int?)0)
                                          orderby f.Secuencia
                                          select f).ToList();
            base.ViewBag.tablaListado = this.RenderViewToString("~/Views/TV/RenderView/TablaTVShow.cshtml", base.ViewBag.ListadoTVSHOW);
            return View(reg);
        }

        public string TablaTVShow(int? rowid)
        {
            base.ViewBag.ListadoTVSHOW = (from f in DB.DetalleTVShow
                                          where f.EncabezadoID == rowid
                                          orderby f.Secuencia
                                          select f).ToList();
            return this.RenderViewToString("~/Views/TV/RenderView/TablaTVShow.cshtml", base.ViewBag.ListadoTVSHOW);
        }

        public string GuardarTVShow()
        {
            int encabezado_id = int.Parse(base.Request.Params["rowid_encabezado"]);
            int rowid = int.Parse(base.Request.Params["rowid"]);
            int secuencia = int.Parse(base.Request.Params["secuencia"]);
            int duracion = int.Parse(base.Request.Params["duracion"]);
            int tipo = int.Parse(base.Request.Params["tipo"]);
            string url = "";
            Models.BI_REYMON.Tipo regTipo = (from f in DB.Tipo
                                             where f.RowID == tipo
                                             select f).FirstOrDefault();
            if (regTipo.Nombre == "Imagen")
            {
                try
                {
                    HttpPostedFileBase img = base.Request.Files[0];
                    if (img.ContentLength > 0)
                    {
                        url = GuardarRecurso(img);
                        if (url.Contains("Error"))
                        {
                            base.Response.StatusCode = 500;
                            return url;
                        }
                    }
                    else
                    {
                        url = base.Request.Params["url_img"];
                    }
                }
                catch (Exception)
                {
                    url = base.Request.Params["url_img"];
                }
            }
            else if (regTipo.Nombre == "Video LOCAL")
            {
                url = base.Request.Params["url_videoL"];
            }
            else if (regTipo.Nombre == "Video YOUTUBE")
            {
                url = base.Request.Params["url_videoY"];
            }
            else if (regTipo.Nombre == "Reporte")
            {
                url = base.Request.Params["url_reporte"];
            }
            if (duracion == 0)
            {
                base.Response.StatusCode = 500;
                return "La duracion no puede ser 0 Segundos ";
            }
            Models.BI_REYMON.DetalleTVShow tv = new Models.BI_REYMON.DetalleTVShow();
            if (rowid > 0)
            {
                tv = (from f in DB.DetalleTVShow
                      where f.RowID == rowid
                      select f).FirstOrDefault();
                tv.FechaModificacion = DateTime.Now;
                tv.UsuarioCreacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
            }
            else
            {
                tv.FechaCreacion = DateTime.Now;
                tv.UsuarioCreacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
            }
            tv.EncabezadoID = encabezado_id;
            tv.TipoID = tipo;
            tv.URL = url;
            tv.Secuencia = secuencia;
            tv.Duracion = duracion;
            if (tv.RowID == 0)
            {
                DB.DetalleTVShow.Add(tv);
            }
            DB.SaveChanges();
            return "Guardado Correctamente";
        }

        public string EliminarRegistroTVShow(int rowid)
        {
            Models.BI_REYMON.DetalleTVShow reg = (from f in DB.DetalleTVShow
                                                  where f.RowID == rowid
                                                  select f).FirstOrDefault();
            DB.DetalleTVShow.Remove(reg);
            DB.SaveChanges();
            return "";
        }

        public JsonResult GuardarEncabezadoTVShow()
        {
            try
            {
                int IDRol = int.Parse(base.Request.Params["rol"]);
                int rowid = int.Parse(base.Request.Params["rowid"]);
                if ((from f in DB.EncabezadoTVShow
                     where f.RolID == (int?)IDRol
                     select f).Count() > 0)
                {
                    base.Response.StatusCode = 500;
                    return Json(new
                    {
                        mensaje = "Rol Ya Asignado"
                    }, JsonRequestBehavior.AllowGet);
                }
                Models.BI_REYMON.EncabezadoTVShow reg = new Models.BI_REYMON.EncabezadoTVShow();
                reg.RolID = IDRol;
                reg.Activo = true;
                reg.FechaCreacion = DateTime.Now;
                reg.UsuarioCreacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
                DB.EncabezadoTVShow.Add(reg);
                DB.SaveChanges();
                return Json(new
                {
                    mensaje = "Guardado Correctamente",
                    rowid = reg.RowID
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                base.Response.StatusCode = 500;
                return Json(new
                {
                    mensaje = "Rol Ya Asignado"
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult InfoRegistroTVShow(int rowid)
        {
            Models.BI_REYMON.DetalleTVShow reg = (from f in DB.DetalleTVShow
                                                  where f.RowID == rowid
                                                  select f).FirstOrDefault();
            var data = new
            {
                rowid = reg.RowID,
                tipo = reg.TipoID,
                url = reg.URL,
                secuencia = reg.Secuencia,
                duracion = reg.Duracion,
                nombre_tipo = reg.Tipo.Nombre,
                tipo_reporte = reg.URL
            };
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public string GuardarRecurso(HttpPostedFileBase file)
        {
            try
            {
                string ruta = "";
                if (file != null && file.ContentLength > 0)
                {
                    string Guid_Img = Guid.NewGuid().ToString();
                    Guid_Img = Guid_Img.Substring(1, 7);
                    string nombreArchivo = Guid_Img.Trim() + "_" + Path.GetFileName(file.FileName);
                    string path = Path.Combine(base.Server.MapPath("~/Recursos/IMGTVShow"), nombreArchivo);
                    ruta = "/Recursos/IMGTVShow/" + nombreArchivo;
                    try
                    {
                        Directory.CreateDirectory(base.Server.MapPath("~/Recursos/IMGTVShow"));
                    }
                    catch (Exception)
                    {
                    }
                    file.SaveAs(path);
                }
                if (string.IsNullOrEmpty(ruta))
                {
                    return "Error No hay archivo adjunto ";
                }
                return ruta;
            }
            catch (Exception)
            {
                return "Error Al Guardar La Imagen, Por Favor Revisar Tamaño de Imagen o Formato";
            }
        }

        #endregion

        #endregion

        #region PlaneacionProduccion

        public ActionResult SurtirBodegas()
        {

            return View();

        }

        public JsonResult CargarInfoBodegas(string tipoOrigen)
        {

            try
            {

                string str = this.RenderViewToString("~/Views/TV/SurtirBodegas.cshtml", "");

                DataTable dataTable = ConvertToDataTable(DB.sp_ExcelSurtirBodega().Select(x => new
                {

                    x.BARRAS,
                    x.REFERENCIA,
                    x.TALLA,
                    x.COLOR,
                    x.EXT_PT001,
                    x.EXT_PT010,
                    x.CANT_PED,
                    x.PRIORIDAD

                }).OrderByDescending(x => x.PRIORIDAD).ToList());

                string json = this.DataSetToJSON(new DataSet()
                {
                    Tables = { dataTable }
                });

                return Json(new
                {
                    success = true,
                    var = str,
                    daresult = json
                }, 0);

            }
            catch (Exception)
            {

                return Json(new
                {
                    success = false,
                    responseText = "Error: inesperado, cargue de nuevo la pagina."
                }, 0);

            }

        }

        #endregion



        //COMENTADO

        #region NuevosTVShow
        public ActionResult Reloj()
        {
            return View();
        }

        public ActionResult Reloj2()
        {
            return View();
        }

        public ActionResult Reloj3()
        {
            return View();
        }

        public ActionResult Reloj4()
        {
            return View();
        }

        public ActionResult ranking_supervisoras()
        {
            return View();
        }

        /*public ActionResult Mejores_modulos()
        {
            List<BI.Models.sp_DPYP_Top_Modulos_Mes_Result> MejoresModulos = db.sp_DPYP_Top_Modulos_Mes().ToList();
            ViewBag.MejoresModulos = (from f in MejoresModulos
                                      where f.EFICIENCIA >= 70
                                      orderby f.EFICIENCIA descending
                                      select new DPYP_Top_Modulos_Mes
                                      {
                                          TOTAL_HECHAS = f.TOTAL_HECHAS,
                                          MODULO = f.MODULO,
                                          EFICIENCIA = f.EFICIENCIA
                                      }).ToList();

            List<BI.Models.sp_DPYP_PersonalxModulo_Result> list = db.sp_DPYP_PersonalxModulo().ToList();
            ViewBag.list = (from f in list
                            group f by f.PERSONAL into reg
                            select new DPYP_PersonalxModulo
                            {
                                MODULO = reg.FirstOrDefault().MODULO,
                                PERSONAL = reg.FirstOrDefault().PERSONAL,
                                IMAGEN = reg.FirstOrDefault().IMAGEN,
                            }).ToList();
            return View();
        }*/

        /*public ActionResult Modulos_Mejorar()
        {
            List<BI.Models.sp_DPYP_Top_Modulos_Mes_Result> PeoresModulos = db.sp_DPYP_Top_Modulos_Mes().ToList();
            ViewBag.PeoresModulos = (from f in PeoresModulos
                                     where f.EFICIENCIA <= 90
                                     orderby f.EFICIENCIA descending
                                     select new DPYP_Top_Modulos_Mes
                                     {
                                         TOTAL_HECHAS = f.TOTAL_HECHAS,
                                         MODULO = f.MODULO,
                                         EFICIENCIA = f.EFICIENCIA
                                     }).ToList();

            List<BI.Models.sp_DPYP_PersonalxModulo_Result> list = db.sp_DPYP_PersonalxModulo().ToList();
            ViewBag.list = (from f in list
                            group f by f.PERSONAL into reg
                            select new DPYP_PersonalxModulo
                            {
                                MODULO = reg.FirstOrDefault().MODULO,
                                PERSONAL = reg.FirstOrDefault().PERSONAL,
                                IMAGEN = reg.FirstOrDefault().IMAGEN,
                            }).ToList();
            return View();
        }*/

        /*public ActionResult TopModulos()
        {
            List<BI.Models.sp_DPYP_Top_Modulos_Mes_Result> lista = db.sp_DPYP_Top_Modulos_Mes().ToList();
            ViewBag.lista = (from f in lista

                             orderby f.EFICIENCIA ascending
                             select new DPYP_Top_Modulos_Mes
                             {
                                 TOTAL_HECHAS = f.TOTAL_HECHAS,
                                 MODULO = f.MODULO,
                                 EFICIENCIA = f.EFICIENCIA
                             }).ToList();

            List<BI.Models.sp_DPYP_Top_Modulos_Mes_Result> MejoresModulos = db.sp_DPYP_Top_Modulos_Mes().ToList();
            ViewBag.MejoresModulos = (from f in MejoresModulos
                                      where f.EFICIENCIA >= 70
                                      orderby f.EFICIENCIA descending
                                      select new DPYP_Top_Modulos_Mes
                                      {
                                          TOTAL_HECHAS = f.TOTAL_HECHAS,
                                          MODULO = f.MODULO,
                                          EFICIENCIA = f.EFICIENCIA
                                      }).Take(1).ToList();

            List<BI.Models.sp_DPYP_PersonalxModulo_Result> list = db.sp_DPYP_PersonalxModulo().ToList();
            ViewBag.list = (from f in list
                            group f by f.PERSONAL into reg
                            select new DPYP_PersonalxModulo
                            {
                                MODULO = reg.FirstOrDefault().MODULO,
                                PERSONAL = reg.FirstOrDefault().PERSONAL,
                                IMAGEN = reg.FirstOrDefault().IMAGEN,


                            }).ToList();
            return View();
        }*/

        /*public ActionResult Topsupervisoras()
        {
            List<BI.Models.sp_DPYP_Top_Modulos_Mes_Result> lista = db.sp_DPYP_Top_Modulos_Mes().ToList();
            ViewBag.lista = (from f in lista

                             orderby f.EFICIENCIA descending
                             select new DPYP_Top_Modulos_Mes
                             {
                                 TOTAL_HECHAS = f.TOTAL_HECHAS,
                                 MODULO = f.MODULO,
                                 EFICIENCIA = f.EFICIENCIA
                             }).ToList();

            List<BI.Models.sp_DPYP_PersonalxModulo_Result> list = db.sp_DPYP_PersonalxModulo().ToList();
            ViewBag.list = (from f in list
                            group f by f.PERSONAL into reg
                            select new DPYP_PersonalxModulo
                            {
                                MODULO = reg.FirstOrDefault().MODULO,
                                PERSONAL = reg.FirstOrDefault().PERSONAL,
                                IMAGEN = reg.FirstOrDefault().IMAGEN,


                            }).ToList();
            return View();
        }*/

        /*public ActionResult ListadoModulos()
        {
            string fecha = (DateTime.Now.AddDays(-6).Year.ToString() + "" + DateTime.Now.AddDays(-6).Month.ToString("00") + "" + DateTime.Now.AddDays(-6).Day.ToString("00"));
            string fechainicio = (DateTime.Now.AddDays(-6).Year.ToString() + "" + DateTime.Now.Month.ToString("00") + "" + "01");
            DateTime fechainicio2 = DateTime.ParseExact(fechainicio, "yyyyMMdd", null);
            string fechaFinal = DateTime.ParseExact(fechainicio, "yyyyMMdd", null).AddMonths(1).AddDays(-1).ToString("yyyyMMdd");

            List<ModuloPiso2> Fechaint = (from f in db.vw_OperacionModulos
                                          select new ModuloPiso2
                                          {
                                              HECHAS1 = f.HECHAS1,
                                              HECHAS2 = f.HECHAS2,
                                              HECHAS3 = f.HECHAS3,
                                              HECHAS4 = f.HECHAS4,
                                              HECHAS5 = f.HECHAS5,
                                              HECHAS6 = f.HECHAS6,
                                              HECHAS7 = f.HECHAS7,
                                              ModuloID = f.MODULO,
                                              META1 = f.META1,
                                              META2 = f.META2,
                                              META3 = f.META3,
                                              META4 = f.META4,
                                              META5 = f.META5,
                                              META6 = f.META6,
                                              META7 = f.META7,
                                              TOTAL_HECHAS = f.TOTAL_HECHAS,
                                              TOTAL_META = f.TOTAL_META
                                          }).ToList();

            ViewBag.Modulos = Fechaint.OrderBy(x => x.ModuloID);
            return View();
        }*/

        #endregion

        #region TvShowTopAlistadores

        /*public ActionResult TvShowTopAlistadores()
        {
            string fecha = DateTime.Now.Day.ToString("00") + "/" + DateTime.Now.Month.ToString("00") + "/" + DateTime.Now.Year.ToString();
            DateTime fechadate = DateTime.ParseExact(fecha, "dd/MM/yyyy", null);


            List<BI.Models.sp_BI_InfoAlistadores_Result> lista = db.sp_BI_InfoAlistadores().ToList();
            ViewBag.lista = (from f in lista
                                 //where f.FECHA_HORA == fechadate
                             group f by f.USUARIO into reg
                             orderby reg.Sum(x => x.CANTIDAD) descending
                             select new InformacionAlistadores
                             {
                                 USUARIO = reg.FirstOrDefault().USUARIO.ToUpper(),
                                 //FECHA_HORA = (DateTime)reg.FirstOrDefault().FECHA_HORA,
                                 CANTIDAD = reg.Sum(x => x.CANTIDAD),
                                 HORAS = reg.FirstOrDefault().HORAS,
                                 PROMEDIO = reg.FirstOrDefault().PROMEDIO

                             }).ToList();

            ViewBag.list = (from f in lista
                            group f by f.HORAS into reg
                            select new InformacionAlistadores
                            {
                                HORAS = reg.FirstOrDefault().HORAS,
                                PROMEDIO = reg.FirstOrDefault().PROMEDIO,
                                CANTIDAD = reg.Sum(x => x.CANTIDAD)
                            }).ToList();
            string[] Nombreconpunto = new string[4];
            string nombreSinPunto = "";
            return View();
        }
        */

        #endregion

        #region Carrusel

        /*public ActionResult Carrusel()
        {
            List<BI.Models.sp_DPYP_Top_Modulos_Mes_Result> lista = db.sp_DPYP_Top_Modulos_Mes().ToList();
            ViewBag.lista = (from f in lista

                             orderby f.EFICIENCIA ascending
                             select new DPYP_Top_Modulos_Mes
                             {
                                 TOTAL_HECHAS = f.TOTAL_HECHAS,
                                 MODULO = f.MODULO,
                                 EFICIENCIA = f.EFICIENCIA
                             }).ToList();

            List<BI.Models.sp_DPYP_PersonalxModulo_Result> list = db.sp_DPYP_PersonalxModulo().ToList();
            ViewBag.list = (from f in list
                            group f by f.PERSONAL into reg
                            select new DPYP_PersonalxModulo
                            {
                                MODULO = reg.FirstOrDefault().MODULO,
                                PERSONAL = reg.FirstOrDefault().PERSONAL,
                                IMAGEN = reg.FirstOrDefault().IMAGEN,


                            }).ToList();
            return View();


        }*/

        /*public ActionResult Ensayo()
        {
            List<BI.Models.sp_DPYP_PersonalxModulo_Result> list = db.sp_DPYP_PersonalxModulo().ToList();
            ViewBag.list = (from f in list
                            group f by f.PERSONAL into reg
                            select new DPYP_PersonalxModulo
                            {
                                MODULO = reg.FirstOrDefault().MODULO,
                                PERSONAL = reg.FirstOrDefault().PERSONAL,
                                IMAGEN = reg.FirstOrDefault().IMAGEN,


                            }).ToList();
            return View();
        }*/

        #endregion

        #region TvShowTopEmpacadores

        /*public ActionResult TvShowTopEmpacadores()
        {
            string fecha = DateTime.Now.Day.ToString("00") + "/" + DateTime.Now.Month.ToString("00") + "/" + DateTime.Now.Year.ToString();
            DateTime fechadate = DateTime.ParseExact(fecha, "dd/MM/yyyy", null);


            List<BI.Models.sp_BI_InfoEmpacadores_Result> lista = db.sp_BI_InfoEmpacadores().ToList();
            ViewBag.lista = (from f in lista
                                 //where f.FECHA_HORA == fechadate
                             group f by f.USUARIO into reg
                             orderby reg.Sum(x => x.CANTIDAD) descending
                             select new InformacionAlistadores
                             {
                                 USUARIO = reg.FirstOrDefault().USUARIO.ToUpper(),
                                 //FECHA_HORA = (DateTime)reg.FirstOrDefault().FECHA_HORA,
                                 PROMEDIO = reg.FirstOrDefault().PROMEDIO,
                                 CANTIDAD = reg.Sum(x => x.CANTIDAD)
                             }).ToList();

            ViewBag.list = (from f in lista
                            group f by f.HORAS into reg
                            select new InformacionAlistadores
                            {
                                HORAS = reg.FirstOrDefault().HORAS,
                                PROMEDIO = reg.FirstOrDefault().PROMEDIO,
                                CANTIDAD = reg.Sum(x => x.CANTIDAD)
                            }).ToList();

            string[] Nombreconpunto = new string[4];
            string nombreSinPunto = "";
            return View();
        }*/

        #endregion

        #region Gestión_de_Almacén  

        /*public ActionResult GestionAlmacen(int NumMesa)
        {
            ViewBag.NumMesa = NumMesa;

            int Produ = 0;

            List<BI.Models.sp_WMS_Gestion_Almacen_Result> lista2 = db.sp_WMS_Gestion_Almacen().ToList();
            List<GestionAlmacen> lista21 = (from f in db.sp_BI_InfoEmpacadores()
                                            group f by f.USUARIO into reg
                                            select new GestionAlmacen
                                            {
                                                Produ = reg.FirstOrDefault().CANTIDAD,
                                                Usuario = reg.FirstOrDefault().USUARIO,
                                            }).ToList();

            ViewBag.total = lista2;

            List<GestionAlmacen> lista3 = new List<GestionAlmacen>();
            int puesto = 1;

            ViewBag.lista3 = (from f in lista21
                              group f by f.Usuario into reg
                              orderby reg.Sum(x => x.Produ) descending
                              select new GestionAlmacen
                              {
                                  Puesto = puesto++.ToString(),
                                  Usuario = reg.FirstOrDefault().Usuario,
                                  Produ = reg.Sum(x => x.Produ)
                              }).ToList();

            ViewBag.lista2 = (from f in lista2
                              where f.NumMesa == NumMesa
                              orderby f.Hora descending
                              select new GestionAlmacen
                              {
                                  Usuario = f.Usuario,
                                  Hora = f.Hora,
                                  Meta = f.Meta,
                                  NoPersonas = f.NoPersonas,
                                  NumCaja = f.NumCaja,
                                  NumMesa = f.NumMesa,
                                  Produ = f.Produ,
                                  Empaque = f.Empaque
                              }).ToList();

            ViewBag.Usuario = (from f in lista2
                               select new GestionAlmacen
                               {
                                   Usuario = f.Usuario,
                               }).ToList();

            ViewBag.NoPersonas = (from f in lista2
                                  select new GestionAlmacen
                                  {
                                      NoPersonas = f.NoPersonas,
                                  }).ToList();

            ViewBag.NumCaja = (from f in lista2
                               select new GestionAlmacen
                               {
                                   NumCaja = f.NumCaja,
                               }).ToList();

            ViewBag.NumMesa = (from f in lista2
                               select new GestionAlmacen
                               {
                                   NumMesa = f.NumMesa,
                               }).ToList();

            //ViewBag.Produ = (from f in lista2
            //                 select new GestionAlmacen
            //                 {
            //                     Produ = f.Produ,
            //                 }).ToList();


            return View("GestionAlmacen", ViewBag.lista2);
        }*/

        #endregion

        #region MapaVentas

        /*public ActionResult MapaVentas()
        {
            string ano = DateTime.Now.ToString("yyyy");
            List<VentasMesAsesor2> lista = (from f in db.VentasMesAsesor2
                                            where f.RYEAR == ano
                                            select f).ToList();
            List<VentasMesAsesor2> listaG = new List<VentasMesAsesor2>();
            int mesActual = DateTime.Now.Month;
            foreach (VentasMesAsesor2 item in lista)
            {
                item.PERIODO = OrdenMes(item.RMONTH);
                listaG.Add(item);
            }
            lista = new List<VentasMesAsesor2>();
            int num;
            for (int i = 1; i < 5; i = num + 1)
            {
                lista.AddRange(from f in listaG
                               where f.PERIODO == mesActual
                               select f);
                mesActual--;
                num = i;
            }
            List<VentasAno> ventas2 = (from f in lista
                                       orderby f.PERIODO
                                       group f by f.RMONTH into reg
                                       select new VentasAno
                                       {
                                           pre = reg.Sum((VentasMesAsesor2 f) => f.PRESUPUESTO),
                                           ped = reg.Sum((VentasMesAsesor2 f) => f.PEDIDO),
                                           fac = reg.Sum((VentasMesAsesor2 f) => f.FACTURA) + reg.Sum((VentasMesAsesor2 f) => f.DEVOLUCION) + reg.Sum((VentasMesAsesor2 f) => f.NOTASINT),
                                           mes = reg.FirstOrDefault().RMONTH
                                       }).ToList();
            ventas2 = (from reg in ventas2
                       select new VentasAno
                       {
                           pre = Math.Round((!reg.pre.HasValue) ? decimal.Zero : reg.pre.Value, 0),
                           ped = Math.Round((!reg.pre.HasValue) ? decimal.Zero : reg.ped.Value, 0),
                           fac = Math.Round((!reg.pre.HasValue) ? decimal.Zero : reg.fac.Value, 0),
                           mes = reg.mes
                       }).ToList();
            List<Usuario> vendedor = (from f in db.Usuario
                                      where f.Identificacion == (int?)1001
                                      select f).ToList();
            IList<Clientes> clientes = db.Clientes.ToList();
            int a = (from f in clientes
                     group f by f.rowid_tercero).Count();
            int b = (from f in clientes
                     group f by f.sucursal).Count();
            List<Zonas> zonas = (from f in clientes
                                 group f by f.zona into dat
                                 select new Zonas
                                 {
                                     ase = dat.FirstOrDefault().vendedor,
                                     zona = dat.FirstOrDefault().descripcion
                                 }).ToList();
            base.ViewBag.ventas = ventas2;
            base.ViewBag.vendedor = vendedor;
            base.ViewBag.zonas = zonas;
            base.ViewBag.i = 0;
            base.ViewBag.a = a;
            base.ViewBag.b = b;
            base.ViewBag.renderVentas = this.RenderViewToString("~/Views/TV/RenderView/VentasAsesor.cshtml", base.ViewBag.ventas);
            base.ViewBag.renderDatos = this.RenderViewToString("~/Views/TV/RenderView/DatosAsesor.cshtml", base.ViewBag.vendedor);
            base.ViewBag.renderZonas = this.RenderViewToString("~/Views/TV/RenderView/AsesorGeneral.cshtml", base.ViewBag.zonas);
            return View(ventas2);
        }*/

        /*public JsonResult VentasAsesorUnico()
        {
            string ano = DateTime.Now.ToString("yyyy");
            string asesor = base.Request.Params["id"];
            List<VentasMesAsesor2> lista2 = new List<VentasMesAsesor2>();
            IList<Clientes> clientes2 = new List<Clientes>();
            if (asesor == "1001")
            {
                lista2 = (from f in db.VentasMesAsesor2
                          where f.RYEAR == ano
                          select f).ToList();
                clientes2 = db.Clientes.ToList();
            }
            else
            {
                lista2 = (from f in db.VentasMesAsesor2
                          where (f.RYEAR == ano) ? (f.ID == asesor) : (asesor == "")
                          select f).ToList();
                clientes2 = (from f in db.Clientes
                             where f.id_vendedor == asesor
                             select f).ToList();
            }
            List<VentasMesAsesor2> listaG = new List<VentasMesAsesor2>();
            int mesActual = DateTime.Now.Month;
            foreach (VentasMesAsesor2 item in lista2)
            {
                item.PERIODO = OrdenMes(item.RMONTH);
                listaG.Add(item);
            }
            lista2 = new List<VentasMesAsesor2>();
            int num;
            for (int i = 1; i < 5; i = num + 1)
            {
                lista2.AddRange(from f in listaG
                                where f.PERIODO == mesActual
                                select f);
                mesActual--;
                num = i;
            }
            List<VentasAno> ventas2 = (from f in lista2
                                       orderby f.PERIODO
                                       group f by f.RMONTH into reg
                                       select new VentasAno
                                       {
                                           pre = reg.Sum((VentasMesAsesor2 f) => f.PRESUPUESTO),
                                           ped = reg.Sum((VentasMesAsesor2 f) => f.PEDIDO),
                                           fac = reg.Sum((VentasMesAsesor2 f) => f.FACTURA) + reg.Sum((VentasMesAsesor2 f) => f.DEVOLUCION) + reg.Sum((VentasMesAsesor2 f) => f.NOTASINT),
                                           mes = reg.FirstOrDefault().RMONTH
                                       }).ToList();
            ventas2 = (from reg in ventas2
                       select new VentasAno
                       {
                           pre = Math.Round((!reg.pre.HasValue) ? decimal.Zero : reg.pre.Value, 0),
                           ped = Math.Round((!reg.pre.HasValue) ? decimal.Zero : reg.ped.Value, 0),
                           fac = Math.Round((!reg.pre.HasValue) ? decimal.Zero : reg.fac.Value, 0),
                           mes = reg.mes
                       }).ToList();
            int ase = int.Parse(asesor);
            List<Usuario> vendedor = (from f in db.Usuario
                                      where f.Identificacion == (int?)ase
                                      select f).ToList();
            int a = (from f in clientes2
                     group f by f.rowid_tercero).Count();
            int b = (from f in clientes2
                     group f by f.sucursal).Count();
            List<Zonas> zonas = new List<Zonas>();
            if (asesor != "1001")
            {
                zonas = (from f in clientes2
                         group f by f.zona into dat
                         select new Zonas
                         {
                             ase = dat.FirstOrDefault().vendedor,
                             zona = dat.FirstOrDefault().descripcion
                         }).ToList();
            }
            base.ViewBag.ventas = ventas2;
            base.ViewBag.vendedor = vendedor;
            base.ViewBag.zonas = zonas;
            base.ViewBag.i = 1;
            base.ViewBag.a = a;
            base.ViewBag.b = b;
            base.ViewBag.presupuesto = string.Format("${0:#,#}", ventas2.Sum((VentasAno f) => f.pre));
            base.ViewBag.pedido = string.Format("${0:#,#}", ventas2.Sum((VentasAno f) => f.ped));
            base.ViewBag.factura = string.Format("${0:#,#}", ventas2.Sum((VentasAno f) => f.fac));
            string tabla = this.RenderViewToString("~/Views/TV/RenderView/VentasAsesor.cshtml", base.ViewBag.ventas);
            string datos = this.RenderViewToString("~/Views/TV/RenderView/DatosAsesor.cshtml", base.ViewBag.vendedor);
            string zona = this.RenderViewToString("~/Views/TV/RenderView/AsesorGeneral.cshtml", base.ViewBag.zonas);
            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                tabla = tabla,
                datos = datos,
                zonas = zona,
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;
        }*/

        #endregion

        #region VentasTotales

        /*public ActionResult VentasTotales()
        {
            string anio = DateTime.Now.ToString("yyyy");
            List<VentasTotalesGrafica> List = (from f in db.Proyeccion
                                               where f.RYEAR == anio
                                               select f into reg
                                               select new VentasTotalesGrafica
                                               {
                                                   Mes = reg.RMONTH,
                                                   a = reg.EJEREYMON,
                                                   b = reg.EJEMANPOWER + reg.EJEREYMON + reg.EJETIENDA
                                               }).ToList();
            List<VentasTotalesGrafica> a = new List<VentasTotalesGrafica>();
            foreach (VentasTotalesGrafica item in List)
            {
                item.order = OrdenMes(item.Mes);
                item.Mes = item.Mes.Substring(0, 3);
                a.Add(item);
            }
            a = (from f in a
                 orderby f.order
                 select f).ToList();
            base.ViewBag.proyeccion = (from reg in a.ToList()
                                       select new
                                       {
                                           y = reg.Mes,
                                           a = reg.a,
                                           b = reg.b
                                       }).ToArray();
            base.ViewBag.reymon = string.Format("$ {0:###,0.}", (from f in db.Proyeccion
                                                                 where f.RYEAR == anio
                                                                 select f).Sum((Proyeccion f) => f.EJEREYMON));
            base.ViewBag.manpower = string.Format("$ {0:###,0.}", (from f in db.Proyeccion
                                                                   where f.RYEAR == anio
                                                                   select f).Sum((Proyeccion f) => f.EJEMANPOWER + f.EJEREYMON + f.EJETIENDA));
            return View();
        }*/

        #endregion

        #region PlaneacionProduccion

        /*public ActionResult PlaneacionProduccion()
        {
            int year = DateTime.Now.Year;
            int month = DateTime.Now.Month;
            string mes2 = "";
            mes2 = ((month >= 10) ? (year.ToString() + month) : (year.ToString() + "0" + month));
            List<sp_ReporteProyeccionReferencia_Result> sp = db.sp_ReporteProyeccionReferencia(mes2, mes2).ToList();
            List<ProyeccionReferenciaAgrupacion> agrupacion = (from f in sp
                                                               group f by f.descripcion into reg
                                                               select new ProyeccionReferenciaAgrupacion
                                                               {
                                                                   agrupacion = reg.First(),
                                                                   lista = reg.ToList()
                                                               }).ToList();
            base.ViewBag.proyeccion = (from reg in agrupacion.ToList()
                                       select new
                                       {
                                           y = reg.agrupacion.descripcion,
                                           a = reg.lista.Sum((sp_ReporteProyeccionReferencia_Result f) => f.planeacion),
                                           b = reg.lista.Sum((sp_ReporteProyeccionReferencia_Result f) => f.entrega),
                                           c = reg.lista.Sum((sp_ReporteProyeccionReferencia_Result f) => f.venta)
                                       }).ToArray();
            base.ViewBag.planeacion = string.Format(" {0:###,0.}", agrupacion.Sum((ProyeccionReferenciaAgrupacion f) => f.lista.Sum((sp_ReporteProyeccionReferencia_Result t) => t.planeacion)));
            base.ViewBag.entrega = string.Format(" {0:###,0.}", agrupacion.Sum((ProyeccionReferenciaAgrupacion f) => f.lista.Sum((sp_ReporteProyeccionReferencia_Result t) => t.entrega)));
            base.ViewBag.venta = string.Format(" {0:###,0.}", agrupacion.Sum((ProyeccionReferenciaAgrupacion f) => f.lista.Sum((sp_ReporteProyeccionReferencia_Result t) => t.venta)));
            return View();
        }*/

        #endregion

        //FINISH COMENTADO        

    }

}