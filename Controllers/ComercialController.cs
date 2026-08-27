
using BI_REYMON.Models;
using BI_REYMON.Models.BI_REYMON;
using BI_REYMON.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace BI_REYMON.Controllers
{

    public class ComercialController : Controller
    {

        public BI_REYMONEntities DB = new BI_REYMONEntities();
        public BusquedaController Busqueda = new BusquedaController();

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
        public List<Objeto> Asesores()
        {
            string Si = "Activo";
            List<Objeto> Asesor = (from f in DB.PuntosDeEnvio
                                   where f.estado_cliente == Si && f.estado_punto == Si && f.estado_sucursal == Si
                                   orderby f.vendedor
                                   group f by f.id_vendedor into Vendedor
                                   select new Objeto
                                   {
                                       Id = Vendedor.FirstOrDefault().id_vendedor,
                                       Label = Vendedor.FirstOrDefault().vendedor
                                   }).Distinct().OrderBy(x => x.Label).ToList();
            return Asesor;
        }
        public List<Objeto> Mercaderistas()
        {
            string Si = "Activo";
            List<Objeto> Mercaderista = (from f in DB.PuntosDeEnvio
                                         where f.estado_cliente == Si && f.estado_punto == Si && f.estado_sucursal == Si
                                         orderby f.mercaderista
                                         group f by f.id_mercaderistas into Merca
                                         select new Objeto
                                         {
                                             Id = Merca.FirstOrDefault().id_mercaderistas,
                                             Label = Merca.FirstOrDefault().mercaderista
                                         }).Distinct().ToList();
            return Mercaderista;
        }
        public List<Objeto> CondicionPago()
        {

            List<Objeto> Condicion = (from f in DB.ListaPedidos
                                      group f by f.CondicionPago into Pago
                                      select new Objeto
                                      {
                                          Id = Pago.FirstOrDefault().CondicionPago,
                                          Label = Pago.FirstOrDefault().CondicionPago
                                      }).OrderBy(x => x.Label).ToList();
            return Condicion;
        }
        public List<Zona> CentrosOperacion(string ID)
        {

            string Si = "Activo";
            List<Zona> zonas = (from f in DB.PuntosDeEnvio
                                where f.estado_cliente == Si && f.estado_punto == Si && f.estado_sucursal == Si
                                where (ID != "") ? (f.id_vendedor == ID) : (ID == "")
                                orderby f.zona
                                group f by f.id_condicion_pago into Pago
                                select new Zona
                                {
                                    IdZona = Pago.FirstOrDefault().id_condicion_pago,
                                    NomZona = Pago.FirstOrDefault().condicion_pago
                                }).Distinct().ToList();
            return zonas;

        }
        public List<Objeto> Clientes()
        {
            string Si = "Activo";
            List<Objeto> Cliente = (from c in DB.PuntosDeEnvio
                                    where c.estado_cliente == Si && c.estado_punto == Si && c.estado_sucursal == Si
                                    orderby c.cliente
                                    group c by c.rowid_cliente into reg
                                    orderby reg.FirstOrDefault().cliente
                                    select new Objeto
                                    {
                                        idint = reg.FirstOrDefault().rowid_cliente,
                                        Label = reg.FirstOrDefault().cliente
                                    }).ToList();
            return Cliente;
        }
        public string SelectVen(string ida, int? rol, string idusu)
        {
            string Si = "Activo";
            List<Zona> Zonas = (from f in DB.PuntosDeEnvio
                                where f.estado_cliente == Si && f.estado_punto == Si && f.estado_sucursal == Si
                                where (ida != "") ? (f.id_vendedor == ida) : (ida == "")
                                where (idusu != "") ? (f.id_zona == idusu) : (idusu == "")
                                orderby f.vendedor
                                group f by f.id_vendedor into Vendedor
                                select new Zona
                                {
                                    IdZona = Vendedor.FirstOrDefault().id_vendedor,
                                    NomZona = Vendedor.FirstOrDefault().vendedor
                                }).Distinct().ToList();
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
        public string SelectMerca(string idzona, string idvendedor)
        {
            string result = "<option value=''>Seleccione...</option>";
            try
            {
                List<Mercaderista> Mercaderistas = (from M in DB.PuntosDeEnvio
                                                    where (idzona != "") ? (M.id_zona == idzona) : (idzona == "")
                                                    where (idvendedor != "") ? (M.id_vendedor == idvendedor) : (idvendedor == "")
                                                    where M.id_mercaderistas != null || M.mercaderista != null
                                                    group M by M.id_mercaderistas into mer
                                                    select new Mercaderista
                                                    {
                                                        Id_Mer = mer.FirstOrDefault().id_mercaderistas,
                                                        Nombre = mer.FirstOrDefault().mercaderista,

                                                    }).OrderBy(x => x.Nombre).ToList();
                foreach (var item in Mercaderistas)
                {
                    result = result + "<option value='" + item.Id_Mer + "'>" + item.Nombre + "</option>";
                }
            }
            catch (Exception)
            {

            }
            return result;
        }
        public string SelectCliente(string idzona, string idasesor)
        {


            if (((Models.BI_REYMON.Usuario)Session["curUser"]).RolID == 9)
            {
                idasesor = ((Models.BI_REYMON.Usuario)Session["curUser"]).Identificacion.ToString();
            }
            string result = "<option value=''>Seleccione...</option>";
            try
            {

                List<Clientes1> Clientes = (from M in DB.PuntosDeEnvio
                                            where (idzona != "") ? (M.id_zona == idzona) : (idzona == "")
                                            where (idasesor != "") ? (M.id_vendedor == idasesor) : (idasesor == "")
                                            group M by M.rowid_cliente into T
                                            orderby T.FirstOrDefault().cliente
                                            select new Clientes1
                                            {
                                                id_tercero = T.FirstOrDefault().rowid_cliente,
                                                tercero = T.FirstOrDefault().cliente
                                            }).OrderBy(x => x.tercero).ToList();
                foreach (var item in Clientes)
                {

                    result = result + "<option value='" + item.id_tercero + "'>" + item.tercero + "</option>";

                }
            }
            catch
            {
                Redirect("~/Views/Shared/Error");
            }
            return result;

        }
        public string SelectSucursal(string cliente, string co)
        {
            DB.Database.CommandTimeout = 150;
            int t = (cliente != "") ? (int.Parse(cliente)) : (0);
            string result = "<option value=''>Seleccione...</option>";
            List<Sucursal> Sucursal = (from M in DB.PuntosDeEnvio
                                       where (co != "") ? (M.id_zona == co) : (co == "")
                                       where (t != 0) ? (M.rowid_cliente == t) : (t == 0)
                                       where M.id_sucursal != null || M.sucursal != null
                                       group M by M.sucursal into a
                                       orderby a.FirstOrDefault().sucursal
                                       select new Sucursal
                                       {
                                           Id_Sucu = a.FirstOrDefault().id_sucursal,
                                           Sucu = a.FirstOrDefault().sucursal
                                       }).Distinct().ToList();
            foreach (var item in Sucursal)
            {

                result = result + "<option value='" + item.Id_Sucu + "'>" + item.Id_Sucu + " - " + item.Sucu + "</option>";
            }
            return result;
        }
        public string SelectPuntoEnvio(string CO, string idcliente, string idmercaderista, string idSucursal)
        {
            int t = (idcliente != "") ? (int.Parse(idcliente)) : (0);
            string result = "<option value=''>Seleccione...</option>";
            List<Models.BI_REYMON.PuntosDeEnvio> Clientes = (from M in DB.PuntosDeEnvio
                                                             where (CO != "") ? (M.id_zona == CO) : (CO == "")
                                                             where (idmercaderista != "") ? (M.id_mercaderistas == idmercaderista) : (idmercaderista == "")
                                                             where (t != 0) ? (M.rowid_cliente == t) : (t == 0)
                                                             where (idSucursal != "") ? (M.id_sucursal == idSucursal) : (idSucursal == "")
                                                             orderby M.punto
                                                             select M).Distinct().ToList();
            foreach (var item in Clientes)
            {
                result = result + "<option value='" + item.rowid_punto + "'>" + item.ciudad + " - " + item.depto + "-" + item.direccion + "-" + item.punto + "</option>";
            }
            return result;
        }
        public string SelectDireccion(string rowid, string id, string mer, string ven)
        {
            int t = int.Parse(rowid);
            string result = "<option value=''>Seleccione...</option>";
            List<Direccion> direccions = (from f in DB.PuntosDeEnvio
                                          where (id != "") ? (f.id_sucursal == id) : (id == "")
                                          where (t != 0) ? (f.rowid_cliente == t) : (t == 0)
                                          where (mer != "") ? (f.id_mercaderistas == mer) : (mer == "")
                                          where (ven != "") ? (f.id_vendedor == ven) : (ven == "")
                                          orderby f.punto
                                          select new Direccion
                                          {
                                              Punto = f.rowid_punto,
                                              direccion = f.direccion,
                                              Ciudad = f.ciudad,
                                              Depto = f.depto
                                          }).ToList();
            foreach (var item in direccions)
            {
                result = result + "<option value='" + item.Punto + "'>" + item.direccion + " - " + item.Depto + " - " + item.Ciudad + "</option>";
            }
            return result;
        }

        #endregion

        #region Analisis de Ventas

        [CheckSessionOut]
        public ActionResult AnalisisVentas()
        {
            DB.Database.CommandTimeout = 600;

            ViewBag.Asesor = Busqueda.Asesores();
            ViewBag.Referencias = Busqueda.Referencia();
            ViewBag.Linea = Busqueda.Linea();
            ViewBag.Confeccion = Busqueda.Confeccion();
            ViewBag.Color = Busqueda.Color();
            ViewBag.Mundo = Busqueda.Mundo();

            string MesActual = DateTime.Now.ToString("MM");
            string Añoactual = DateTime.Now.ToString("yyyy");
            ViewBag.añoinicial = Añoactual;
            ViewBag.añofinal = Añoactual;
            int? PeriodoInicial = int.Parse(Añoactual + MesActual);
            int? PeriodoFinal = int.Parse(Añoactual + MesActual);

            int? identificacion = null;
            if (((Models.BI_REYMON.Usuario)Session["curUser"]).RolID == 9)
            {
                identificacion = ((Models.BI_REYMON.Usuario)Session["curUser"]).Identificacion;
            }

            DB.sp_TempTopVentas(1, PeriodoInicial, PeriodoFinal, null, null, "", "", identificacion?.ToString(), "", "", "", "", "", "", "", null);
            List<Models.BI_REYMON.Top_Ventas> Referencias = DB.Top_Ventas.OrderByDescending(x => x.Cant).Take(10).ToList();

            DB.sp_TempTopVentas(2, PeriodoInicial, PeriodoFinal, null, null, "", "", identificacion?.ToString(), "", "", "", "", "", "", "", null);
            List<Models.BI_REYMON.Top_Ventas> Zona = DB.Top_Ventas.OrderByDescending(x => x.Cant).Take(10).ToList();

            DB.sp_TempTopVentas(3, PeriodoInicial, PeriodoFinal, null, null, "", "", identificacion?.ToString(), "", "", "", "", "", "", "", null);
            List<Models.BI_REYMON.Top_Ventas> Color = DB.Top_Ventas.OrderByDescending(x => x.Cant).Take(10).ToList();

            DB.sp_TempTopVentas(4, PeriodoInicial, PeriodoFinal, null, null, "", "", identificacion?.ToString(), "", "", "", "", "", "", "", null);
            List<Models.BI_REYMON.Top_Ventas> Linea = DB.Top_Ventas.OrderByDescending(x => x.Cant).Take(10).ToList();

            ViewBag.NombreReferencia = Referencias.Select(x => x.Referencia);
            ViewBag.CantReferencia = Referencias.Select(x => x.Cant);
            ViewBag.CantReferencia2 = Referencias.OrderByDescending(x => x.Val).Select(x => x.Val);
            ViewBag.NombreReferencia2 = Referencias.OrderByDescending(x => x.Val).Select(x => x.Referencia);

            ViewBag.NombreDZona = Zona.Select(x => x.Referencia);
            ViewBag.ValorDZona = Zona.Select(x => x.Cant);
            ViewBag.ValorDZona2 = Zona.OrderByDescending(x => x.Val).Select(x => x.Val);
            ViewBag.NombreDZona2 = Zona.OrderByDescending(x => x.Val).Select(x => x.Referencia);

            ViewBag.NombreColor = Color.Select(x => x.Referencia);
            ViewBag.ValorColor = Color.Select(x => x.Cant);
            ViewBag.ValorColor2 = Color.OrderByDescending(x => x.Val).Select(x => x.Val);
            ViewBag.NombreColor2 = Color.OrderByDescending(x => x.Val).Select(x => x.Referencia);

            ViewBag.NombreLinea = Linea.Select(x => x.Referencia);
            ViewBag.ValorLinea = Linea.Select(x => x.Cant);
            ViewBag.ValorLinea2 = Linea.OrderByDescending(x => x.Val).Select(x => x.Val);
            ViewBag.NombreLinea2 = Linea.OrderByDescending(x => x.Val).Select(x => x.Referencia);

            ViewBag.PeriodoInicial = PeriodoInicial;
            ViewBag.PeriodoFinal = PeriodoFinal;

            List<Models.BI_REYMON.Menu> menu = DB.Menu.Where(x => x.Metodo == "AnalisisCompra").ToList();
            ViewBag.me = menu;

            ViewBag.GraficoReferencia = RenderViewToString("~/Views/Comercial/RenderView/AnalisisVentaRender.cshtml", ViewBag.NombreReferencia);
            return View();
        }

        [CheckSessionOut]
        public JsonResult FiltroAnalisisVentas()
        {
            int? Pun;
            List<Models.BI_REYMON.Top_Ventas> ReferenciasLis = new List<Models.BI_REYMON.Top_Ventas>();
            List<Models.BI_REYMON.Top_Ventas> Zona = new List<Models.BI_REYMON.Top_Ventas>();
            List<Models.BI_REYMON.Top_Ventas> Linea = new List<Models.BI_REYMON.Top_Ventas>();
            List<Models.BI_REYMON.Top_Ventas> Color = new List<Models.BI_REYMON.Top_Ventas>();

            int? rol = ((Models.BI_REYMON.Usuario)Session["curUser"]).RolID;
            string merca = Request.Params["merca"];
            string asesor = Request.Params["asesor"];
            if (asesor == "0")
            {
                asesor = "";
            }
            string cliente = Request.Params["cliente"];
            int? clie = 0;
            if (cliente != null && cliente != "")
            {
                clie = int.Parse(cliente);
            }
            string sucu = Request.Params["sucu"];
            string mundo = Request.Params["mundo"];
            string linea = Request.Params["linea"];
            string con = Request.Params["con"];
            string punto = Request.Params["punto"];
            if (punto != "")
            {
                Pun = int.Parse(punto);
            }
            else { Pun = null; }
            string color = Request.Params["color"];
            string refe = Request.Params["refe"];
            string zona = Request.Params["zona"];
            string mesini = Request.Params["mesini"];
            string mesfin = Request.Params["mesfin"];
            int? PeriodoInicial = int.Parse(mesini);
            int? PeriodoFinal = int.Parse(mesfin);
            int Mesuno = int.Parse(mesini.Substring(mesini.Length - 2));
            int Mesdos = int.Parse(mesfin.Substring(mesini.Length - 2));
            string id = "";
            DateTime Mesini = new DateTime(int.Parse(mesini.Substring(0, 4)), Mesuno, 1);
            DateTime Mesfin = new DateTime(int.Parse(mesfin.Substring(0, 4)), Mesdos, 1);

            ViewBag.añoinicial = mesini.Substring(0, 4);
            ViewBag.añofinal = mesfin.Substring(0, 4);
            ViewBag.MesInicial = Mesini.ToString("MMMM").ToUpper();
            ViewBag.MesActual = Mesfin.ToString("MMMM").ToUpper();

            //Convertir el String Referencia en un Array 
            string se2 = ",";
            string[] Referencias = refe.Split(Convert.ToChar(se2));
            string[] ArrayRefer = Referencias;
            //Fin 

            for (int i = 0; i < ArrayRefer.Length; i++)
            {
                id = ArrayRefer[i];

                DB.sp_TempTopVentas(1, PeriodoInicial, PeriodoFinal, Pun, clie, sucu, zona, asesor, merca, linea, "", con, id, color, mundo, null);
                ReferenciasLis.AddRange(DB.Top_Ventas.OrderByDescending(x => x.Cant).Take(10).ToList());

                DB.sp_TempTopVentas(2, PeriodoInicial, PeriodoFinal, Pun, clie, sucu, zona, asesor, merca, linea, "", con, id, color, mundo, null);
                Zona.AddRange(DB.Top_Ventas.OrderByDescending(x => x.Cant).Take(10).ToList());

                DB.sp_TempTopVentas(3, PeriodoInicial, PeriodoFinal, Pun, clie, sucu, zona, asesor, merca, linea, "", con, id, color, mundo, null);
                Color.AddRange(DB.Top_Ventas.OrderByDescending(x => x.Cant).Take(10).ToList());

                DB.sp_TempTopVentas(4, PeriodoInicial, PeriodoFinal, Pun, clie, sucu, zona, asesor, merca, linea, "", con, id, color, mundo, null);
                Linea.AddRange(DB.Top_Ventas.OrderByDescending(x => x.Cant).Take(10).ToList());
            }

            //Obtener los Datos Para Mostrarlos
            List<Asesor> ase = (from a in DB.PuntosDeEnvio
                                where (asesor != "") ? (a.id_vendedor == asesor) : (asesor == "")
                                select new Asesor
                                {
                                    Name_Asesor = a.vendedor
                                }).ToList();

            List<Zona> zon = (from s in DB.PuntosDeEnvio
                              where (zona != "") ? (s.id_zona == zona) : (zona == "")
                              select new Zona
                              {
                                  NomZona = s.zona
                              }).ToList();

            List<Mercaderista> mercaderistas = (from m in DB.PuntosDeEnvio
                                                where (merca != "") ? (m.id_mercaderistas == merca) : (merca == "")
                                                select new Mercaderista
                                                {
                                                    Nombre = m.mercaderista
                                                }).ToList();

            List<Cliente> client = (from c in DB.PuntosDeEnvio
                                    where (cliente != "") ? (c.rowid_cliente == clie) : (cliente == "")
                                    select new Cliente
                                    {
                                        Nombre_Cliente = c.cliente
                                    }).ToList();

            List<Direccion> direccions = (from d in DB.PuntosDeEnvio
                                          where (punto != "") ? (d.rowid_punto == Pun) : (punto == "")
                                          select new Direccion
                                          {
                                              direccion = d.direccion
                                          }).ToList();

            //Mostrar Datos En El Serch
            ViewBag.adviserH2 = (asesor != "") ? (" ▾Asesor: " + ase.FirstOrDefault().Name_Asesor + " ⮂") : asesor = "";
            ViewBag.zonaH2 = (zona != "") ? (" ▾Zona: " + zon.FirstOrDefault().NomZona + " ⮂") : zona = "";
            ViewBag.mercaH2 = (merca != "") ? (" ▾Mercaderista: " + mercaderistas.FirstOrDefault().Nombre + " ⮂") : merca = "";
            ViewBag.clienteH2 = (cliente != null && cliente != "") ? (" ▾Cliente: " + client.FirstOrDefault().Nombre_Cliente + " ⮂") : cliente = "";
            ViewBag.sucursalH2 = (sucu != "") ? (" ▾Sucursar: " + sucu + " ⮂") : sucu = null;
            ViewBag.puntoEnvioH2 = (punto != "" && punto != null) ? (" ▾Punto Envio: " + direccions.FirstOrDefault().direccion + " ⮂") : punto = "";
            ViewBag.ReferenciaH2 = (refe != "" && refe != null) ? (" ▾Referencia: " + refe + " ⮂") : refe = "";
            ViewBag.lineaH2 = (linea != "") ? (" ▾Linea: " + linea + " ⮂") : linea = "";
            ViewBag.confeccionH2 = (con != "") ? (" ▾Confeccion: " + con + " ⮂") : con = "";
            ViewBag.colorH2 = (color != "") ? (" ▾Color: " + color + " ⮂") : color = "";
            ViewBag.mundoH2 = (mundo != "") ? (" ▾Mundo: " + mundo + " ⮂") : mundo = "";
            //Finish Mostrar Datos En El Serch.

            ViewBag.NombreReferencia = ReferenciasLis.Select(x => x.Referencia);
            ViewBag.CantReferencia = ReferenciasLis.Select(x => x.Cant);
            ViewBag.CantReferencia2 = ReferenciasLis.OrderByDescending(x => x.Val).Select(x => x.Val);
            ViewBag.NombreReferencia2 = ReferenciasLis.OrderByDescending(x => x.Val).Select(x => x.Referencia);

            ViewBag.NombreDZona = Zona.Select(x => x.Referencia);
            ViewBag.ValorDZona = Zona.Select(x => x.Cant);
            ViewBag.ValorDZona2 = Zona.OrderByDescending(x => x.Val).Select(x => x.Val);
            ViewBag.NombreDZona2 = Zona.OrderByDescending(x => x.Val).Select(x => x.Referencia);

            ViewBag.NombreColor = Color.Select(x => x.Referencia);
            ViewBag.ValorColor = Color.Select(x => x.Cant);
            ViewBag.ValorColor2 = Color.OrderByDescending(x => x.Val).Select(x => x.Val);
            ViewBag.NombreColor2 = Color.OrderByDescending(x => x.Val).Select(x => x.Referencia);

            ViewBag.NombreLinea = Linea.Select(x => x.Referencia);
            ViewBag.ValorLinea = Linea.Select(x => x.Cant);
            ViewBag.ValorLinea2 = Linea.OrderByDescending(x => x.Val).Select(x => x.Val);
            ViewBag.NombreLinea2 = Linea.OrderByDescending(x => x.Val).Select(x => x.Referencia);

            ViewBag.PeriodoInicial = PeriodoInicial;
            ViewBag.PeriodoFinal = PeriodoFinal;


            string GraficoReferencia = this.RenderViewToString("~/Views/Comercial/RenderView/AnalisisVentaRender.cshtml", ViewBag.NombreReferencia);
            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                NombreR = GraficoReferencia,

                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;

        }

        #endregion

        #region Mapa Zona

        [CheckSessionOut]
        public ActionResult MapaZonas()
        {

            //Fecha De Actualizacion
            ViewBag.me = MenuFecha.Menu("MapaZonas");

            #region Lista Mobile
            //Lista Mobile

            List<Zona> ZonaMobile = (
                from z in DB.PuntosDeEnvio
                where z.estado_cliente == "Activo" && z.estado_punto == "Activo" && z.estado_sucursal == "Activo"
                group z by z.id_zona into Z
                select new Zona
                {

                    IdZona = Z.FirstOrDefault().id_zona,
                    NomZona = Z.FirstOrDefault().zona

                }).Distinct().ToList();

            //DB.RecaudoCartera

            #endregion

            #region InfoZonas
            //InfoZonas
            List<Models.BI_REYMON.VentasMesZonas> ListZona = new List<Models.BI_REYMON.VentasMesZonas>();
            string Fecha = String.Format((DateTime.Now.ToString("yyyy")));
            ViewBag.fe = int.Parse(Fecha);
            ViewBag.id = "1001";
            ViewBag.asesor = "MANUFACTURAS REYMON SA";
            List<Models.BI_REYMON.VentasMesZonas> VentasMesZonas = (from a in DB.VentasMesZonas
                                                                    where a.Ryear == Fecha
                                                                    select a).ToList();

            ListZona = (from a in VentasMesZonas
                        group a by a.Rmonth into reg
                        select new Models.BI_REYMON.VentasMesZonas
                        {
                            Presupuesto = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.Presupuesto),
                            Pedido = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.Pedido - f.PedidoCons),
                            Factura = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.Factura),
                            Devolucion = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.Devolucion),
                            NotasInt = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.NotasInt),
                            VentasCons = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.VentasCons),
                            PedidoCons = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.PedidoCons + f.PedidoConsA),
                            Rmonth = reg.FirstOrDefault().Rmonth,
                            Ryear = reg.FirstOrDefault().Ryear,
                            Periodo = reg.FirstOrDefault().Periodo,
                        }).ToList();
            //Finish InfoZonas
            #endregion

            #region Datos Zonas
            //Datos Zonas
            int fechafinal = int.Parse(DateTime.Now.ToString("yyyyMM"));


            List<Models.BI_REYMON.RecaudoCartera> RecaudoCartera = (from R in DB.RecaudoCartera
                                                                    where R.IdZona != null
                                                                    where R.Periodo == fechafinal
                                                                    where R.IdAsesor == "1001"
                                                                    select R).ToList();

            ViewBag.Cartera = RecaudoCartera;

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
            List<Models.BI_REYMON.Inf_CarteraCiente> listaGeneralDetalle = DB.Inf_CarteraCiente.ToList();
            listaGeneralDetalle = empList.ToList();

            List<listadoCartera> Cartera = (from f in listaGeneralDetalle
                                            group f by f.RowIdTercero into s
                                            select new listadoCartera
                                            {
                                                valorven = s.Sum((Models.BI_REYMON.Inf_CarteraCiente su) => su.VrVencido),
                                                valor = s.Sum((Models.BI_REYMON.Inf_CarteraCiente su) => su.Saldo),
                                            }).ToList();

            decimal? ValorVencidoCar = Cartera.Select(x => x.valorven).Sum();
            decimal? SaldoCartera = Cartera.Select(x => x.valor).Sum();

            List<Models.BI_REYMON.PuntosDeEnvio> Cliente = (from v in DB.PuntosDeEnvio
                                                            where v.estado_cliente == "Activo" && v.estado_punto == "Activo" && v.estado_sucursal == "Activo"
                                                            group v by v.rowid_cliente into reg
                                                            select reg.FirstOrDefault()).ToList();

            List<Models.BI_REYMON.PuntosDeEnvio> Sucursales = (from C in DB.PuntosDeEnvio
                                                               where C.estado_cliente == "Activo" && C.estado_punto == "Activo" && C.estado_sucursal == "Activo"
                                                               select C).ToList();

            List<Models.BI_REYMON.RecaudoCartera> RecaudoCar = DB.RecaudoCartera.Where(x => x.IdZona != null).ToList();
            int? hoy = int.Parse(DateTime.Now.ToString("yyyyMM"));

            List<Models.BI_REYMON.RecaudoCartera> Recaudo2 = (from v in RecaudoCar
                                                              where v.Periodo == hoy
                                                              group v by v.IdZona into s
                                                              select new Models.BI_REYMON.RecaudoCartera
                                                              {
                                                                  Cumplido = s.Sum(x => x.Cumplido),
                                                                  IdAsesor = s.FirstOrDefault().IdAsesor,
                                                                  IdZona = s.FirstOrDefault().IdZona,
                                                              }).ToList();

            List<Models.BI_REYMON.RecaudoCartera> Recaudo = (from v in RecaudoCar
                                                             where v.Periodo == hoy
                                                             group v by v.IdZona into s
                                                             select new Models.BI_REYMON.RecaudoCartera
                                                             {
                                                                 Proyeccion = s.Sum(x => x.Proyeccion),
                                                                 IdAsesor = s.FirstOrDefault().IdAsesor,
                                                                 IdZona = s.FirstOrDefault().IdZona,
                                                             }).ToList();

            ViewBag.totalclientes = Cliente.Count();
            ViewBag.CanSucursales = Sucursales.Count();
            ViewBag.ValorVencidoCar = ValorVencidoCar;
            ViewBag.SaldoCartera = SaldoCartera;
            //Finish Datos Zonas
            #endregion


            //Zonas Mapa
            var Zonas = (from a in DB.PuntosDeEnvio select new Zona { IdZona = a.id_zona, NomZona = a.zona }).ToList();
            ViewBag.Z10 = (from z in Zonas where z.IdZona == "Z10" select z.NomZona).FirstOrDefault();
            ViewBag.Z11 = (from z in Zonas where z.IdZona == "Z11" select z.NomZona).FirstOrDefault();
            ViewBag.Z12 = (from z in Zonas where z.IdZona == "Z12" select z.NomZona).FirstOrDefault();
            ViewBag.Z13 = (from z in Zonas where z.IdZona == "Z13" select z.NomZona).FirstOrDefault();
            ViewBag.Z14 = (from z in Zonas where z.IdZona == "Z14" select z.NomZona).FirstOrDefault();
            ViewBag.Z15 = (from z in Zonas where z.IdZona == "Z15" select z.NomZona).FirstOrDefault();
            ViewBag.Z16 = (from z in Zonas where z.IdZona == "Z16" select z.NomZona).FirstOrDefault();
            ViewBag.Z17 = (from z in Zonas where z.IdZona == "Z17" select z.NomZona).FirstOrDefault();
            ViewBag.Z18 = (from z in Zonas where z.IdZona == "Z18" select z.NomZona).FirstOrDefault();
            ViewBag.Z19 = (from z in Zonas where z.IdZona == "Z19" select z.NomZona).FirstOrDefault();
            ViewBag.Z21 = (from z in Zonas where z.IdZona == "Z21" select z.NomZona).FirstOrDefault();
            //Si es Mobile
            if (Request.Browser.IsMobileDevice)
            {
                ViewBag.Zonas2 = ZonaMobile;
            }
            string CO = "";
            ViewBag.Zona = CO;
            List<string> fecha = (from l in ListZona select l.Ryear).ToList();
            ViewBag.ListZona = ListZona;
            ViewBag.fe = int.Parse(Fecha);
            base.ViewBag.renderZonas = this.RenderViewToString("~/Views/Comercial/RenderView/InfoZonas.cshtml", base.ViewBag.ListZona);
            base.ViewBag.datos = this.RenderViewToString("~/Views/Comercial/RenderView/DatosZonas.cshtml", base.ViewBag.Zona);
            return View();
        }
        public JsonResult VentasZonas(string filtro, string co, string id)
        {
            #region Titulo Asesor
            //Name Zona
            string asesor = (from a in DB.PuntosDeEnvio
                             where (co != "") ? (a.id_zona == co) : (a.id_vendedor == "1001")
                             where a.estado_cliente == "Activo" && a.estado_punto == "Activo" && a.estado_sucursal == "Activo"
                             select a.zona).FirstOrDefault();
            ViewBag.asesor = asesor;

            //Name Vendedor
            string asesorname = (from a in DB.PuntosDeEnvio
                                 where (co != "") ? (a.id_zona == co) : (a.id_zona == "1001")
                                 where a.estado_cliente == "Activo" && a.estado_punto == "Activo" && a.estado_sucursal == "Activo"
                                 select a.vendedor).FirstOrDefault();
            ViewBag.asesorName = asesorname;
            #endregion

            #region InfoZonas
            // Vista Datos InfoZonas
            List<Models.BI_REYMON.VentasMesZonas> ListZona = new List<Models.BI_REYMON.VentasMesZonas>();
            List<Models.BI_REYMON.VentasMesZonas> VentasMesZonas = (from p in DB.VentasMesZonas
                                                                    where (co != "") ? (p.Zona == co) : (co == "")
                                                                    where p.Ryear == filtro
                                                                    select p).ToList();

            ListZona = (from a in VentasMesZonas
                        group a by a.Rmonth into reg
                        select new Models.BI_REYMON.VentasMesZonas
                        {
                            Presupuesto = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.Presupuesto),
                            Pedido = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.Pedido - f.PedidoCons),
                            Factura = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.Factura),
                            Devolucion = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.Devolucion),
                            NotasInt = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.NotasInt),
                            VentasCons = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.VentasCons),
                            PedidoCons = reg.Sum((Models.BI_REYMON.VentasMesZonas f) => f.PedidoCons + f.PedidoConsA),
                            Rmonth = reg.FirstOrDefault().Rmonth,
                            Ryear = reg.FirstOrDefault().Ryear,
                            Periodo = reg.FirstOrDefault().Periodo,
                            Zona = reg.FirstOrDefault().Zona,
                        }).ToList();
            ViewBag.ListZona = ListZona;
            //Finish InfoZonas
            #endregion

            #region Datos Zonas
            //Datos Zonas
            string VaribaleNoUsable = "";
            int fechafinal = int.Parse(DateTime.Now.ToString("yyyyMM"));
            List<Models.BI_REYMON.RecaudoCartera> RecaudoCartera = (from R in DB.RecaudoCartera
                                                                    where R.IdZona != null
                                                                    where R.Periodo == fechafinal
                                                                    where (id != null && id != "") ? (R.IdAsesor == id) : (VaribaleNoUsable == id)
                                                                    where (co != null && co != "") ? (R.IdZona == co) : (VaribaleNoUsable == co)
                                                                    select R).ToList();

            ViewBag.Cartera = RecaudoCartera;

            DataSet dataset = new DataSet();
            dataset.Tables.Add(UtilTool.Consultar("SELECT * FROM [BI_REYMON].[dbo].[Inf_CarteraCiente] where IdZona ='" + co + "'", ""));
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

            List<listadoCartera> Cartera = (from g in listaGeneralDetalle
                                            group g by g.Cliente into s
                                            select new listadoCartera
                                            {
                                                valor = s.Sum((Models.BI_REYMON.Inf_CarteraCiente su) => su.Saldo),
                                                valorven = s.Sum((Models.BI_REYMON.Inf_CarteraCiente su) => su.VrVencido),
                                            }).Distinct().ToList();

            decimal? ValorVencidoCar = Cartera.Select(x => x.valorven).Sum();
            ViewBag.ValorVencidoCar = ValorVencidoCar;
            decimal? SaldoCartera = Cartera.Select(x => x.valor).Sum();
            ViewBag.SaldoCartera = SaldoCartera;


            List<Models.BI_REYMON.PuntosDeEnvio> Cliente = (from v in DB.PuntosDeEnvio
                                                            where co != "" ? (v.id_zona == co) : (co == "")
                                                            where v.estado_cliente == "Activo" && v.estado_punto == "Activo" && v.estado_sucursal == "Activo"
                                                            group v by v.rowid_cliente into reg
                                                            select reg.FirstOrDefault()).ToList();
            ViewBag.totalclientes = Cliente.Count();

            List<Models.BI_REYMON.PuntosDeEnvio> Sucursales = (from C in DB.PuntosDeEnvio
                                                               where co != "" ? (C.id_zona == co) : (co == "")
                                                               where C.estado_cliente == "Activo" && C.estado_punto == "Activo" && C.estado_sucursal == "Activo"
                                                               select C).ToList();
            ViewBag.CanSucursales = Sucursales.Count();
            //Finish Datos Zonas
            #endregion

            ViewBag.fe = int.Parse(filtro);
            ViewBag.Zona = co;

            //Si es Mobile
            if (Request.Browser.IsMobileDevice)
            {
                id = (from v in DB.PuntosDeEnvio
                      where v.id_zona == co
                      where v.estado_cliente == "Activo" && v.estado_punto == "Activo" && v.estado_sucursal == "Activo"
                      group v by v.id_zona into zona1
                      select zona1.FirstOrDefault().id_vendedor).FirstOrDefault();
                ViewBag.id = id;
            }
            else
            {
                ViewBag.id = id;
            }

            string zona = this.RenderViewToString("~/Views/Comercial/RenderView/InfoZonas.cshtml", base.ViewBag.ListZona);
            string ase = this.RenderViewToString("~/Views/Comercial/RenderView/DatosZonas.cshtml", base.ViewBag.Zona);

            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                zona = zona,
                ase = ase,
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;

            return jsonResult;
        }
        public ActionResult ModalClientes(string co, string filtro)
        {
            List<Objeto> Cliente = (from v in DB.PuntosDeEnvio
                                    where v.id_zona == co
                                    where v.estado_cliente == "Activo" && v.estado_punto == "Activo" && v.estado_sucursal == "Activo"
                                    orderby v.cliente
                                    group v by v.rowid_cliente into reg
                                    select new Objeto
                                    {
                                        idint = reg.FirstOrDefault().rowid_cliente,
                                        Label = reg.FirstOrDefault().cliente,
                                    }).ToList();

            return View(Cliente);
        }
        public ActionResult ModalPuntos(string co, string filtro)
        {

            List<ModalPuntosEnvio> puntos = (from f in DB.PuntosDeEnvio
                                             where f.id_zona == co
                                             where f.estado_cliente == "Activo" && f.estado_punto == "Activo" && f.estado_sucursal == "Activo"
                                             select new ModalPuntosEnvio
                                             {
                                                 punto = f.punto,
                                                 direccion = f.direccion,
                                                 ciudad = f.ciudad,
                                                 mercaderista = f.mercaderista,
                                                 Depto = f.depto
                                             }).ToList();

            return View(puntos);
        }
        public ActionResult ModalPedido(string Periodo, string CO)
        {
            TempData["zona"] = CO;
            TempData["Periodo"] = Periodo;

            return RedirectToAction("ListaPedidos");
        }
        public ActionResult ModalPedidoCons(string Periodo, string CO)
        {
            TempData["zona"] = CO;
            TempData["Periodo"] = Periodo;

            return RedirectToAction("ListaPedidos");
        }
        public ActionResult ModalesZona(short Num, string Periodo, string CO)
        {
            string Nombre = "";
            switch (Num)
            {
                case 1: Nombre = "FACTURA"; break;
                case 2: Nombre = "DEVOLUCIÓN"; break;
                case 3: Nombre = "DESCUENTO"; break;
                case 4: Nombre = "VENTAS"; break;
            }

            DB.sp_TempDocumentos(Num, int.Parse(Periodo), CO);
            List<Models.BI_REYMON.Documentos> documentos = DB.Documentos.Select(x => x).ToList();

            ViewBag.Periodo = Periodo;
            ViewBag.CO = CO;
            ViewBag.Nombre = Nombre;

            return View(documentos);
        }
        #endregion

        #region Mapa Ventas

        [CheckSessionOut]
        public ActionResult MapaVentas()
        {
            List<Zona> ZonaMobile = (from z in DB.PuntosDeEnvio
                                     group z by z.id_zona into Z
                                     select new Zona { IdZona = Z.FirstOrDefault().id_zona, NomZona = Z.FirstOrDefault().zona }).Distinct().ToList();

            List<Models.BI_REYMON.VentasAsesor> ListZona = new List<Models.BI_REYMON.VentasAsesor>();
            //Datos Asesor General
            string Fecha = "2021";
            ViewBag.id = "1001";
            ViewBag.asesor = "MANUFACTURAS REYMON SA";
            List<Models.BI_REYMON.VentasAsesor> VentasMesZonas = (from p in DB.VentasAsesor
                                                                  where p.RYEAR == Fecha
                                                                  select p).ToList();
            ListZona = (from a in VentasMesZonas
                        group a by a.RMONTH into Ven
                        select new Models.BI_REYMON.VentasAsesor
                        {
                            RMONTH = Ven.FirstOrDefault().RMONTH,
                            PRESUPUESTO = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.PRESUPUESTO),
                            PEDIDO = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.PEDIDO),
                            FACTURA = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.FACTURA),
                            DEVOLUCION = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.DEVOLUCION),
                            NOTASINT = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.NOTASINT),
                            FACTURA_ANT = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.FACTURA_ANT),
                            DEVOLUCION_ANT = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.DEVOLUCION_ANT),
                            NOTASINTANT = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.NOTASINTANT),
                        }).ToList();
            //Finish Asesor General


            //Datos Asesor
            List<Models.BI_REYMON.PuntosDeEnvio> Cliente = (from v in DB.PuntosDeEnvio
                                                            where v.estado_cliente == "Activo" && v.estado_punto == "Activo" && v.estado_sucursal == "Activo"
                                                            group v by v.rowid_cliente into reg
                                                            select reg.FirstOrDefault()).ToList();

            List<Models.BI_REYMON.PuntosDeEnvio> Sucursales = (from C in DB.PuntosDeEnvio
                                                               select C).ToList();




            //Finish Datos Asesor

            ViewBag.totalclientes = Cliente.Count();
            ViewBag.CanSucursales = Sucursales.Count();

            //Zonas Mapa
            var Zonas = (from a in DB.PuntosDeEnvio select new Zona { IdZona = a.id_zona, NomZona = a.zona }).ToList();
            ViewBag.Z10 = (from z in Zonas where z.IdZona == "Z10" select z.NomZona).FirstOrDefault();
            ViewBag.Z11 = (from z in Zonas where z.IdZona == "Z11" select z.NomZona).FirstOrDefault();
            ViewBag.Z12 = (from z in Zonas where z.IdZona == "Z12" select z.NomZona).FirstOrDefault();
            ViewBag.Z13 = (from z in Zonas where z.IdZona == "Z13" select z.NomZona).FirstOrDefault();
            ViewBag.Z14 = (from z in Zonas where z.IdZona == "Z14" select z.NomZona).FirstOrDefault();
            ViewBag.Z15 = (from z in Zonas where z.IdZona == "Z15" select z.NomZona).FirstOrDefault();
            ViewBag.Z16 = (from z in Zonas where z.IdZona == "Z16" select z.NomZona).FirstOrDefault();
            ViewBag.Z17 = (from z in Zonas where z.IdZona == "Z17" select z.NomZona).FirstOrDefault();
            ViewBag.Z18 = (from z in Zonas where z.IdZona == "Z18" select z.NomZona).FirstOrDefault();
            ViewBag.Z19 = (from z in Zonas where z.IdZona == "Z19" select z.NomZona).FirstOrDefault();
            ViewBag.Z21 = (from z in Zonas where z.IdZona == "Z21" select z.NomZona).FirstOrDefault();
            //Si es Mobile
            if (Request.Browser.IsMobileDevice)
            {
                ViewBag.Zonas2 = ZonaMobile;
            }
            string CO = "";
            ViewBag.Zona = CO;
            List<string> fecha = (from l in ListZona select l.RYEAR).ToList();
            ViewBag.ListZona = ListZona;
            ViewBag.fe = int.Parse(Fecha);
            ViewBag.renderZonas = this.RenderViewToString("~/Views/Comercial/RenderView/AsesorGeneral.cshtml", base.ViewBag.ListZona);
            ViewBag.datos = this.RenderViewToString("~/Views/Comercial/RenderView/DatosAsesor.cshtml", base.ViewBag.Zona);
            return View();
        }
        public JsonResult VentasAsesorUnicov2(string filtro, string co, string id)
        {

            switch (co)
            {
                case "Z15":
                    id = "1005";
                    break;
                case "Z17":
                    id = "1004";
                    break;
                case "Z14":
                    id = "1002";
                    break;
            }


            //Name Vendedor
            string asesorname = (from a in DB.PuntosDeEnvio
                                 where a.estado_cliente == "Activo" && a.estado_punto == "Activo" && a.estado_sucursal == "Activo"
                                 where (co != "") ? (a.id_zona == co) : (a.id_vendedor == "1001")
                                 select a.vendedor).FirstOrDefault();

            // Asesor General (Table)
            List<Models.BI_REYMON.VentasAsesor> ListZona = new List<Models.BI_REYMON.VentasAsesor>();
            List<Models.BI_REYMON.VentasAsesor> VentasMesZonas = (from p in DB.VentasAsesor
                                                                  where (id != "1001" && id != null) ? (p.ID == id) : (id == "1001")
                                                                  where p.RYEAR == filtro
                                                                  select p).ToList();


            ListZona = (from a in VentasMesZonas
                        orderby a.PERIODO
                        group a by a.RMONTH into Ven
                        select new Models.BI_REYMON.VentasAsesor
                        {
                            ASESOR = Ven.FirstOrDefault().ASESOR,
                            RMONTH = Ven.FirstOrDefault().RMONTH,
                            PRESUPUESTO = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.PRESUPUESTO),
                            PEDIDO = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.PEDIDO),
                            FACTURA = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.FACTURA),
                            DEVOLUCION = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.DEVOLUCION),
                            NOTASINT = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.NOTASINT),
                            FACTURA_ANT = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.FACTURA_ANT),
                            DEVOLUCION_ANT = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.DEVOLUCION_ANT),
                            NOTASINTANT = Ven.Sum((Models.BI_REYMON.VentasAsesor x) => x.NOTASINTANT),
                        }).ToList();
            //Finish 


            //Datos Asesor(Cuadro)
            List<Models.BI_REYMON.PuntosDeEnvio> Cliente = (from v in DB.PuntosDeEnvio
                                                            where co != "" ? (v.id_zona == co) : (co == "")
                                                            where v.estado_cliente == "Activo" && v.estado_punto == "Activo" && v.estado_sucursal == "Activo"
                                                            group v by v.rowid_cliente into reg
                                                            select reg.FirstOrDefault()).ToList();

            List<Models.BI_REYMON.PuntosDeEnvio> Sucursales = (from C in DB.PuntosDeEnvio
                                                               where co != "" ? (C.id_zona == co) : (co == "")
                                                               select C).ToList();
            //Finish Datos Asesor

            ViewBag.ListZona = ListZona;
            ViewBag.fe = int.Parse(filtro);
            ViewBag.asesor = asesorname;
            ViewBag.Zona = co;
            //Si es Mobile
            if (Request.Browser.IsMobileDevice)
            {
                id = (from v in DB.PuntosDeEnvio
                      where v.id_zona == co
                      where v.estado_cliente == "Activo" && v.estado_punto == "Activo" && v.estado_sucursal == "Activo"
                      group v by v.id_zona into zona1
                      select zona1.FirstOrDefault().id_vendedor).FirstOrDefault();
                ViewBag.id = id;
            }
            else
            {
                ViewBag.id = id;
            }

            ViewBag.totalclientes = Cliente.Count();
            ViewBag.CanSucursales = Sucursales.Count();

            string zona = this.RenderViewToString("~/Views/Comercial/RenderView/AsesorGeneral.cshtml", base.ViewBag.ListZona);
            string ase = this.RenderViewToString("~/Views/Comercial/RenderView/DatosAsesor.cshtml", base.ViewBag.asesor);

            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                zona = zona,
                ase = ase,
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;

        }
        #endregion

        #region Analisis Pedidos

        [CheckSessionOut]
        public ActionResult ListaPedidos(string id)
        {

            string zona = "";
            int fechaInicio = 0;
            int fechaFinal = 0;

            var validation = TempData["zona"];
            if (validation != null)
            {
                zona = validation.ToString() ?? "";
                var periodo = TempData["Periodo"].ToString();
                fechaInicio = int.Parse(periodo + "01");
                fechaFinal = int.Parse(periodo + "31");
            }

            ViewBag.me = DB.Menu.Where(x => x.Metodo == "ListaPedidos").ToList();
            ViewBag.asesor = Busqueda.Asesores();
            ViewBag.mercaderista = Busqueda.Mercaderistas();
            ViewBag.condicion = Busqueda.CondicionPago();
            ViewBag.cliente = Busqueda.Clientes();
            ViewBag.zona = Busqueda.CentrosOperacion(id);
            ViewBag.estados = ObtenerEstados();

            int hoy = int.Parse(DateTime.Today.ToString("yyyyMMdd"));
            List<Models.BI_REYMON.ListaPedidos> lista = ObtenerListaPedidos(zona, fechaInicio, fechaFinal, hoy);

            ViewBag.lista = lista;
            ViewBag.refe = ObtenerReferencias(lista);
            ViewBag.lista = RenderViewToString("~/Views/Comercial/RenderView/ListaPedidos.cshtml", ViewBag.lista);

            return View();

        }
        private List<ListaPedidos> ObtenerListaPedidos(string zona, int fechaInicio, int fechaFinal, int hoy)
        {
            if (!string.IsNullOrEmpty(zona))
            {
                return DB.ListaPedidos
                         .Where(f => f.FechaEntrega >= fechaInicio &&
                                     f.FechaEntrega <= fechaFinal &&
                                     f.IdZona == zona &&
                                     f.Estado != "ANULADO")
                         .OrderBy(f => f.Pedido)
                         .ToList();
            }
            else
            {
                return DB.ListaPedidos
                         .Where(f => f.Fecha == hoy &&
                                     f.Estado != "ANULADO")
                         .OrderBy(f => f.Pedido)
                         .ToList();
            }
        }
        private List<Estado> ObtenerEstados()
        {
            return DB.Estado
                     .AsNoTracking()
                     .Where(x => x.Agrupacion.Nombre == "EstadoPedido" &&
                                 x.Agrupacion.Activo == true &&
                                 x.Activo == true &&
                                 x.Agrupacion.Nombre != "NO ANULADO")
                     .ToList();
        }
        private List<listaPedidos> ObtenerReferencias(List<ListaPedidos> lista)
        {
            return lista
                   .Select(r => new listaPedidos
                   {
                       factura = r.Factura,
                       vr_brutof = r.VrBrutoF
                   })
                   .Distinct()
                   .ToList();
        }


        public JsonResult FiltroPedidos()
        {

            #region Menu

            base.ViewBag.me = DB.Menu
                                .Where(f => f.Metodo == "ListaPedidos")
                                .ToList();

            #endregion

            #region Parametros

            string rol = base.Request.Params["rol"] ?? "";
            string cambiarString = base.Request.Params["cambiar"] ?? "";
            int cambiar = (!string.IsNullOrEmpty(cambiarString)) ? (int.Parse(cambiarString)) : (0);

            string fechaIn = base.Request.Params["fechaIn"] ?? "";
            string fechaFn = base.Request.Params["fechaFn"] ?? "";
            int inicio = (!string.IsNullOrEmpty(fechaIn)) ? (int.Parse(fechaIn)) : (0);
            int final = (!string.IsNullOrEmpty(fechaFn)) ? (int.Parse(fechaFn)) : (0);

            string asesor = base.Request.Params["asesor"] ?? "";
            string mercaderista = (rol == "21") ? "" : base.Request.Params["mercaderista"] ?? "";
            string zona = (string)(base.Request.Params["zona"] ?? "");

            string cliente = base.Request.Params["cliente"] ?? "";
            int clie = (cliente != null && cliente != "") ? (int.Parse(cliente)) : (0);

            string condicion = base.Request.Params["condicion"] ?? "";
            string estados = base.Request.Params["estado"] ?? "";

            #endregion

            #region Variables

            List<Models.BI_REYMON.ListaPedidos> lista = new List<Models.BI_REYMON.ListaPedidos>();

            DateTime fechaHoy = DateTime.Today;
            DateTime fechaInicio = new DateTime(inicio / 10000, (inicio / 100) % 100, inicio % 100);
            DateTime fechaFinal = new DateTime(final / 10000, (final / 100) % 100, final % 100);

            #endregion

            DB.Database.CommandTimeout = 120; // Establece el tiempo de espera en segundos

            if (fechaInicio == fechaHoy && fechaFinal == fechaHoy)
                lista = FiltrarPedidosView(cambiar, fechaIn, fechaFn, asesor, mercaderista, zona, clie, condicion, estados);
            else
                lista = FiltrarPedidosTable(cambiar, fechaIn, fechaFn, asesor, mercaderista, zona, clie, condicion, estados);

            ViewBag.lista = lista;
            ViewBag.refe = lista.Select(r =>
                                new listaPedidos
                                {
                                    factura = r.Factura,
                                    vr_brutof = r.VrBrutoF
                                })
                                .Distinct()
                                .ToList();

            string render = RenderViewToString("~/Views/Comercial/RenderView/ListaPedidos.cshtml", ViewBag.lista);
            JsonResult jsonResult = new JsonResult
            {
                Data = new
                {
                    success = true,
                    dataDetalle = render,
                    MaxJsonLength = 86753090
                },
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                MaxJsonLength = 86753090
            };
            return jsonResult;
        }
        private List<ListaPedidos> FiltrarPedidosView(int cambiar, string fechaIn, string fechaFn, string asesor, string mercaderista, string zona, int clie, string condicion, string estados)
        {

            var query = DB.Sp_ReporteListaPedidos(cambiar, fechaIn, fechaFn, asesor, mercaderista, zona, clie, condicion, estados);

            var query2 = query.Select(f => new BI_REYMON.Models.BI_REYMON.ListaPedidos
            {
                RowIdPed = f.RowIdPed,
                RowIdFac = f.RowidFac,
                Ticket = f.Ticket,
                Pedido = f.Pedido,
                Factura = f.Factura,
                Fecha = !string.IsNullOrEmpty(f.Fecha) ? (int?)int.Parse(f.Fecha) : (int?)null,
                FechaEntrega = !string.IsNullOrEmpty(f.FechaEntrega) ? (int?)int.Parse(f.FechaEntrega) : (int?)null,
                FechaFactura = !string.IsNullOrEmpty(f.FechaFactura) ? (int?)int.Parse(f.FechaFactura) : (int?)null,
                FechaAprobacionCart = f.FechaAprobacionCart,
                Estado = f.Estado,
                Anulado = f.Anulado,
                Idvendedor = f.IdVendedor,
                IdMercaderista = f.IdMercaderista,
                RowIdCliente = f.RowIdCliente,
                Cliente = f.Cliente,
                CondicionPago = f.CondicionPago,
                CantPed = (decimal)f.CantPed,
                CantFac = f.CantFac,
                CantFP = f.CantFP,
                OntimeReymon = f.OntimeReymon,
                OntimeCedi = f.OntimeCedi,
                VrBruto = f.VrBruto,
                VrNeto = f.VrNeto,
                VrBrutoF = f.VrBrutoF,
                VrNetoF = f.VrNetoF,
                FechaImpresion = !string.IsNullOrEmpty(f.FechaImpresion) ? (int?)int.Parse(f.FechaImpresion) : (int?)null,
                IdVehiculo = f.IdVehiculo,
                Guia = f.Guia,
                OC = f.OC,
                FechaVto = !string.IsNullOrEmpty(f.FechaVto) ? (int?)int.Parse(f.FechaVto) : (int?)null,
                IdZona = f.IdZona,
                CO = f.CO,
                Vendedor = f.vendedor,
                Zona = f.zona,
                id_punto = f.id_punto,
                Punto = f.Punto,
                direccion = f.Direccion
            }).ToList();

            return query2;

        }
        private List<ListaPedidos> FiltrarPedidosTable(int cambiar, string fechaIn, string fechaFn, string asesor, string mercaderista, string zona, int clie, string condicion, string estados)
        {

            var query = DB.Sp_ReporteListaPedidos(cambiar, fechaIn, fechaFn, asesor, mercaderista, zona, clie, condicion, estados);

            var query2 = query.ToList().Select(f => new BI_REYMON.Models.BI_REYMON.ListaPedidos
            {
                RowIdPed = f.RowIdPed,
                RowIdFac = f.RowidFac,
                Ticket = f.Ticket,
                Pedido = f.Pedido,
                Factura = f.Factura,
                Fecha = !string.IsNullOrEmpty(f.Fecha) ? (int?)int.Parse(f.Fecha) : (int?)null,
                FechaEntrega = !string.IsNullOrEmpty(f.FechaEntrega) ? (int?)int.Parse(f.FechaEntrega) : (int?)null,
                FechaFactura = !string.IsNullOrEmpty(f.FechaFactura) ? (int?)int.Parse(f.FechaFactura) : (int?)null,
                FechaAprobacionCart = f.FechaAprobacionCart,
                Estado = f.Estado,
                Anulado = f.Anulado,
                Idvendedor = f.IdVendedor,
                IdMercaderista = f.IdMercaderista,
                RowIdCliente = f.RowIdCliente,
                Cliente = f.Cliente,
                CondicionPago = f.CondicionPago,
                CantPed = (decimal)f.CantPed,
                CantFac = f.CantFac,
                CantFP = f.CantFP,
                OntimeReymon = f.OntimeReymon,
                OntimeCedi = f.OntimeCedi,
                VrBruto = f.VrBruto,
                VrNeto = f.VrNeto,
                VrBrutoF = f.VrBrutoF,
                VrNetoF = f.VrNetoF,
                FechaImpresion = !string.IsNullOrEmpty(f.FechaImpresion) ? (int?)int.Parse(f.FechaImpresion) : (int?)null,
                IdVehiculo = f.IdVehiculo,
                Guia = f.Guia,
                OC = f.OC,
                FechaVto = !string.IsNullOrEmpty(f.FechaVto) ? (int?)int.Parse(f.FechaVto) : (int?)null,
                IdZona = f.IdZona,
                CO = f.CO,
                Vendedor = f.vendedor,
                Zona = f.zona,
                id_punto = f.id_punto,
                Punto = f.Punto,
                direccion = f.Direccion
            }).ToList();

            return query2;

        }


        public ActionResult ListaPedidosModalPVC()
        {

            #region Menu

            base.ViewBag.me = DB.Menu
                                .Where(f => f.Metodo == "ListaPedidos")
                                .ToList();

            #endregion

            #region Parametros

            string pedido = base.Request.Params["pedido"] ?? "";
            string id = base.Request.Params["id"] ?? "";
            int rowid = !string.IsNullOrEmpty(id) ? int.Parse(id) : 0;
            ObjectResult<Sp_DetallePedidoX_Result> sp_DetallePedidoX_Results;
            ObjectResult<Sp_ConsultaPedido_Result> sp_ConsultaPedido_Results;

            #endregion

            sp_ConsultaPedido_Results = DB.Sp_ConsultaPedido(pedido);
            var data = sp_ConsultaPedido_Results.FirstOrDefault();


            if (rowid != 0)
                sp_DetallePedidoX_Results = DB.Sp_DetallePedidoX(rowid);
            else
                throw new Exception("Id Enviado 0");

            var result = sp_DetallePedidoX_Results.ToList();

            if (result == null || result.Count() == 0)
                throw new Exception("Sin Informacion");

            ViewBag.ModalEncabezado = data ?? new Sp_ConsultaPedido_Result();
            ViewBag.RowPed = rowid;
            ViewBag.pedido = pedido;
            ViewBag.ModalPVC = result;
            ViewBag.CantPedModal = result.Sum(x => x.CantPed);
            ViewBag.CantFacModal = result.Sum(x => x.CantFac);

            return View();

        }

        public ActionResult ListaPedidosModalPVC2()
        {

            #region Menu

            base.ViewBag.me = DB.Menu
                                .Where(f => f.Metodo == "ListaPedidos")
                                .ToList();

            #endregion

            #region Parametros

            string request = base.Request.Params["rowPed"] ?? "";
            string refe = base.Request.Params["refe"] ?? "";
            int rowPed = (!string.IsNullOrEmpty(request)) ? (int.Parse(request)) : (0);
            ObjectResult<Sp_DetallePedidoXRefY_Result> sp_DetallePedidoXRefY_Results;

            #endregion

            if (rowPed != 0 && refe != "")
                sp_DetallePedidoXRefY_Results = DB.Sp_DetallePedidoXRefY(rowPed, refe);
            else
                throw new Exception("Parametros Invalidos");

            var result = sp_DetallePedidoXRefY_Results.ToList();

            if (result == null || result.Count() == 0)
                throw new Exception("Sin Informacion");

            ViewBag.ModalPVC2 = result;
            ViewBag.CantPedModal2 = result.Sum(x => x.CantPed);
            ViewBag.CantFacModal2 = result.Sum(x => x.CantFac);

            return View();

        }


        #region Select

        [CheckSessionOut]
        public string pedidos()
        {
            string result = "<option value=''>Todos</option>";
            foreach (IGrouping<string, Models.BI_REYMON.ListaPedidos> item in (from f in DB.ListaPedidos
                                                                               orderby f.CondicionPago
                                                                               group f by f.CondicionPago).ToList())
            {
                result = result + "<option value='" + item.FirstOrDefault().CondicionPago + "'>" + item.FirstOrDefault().CondicionPago + "</option>";
            }
            return result;
        }
        public string pediZona()
        {
            string result = "<option value=''>Todos</option>";
            foreach (IGrouping<string, Models.BI_REYMON.ListaPedidos> item in (from f in DB.ListaPedidos
                                                                               group f by f.IdZona).ToList())
            {
                result = result + "<option value='" + item.FirstOrDefault().IdZona + "'>" + item.FirstOrDefault().IdZona + "</option>";
            }
            return result;
        }

        #endregion

        #region Descarga De Facturas

        [CheckSessionOut]
        public ActionResult Download()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Download(string fileName)
        {
            string rempla = Regex.Replace(fileName, @"[-]", "", RegexOptions.None, TimeSpan.FromSeconds(1.5));
            var datito = rempla.Trim();
            string numero = "1";
            string PDF = ".pdf";
            string conca = numero += datito += PDF;

            string path = Path.Combine(@"\\10.0.0.4\Certificaciones 2.1\FACTURAS\PDF", conca);
            return File(path, "application/pdf", conca);
        }

        #endregion

        #endregion

        #region  PPTO Por Cliente

        [CheckSessionOut]
        public ActionResult ProyeccionPE()
        {

            string Añoactual = DateTime.Now.AddYears(-1).ToString("yyyy");
            int? PeriodoInicial = int.Parse(Añoactual + "01");
            int? PeriodoFinal = int.Parse(Añoactual + 12);

            ViewBag.PeriodoInicial = PeriodoInicial;
            ViewBag.PeriodoFinal = PeriodoFinal;

            //Selects
            ViewBag.Asesor = Busqueda.Asesores();
            return View();

        }

        public JsonResult FiltroProyeccionPE()
        {
            int? Pun;
            string asesor = base.Request.Params["asesor"];
            if (asesor == "0")
            {
                asesor = null;
            }
            string zona = base.Request.Params["zona"];
            string merca = base.Request.Params["merca"];
            string cliente = base.Request.Params["cliente"];
            int? clie = null;
            if (cliente != null && cliente != "")
            {
                clie = int.Parse(cliente);
            }
            string sucu = base.Request.Params["sucu"];
            string punto = base.Request.Params["punto"];
            if (punto != "") { Pun = int.Parse(punto); }
            else { Pun = null; }
            string mesini = base.Request.Params["mesini"];
            string mesfin = base.Request.Params["mesfin"];
            int? PeriodoInicial = int.Parse(mesini);
            int? PeriodoFinal = int.Parse(mesfin);

            ViewBag.añoinicial = mesini;
            ViewBag.añofinal = mesfin;
            int AñoAnterior = int.Parse(mesini.Substring(0, mesini.Length - 2)) - 1;
            string AñoAnteriorStr = AñoAnterior.ToString();
            ViewBag.añoAnterior = AñoAnterior;

            #region Grafica ProyeccionPE
            var validacion = DB.sp_TempPresupuesto(PeriodoInicial, PeriodoFinal, zona, asesor, merca, clie, sucu, Pun);
            List<Models.BI_REYMON.Presupuesto> Presupuesto = DB.Presupuesto.ToList();
            var Asesor = DB.PuntosDeEnvio.Where(x => x.id_vendedor == asesor).Select(x => x.vendedor).FirstOrDefault();
            decimal totalVentasAnt = Presupuesto.Sum(item => item.VentasAnt);
            decimal totalPresupuesto1 = Presupuesto.Sum(item => item.Presupuesto1);
            decimal totalPedido = Presupuesto.Sum(item => item.Pedido);
            decimal totalVentas = Presupuesto.Sum(item => item.Ventas);
            List<PresupuestoModel> ModelPresupuesto = new List<PresupuestoModel>{new PresupuestoModel{
                Vendedor = Asesor,
                VentasAnt = totalVentasAnt,
                Presupuesto1 = totalPresupuesto1,
                Pedido = totalPedido,
                Ventas = totalVentas
            }};
            ViewBag.Presupuesto = ModelPresupuesto;
            #endregion

            #region Tablas ProyeccionPE
            mesini = mesini.Substring(0, mesini.Length - 2) + "01";
            mesfin = mesfin.Substring(0, mesini.Length - 2) + "12";
            PeriodoInicial = int.Parse(mesini);
            PeriodoFinal = int.Parse(mesfin);
            var validacion2 = DB.sp_TempPresupuesto(PeriodoInicial, PeriodoFinal, zona, asesor, merca, clie, sucu, Pun);
            var TablaMeses = DB.sp_TempCumplimientoXMes().ToList();
            ViewBag.CumplimientoMeses = TablaMeses;

            var ModelCumplimientoMesAnterior = new List<Models.BI_REYMON.sp_TempCumplimientoXMes_Result>{new Models.BI_REYMON.sp_TempCumplimientoXMes_Result{
                Enero = TablaMeses.Where(x=>x.Tipo == AñoAnteriorStr ).Sum(item => item.Enero),
                Febrero = TablaMeses.Where(x=>x.Tipo == AñoAnteriorStr).Sum(item => item.Febrero),
                Marzo = TablaMeses.Where(x=>x.Tipo == AñoAnteriorStr).Sum(item => item.Marzo),
                Abril = TablaMeses.Where(x => x.Tipo == AñoAnteriorStr).Sum(item => item.Abril),
                Mayo = TablaMeses.Where(x=>x.Tipo == AñoAnteriorStr).Sum(item => item.Mayo),
                Junio = TablaMeses.Where(x => x.Tipo == AñoAnteriorStr).Sum(item => item.Junio),
                Julio = TablaMeses.Where(x=>x.Tipo == AñoAnteriorStr).Sum(item => item.Julio),
                Agosto = TablaMeses.Where(x => x.Tipo == AñoAnteriorStr).Sum(item => item.Agosto),
                Septiembre = TablaMeses.Where(x=>x.Tipo == AñoAnteriorStr).Sum(item => item.Septiembre),
                Octubre = TablaMeses.Where(x => x.Tipo == AñoAnteriorStr).Sum(item => item.Octubre),
                Noviembre = TablaMeses.Where(x=>x.Tipo == AñoAnteriorStr).Sum(item => item.Noviembre),
                Diciembre = TablaMeses.Where(x => x.Tipo == AñoAnteriorStr).Sum(item => item.Diciembre),
            }};
            ViewBag.TotalAnterior = ModelCumplimientoMesAnterior;

            var ModelCumplimientoMesPED = new List<Models.BI_REYMON.sp_TempCumplimientoXMes_Result>{new Models.BI_REYMON.sp_TempCumplimientoXMes_Result{
                Enero = TablaMeses.Where(x=>x.Tipo == "PED." ).Sum(item => item.Enero),
                Febrero = TablaMeses.Where(x=>x.Tipo == "PED.").Sum(item => item.Febrero),
                Marzo = TablaMeses.Where(x=>x.Tipo =="PED.").Sum(item => item.Marzo),
                Abril = TablaMeses.Where(x => x.Tipo == "PED.").Sum(item => item.Abril),
                Mayo = TablaMeses.Where(x=>x.Tipo == "PED.").Sum(item => item.Mayo),
                Junio = TablaMeses.Where(x => x.Tipo == "PED.").Sum(item => item.Junio),
                Julio = TablaMeses.Where(x=>x.Tipo == "PED.").Sum(item => item.Julio),
                Agosto = TablaMeses.Where(x => x.Tipo == "PED.").Sum(item => item.Agosto),
                Septiembre = TablaMeses.Where(x=>x.Tipo == "PED.").Sum(item => item.Septiembre),
                Octubre = TablaMeses.Where(x => x.Tipo == "PED.").Sum(item => item.Octubre),
                Noviembre = TablaMeses.Where(x=>x.Tipo == "PED.").Sum(item => item.Noviembre),
                Diciembre = TablaMeses.Where(x => x.Tipo == "PED.").Sum(item => item.Diciembre),
            }};
            ViewBag.TotalPED = ModelCumplimientoMesPED;


            var ModelCumplimientoMesPPTO = new List<Models.BI_REYMON.sp_TempCumplimientoXMes_Result>{new Models.BI_REYMON.sp_TempCumplimientoXMes_Result{
                Enero = TablaMeses.Where(x=>x.Tipo == "PPTO.").Sum(item => item.Enero),
                Febrero = TablaMeses.Where(x=>x.Tipo == "PPTO.").Sum(item => item.Febrero),
                Marzo = TablaMeses.Where(x=>x.Tipo == "PPTO.").Sum(item => item.Marzo),
                Abril = TablaMeses.Where(x => x.Tipo == "PPTO.").Sum(item => item.Abril),
                Mayo = TablaMeses.Where(x=>x.Tipo == "PPTO.").Sum(item => item.Mayo),
                Junio = TablaMeses.Where(x => x.Tipo == "PPTO.").Sum(item => item.Junio),
                Julio = TablaMeses.Where(x=>x.Tipo == "PPTO.").Sum(item => item.Julio),
                Agosto = TablaMeses.Where(x => x.Tipo == "PPTO.").Sum(item => item.Agosto),
                Septiembre = TablaMeses.Where(x=>x.Tipo == "PPTO.").Sum(item => item.Septiembre),
                Octubre = TablaMeses.Where(x => x.Tipo == "PPTO.").Sum(item => item.Octubre),
                Noviembre = TablaMeses.Where(x=>x.Tipo == "PPTO.").Sum(item => item.Noviembre),
                Diciembre = TablaMeses.Where(x => x.Tipo == "PPTO.").Sum(item => item.Diciembre),
            }};
            ViewBag.TotalPPTO = ModelCumplimientoMesPPTO;

            var ModelCumplimientoMesVENT = new List<Models.BI_REYMON.sp_TempCumplimientoXMes_Result>{new Models.BI_REYMON.sp_TempCumplimientoXMes_Result{
                Enero = TablaMeses.Where(x=>x.Tipo == "VENT.").Sum(item => item.Enero),
                Febrero = TablaMeses.Where(x=>x.Tipo == "VENT.").Sum(item => item.Febrero),
                Marzo = TablaMeses.Where(x=>x.Tipo == "VENT.").Sum(item => item.Marzo),
                Abril = TablaMeses.Where(x => x.Tipo == "VENT.").Sum(item => item.Abril),
                Mayo = TablaMeses.Where(x=>x.Tipo == "VENT.").Sum(item => item.Mayo),
                Junio = TablaMeses.Where(x => x.Tipo == "VENT.").Sum(item => item.Junio),
                Julio = TablaMeses.Where(x=>x.Tipo == "VENT.").Sum(item => item.Julio),
                Agosto = TablaMeses.Where(x => x.Tipo == "VENT.").Sum(item => item.Agosto),
                Septiembre = TablaMeses.Where(x=>x.Tipo == "VENT.").Sum(item => item.Septiembre),
                Octubre = TablaMeses.Where(x => x.Tipo == "VENT.").Sum(item => item.Octubre),
                Noviembre = TablaMeses.Where(x=>x.Tipo == "VENT.").Sum(item => item.Noviembre),
                Diciembre = TablaMeses.Where(x => x.Tipo == "VENT.").Sum(item => item.Diciembre),
            }};
            ViewBag.TotalVENT = ModelCumplimientoMesVENT;

            #endregion

            string TablaPTTE = this.RenderViewToString("~/Views/Comercial/RenderView/FiltroProyeccionPE.cshtml", ViewBag.lista2);
            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                NombreR = TablaPTTE,
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;

        }

        #endregion

        #region Detalle Cliente

        [CheckSessionOut]
        public ActionResult DetalleCliente()
        {

            string Añoactual = DateTime.Now.AddYears(-1).ToString("yyyy");
            int? PeriodoInicial = int.Parse(Añoactual + "01");
            int? PeriodoFinal = int.Parse(Añoactual + 12);

            ViewBag.PeriodoInicial = PeriodoInicial;
            ViewBag.PeriodoFinal = PeriodoFinal;

            //Selects
            ViewBag.Asesor = Busqueda.Asesores();
            return View();

        }

        public JsonResult FiltroDetalleCliente()
        {
            int? Pun;
            string asesor = base.Request.Params["asesor"];
            if (asesor == "0")
            {
                asesor = "";
            }
            string zona = base.Request.Params["zona"];
            string merca = base.Request.Params["merca"];
            string cliente = base.Request.Params["cliente"];
            int? clie = 0;
            if (cliente != null && cliente != "")
            {
                clie = int.Parse(cliente);
            }
            string sucu = base.Request.Params["sucu"];
            string punto = base.Request.Params["punto"];
            if (punto != "") { Pun = int.Parse(punto); }
            else { Pun = null; }
            string mesini = base.Request.Params["mesini"];
            string mesfin = base.Request.Params["mesfin"];
            int? PeriodoInicial = int.Parse(mesini);
            int? PeriodoFinal = int.Parse(mesfin);

            List<Models.BI_REYMON.PuntosDeEnvio> puntosdeenvios = (from p in DB.PuntosDeEnvio
                                                                   orderby p.rowid ascending
                                                                   where p.rowid_cliente == clie
                                                                   where (asesor != "") ? (p.id_vendedor == asesor) : (asesor == "")
                                                                   where (zona != "") ? (p.id_zona == zona) : (zona == "")
                                                                   select p).ToList();

            ViewBag.puntosdeenvios = puntosdeenvios;


            //Primer Bloque
            DB.sp_TempInfoCliente(PeriodoInicial, PeriodoFinal, clie);
            List<Models.BI_REYMON.InfoCliente> infocliente = (from p in DB.InfoCliente select p).ToList();
            ViewBag.documento = infocliente.Select(x => x.documento).FirstOrDefault();
            ViewBag.cliente = infocliente.Select(x => x.cliente).FirstOrDefault();
            ViewBag.condicionpago = infocliente.Select(x => x.condicionpago).FirstOrDefault();
            ViewBag.negociacion = infocliente.Select(x => x.negociacion).FirstOrDefault();
            ViewBag.tasa = infocliente.Select(x => x.tasa).FirstOrDefault();
            ViewBag.puntos = infocliente.Select(x => x.puntos).FirstOrDefault();
            ViewBag.cupo = infocliente.Select(x => x.cupo).FirstOrDefault();
            ViewBag.factura = infocliente.Select(x => x.factura).FirstOrDefault();
            ViewBag.devolucion = infocliente.Select(x => x.devolucion).FirstOrDefault();
            ViewBag.descuento = infocliente.Select(x => x.descuento).FirstOrDefault();

            //Segundo Bloque
            DB.sp_TempVentasAno(clie, null);
            List<Models.BI_REYMON.VentasAno> ventasano = (from p in DB.VentasAno orderby p.year select p).ToList();
            ViewBag.ventasano = ventasano;


            //Tercer Bloque
            DB.sp_TempVentasPuntos(PeriodoInicial, PeriodoFinal, clie);
            List<Models.BI_REYMON.VentasPuntos> ventaspuntos = (from p in DB.VentasPuntos orderby p.pedidos descending select p).ToList();
            ViewBag.VentasPuntos = ventaspuntos;



            //Cuarto Bloque
            List<Models.BI_REYMON.Top_Ventas> ReferenciasHombre = new List<Models.BI_REYMON.Top_Ventas>();
            List<Models.BI_REYMON.Top_Ventas> ReferenciasMujer = new List<Models.BI_REYMON.Top_Ventas>();
            List<Models.BI_REYMON.Top_Ventas> ReferenciasBrasier = new List<Models.BI_REYMON.Top_Ventas>();
            List<Models.BI_REYMON.Top_Ventas> ReferenciasNino = new List<Models.BI_REYMON.Top_Ventas>();
            List<Models.BI_REYMON.Top_Ventas> ReferenciasNina = new List<Models.BI_REYMON.Top_Ventas>();

            /*HOMBRE*/
            DB.sp_TempTopVentas(1, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "HOMBRE", null, null, null, null, null, null);
            ReferenciasHombre = (from t in DB.Top_Ventas orderby t.Cant descending select t).Take(5).ToList();
            decimal Sum_ReferenciasHombre = ReferenciasHombre.Select(x => x.Cant).Sum();
            DB.sp_TempTopVentas(4, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "HOMBRE", null, null, null, null, null, null);
            decimal? TotalHombreLinea = DB.Top_Ventas.Select(x => x.Cant).FirstOrDefault();

            /*MUJER*/
            DB.sp_TempTopVentas(1, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "MUJER", null, null, null, null, null, null);
            ReferenciasMujer = (from t in DB.Top_Ventas orderby t.Cant descending select t).Take(5).ToList();
            decimal Sum_ReferenciasMujer = ReferenciasMujer.Select(x => x.Cant).Sum();
            DB.sp_TempTopVentas(4, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "MUJER", null, null, null, null, null, null);
            decimal? TotalMujerLinea = DB.Top_Ventas.Select(x => x.Cant).FirstOrDefault();

            /*BRASIER*/
            DB.sp_TempTopVentas(1, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "BRASIER", null, null, null, null, null, null);
            ReferenciasBrasier = (from t in DB.Top_Ventas orderby t.Cant descending select t).Take(5).ToList();
            decimal Sum_ReferenciasBrasier = ReferenciasBrasier.Select(x => x.Cant).Sum();
            DB.sp_TempTopVentas(4, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "BRASIER", null, null, null, null, null, null);
            decimal? TotalBrasierLinea = DB.Top_Ventas.Select(x => x.Cant).FirstOrDefault();

            /*NIÑO*/
            DB.sp_TempTopVentas(1, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "NIÑO", null, null, null, null, null, null);
            ReferenciasNino = (from t in DB.Top_Ventas orderby t.Cant descending select t).Take(5).ToList();
            decimal Sum_ReferenciasNino = ReferenciasNino.Select(x => x.Cant).Sum();
            DB.sp_TempTopVentas(4, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "NIÑO", null, null, null, null, null, null);
            decimal? TotalNinoLinea = DB.Top_Ventas.Select(x => x.Cant).FirstOrDefault();

            /*NIÑA*/
            DB.sp_TempTopVentas(1, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "NIÑA", null, null, null, null, null, null);
            ReferenciasNina = (from t in DB.Top_Ventas orderby t.Cant descending select t).Take(5).ToList();
            decimal Sum_ReferenciasNina = ReferenciasNina.Select(x => x.Cant).Sum();
            DB.sp_TempTopVentas(4, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "NIÑA", null, null, null, null, null, null);
            decimal? TotalNinaLinea = DB.Top_Ventas.Select(x => x.Cant).FirstOrDefault();

            //DATOS TOP 5
            ViewBag.ReferenciasHombre = ReferenciasHombre;
            ViewBag.ReferenciasMujer = ReferenciasMujer;
            ViewBag.ReferenciasBrasier = ReferenciasBrasier;
            ViewBag.ReferenciasNino = ReferenciasNino;
            ViewBag.ReferenciasNina = ReferenciasNina;

            //TOTAL TOP 5
            ViewBag.TotalHombreLinea = TotalHombreLinea;
            ViewBag.TotalMujerLinea = TotalMujerLinea;
            ViewBag.TotalBrasierLinea = TotalBrasierLinea;
            ViewBag.TotalNinoLinea = TotalNinoLinea;
            ViewBag.TotalNinaLinea = TotalNinaLinea;

            //PORCENTAJE
            ViewBag.PorcHombre = Sum_ReferenciasHombre != 0 && TotalHombreLinea != 0 ? (Sum_ReferenciasHombre / TotalHombreLinea * 100) : 0;
            ViewBag.PorcMujer = Sum_ReferenciasMujer != 0 && TotalMujerLinea != 0 ? (Sum_ReferenciasMujer / TotalMujerLinea * 100) : 0;
            ViewBag.PorcBrasier = Sum_ReferenciasBrasier != 0 && TotalBrasierLinea != 0 ? (Sum_ReferenciasBrasier / TotalBrasierLinea * 100) : 0;
            ViewBag.PorcNino = Sum_ReferenciasNino != 0 && TotalNinoLinea != 0 ? (Sum_ReferenciasNino / TotalNinoLinea * 100) : 0;
            ViewBag.PorcNina = Sum_ReferenciasNina != 0 && TotalNinaLinea != 0 ? (Sum_ReferenciasNina / TotalNinaLinea * 100) : 0;



            //Obtener los Datos Para Mostrarlos
            List<Asesor> ase = (from a in DB.PuntosDeEnvio
                                where (asesor != "") ? (a.id_vendedor == asesor) : (asesor == "")
                                select new Asesor
                                {
                                    Name_Asesor = a.vendedor
                                }).ToList();

            List<Zona> zon = (from s in DB.PuntosDeEnvio
                              where (zona != "") ? (s.id_zona == zona) : (zona == "")
                              select new Zona
                              {
                                  NomZona = s.zona
                              }).ToList();

            List<Mercaderista> mercaderistas = (from m in DB.PuntosDeEnvio
                                                where (merca != "") ? (m.id_mercaderistas == merca) : (merca == "")
                                                select new Mercaderista
                                                {
                                                    Nombre = m.mercaderista
                                                }).ToList();

            List<Cliente> client = (from c in DB.PuntosDeEnvio
                                    where (cliente != "") ? (c.rowid_cliente == clie) : (cliente == "")
                                    select new Cliente
                                    {
                                        Nombre_Cliente = c.cliente
                                    }).ToList();

            List<Direccion> direccions = (from d in DB.PuntosDeEnvio
                                          where (punto != "") ? (d.rowid_punto == Pun) : (punto == "")
                                          select new Direccion
                                          {
                                              direccion = d.direccion
                                          }).ToList();

            ViewBag.PeriodoInicial = PeriodoInicial;
            ViewBag.PeriodoFinal = PeriodoFinal;

            string TablaPTTE = this.RenderViewToString("~/Views/Comercial/RenderView/DetalleClienteRender.cshtml", ViewBag.cliente);
            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                NombreR = TablaPTTE,
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;

        }

        public JsonResult FiltroDetalleCliente2()
        {
            int? Pun;
            string asesor = base.Request.Params["asesor"];
            if (asesor == "0")
            {
                asesor = "";
            }
            string zona = base.Request.Params["zona"];
            string merca = base.Request.Params["merca"];
            string cliente = base.Request.Params["cliente"];
            int? clie = 0;
            if (cliente != null && cliente != "")
            {
                clie = int.Parse(cliente);
            }
            string sucu = base.Request.Params["sucu"];
            string punto = base.Request.Params["punto"];
            if (punto != "") { Pun = int.Parse(punto); }
            else { Pun = null; }
            string mesini = base.Request.Params["mesini"];
            string mesfin = base.Request.Params["mesfin"];
            int? PeriodoInicial = int.Parse(mesini);
            int? PeriodoFinal = int.Parse(mesfin);

            List<Models.BI_REYMON.PuntosDeEnvio> puntosdeenvios = (from p in DB.PuntosDeEnvio
                                                                   orderby p.rowid ascending
                                                                   where p.rowid_cliente == clie
                                                                   where (asesor != "") ? (p.id_vendedor == asesor) : (asesor == "")
                                                                   where (zona != "") ? (p.id_zona == zona) : (zona == "")
                                                                   select p).ToList();

            ViewBag.puntosdeenvios = puntosdeenvios;


            //Primer Bloque
            DB.sp_TempInfoCliente(PeriodoInicial, PeriodoFinal, clie);
            List<Models.BI_REYMON.InfoCliente> infocliente = (from p in DB.InfoCliente select p).ToList();
            ViewBag.documento = infocliente.Select(x => x.documento).FirstOrDefault();
            ViewBag.cliente = infocliente.Select(x => x.cliente).FirstOrDefault();
            ViewBag.condicionpago = infocliente.Select(x => x.condicionpago).FirstOrDefault();
            ViewBag.negociacion = infocliente.Select(x => x.negociacion).FirstOrDefault();
            ViewBag.tasa = infocliente.Select(x => x.tasa).FirstOrDefault();
            ViewBag.puntos = infocliente.Select(x => x.puntos).FirstOrDefault();
            ViewBag.cupo = infocliente.Select(x => x.cupo).FirstOrDefault();
            ViewBag.factura = infocliente.Select(x => x.factura).FirstOrDefault();
            ViewBag.devolucion = infocliente.Select(x => x.devolucion).FirstOrDefault();
            ViewBag.descuento = infocliente.Select(x => x.descuento).FirstOrDefault();

            //Segundo Bloque
            DB.sp_TempVentasAno(clie, null);
            List<Models.BI_REYMON.VentasAno> ventasano = (from p in DB.VentasAno orderby p.year select p).ToList();
            ViewBag.ventasano = ventasano;


            //Tercer Bloque
            DB.sp_TempVentasPuntos(PeriodoInicial, PeriodoFinal, clie);
            List<Models.BI_REYMON.VentasPuntos> ventaspuntos = (from p in DB.VentasPuntos orderby p.pedidos descending select p).ToList();
            ViewBag.VentasPuntos = ventaspuntos;



            //Cuarto Bloque
            List<Models.BI_REYMON.Top_Ventas> ReferenciasHombre = new List<Models.BI_REYMON.Top_Ventas>();
            List<Models.BI_REYMON.Top_Ventas> ReferenciasMujer = new List<Models.BI_REYMON.Top_Ventas>();
            List<Models.BI_REYMON.Top_Ventas> ReferenciasBrasier = new List<Models.BI_REYMON.Top_Ventas>();
            List<Models.BI_REYMON.Top_Ventas> ReferenciasNino = new List<Models.BI_REYMON.Top_Ventas>();
            List<Models.BI_REYMON.Top_Ventas> ReferenciasNina = new List<Models.BI_REYMON.Top_Ventas>();

            /*HOMBRE*/
            DB.sp_TempTopVentas(1, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "HOMBRE", null, null, null, null, null, null);
            ReferenciasHombre = (from t in DB.Top_Ventas orderby t.Cant descending select t).Take(5).ToList();
            decimal Sum_ReferenciasHombre = ReferenciasHombre.Select(x => x.Cant).Sum();
            DB.sp_TempTopVentas(4, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "HOMBRE", null, null, null, null, null, null);
            decimal? TotalHombreLinea = DB.Top_Ventas.Select(x => x.Cant).FirstOrDefault();

            /*MUJER*/
            DB.sp_TempTopVentas(1, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "MUJER", null, null, null, null, null, null);
            ReferenciasMujer = (from t in DB.Top_Ventas orderby t.Cant descending select t).Take(5).ToList();
            decimal Sum_ReferenciasMujer = ReferenciasMujer.Select(x => x.Cant).Sum();
            DB.sp_TempTopVentas(4, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "MUJER", null, null, null, null, null, null);
            decimal? TotalMujerLinea = DB.Top_Ventas.Select(x => x.Cant).FirstOrDefault();

            /*BRASIER*/
            DB.sp_TempTopVentas(1, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "BRASIER", null, null, null, null, null, null);
            ReferenciasBrasier = (from t in DB.Top_Ventas orderby t.Cant descending select t).Take(5).ToList();
            decimal Sum_ReferenciasBrasier = ReferenciasBrasier.Select(x => x.Cant).Sum();
            DB.sp_TempTopVentas(4, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "BRASIER", null, null, null, null, null, null);
            decimal? TotalBrasierLinea = DB.Top_Ventas.Select(x => x.Cant).FirstOrDefault();

            /*NIÑO*/
            DB.sp_TempTopVentas(1, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "NIÑO", null, null, null, null, null, null);
            ReferenciasNino = (from t in DB.Top_Ventas orderby t.Cant descending select t).Take(5).ToList();
            decimal Sum_ReferenciasNino = ReferenciasNino.Select(x => x.Cant).Sum();
            DB.sp_TempTopVentas(4, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "NIÑO", null, null, null, null, null, null);
            decimal? TotalNinoLinea = DB.Top_Ventas.Select(x => x.Cant).FirstOrDefault();

            /*NIÑA*/
            DB.sp_TempTopVentas(1, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "NIÑA", null, null, null, null, null, null);
            ReferenciasNina = (from t in DB.Top_Ventas orderby t.Cant descending select t).Take(5).ToList();
            decimal Sum_ReferenciasNina = ReferenciasNina.Select(x => x.Cant).Sum();
            DB.sp_TempTopVentas(4, PeriodoInicial, PeriodoFinal, Pun, clie, null, null, null, null, "NIÑA", null, null, null, null, null, null);
            decimal? TotalNinaLinea = DB.Top_Ventas.Select(x => x.Cant).FirstOrDefault();

            //DATOS TOP 5
            ViewBag.ReferenciasHombre = ReferenciasHombre;
            ViewBag.ReferenciasMujer = ReferenciasMujer;
            ViewBag.ReferenciasBrasier = ReferenciasBrasier;
            ViewBag.ReferenciasNino = ReferenciasNino;
            ViewBag.ReferenciasNina = ReferenciasNina;

            //TOTAL TOP 5
            ViewBag.TotalHombreLinea = TotalHombreLinea;
            ViewBag.TotalMujerLinea = TotalMujerLinea;
            ViewBag.TotalBrasierLinea = TotalBrasierLinea;
            ViewBag.TotalNinoLinea = TotalNinoLinea;
            ViewBag.TotalNinaLinea = TotalNinaLinea;

            //PORCENTAJE
            ViewBag.PorcHombre = Sum_ReferenciasHombre != 0 && TotalHombreLinea != 0 ? (Sum_ReferenciasHombre / TotalHombreLinea * 100) : 0;
            ViewBag.PorcMujer = Sum_ReferenciasMujer != 0 && TotalMujerLinea != 0 ? (Sum_ReferenciasMujer / TotalMujerLinea * 100) : 0;
            ViewBag.PorcBrasier = Sum_ReferenciasBrasier != 0 && TotalBrasierLinea != 0 ? (Sum_ReferenciasBrasier / TotalBrasierLinea * 100) : 0;
            ViewBag.PorcNino = Sum_ReferenciasNino != 0 && TotalNinoLinea != 0 ? (Sum_ReferenciasNino / TotalNinoLinea * 100) : 0;
            ViewBag.PorcNina = Sum_ReferenciasNina != 0 && TotalNinaLinea != 0 ? (Sum_ReferenciasNina / TotalNinaLinea * 100) : 0;



            //Obtener los Datos Para Mostrarlos
            List<Asesor> ase = (from a in DB.PuntosDeEnvio
                                where (asesor != "") ? (a.id_vendedor == asesor) : (asesor == "")
                                select new Asesor
                                {
                                    Name_Asesor = a.vendedor
                                }).ToList();

            List<Zona> zon = (from s in DB.PuntosDeEnvio
                              where (zona != "") ? (s.id_zona == zona) : (zona == "")
                              select new Zona
                              {
                                  NomZona = s.zona
                              }).ToList();

            List<Mercaderista> mercaderistas = (from m in DB.PuntosDeEnvio
                                                where (merca != "") ? (m.id_mercaderistas == merca) : (merca == "")
                                                select new Mercaderista
                                                {
                                                    Nombre = m.mercaderista
                                                }).ToList();

            List<Cliente> client = (from c in DB.PuntosDeEnvio
                                    where (cliente != "") ? (c.rowid_cliente == clie) : (cliente == "")
                                    select new Cliente
                                    {
                                        Nombre_Cliente = c.cliente
                                    }).ToList();

            List<Direccion> direccions = (from d in DB.PuntosDeEnvio
                                          where (punto != "") ? (d.rowid_punto == Pun) : (punto == "")
                                          select new Direccion
                                          {
                                              direccion = d.direccion
                                          }).ToList();

            ViewBag.PeriodoInicial = PeriodoInicial;
            ViewBag.PeriodoFinal = PeriodoFinal;

            string TablaPTTE = this.RenderViewToString("~/Views/Comercial/RenderView/DetalleClienteRender2.cshtml", ViewBag.cliente);
            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                success = true,
                NombreR = TablaPTTE,
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;

        }

        #endregion

        #region Comparativo Ref Anual

        [CheckSessionOut]
        public ActionResult analisisRefe()
        {

            ViewBag.Asesor = Busqueda.Asesores();
            ViewBag.Referencias = Busqueda.Referencia();
            ViewBag.Linea = Busqueda.Linea();
            ViewBag.Confeccion = Busqueda.Confeccion();
            ViewBag.Mundo = Busqueda.Mundo();

            List<Models.BI_REYMON.Menu> menu = DB.Menu.Where(x => x.Metodo == "analisisRefe").Select(x => x).ToList();
            ViewBag.me = menu;

            string AnoactualName = DateTime.Now.ToString("yyyy MMMM");
            string AnoAnteriorName = DateTime.Now.AddYears(-1).ToString("yyyy MMMM");
            int añoActual = DateTime.Now.Year;
            int añoAnterior = añoActual - 1;

            ViewBag.añoinicial = AnoAnteriorName;
            ViewBag.añofinal = AnoactualName;
            ViewBag.añoinicial2 = añoAnterior.ToString();
            ViewBag.añofinal2 = añoActual.ToString();

            int Añoactual = int.Parse(DateTime.Now.ToString("yyyyMM"));
            int AnoAnterior = int.Parse(DateTime.Now.AddYears(-1).ToString("yyyyMM"));
            string identificacion = null;
            if (((Models.BI_REYMON.Usuario)Session["curUser"]).RolID == 9)
            {
                identificacion = ((Models.BI_REYMON.Usuario)Session["curUser"]).Identificacion.ToString();
            }
            DB.sp_TempComparaRef(AnoAnterior, AnoAnterior, Añoactual, Añoactual, null, null, null, null, identificacion, null, null, null, null, null, null, null);
            List<Models.BI_REYMON.Compara_Ref> Lista = DB.Compara_Ref.OrderBy(x => x.REFERENCIA).ToList();
            ViewBag.lista = Lista;
            List<Models.BI_REYMON.Compara_Ref> compara_Refs = Lista.Select(f => new Models.BI_REYMON.Compara_Ref
            { REFERENCIA = f.REFERENCIA, LINEA = f.LINEA, VR1 = f.VR1, VR2 = f.VR2, CANT1 = f.CANT1, CANT2 = f.CANT2 }).OrderByDescending(x => x.VR1).Take(10).ToList();

            ViewBag.grafica = compara_Refs;
            ViewBag.list = this.RenderViewToString("~/Views/Comercial/RenderView/AnalisisRefeRender.cshtml", ViewBag.lista);
            return View();
        }

        public JsonResult FiltroAnalisisRefe()
        {
            int? Pun, clie;
            string fecha = Request.Params["fecha"];
            string mesini = Request.Params["mesini"];
            string mesfin = Request.Params["mesfin"];

            DateTime fechaDateTime = DateTime.ParseExact(fecha, "yyyy", CultureInfo.InvariantCulture);
            DateTime fechaDateTime2 = fechaDateTime.AddYears(-1);
            string FechaInicial = fechaDateTime2.ToString("yyyy") + mesini;
            string FechaInicial2 = fechaDateTime2.ToString("yyyy") + mesfin;
            string FechaFinal = fecha + mesini;
            string FechaFinal2 = fecha + mesfin;

            int? PeriodoInicial = int.Parse(FechaInicial);
            int? PeriodoInicial2 = int.Parse(FechaInicial2);

            int? PeriodoFinal = int.Parse(FechaFinal);
            int? PeriodoFinal2 = int.Parse(FechaFinal2);


            string punto = Request.Params["punto"];
            if (punto == "")
            {
                Pun = null;
            }
            else if (punto == null)
            {
                Pun = null;
            }
            else
            {
                Pun = int.Parse(punto);
            }
            string asesor = Request.Params["asesor"];
            if (asesor == "0")
            {
                asesor = "";
            }
            string sucursal = Request.Params["sucursal"];
            string zona = Request.Params["zona"];
            string cliente = Request.Params["cliente"];
            if (cliente == "")
            {
                clie = null;
            }
            else if (cliente == null)
            {
                clie = null;
            }
            else
            {
                clie = int.Parse(cliente);
            }
            string mercaderista = Request.Params["mercaderista"];
            string linea = Request.Params["linea"];
            string confeccion = Request.Params["confeccion"];
            string referecias = Request.Params["referecias"];
            string mundo = Request.Params["mundo"];

            var AñoMes = String.Format("{0:yyyy MMMM}", DateTime.ParseExact(PeriodoInicial.ToString(), "yyyyMM", CultureInfo.InvariantCulture));
            var Mes = String.Format("{0:MMMM}", DateTime.ParseExact(PeriodoInicial2.ToString(), "yyyyMM", CultureInfo.InvariantCulture));
            var AñoMes2 = String.Format("{0:yyyy MMMM}", DateTime.ParseExact(PeriodoFinal.ToString(), "yyyyMM", CultureInfo.InvariantCulture));
            var Mes2 = String.Format("{0:MMMM}", DateTime.ParseExact(PeriodoFinal2.ToString(), "yyyyMM", CultureInfo.InvariantCulture));

            if (PeriodoInicial == PeriodoInicial2 && PeriodoFinal == PeriodoFinal2)
            {
                ViewBag.añoinicial = AñoMes;
                ViewBag.añofinal = AñoMes2;
            }
            else
            {
                ViewBag.añoinicial = AñoMes + "-" + Mes;
                ViewBag.añofinal = AñoMes2 + "-" + Mes2;
            }

            ViewBag.añoinicial2 = String.Format("{0:yyyy}", DateTime.ParseExact(PeriodoInicial.ToString(), "yyyyMM", CultureInfo.InvariantCulture));
            ViewBag.añofinal2 = String.Format("{0:yyyy}", DateTime.ParseExact(PeriodoFinal.ToString(), "yyyyMM", CultureInfo.InvariantCulture));

            //Convertir el String Referencia en un Array 
            string se2 = ",";
            string refe = "";
            string[] Referencias = referecias.Split(Convert.ToChar(se2));
            string[] ArrayRefer = Referencias;
            List<Models.BI_REYMON.Compara_Ref> Lista = new List<Models.BI_REYMON.Compara_Ref>();
            List<Models.BI_REYMON.Compara_Ref> compara_Refs = new List<Models.BI_REYMON.Compara_Ref>();
            for (int i = 0; i < ArrayRefer.Length; i++)
            {
                refe = ArrayRefer[i];
                DB.sp_TempComparaRef(PeriodoInicial, PeriodoInicial2, PeriodoFinal, PeriodoFinal2, Pun, clie, sucursal, zona, asesor, mercaderista, linea, null, confeccion, refe, null, mundo);
                Lista.AddRange(DB.Compara_Ref.OrderBy(x => x.REFERENCIA).ToList());
                compara_Refs.AddRange(Lista.Select(f => new Models.BI_REYMON.Compara_Ref { REFERENCIA = f.REFERENCIA, LINEA = f.LINEA, VR1 = f.VR1, VR2 = f.VR2, CANT1 = f.CANT1, CANT2 = f.CANT2 }).OrderByDescending(x => x.VR1).Take(10).ToList());
            }

            ViewBag.lista = Lista;
            ViewBag.grafica = compara_Refs;

            List<Models.BI_REYMON.Menu> menu = DB.Menu.Where(x => x.Metodo == "analisisRefe").Select(x => x).ToList();
            ViewBag.me = menu;

            string render = this.RenderViewToString("~/Views/Comercial/RenderView/AnalisisRefeRender.cshtml", ViewBag.lista);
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

        #region Mis Mercaderistas

        [CheckSessionOut]
        public ActionResult Mismercaderis()
        {
            List<Models.BI_REYMON.Menu> menu = DB.Menu.Where(x => x.Metodo == "Mismercaderis").Select(x => x).ToList();

            var id_ven = TempData["id"];
            ViewBag.id = id_ven;

            return View();
        }

        [CheckSessionOut]
        public JsonResult FiltroMisMercaderistas(string tipo, string zona, string mercaderista, string año)
        {
            string Tipo = tipo;
            string Mercaderista = mercaderista;
            string Zona = zona;
            string Año = año;

            int? Fechainicio = 0;
            int? FechaFinal = 0;

            if (int.Parse(Año) == int.Parse(DateTime.Now.ToString("yyyy")))
            {
                Fechainicio = int.Parse(Año + "01");
                FechaFinal = int.Parse(Año + "12");
                //FechaFinal = int.Parse(DateTime.Now.ToString("yyyyMM"));
            }
            else
            {
                Fechainicio = int.Parse(Año + "01");
                FechaFinal = int.Parse(Año + "12");
            }
            string FechaConversion = Fechainicio.ToString();
            int AñoAnterior = int.Parse(FechaConversion.Substring(0, FechaConversion.Length - 2)) - 1;
            string AñoAnteriorStr = AñoAnterior.ToString();
            DataSet Resultado = new DataSet();
            List<Models.BI_REYMON.Sp_ReporteMercaderistas_Result> lista = new List<Models.BI_REYMON.Sp_ReporteMercaderistas_Result>();
            List<Models.BI_REYMON.Sp_ReporteCumpPunto_Result> lista2 = new List<Models.BI_REYMON.Sp_ReporteCumpPunto_Result>();

            if (Mercaderista != null)
            {
                Resultado.Tables.Add(UtilTool.Consultar("EXEC Sp_ReporteMercaderistas '" + Zona + "', '" + Fechainicio + "', '" + FechaFinal + "'", ""));
                var empList = Resultado.Tables[0].AsEnumerable().Select(r => new Models.BI_REYMON.Sp_ReporteMercaderistas_Result
                {
                    IdMercaderista = r.Field<string>("IdMercaderista"),
                    Mercaderista = r.Field<string>("Mercaderista"),
                    Presupuesto = r.Field<Decimal>("Presupuesto"),
                    Pedido = r.Field<Decimal>("Pedido"),
                    Ventas = r.Field<Decimal>("Ventas"),
                    PresupuestoMes = r.Field<Decimal>("PresupuestoMes"),
                    PedidosMes = r.Field<Decimal>("PedidosMes"),
                    VentasMes = r.Field<Decimal>("VentasMes"),
                    VentasAnterior = r.Field<Decimal>("VentasAnterior"),
                }).ToList();
                lista = empList.ToList();

                var validacion2 = DB.sp_TempPresupuesto(Fechainicio, FechaFinal, null, null, Mercaderista, null, null, null);
                var TablaMeses = DB.sp_TempCumplimientoXMes().ToList();
                ViewBag.CumplimientoMeses = TablaMeses;

            }
            else
            {

                Resultado.Tables.Add(UtilTool.Consultar("EXEC Sp_ReporteMercaderistas '" + Zona + "', '" + Fechainicio + "', '" + FechaFinal + "'", ""));
                var empList = Resultado.Tables[0].AsEnumerable().Select(r => new Models.BI_REYMON.Sp_ReporteMercaderistas_Result
                {
                    IdMercaderista = r.Field<string>("IdMercaderista"),
                    Mercaderista = r.Field<string>("Mercaderista"),
                    Presupuesto = r.Field<Decimal>("Presupuesto"),
                    Pedido = r.Field<Decimal>("Pedido"),
                    Ventas = r.Field<Decimal>("Ventas"),
                    PresupuestoMes = r.Field<Decimal>("PresupuestoMes"),
                    PedidosMes = r.Field<Decimal>("PedidosMes"),
                    VentasMes = r.Field<Decimal>("VentasMes"),
                    VentasAnterior = r.Field<Decimal>("VentasAnterior"),
                }).ToList();
                lista = empList;
            }

            ViewBag.list = lista;
            ViewBag.AñoFiltro = Año;
            string render = "";
            string render2 = "";

            if (Mercaderista != null)
            {
                /*Manda Los Registros a la Grafica */
                ViewBag.Mercaderista = lista.Where(x => x.IdMercaderista == Mercaderista).Select(x => x.Mercaderista).FirstOrDefault();
                ViewBag.Grafica_Presupuesto = lista.Where(x => x.IdMercaderista == Mercaderista).Select(x => x.Presupuesto).FirstOrDefault();
                ViewBag.Grafica_Pedidos = lista.Where(x => x.IdMercaderista == Mercaderista).Select(x => x.Pedido).FirstOrDefault();
                ViewBag.Grafica_Ventas = lista.Where(x => x.IdMercaderista == Mercaderista).Select(x => x.Ventas).FirstOrDefault();
                ViewBag.Grafica_VentasAnterior = lista.Where(x => x.IdMercaderista == Mercaderista).Select(x => x.VentasAnterior).FirstOrDefault();
                ViewBag.Id_Mercaderista = Mercaderista + ".jpg";
                ViewBag.AñoAnterior = int.Parse(Año) - 1;
                render = RenderViewToString("~/Views/Comercial/RenderView/MisMercaderisGraficaRender.cshtml", ViewBag.list);
                render2 = RenderViewToString("~/Views/Comercial/RenderView/MisMercaderisTablaRender.cshtml", ViewBag.list);


            }
            else
            {
                render = RenderViewToString("~/Views/Comercial/RenderView/MisMercaderisRender.cshtml", ViewBag.list);
            }

            JsonResult jsonResult = new JsonResult();
            jsonResult.Data = new
            {
                Success = true,
                dataDetalle = render,
                dataDetalle2 = render2,
                MaxJsonLength = 86753090
            };
            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;

        }

        #endregion

    }

}
