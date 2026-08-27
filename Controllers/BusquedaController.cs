using BI_REYMON.Models;
using BI_REYMON.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace BI_REYMON.Controllers
{
    public class BusquedaController : Controller
    {
        public Models.BI_REYMON.BI_REYMONEntities DB = new Models.BI_REYMON.BI_REYMONEntities();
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
        public List<Objeto> Referencia()
        {
            List<Objeto> referencia = DB.SKU.OrderBy(x => x.REFERENCIA).GroupBy(x => x.REFERENCIA)
                                      .Select(x => new Objeto { Id = x.FirstOrDefault().REFERENCIA })
                                      .Distinct().ToList();
            return referencia;
        }
        public List<Objeto> Linea()
        {
            List<Objeto> Linea = DB.SKU.OrderBy(x => x.LINEA).GroupBy(x => x.LINEA)
                                 .Select(x => new Objeto { Id = x.FirstOrDefault().LINEA })
                                 .Distinct().ToList();
            return Linea;
        }
        public List<Objeto> Confeccion()
        {
            List<Objeto> Confeccion = DB.SKU.OrderBy(x => x.CONFECCION).GroupBy(x => x.CONFECCION)
                                 .Select(x => new Objeto { Id = x.FirstOrDefault().CONFECCION })
                                 .Distinct().ToList();
            return Confeccion;
        }
        public List<Objeto> Color()
        {
            List<Objeto> Color = DB.SKU.OrderBy(x => x.COLOR).GroupBy(x => x.COLOR)
                                 .Select(x => new Objeto { Id = x.FirstOrDefault().COLOR })
                                 .Distinct().ToList();
            return Color;
        }
        public List<Objeto> Mundo()
        {
            List<Objeto> Mundo = DB.SKU.OrderBy(x => x.MUNDO).GroupBy(x => x.MUNDO)
                                 .Select(x => new Objeto { Id = x.FirstOrDefault().MUNDO })
                                 .Distinct().ToList();
            return Mundo;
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


            if ((((Models.BI_REYMON.Usuario)Session["curUser"])).RolID == 9)
            {
                idasesor = ((((Models.BI_REYMON.Usuario)Session["curUser"])).Identificacion).ToString();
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
                                       where (co != "") ? (M.zona == co) : (co == "")
                                       where (t != 0) ? (M.rowid_cliente == t) : (t == 0)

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
            int t = int.Parse(idcliente);
            string result = "<option value=''>Seleccione...</option>";
            List<Models.BI_REYMON.PuntosDeEnvio> Clientes = (from M in DB.PuntosDeEnvio
                                                             where (CO != "") ? (M.zona == CO) : (CO == "")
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

        public static DataSet ReturnDataSet(string Query, SqlConnection connection)
        {
            try
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();
                DataSet dataSet = new DataSet("ReturnDS");
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(Query, connection);
                sqlDataAdapter.SelectCommand.CommandTimeout = 1000;
                sqlDataAdapter.Fill(dataSet);
                return dataSet;
            }
            catch (Exception)
            {
                return (DataSet)null;
            }
            finally
            {
                connection.Close();
            }
        }

    }
}
