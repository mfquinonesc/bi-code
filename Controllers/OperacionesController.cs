using BI_REYMON.Utilidades;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace BI_REYMON.Controllers
{
    public class OperacionesController : Controller
    {
        Models.BI_REYMON.BI_REYMONEntities db = new Models.BI_REYMON.BI_REYMONEntities();

        #region MonitorOp

        [CheckSessionOut]
        public ActionResult MonitorOp()
        {
            List<Models.BI_REYMON.Menu> menu = db.Menu.Where(x => x.Metodo == "MonitorOp").Select(x => x).ToList();
            var seguimientoOp = db.Act_SeguimientoOp;

            ViewBag.op = seguimientoOp.Select(x => new op_Sku { op = x.OP }).Distinct().OrderBy(x => x.op).ToList();
            ViewBag.refe = seguimientoOp.Select(x => new op_Sku { referencia = x.REFERENCIA, }).Distinct().OrderBy(x => x.referencia).ToList();
            ViewBag.lista = seguimientoOp.Where(x => x.ESTADO == "Aprobado" && x.OP != "001-OSP-1868").ToList();
            ViewBag.me = menu;

            ViewBag.list = this.RenderViewToString("~/Views/Operaciones/RenderView/MonitorOpRender.cshtml", ViewBag.lista);
            return View();

        }

        public JsonResult consultaYgraficas(string grafica, string co, string numero, string refe, string fechaIn, string fechaFn)
        {
            string op = !string.IsNullOrEmpty(numero) ? co + "-OP-" + numero.PadLeft(8 - numero.Length) : "";

            string hoy = DateTime.Now.ToString("dd/MM/yyyy");
            DateTime fechaInicial = !string.IsNullOrEmpty(fechaIn) ? DateTime.Parse(fechaIn) : DateTime.MinValue;
            DateTime fechaFinal = !string.IsNullOrEmpty(fechaFn) ? DateTime.Parse(fechaFn) : DateTime.MinValue;
            List<Models.BI_REYMON.Act_SeguimientoOp> lista = new List<Models.BI_REYMON.Act_SeguimientoOp>();
            var seguimientoOp = db.Act_SeguimientoOp;
            string render = "";

            if (grafica != null)
            {

                lista = fechaIn == hoy ? seguimientoOp.Where(x => x.ESTADO == "Aprobado").ToList() :
                                   op != "" ? seguimientoOp.Where(x => refe == "" || x.REFERENCIA == refe).ToList() :
                                   seguimientoOp.Where(x => (op == "" || x.OP == op) && (refe == "" || x.REFERENCIA == refe) &&
                                   (fechaInicial == DateTime.MinValue || x.FECHA >= fechaInicial) && (fechaFinal == DateTime.MinValue || x.FECHA <= fechaFinal)).ToList();
            }
            else
            {
                lista = op != "" ? seguimientoOp.Where(x => refe == "" || x.REFERENCIA == refe).ToList() :
                                  seguimientoOp.Where(x => (op == "" || x.OP == op) && (refe == "" || x.REFERENCIA == refe) &&
                                  (fechaInicial == DateTime.MinValue || x.FECHA >= fechaInicial) && (fechaFinal == DateTime.MinValue || x.FECHA <= fechaFinal)).ToList();
            }

            ViewBag.lista = lista;
            ViewBag.Grafica = grafica;

            if (grafica != null)
            {
                render = this.RenderViewToString("~/Views/Operaciones/RenderView/GraficaMonitorOp.cshtml", ViewBag.lista);
            }
            else
            {
                render = this.RenderViewToString("~/Views/Operaciones/RenderView/MonitorOpRender.cshtml", ViewBag.lista);
            }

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

        public JsonResult DetalleProcesoOp()
        {
            int? rowid = Convert.ToInt32(Request.Params["dato"]);
            string Dato = Request.Params["OP"];
            ViewBag.Dato = Dato;
            string render = "";

            if (Dato != "pvc")
            {

                List<Models.BI_REYMON.Inf_OP_TEP> lista = db.Inf_OP_TEP.Where(x => x.ROWID_OP == rowid).ToList();
                ViewBag.Tep = lista;

                List<Models.BI_REYMON.Inf_OP_Transito> lista2 = db.Inf_OP_Transito.Where(x => x.ROWID == rowid).ToList();
                ViewBag.Transito = lista2;

                List<Models.BI_REYMON.Act_SeguimientoOp> listaSeguimiento = db.Act_SeguimientoOp.Where(x => x.ROWID == rowid).ToList();
                ViewBag.Seguimiento = listaSeguimiento;

                render = this.RenderViewToString("~/Views/Operaciones/RenderView/ModalMonitorOp.cshtml", ViewBag.Tep);
            }
            else
            {
                List<Models.BI_REYMON.vw_OP_SKU> lista = db.vw_OP_SKU.Where(x => x.ROWID_OP == rowid).ToList();

                ViewBag.comple = lista.GroupBy(f => new { f.REFERENCIA })
                    .Select(r => new op_Sku
                    {
                        referencia = r.FirstOrDefault().REFERENCIA.Trim(),
                        op = r.FirstOrDefault().OP.Trim(),
                        linea = r.FirstOrDefault().LINEA.Trim(),
                        talla = r.FirstOrDefault().TALLA.Trim(),
                        color = r.FirstOrDefault().COLOR.Trim(),
                        clave = r.FirstOrDefault().CLAVE.Trim(),
                        descripcion = r.FirstOrDefault().DESCRIPCION.Trim(),
                        cant_pla = r.Sum(s => s.CANT_PLANEADA),
                        cant_or = r.Sum(s => s.CANT_ORDENADA),
                        cant_comp = r.Sum(s => s.CANT_COMPLETADA)
                    })
                    .OrderBy(o => o.referencia)
                    .ThenBy(o => o.color)
                    .ThenBy(o => o.clave)
                    .ToList();

                ViewBag.incom = lista.GroupBy(f => new { f.REFERENCIA, f.COLOR })
                     .Select(r => new op_Sku
                     {
                         referencia = r.FirstOrDefault().REFERENCIA.Trim(),
                         op = r.FirstOrDefault().OP.Trim(),
                         linea = r.FirstOrDefault().LINEA.Trim(),
                         talla = r.FirstOrDefault().TALLA.Trim(),
                         color = r.FirstOrDefault().COLOR.Trim(),
                         clave = r.FirstOrDefault().CLAVE.Trim(),
                         descripcion = r.FirstOrDefault().DESCRIPCION.Trim(),
                         cant_pla = r.Sum(s => s.CANT_PLANEADA),
                         cant_or = r.Sum(s => s.CANT_ORDENADA),
                         cant_comp = r.Sum(s => s.CANT_COMPLETADA)
                     })
                     .OrderBy(o => o.referencia)
                     .ThenBy(o => o.color)
                     .ThenBy(o => o.clave)
                     .ToList();

                ViewBag.com = lista.GroupBy(f => new { f.REFERENCIA, f.COLOR, f.CLAVE })
                     .Select(r => new op_Sku
                     {
                         referencia = r.FirstOrDefault().REFERENCIA.Trim(),
                         op = r.FirstOrDefault().OP.Trim(),
                         linea = r.FirstOrDefault().LINEA.Trim(),
                         talla = r.FirstOrDefault().TALLA.Trim(),
                         color = r.FirstOrDefault().COLOR.Trim(),
                         clave = r.FirstOrDefault().CLAVE.Trim(),
                         descripcion = r.FirstOrDefault().DESCRIPCION.Trim(),
                         cant_pla = r.Sum(s => s.CANT_PLANEADA),
                         cant_or = r.Sum(s => s.CANT_ORDENADA),
                         cant_comp = r.Sum(s => s.CANT_COMPLETADA)
                     })
                     .OrderBy(o => o.referencia)
                     .ThenBy(o => o.color)
                     .ThenBy(o => o.clave)
                     .ToList();

                ViewBag.talla = lista.GroupBy(f => new { f.TALLA })
                    .Select(r => new op_Sku
                    {
                        talla = r.FirstOrDefault().TALLA.Trim(),
                        clave = r.FirstOrDefault().CLAVE.Trim(),
                    })
                    .OrderBy(o => o.clave)
                    .ToList();

                render = this.RenderViewToString("~/Views/Operaciones/RenderView/ModalMonitorOp.cshtml", ViewBag.incom);
            }

            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                dataDetalle = render,
                maxJsonlength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;
        }

        #endregion

        #region RenderViewToString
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
    }
}
