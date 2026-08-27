using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace BI_REYMON.Utilidades
{
    #region CarteraTablaNueva
    public partial class CarteraTablaNueva
    {
        [Display(Name = "MES")]
        public string mes { get; set; }
        [Display(Name = "RECAUDADO")]
        public int recaudado { get; set; }
        [Display(Name = "DEBE")]
        public int debe { get; set; }
        [Display(Name = "HABER")]
        public int haber { get; set; }
        [Display(Name = "TOTAL")]
        public int total { get; set; }
        [Display(Name = "OBTENIDO")]
        public int obtenido { get; set; }
    }


    #endregion

    #region Mismercaderistas 

    public partial class InfoMerca
    {

        public Nullable<int> PERIODO { get; set; }
        public string IDMERCADERISTA { get; set; }
        public Nullable<int> ROWIDMERCADERISTA { get; set; }
        public string mercaderista { get; set; }

        public Nullable<decimal> PEDIDO { get; set; }
        public Nullable<decimal> VENTAS { get; set; }
        public Nullable<decimal> PRESUPUESTO { get; set; }


    }
    #endregion

    #region SortByLigthsBI
    public partial class SortByLigthsBI
    {


        public string PERIODO { get; set; }
        public string LINEA { get; set; }
        public string REFERENCIA { get; set; }
        public string CLAVE { get; set; }
        public string TALLA { get; set; }
        public string COLOR { get; set; }
        [Display(Name = "PVC")]
        public string PVC { get; set; }
        public string PVCAAA { get; set; }
        public Nullable<decimal> CAN_PED { get; set; }
        public Nullable<decimal> TOTAL { get; set; }
    }
    #endregion

    #region sortbyligths

    public partial class SortByLigths
    {


        public string LINEA { get; set; }
        public string REFERENCIA { get; set; }
        public string COLOR { get; set; }
        public string PVC { get; set; }
        public string PERIODO { get; set; }
        public string TALLA { get; set; }
        public Nullable<decimal> CANTIDAD { get; set; }
        public Nullable<decimal> C2_18 { get; set; }
        public Nullable<decimal> C4_28 { get; set; }
        public Nullable<decimal> C6_30_XS { get; set; }
        public Nullable<decimal> C8_32_S { get; set; }
        public Nullable<decimal> C10_34_M { get; set; }
        public Nullable<decimal> C12_36_L { get; set; }
        public Nullable<decimal> C14_38_XL { get; set; }
        public Nullable<decimal> C16_40_XXL { get; set; }
    }

    #endregion

    #region Transferencias
    public partial class Transferencia
    {
        public string DOCUMENTO { get; set; }
        public Nullable<System.DateTime> Fecha_Transferencias { get; set; }
        public string PVC { get; set; }
        public string GUIA { get; set; }
        public Nullable<decimal> CANT_ENT { get; set; }
        public Nullable<decimal> COSTO_UNI { get; set; }
        public Nullable<decimal> COSTO_TOTAL { get; set; }
        public Nullable<decimal> CANT_PED { get; set; }
    }
    #endregion

    #region  ModalesMundo

    public class ModalDetails
    {
        public string LINEA { get; set; }
        public string CLASIF { get; set; }
        public string PRIORIDAD { get; set; }
        public string MUNDO { get; set; }
        public decimal? VALORFAC { get; set; }
        public decimal? VALORDEV { get; set; }
        public decimal? UNIDADES { get; set; }
        public string RYEAR { get; set; }
        public Nullable<int> PERIODO { get; set; }
        public string RMONTH { get; set; }
    }

    public class ModalDetailsofDetails
    {
        public string MUNDO { get; set; }
    }

    #endregion

    #region GestionAlmacen
    public partial class GestionAlmacen
    {
        public string Puesto { get; set; }
        public string Empaque { get; set; }
        public DateTime? Hora { get; set; }
        public int? Meta { get; set; }
        public int NoPersonas { get; set; }
        public int NumCaja { get; set; }
        public int NumMesa { get; set; }
        public int? Produ { get; set; }
        public string Usuario { get; set; }
    }

    #endregion

    #region Detallefac

    public partial class Detallefac
    {

        public int ROWID_PED { get; set; }
        public Nullable<int> FECHA_ENTREGA { get; set; }
        public int ROWID_EXT { get; set; }
        public string REFERENCIAP { get; set; }
        public string TALLAP { get; set; }
        public string COLORP { get; set; }
        public decimal? CANT_PED { get; set; }
        public decimal? CANT_REM { get; set; }
        public decimal? CANT_COM { get; set; }
        public decimal? CANT_FAC { get; set; }
        public int ROWID_CLIENTE { get; set; }
        public string ID_SUCURSAL { get; set; }
        public int ROWID_MER { get; set; }
        public string CLAVE { get; set; }
        public int ROWID_PUNTO { get; set; }
        public int ROWID_VEN { get; set; }

    }

    #endregion

    #region TopAlistadoresyEmpacadores

    public partial class InformacionAlistadores
    {
        public string USUARIO { get; set; }
        public DateTime FECHA_HORA { get; set; }
        public Nullable<int> CANTIDAD { get; set; }
        public int? HORAS { get; set; }
        public int? PROMEDIO { get; set; }
        public int rowid { get; set; }
    }


    public partial class informe_Top
    {
        public int FECHA_GRAFICA { get; set; }
        public string USUARIO { get; set; }
        public DateTime? FECHA_HORA { get; set; }
        public Nullable<int> CANTIDAD { get; set; }
        public int? HORAS { get; set; }
        public int? PROMEDIO { get; set; }
        public int rowid { get; set; }
    }


    #endregion

    #region Colorsinrayas

    public partial class Colorsinrayas
    {
        public string color { get; set; }
        public string colorSinRayas { get; set; }
        public string colorHex { get; set; }
    }
    #endregion

    #region modales mapa ventas 

    public partial class Clientes1
    {
        public int? id_tercero { get; set; }
        public string RowIdTercero { get; set; }
        public String id_vendedor { get; set; }

        public string tercero { get; set; }
        public Nullable<decimal> Presupuesto { get; set; }
        public Nullable<decimal> Facturado { get; set; }
    }


    public partial class ModalPuntosEnvio
    {

        public string mercaderista { get; set; }
        public string ciudad { get; set; }
        public string Depto { get; set; }
        public string punto { get; set; }
        public string direccion { get; set; }

    }

    #endregion

    #region InfoVentasGs

    public partial class infoVentasGs
    {
        public System.DateTime Fecha { get; set; }
        public string Cliente { get; set; }
        public string Bodega { get; set; }
        public string CO { get; set; }
        public string Desc_CO { get; set; }
        public string Ciudad { get; set; }
        public string CodBarra_Principal { get; set; }
        public string REFERENCIA_REY { get; set; }
        public string TALLA_REY { get; set; }
        public string COLOR_REY { get; set; }
        public Nullable<int> Cantidad { get; set; }
        public Nullable<decimal> CostoUnidad { get; set; }
        public Nullable<decimal> CostoTotal { get; set; }
    }

    #endregion

    #region OrdenConfeccion

    public partial class OrdenConfeccion
    {
        public int RowID { get; set; }
        public string Referencia { get; set; }
        public string Talla { get; set; }
        public string Color_SKU { get; set; }
        public string NOTAS { get; set; }
        public string Clave { get; set; }
        public string Color_Tela { get; set; }
        public string Color_telaCO { get; set; }
        public Nullable<decimal> Cant_Planeada { get; set; }
        public string OP { get; set; }
        public string OP_Padre { get; set; }
        public string Tipo_de_Material { get; set; }
        public Nullable<int> Material { get; set; }
        public string Codigo_tela { get; set; }
        public string Estado { get; set; }
        public System.DateTime? Fecha_creacion { get; set; }
        public string Descripcion_Referencia { get; set; }
        public Nullable<decimal> Total { get; set; }
        public string Marca { get; set; }
        public string Linea { get; set; }
        public string Mundo { get; set; }
        public string Agregados { get; set; }
        public string Apliques { get; set; }
        public string ELASTICO1 { get; set; }
        public string ELASTICO2 { get; set; }
        public string ESTAMPADO { get; set; }
        public string CONFECCION { get; set; }
        public string CLASIFICACION { get; set; }
        public string UM { get; set; }
    }

    #endregion

    #region ModulosPiso

    public partial class OperacionesModulo
    {
        public int RowId { get; set; }
        public string Dia { get; set; }
        public string Mes { get; set; }
        public int OperacionDiaID { get; set; }
        public int Fecha { get; set; }
        public Nullable<int> Hora { get; set; }
        public Nullable<int> Cant { get; set; }
        public Nullable<int> itemid2 { get; set; }
        public Nullable<int> minutos { get; set; }
        public int NumeroModulo { get; set; }
        public string Ubicacion { get; set; }
        public string tipoconfeccion { get; set; }
        public Nullable<double> tiempoN { get; set; }
        public Nullable<double> TIEMPO { get; set; }
        public int Personas { get; set; }
        public string item_referencia { get; set; }
        public string periodo { get; set; }
        public Nullable<double> TiempoUnidad { get; set; }
        public Nullable<double> meta { get; set; }
        public Nullable<double> metaefi { get; set; }
        public Nullable<double> eficiencia { get; set; }
    }

    public partial class ModuloPiso
    {
        public int RowId { get; set; }
        public int OperacionDiaID { get; set; }
        public int Fecha { get; set; }
        public Nullable<int> Hora { get; set; }
        public Nullable<int> Cant { get; set; }
        public Nullable<int> itemid2 { get; set; }
        public Nullable<int> minutos { get; set; }
        public int NumeroModulo { get; set; }
        public string Ubicacion { get; set; }
        public int Personas { get; set; }
        public string item_referencia { get; set; }
        public Nullable<double> TiempoUnidad { get; set; }
        public Nullable<int> meta { get; set; }
        public Nullable<double> eficiencia { get; set; }
    }
    public partial class ModuloPiso2
    {
        public int ModuloID { get; set; }
        public Nullable<int> HECHAS1 { get; set; }
        public Nullable<int> HECHAS2 { get; set; }
        public Nullable<int> HECHAS3 { get; set; }
        public Nullable<int> HECHAS4 { get; set; }
        public Nullable<int> HECHAS5 { get; set; }
        public Nullable<int> HECHAS6 { get; set; }
        public Nullable<int> HECHAS7 { get; set; }
        public Nullable<int> TOTAL_HECHAS { get; set; }
        public Nullable<double> META1 { get; set; }
        public Nullable<double> META2 { get; set; }
        public Nullable<double> META3 { get; set; }
        public Nullable<double> META4 { get; set; }
        public Nullable<double> META5 { get; set; }
        public Nullable<double> META6 { get; set; }
        public Nullable<double> META7 { get; set; }
        public Nullable<double> TOTAL_META { get; set; }
    }
    #endregion

    #region Indicador Compras

    public partial class vw_ComprasMes2
    {
        public int periodo { get; set; }
        public decimal? Presupuesto { get; set; }
        public Nullable<decimal> Valor { get; set; }
        public Nullable<decimal> ValorAñoPasado { get; set; }
        public string RMONTH { get; set; }
    }

    #endregion

    #region AnalisisSKU

    public partial class AnalisisSKU1
    {
        public int RowId { get; set; }
        public string LINEA { get; set; }
        public string CLASIF { get; set; }
        public string MUNDO { get; set; }
        public string COLECCION { get; set; }
        public Nullable<int> PERIODO { get; set; }
        public string RYEAR { get; set; }
        public string RMONTH { get; set; }
        public Nullable<int> ROWID_EXT { get; set; }
        public string REFERENCIA { get; set; }
        public string EXT1 { get; set; }
        public string EXT2 { get; set; }
        public Nullable<int> BODEGA { get; set; }
        public Nullable<decimal> CANTPPR { get; set; }
        public Nullable<decimal> CANTPVT { get; set; }
        public Nullable<decimal> CANTENT { get; set; }
        public Nullable<decimal> CANTPED { get; set; }
        public Nullable<decimal> CANTPEDCONSIG { get; set; }
        public Nullable<decimal> CANTENTTRANSF { get; set; }
        public Nullable<decimal> CANTFAC { get; set; }
        public Nullable<decimal> CANTDEV { get; set; }
        public Nullable<decimal> VALORFAC { get; set; }
        public Nullable<decimal> VALORDEV { get; set; }
        public Nullable<decimal> SALDOINICIAL { get; set; }
        public Nullable<decimal> SALDOFINAL { get; set; }
        public Nullable<decimal> COSTO { get; set; }
    }

    #endregion

    #region Sugerencias


    public partial class Sugerencias
    {
        public int ROWID { get; set; }
        public string PEDIDO { get; set; }
        public string REFERENCIA { get; set; }
        public string TALLA { get; set; }
        public Nullable<decimal> CANT { get; set; }
        public decimal DOC { get; set; }
        public string SUGERENCIA1 { get; set; }
        public Nullable<decimal> DISP1 { get; set; }
        public string SUGERENCIA2 { get; set; }
        public Nullable<decimal> DISP2 { get; set; }
        public string SUGERENCIA3 { get; set; }
        public Nullable<decimal> DISP3 { get; set; }
    }
    #endregion

    #region CarteraVencida

    public partial class CarteraVencida
    {
        public int RowID { get; set; }
        public string Fecha { get; set; }
        public string FechaInt { get; set; }
        public string Semana { get; set; }
        public Nullable<decimal> Ven1a30 { get; set; }
        public Nullable<decimal> Ven31a60 { get; set; }
        public Nullable<decimal> Ven61a90 { get; set; }
        public Nullable<decimal> Ven91a120 { get; set; }
        public Nullable<decimal> Ven121a150 { get; set; }
        public Nullable<decimal> Ven151a180 { get; set; }
        public Nullable<decimal> Ven181a9999 { get; set; }
    }

    #endregion

    #region Nuevo formato Grandes Superficies

    public class CAJASYPVC
    {
        public string PVC { get; set; }
        public int CAJAS { get; set; }


    }

    public class FormatoGrandesSP
    {
        public int ROWID_PED { get; set; }
        public string PEDIDO { get; set; }
        public int? FECHA { get; set; }
        public int ROWID_CLIENTE { get; set; }
        public string CLIENTE { get; set; }
        public string DIRECCION { get; set; }
        public string depto { get; set; }
        public string ciudad { get; set; }
        public string telefono { get; set; }
        public string REMISION { get; set; }
        public string OC { get; set; }
        public string Cod_Cedi { get; set; }

        public string SUCURSAL { get; set; }

        public int? Fecha_Remision { get; set; }

        public string puntoENvio { get; set; }

        public string id_puntoEnvio { get; set; }
        public string id_sucursal { get; set; }

        public int? caja { get; set; }

        public int unidades { get; set; }

        public decimal? PESO { get; set; }

        public string Fecha_pedido { get; set; }

        public string CAJASM { get; set; }

        public string Direccion_sucu { get; set; }
    }



    public class FormatoGrandesSPDetalle
    {
        public string PLU { get; set; }
        public string CODIGO { get; set; }
        public string REFERENCIA { get; set; }
        public string DESCRIPCION { get; set; }
        public string TALLA { get; set; }
        public string COLOR { get; set; }
        public string ARANCEL { get; set; }
        public Nullable<int> CAJA { get; set; }
        public Nullable<int> CANT { get; set; }
        public Nullable<int> CANT_PED { get; set; }
        public decimal UNITARIO { get; set; }
        public Nullable<decimal> TOTAL { get; set; }
        public string tercero { get; set; }
        public int? RowIDPedido { get; set; }
        public decimal? Peso { get; set; }
        public string Pedido { get; set; }
        public decimal? Precio_Unitatio { get; set; }
        public decimal? Precio_Total { get; set; }
    }
    #endregion

    #region ModalesMapaventas

    public class ModalDevoMapaVentas
    {

        public string PERIODO { get; set; }
        public string RYEAR { get; set; }
        public string RMONTH { get; set; }
        public System.DateTime FECHA { get; set; }
        public string ID { get; set; }
        public string ASESOR { get; set; }
        public string Tercero { get; set; }
        public Nullable<decimal> DEVOLUCION { get; set; }
        public string DOCUMENTO { get; set; }
        public string CAUSAL { get; set; }

    }

    public class ModalDescuMapaVentas
    {

        public string PERIODO { get; set; }
        public string RYEAR { get; set; }
        public string RMONTH { get; set; }
        public System.DateTime FECHA { get; set; }
        public string ID { get; set; }
        public string ASESOR { get; set; }
        public string Tercero { get; set; }
        public Nullable<decimal> NOTASINT { get; set; }
        public string DOCUMENTO { get; set; }

    }

    #endregion

    #region PlantillaConPrecios

    public class PlantillaConPrecios
    {
        public string Tercero { get; set; }
        public string Tipo { get; set; }
        public string Consecutivo { get; set; }
        public string Factura { get; set; }
        public string Codigo { get; set; }
        public string Referencia { get; set; }
        public string Descripcion { get; set; }
        public string Talla { get; set; }
        public string Color { get; set; }
        public string Arancel { get; set; }
        public int? Cant { get; set; }
        public decimal Unitario { get; set; }
        public decimal? Total { get; set; }
    }
    #endregion

    #region Tracking Consig

    public class Tracking
    {

        public string Ticket { get; set; }
        public string Pedido { get; set; }
        public decimal? Unidades { get; set; }
        public decimal? Valor { get; set; }
        public string Cliente { get; set; }
        public string Mercaderastia { get; set; }
        public string Asesor { get; set; }
        public string PuntoEnvio { get; set; }
        public int? fechaPedido { get; set; }
        public int? fechaEntrega { get; set; }
        public int? fechaDespacho { get; set; }
        public string Remision { get; set; }
        public int NoGuia { get; set; }
        public string Transportadora { get; set; }
        public string Nofactura { get; set; }
        public int fechaRecibo { get; set; }
        public string estado { get; set; }
        public int DiasRetraso { get; set; }

    }

    #endregion

    #region CrecimientoVentas

    public class Crecimiento
    {

        public string numeromeses { get; set; }
        public string RYEAR1 { get; set; }
        public string RYEAR2 { get; set; }
        public string RMONTH1 { get; set; }
        public string RMONTH2 { get; set; }
        public string MES1 { get; set; }
        public string MES2 { get; set; }
        public decimal? VALOR1 { get; set; }
        public decimal? VALOR2 { get; set; }

    }

    #endregion

    #region endeudamiento
    public class MargenUtilidad
    {
        public string Año { get; set; }
        public string Mes { get; set; }
        public string MesNumero { get; set; }
        public decimal? Ventas { get; set; }
        public decimal? Costos { get; set; }
        public decimal? Costos2 { get; set; }
        public decimal? Activos { get; set; }
        public decimal? Pasivos { get; set; }
        public decimal? Valor_Rem { get; set; }
        public decimal? Valor_Fac { get; set; }
        public decimal? porcentaje1 { get; set; }
        public decimal? Gastos { get; set; }
        public decimal? ingresos { get; set; }
    }
    #endregion

    #region endeudamiento
    public class Endeudamiento
    {

        public decimal? inicio { get; set; }
        public decimal? DB { get; set; }
        public decimal? CR { get; set; }
        public string mes { get; set; }
        public string Año { get; set; }
        public decimal? porcentaje1 { get; set; }
        public decimal? porcentaje2 { get; set; }
        public decimal? porcentaje3 { get; set; }

    }
    #endregion

    #region Mundo
    public class Mundo
    {
        public decimal? Total { get; set; }

        public string Grupo1 { get; set; }

        public decimal? Cantidad1 { get; set; }

    }
    #endregion

    #region InvEnUn

    public class InvVlr
    {

        public string Grupo1 { get; set; }

        public decimal? Cantidad1 { get; set; }

        public string Grupo2 { get; set; }

        public decimal? Cantidad2 { get; set; }

        public string Grupo3 { get; set; }

        public decimal? Cantidad3 { get; set; }

        public decimal? Total { get; set; }






    }


    #endregion

    #region InvEnUn

    public partial class InventarioMensual2
    {
        public int RowID { get; set; }
        public Nullable<int> Periodo { get; set; }
        public string Mes { get; set; }
        public string Id_grupob { get; set; }
        public string GrupoB { get; set; }
        public string Id_bodega { get; set; }
        public string Bodega { get; set; }
        public Nullable<decimal> Cantidad { get; set; }
        public Nullable<decimal> Comp { get; set; }
        public Nullable<decimal> Pedido { get; set; }
        public Nullable<decimal> OP { get; set; }
        public Nullable<decimal> Valor { get; set; }
        public Nullable<decimal> Cant { get; set; }
        public Nullable<decimal> Costo { get; set; }
    }
    public class InvUn
    {

        public string Mes { get; set; }

        public decimal? Total { get; set; }
        public double? Total1 { get; set; }
        public decimal? Total2 { get; set; }

        public string Grupo1 { get; set; }

        public decimal? Cantidad1 { get; set; }
        public double? Cantidad2 { get; set; }

        public string Grupo2 { get; set; }


        public string Grupo3 { get; set; }

        public decimal? Cantidad3 { get; set; }

        public string Bodega { get; set; }
        public string BodegaDESC { get; set; }
    }


    #endregion

    #region Tabla Pedidos
    public class TablaPedidos
    {
        public string Zona { get; set; }

        public string PVC { get; set; }

        public string numero
        { get; set; }
        public string Pedido { get; set; }

        public string ClienteP { get; set; }

        public string ESTADO { get; set; }

        public string direccicon { get; set; }

        public int cantidad { get; set; }

        public DateTime? fecha { get; set; }

        public DateTime? fechaEntrega { get; set; }

        public decimal? Cantidad { get; set; }
        public Nullable<decimal> cnt_WMS { get; set; }
        public Nullable<decimal> cnt_FAC { get; set; }
        public string calcli { get; set; }
        public string nombre_punto { get; set; }
        public int dias_fac { get; set; }
        public Nullable<decimal> valor { get; set; }
        public Nullable<decimal> cnt_rem { get; set; }
        public Nullable<int> SKU { get; set; }
        public string EMP { get; set; }


    }

    #endregion

    #region DatoValorGrafica
    public class DatoValorGrafica
    {
        public string Dato { get; set; }
        public string dat { get; set; }
        public double Valor { get; set; }
        public decimal? CNT_REM { get; set; }
        public DateTime? DatoFecha { get; set; }
        public Int32 Seq { get; set; }
        public int? d { get; set; }
        public int? val { get; set; }
        public decimal? continu { get; set; }
        public decimal? cantiOC { get; set; }
    }
    #endregion

    #region detallegraf
    public class detallegraf
    {
        public string cliente { get; set; }
        public DateTime? fecha { get; set; }
        public DateTime? fechaen { get; set; }
        public string zona { get; set; }
        public string pvc { get; set; }
        public double? numero { get; set; }
        public decimal? cantidad { get; set; }
        public string diraccion { get; set; }
    }
    #endregion

    #region pedidodia
    public class pedidodia
    {
        public string usuario { get; set; }
        public string color { get; set; }
        public string talla { get; set; }
        public DateTime Data { get; set; }
        public string referencia { get; set; }
    }
    #endregion

    #region Export
    public class Export
    {

        public string descripcion { get; set; }
        public string referencia { get; set; }
        public string tallas { get; set; }
        public string unidades { get; set; }
        public string valor_unidad { get; set; }
        public string iva { get; set; }
        public string valor_total { get; set; }
    }
    #endregion

    #region Listempaque
    public class Listempaque
    {
        public string cliente { get; set; }
        public string nombre { get; set; }
        public string direccion { get; set; }
        public string N_factura { get; set; }
        public decimal? N_pedido { get; set; }
        public decimal? documento { get; set; }
        public decimal? peso_neto { get; set; }
        public string refencia { get; set; }
        public string codigo { get; set; }
        public decimal? peso_bruto { get; set; }
        public decimal? posicion { get; set; }
        public string talla { get; set; }
        public string color { get; set; }
        public string Valor { get; set; }
    }
    #endregion

    #region partarancel
    public class partarancel
    {

        //Anexo Factura L19

        public string Nit { get; set; }
        public string Despacho { get; set; }
        public string Sucursal { get; set; }
        public string FechaFactura { get; set; }
        public decimal? Talla28 { get; set; }
        public decimal? TallaXS30 { get; set; }
        public decimal? Talla212 { get; set; }
        public decimal? Talla414 { get; set; }
        public decimal? Talla616 { get; set; }
        public decimal? Talla818 { get; set; }
        public decimal? Talla10x { get; set; }
        public decimal? Talla42 { get; set; }
        public decimal? unidad { get; set; }
        public decimal? Cantt { get; set; }
        public decimal? vrbruto { get; set; }
        public decimal? vrneto { get; set; }
        public decimal? impuesto { get; set; }

        public string Descripcion { get; set; }

        //proforma factura
        public string Cliente { get; set; }
        public string Direccion { get; set; }
        public string Ciudad { get; set; }
        public string Telefono { get; set; }
        public int? rowid { get; set; }
        public string cod_pos { get; set; }
        public string facturavto { get; set; }
        // 
        public string Nombre1 { get; set; }
        public string Direccion1 { get; set; }
        public string Ciudad1 { get; set; }
        public string Telefono1 { get; set; }
        //
        public string posicion { get; set; }
        public int? cantidad { get; set; }
        public int? rowidfactura { get; set; }
        public string arancel { get; set; }
        public string talla { get; set; }
        public decimal? valorUnidad { get; set; }
        public string factura { get; set; }


        //partida Arancelaia
        public string nombre { get; set; }
        public string N_factura { get; set; }
        public string referencia { get; set; }
        public string partida_arencelaria { get; set; }
        public int? talla1 { get; set; }
        public int? talla2 { get; set; }
        public int? talla3 { get; set; }
        public int? talla4 { get; set; }
        public int? talla5 { get; set; }
        public int? talla6 { get; set; }
        public int? talla7 { get; set; }
        public int? talla8 { get; set; }
        public decimal? valorUnitario { get; set; }
        public int? totalU { get; set; }
        public decimal? valor_total { get; set; }
        public string peso_neto { get; set; }
        public string peso_bruto { get; set; }
        //  Remision exito
        public string nombreExito { get; set; }
        public string direccionExito { get; set; }
        public string ciudadExito { get; set; }
        public string Telefono2Exito { get; set; }
        public int? pbxExito { get; set; }
        public string referenciaExito { get; set; }
        public string tallaExito { get; set; }
        public string colorExito { get; set; }
        public string codigodebarras { get; set; }
        public string cantidadExito { get; set; }
    }
    #endregion

    #region box
    public class box
    {
        public int caja1 { get; set; }
        public int NumCaja { get; set; }
        public decimal? peso { get; set; }
        public decimal? volumen { get; set; }
    }
    #endregion

    #region modelopvc
    public class modelopvc
    {
        public string pvc { get; set; }
    }
    #endregion

    #region cabecera1
    public class cabecera1
    {
        public string cliente { get; set; }
        public string direccion { get; set; }
        public string ciudad { get; set; }
        public string telefono { get; set; }
    }
    #endregion

    #region pvc
    public class pvc
    {
        public int row { get; set; }
        public int? ROWID_PED { get; set; }
        public Nullable<int> ROWID_WMS { get; set; }
        public Nullable<int> ROWID_FAC { get; set; }
        public string PEDIDO { get; set; }
        public string FACTURA { get; set; }
        public Nullable<int> FECHA { get; set; }
        public Nullable<int> FECHA_ENTREGA { get; set; }
        public Nullable<int> FECHA_FACTURA { get; set; }
        public string VENDEDOR { get; set; }
        public string MERCADERISTA { get; set; }
        public string CLIENTE { get; set; }
        public string DIRECCION { get; set; }
        public string pais { get; set; }
        public string depto { get; set; }
        public string ciudad { get; set; }
        public string telefono { get; set; }
        public string fax { get; set; }
        public string cod_postal { get; set; }
        public string TICKET { get; set; }
        public Nullable<decimal> CANTFAC { get; set; }
        public Nullable<decimal> VR_BRUTOF { get; set; }
        public Nullable<decimal> VR_NETOF { get; set; }
        public string REMISION { get; set; }
        public string SUCURSAL { get; set; }
        public decimal? PesoTotal { get; set; }
        public int? TotalCajas { get; set; }
        public string ID_CLIENTE { get; set; }

    }
    #endregion

    #region menu1
    public class menu1
    {
        //filtro de pedcontado
        public string Cliente { get; set; }
        public string Pvc { get; set; }
        public string RAZONSOCIAL { get; set; }
        // public System.DateTime Fecha { get; set; }
        public int Rowid { get; set; }
        public Nullable<int> Fechareal { get; set; }
        public String remision { get; set; }
        public string vendedor { get; set; }
        public decimal? valor_neto { get; set; }
        public int? facha_impresion { get; set; }
        public int? fecha { get; set; }
        public string asesor { get; set; }
    }
    #endregion

    #region ListaReemp
    public class ListaReemp
    {
        public int? Dato { get; set; }
        public int? dat { get; set; }
        public double Valor { get; set; }
        public int? DatoFecha { get; set; }
        public Int32 Seq { get; set; }
    }
    #endregion

    #region vi
    public class vi
    {
        public string hora { get; set; }
        public string nombre { get; set; }
        public int? can { get; set; }
    }
    #endregion

    #region listaPedidos
    public class listaPedidos
    {
        public string factura { get; set; }
        public decimal? vr_brutof { get; set; }
    }
    #endregion

    #region op_Sku
    public class op_Sku
    {
        public int? rowid { get; set; }
        public int? rowid_op { get; set; }
        public string op { get; set; }
        public string linea { get; set; }
        public string referencia { get; set; }
        public string descripcion { get; set; }
        public string talla { get; set; }
        public string clave { get; set; }
        public string color { get; set; }
        public decimal? cant_pla { get; set; }
        public decimal? cant_or { get; set; }
        public decimal? cant_comp { get; set; }
    }
    #endregion

    #region AgrupacionComportamiento
    public class AgrupacionComportamiento
    {
        //public string agrupacion { get; set; }
        public string Referencia { get; set; }
        public string Talla { get; set; }
        public string Color { get; set; }
        public int? InventarioInicial { get; set; }
        public int? Entradas { get; set; }
        public int? Total { get; set; }
        public int? Facturado { get; set; }
        public double? MesAnterior { get; set; }
        public List<AgrupacionComportamiento> listado { get; set; }
    }
    #endregion

    #region analisisVenta
    public class AnalisisVen
    {
        public string Linea { get; set; }
        public string Nombre { get; set; }
        public decimal? Valor { get; set; }
        public string Clave { get; set; }
        public string Color { get; set; }
        public string Referencia { get; set; }
        public string Zona { get; set; }


    }
    public class analisisVenta
    {
        public string Linea { get; set; }
        public string Referencia { get; set; }
        public decimal? Uno { get; set; }
        public decimal? Dos { get; set; }
        public decimal? Tres { get; set; }
        public decimal? Cuatro { get; set; }
        public decimal? Cinco { get; set; }
        public decimal? Seis { get; set; }
        public decimal? Siete { get; set; }
        public decimal? Ocho { get; set; }
        public string Color { get; set; }
        public decimal? Ventas { get; set; }

        //public string agrupacion { get; set; }
        public string marca { get; set; }
        public string prioridad { get; set; }
        public string Clasificacion { get; set; }
        public string coleccion { get; set; }
        public string mundo { get; set; }
        public string facturas { get; set; }
        public string confeccion { get; set; }
        public string disney { get; set; }
        public string ryear { get; set; }
        public string rmonth { get; set; }
        public string zona { get; set; }
        public string idasesor { get; set; }
        public string idmerca { get; set; }
        public string documento { get; set; }
        public string idsucu { get; set; }
        public string clasifi { get; set; }
        public string ext1 { get; set; }
        public string ext2 { get; set; }
        public string clave { get; set; }
        public int? rowid { get; set; }
        public int? periodo { get; set; }
        public int? rowid_ase { get; set; }
        public int? rowid_merc { get; set; }
        public int? rowid_terce { get; set; }
        public int? rowid_punto { get; set; }
        public int? rowidext { get; set; }
        public int? bodega { get; set; }
        public decimal? cantfac { get; set; }
        public string canal { get; set; }
        public string ume { get; set; }
        public string promocion { get; set; }
        public string Prioridad { get; set; }

    }
    #endregion

    #region li
    public class li
    {
        public string referen { get; set; }
        public string val1 { get; set; }
        public string val2 { get; set; }
    }
    #endregion

    #region analisisRefe
    public class analisisRefe
    {
        //public string agrupacion { get; set; }
        public string linea { get; set; }
        public string mundo { get; set; }
        public string confeccion { get; set; }
        public string ryear { get; set; }
        public string rmonth { get; set; }
        public string zona { get; set; }
        public string idasesor { get; set; }
        public string idmerca { get; set; }
        public string documento { get; set; }
        public string idsucu { get; set; }
        public string clasifi { get; set; }
        public string referencia { get; set; }
        public int? rowid { get; set; }
        public int? periodo { get; set; }
        public int? rowid_ase { get; set; }
        public int? rowid_merc { get; set; }
        public int? rowid_terce { get; set; }
        public int? rowid_punto { get; set; }
        public int? rowidext { get; set; }
        public int? bodega { get; set; }
        public decimal? valor { get; set; }
        public decimal? cantfac { get; set; }
    }
    #endregion

    #region AgrupacionKPI
    public class AgrupacionKPI
    {
        //public string agrupacion { get; set; }
        public string Semana { get; set; }
        public string Mundo { get; set; }
        public string Linea { get; set; }
        public string Clasificacion { get; set; }
        public string Referencia { get; set; }
        public int? Proyeccion { get; set; }
        public int? Inventario { get; set; }
        public int? Pedidos { get; set; }
        public int? Facturado { get; set; }
        public string Variacion { get; set; }
        public List<AgrupacionKPI> listado { get; set; }
        //public List<KPIComercial> list { get; set; }
    }
    #endregion

    #region AgrupacionKPIPlan
    public class AgrupacionKPIPlan
    {
        //public string agrupacion { get; set; }
        public string Semana { get; set; }
        public string Mundo { get; set; }
        public string Linea { get; set; }
        public string Clasificacion { get; set; }
        public string Referencia { get; set; }
        public int? Proyeccion { get; set; }
        public int? Entregado { get; set; }
        public string Variacion { get; set; }
        public List<AgrupacionKPIPlan> listado { get; set; }
        //public List<KPIPlaneacion> list { get; set; }
    }
    #endregion

    #region kpiSumi
    public class kpiSumi
    {
        public int roiwid { get; set; }
        public string sol { get; set; }
        public DateTime? fecha_sol { get; set; }
        public DateTime? entrega_so { get; set; }
        public string oc { get; set; }
        public DateTime? fecha_oc { get; set; }
        public DateTime? entrega_oc { get; set; }
        public string ec { get; set; }
        public DateTime? fecha_ec { get; set; }
        public string grupo { get; set; }
        public string subgrupo { get; set; }
        public string codigo { get; set; }
        public string referencia { get; set; }
        public string descripcion { get; set; }
        public string ext1 { get; set; }
        public string ext2 { get; set; }
        public string um { get; set; }
        public decimal? cant_oc { get; set; }
        public decimal? cant_ec { get; set; }
        public decimal? cant_sol { get; set; }
        public decimal? inv { get; set; }
    }
    #endregion

    #region grafrefe
    public class grafrefe
    {
        public string descri { get; set; }
        public double? plane { get; set; }
        public double? produ { get; set; }
        public double? venta { get; set; }
    }
    #endregion

    #region EncabezadoKPI
    public class EncabezadoKPI
    {
        public int? Semana { get; set; }
        public int? Inventario { get; set; }
        public int? Pedido { get; set; }
        public int? Facturado { get; set; }
        public int? Proyeccion { get; set; }
        public int? Entregado { get; set; }
    }
    #endregion

    #region Tercero
    public class Tercero
    {
        public string value { get; set; }
    }
    #endregion

    #region Ppal
    public class Ppal
    {
        public string id { get; set; }
        public string value { get; set; }
    }
    #endregion

    #region Ppto
    public class Ppto
    {
        public string asesor { get; set; }
        public decimal? presupuesto { get; set; }
        public decimal? pedido { get; set; }
        public decimal? ventas { get; set; }
    }
    #endregion

    #region despachoDia
    public class despachoDia
    {
        public string ano { get; set; }
        public string dia { get; set; }
        public string mes { get; set; }
        public string fecha { get; set; }
        public decimal? cantf { get; set; }
        public decimal? cantp { get; set; }
        public decimal? subtotalf { get; set; }
        public decimal? subtotalp { get; set; }
    }
    #endregion

    #region Grafica
    public class Grafica
    {
        public int? value { get; set; }
        public string label { get; set; }
    }
    #endregion

    #region GraficaLine
    public class GraficaLine
    {
        public string entrada { get; set; }
        public string salida { get; set; }
        public string label { get; set; }
    }
    #endregion

    #region equivalencia
    public class equivalencia
    {
        public int ROWID { get; set; }
        public string REFERENCIA_CLI { get; set; }
        public string TALLA_CLI { get; set; }
        public string COLOR_CLI { get; set; }
        public string DESCRIPCION_CLI { get; set; }
        public string COD_BARRAS_CLI { get; set; }
        public Nullable<double> PRECIO_CLI { get; set; }
        public string REFERENCIA_REY { get; set; }
        public string DESCRIP_REY { get; set; }
        public string TALLA_REY { get; set; }
        public string COLOR_REY { get; set; }
        public string COD_BARRAS_REY { get; set; }
        public Nullable<decimal> PRECIO_UNITARIO_REY { get; set; }
        public Nullable<int> ID_TERCERO { get; set; }
        public string TERCERO { get; set; }
    }
    #endregion

    #region Objeto
    public class Objeto
    {
        public string GrupoB { get; set; }
        public int idint { get; set; }
        public int? idint2 { get; set; }
        public string Id { get; set; }
        public string Label { get; set; }
        public string Label2 { get; set; }
    }
    #endregion

    #region Medidas
    public class Medidas
    {
        public string Grupo { get; set; }
        public string Medida { get; set; }
        public decimal? Cantidad { get; set; }
        public decimal? Valor { get; set; }
    }
    #endregion

    #region Grafico
    public class Grafico
    {
        public string dato { get; set; }
        public decimal? vr { get; set; }
        public string color { get; set; }
        public string direccion { get; set; }
        public int? per { get; set; }
        public int? punto { get; set; }
        public string ryear { get; set; }
        public string rmonth { get; set; }
        public decimal? presu { get; set; }
        public decimal? pedido { get; set; }
        public decimal? factura { get; set; }
        public decimal? devol { get; set; }
        public decimal? fac_ant { get; set; }
        public decimal? dev_ant { get; set; }
    }
    #endregion

    #region Gradir
    public class Gradir
    {
        public string direccion { get; set; }
        public int? per { get; set; }
        public int? punto { get; set; }
        public string ryear { get; set; }
        public string rmonth { get; set; }
        public decimal? presu { get; set; }
        public decimal? pedido { get; set; }
        public decimal? factura { get; set; }
        public decimal? devol { get; set; }
        public decimal? fac_ant { get; set; }
        public decimal? dev_ant { get; set; }
    }
    #endregion

    #region VentasAno
    public class VentasAno
    {
        public int? per { get; set; }
        public string mes { get; set; }
        public string id { get; set; }
        public string anio { get; set; }
        public decimal? pre { get; set; }
        public decimal? ped { get; set; }
        public decimal? fac { get; set; }
        public decimal? dev { get; set; }
        public decimal? dcn { get; set; }
        public decimal? dcnAnt { get; set; }
        public decimal? facAnt { get; set; }
        public decimal? devAnt { get; set; }
        public decimal? cumplido { get; set; }
        public decimal? facturado { get; set; }
        public decimal? presupuesto { get; set; }
        public decimal? pedidos { get; set; }
        public string razonSocial { get; set; }
        public decimal? valor { get; set; }
        public decimal? valorven { get; set; }
        public decimal? cantidad { get; set; }
        public string listadetalle { get; set; }
        public decimal? ano { get; set; }
        public decimal? pres { get; set; }
        public decimal? PRESUPUESTO { get; set; }
        public decimal? FACTURA { get; set; }
        public decimal? DEVOLUCION { get; set; }
        public decimal? PEDIDO { get; set; }
        public decimal? CUMPLIDO { get; set; }
        public decimal? NOTASINT { get; set; }
        public decimal? CONTADO { get; set; }
    }
    #endregion

    #region AnalisisCliente
    public class AnalisisCliente
    {
        public string Cliente { get; set; }
        public List<AnalisiClienteByPuntoEnvio> PuntosEnvio { get; set; }
    }
    #endregion

    #region AnalisiClienteByPuntoEnvio
    public class AnalisiClienteByPuntoEnvio
    {
        public string PuntoEnvio { get; set; }
        public List<AnalisisClienteByMes> Mes { get; set; }
    }
    #endregion

    #region AnalisisClienteByMes
    public class AnalisisClienteByMes
    {
        public string Direccion { get; set; }
        public int? IDPuntoEnvio { get; set; }
        public string Mes { get; set; }
        public int? NumeroMes { get; set; }
        public decimal? Presupuesto { get; set; }
        public decimal? Facturado { get; set; }
    }
    #endregion

    #region mercaderista
    public class mercaderista
    {
        public String nombre { get; set; }
    }
    #endregion

    #region client
    public class client
    {
        public string razon_social { get; set; }
        public string direccion { get; set; }
    }
    #endregion

    #region VentasCon
    public class VentasCon
    {
        public int? per { get; set; }
        public string mes { get; set; }
        public string anio { get; set; }
        public decimal? pre { get; set; }
        public decimal? ped { get; set; }
        public decimal? fac { get; set; }
        public decimal? dev { get; set; }
        public string idsucu { get; set; }
        public string idasesor { get; set; }
        public string idmerca { get; set; }
        public int? rowid_ase { get; set; }
        public int? rowid_merc { get; set; }
        public int? rowid_terce { get; set; }
        public int? rowid_punto { get; set; }
        public string documento { get; set; }
        public decimal? facAnt { get; set; }
        public decimal? devAnt { get; set; }
    }
    #endregion

    #region VentasExp
    public class VentasExp
    {
        public int? per { get; set; }
        public string mes { get; set; }
        public string anio { get; set; }
        public decimal? pre { get; set; }
        public decimal? ped { get; set; }
        public decimal? fac { get; set; }
        public decimal? dev { get; set; }
        public string idsucu { get; set; }
        public string idasesor { get; set; }
        public string idmerca { get; set; }
        public int? rowid_ase { get; set; }
        public int? rowid_merc { get; set; }
        public int? rowid_terce { get; set; }
        public int? rowid_punto { get; set; }
        public string documento { get; set; }
        public decimal? facAnt { get; set; }
        public decimal? devAnt { get; set; }
    }
    #endregion

    #region Zonas
    public class Zonas
    {
        public string Zona_ID { get; set; }
        public string ase { get; set; }
        public string zona { get; set; }
    }
    #endregion

    #region Referencias
    public class Referencias
    {
        public string refe { get; set; }
    }
    #endregion

    #region FacturacionMesRef
    public class FacturacionMesRef
    {
        //public AnalisisSKU agrupacion { get; set; }
        //public AnalisisSKU agrupacion2 { get; set; }
        //public List<AnalisisSKU> lista { get; set; }
    }
    #endregion

    #region FacturacionMesSKU
    public class FacturacionMesSKU
    {
        //public AnalisisSKU grupo { get; set; }
        //public List<AnalisisSKU> list { get; set; }
    }
    #endregion

    #region ProyeccionList
    public class ProyeccionList
    {
        public BI_REYMON.Models.BI_REYMON.VentasTotales obj { get; set; }
        public int orden { get; set; }
        public decimal? tienda { get; set; }
        public decimal? catalogo { get; set; }
        public decimal? manpower { get; set; }
        public decimal? reymon { get; set; }
    }
    #endregion

    #region Proyeccionend
    public class Proyeccionend
    {
        public Models.BI_REYMON.ProyeccionWeb obj { get; set; }
        public int orden { get; set; }
        public decimal? tienda { get; set; }
        public decimal? catalogo { get; set; }
        public decimal? manpower { get; set; }
        public decimal? reymon { get; set; }
    }
    #endregion

    #region proyecciongraficos
    public class proyecciongraficos
    {
        public int RowID { get; set; }
        public int Periodo { get; set; }
        public string RYEAR { get; set; }
        public string RMONTH { get; set; }
        public int PROWEB { get; set; }
        public int PROYMERLIB { get; set; }
        public int PROLINIO { get; set; }
        public int PRODAFITI { get; set; }
        public int PROEXITO { get; set; }
        public int PROFALA { get; set; }
        public string VENWEB { get; set; }
        public string VENYMERLIB { get; set; }
        public string VENLINIO { get; set; }
        public string VENDAFITI { get; set; }
        public string VENEXITO { get; set; }
        public string VENFALA { get; set; }
        public decimal? Valor { get; set; }

    }
    #endregion

    #region graficas de web referencias 
    public class webreferencias
    {
        public int? Periodo { get; set; }
        public string Barras { get; set; }
        public string Referencia { get; set; }
        public string Talla { get; set; }
        public string Color { get; set; }
        public string Marca { get; set; }
        public string Linea { get; set; }
        public string UM { get; set; }
        public string Depto { get; set; }
        public decimal? Cant { get; set; }
        public decimal? Cant2 { get; set; }
        public decimal? Cant3 { get; set; }
        public decimal? Cant4 { get; set; }
        public decimal? Cant5 { get; set; }
        public decimal? Cant6 { get; set; }
        public decimal? Cant7 { get; set; }
        public decimal? Cant8 { get; set; }
        public decimal? Cant9 { get; set; }
        public decimal? Cant10 { get; set; }
        public decimal? Cantotal { get; set; }
        public decimal? Valor { get; set; }
        public string ciudad { get; set; }
        public string ciudad2 { get; set; }
        public string ciudad3 { get; set; }
        public string ciudad4 { get; set; }
        public string ciudad5 { get; set; }
        public string ciudad6 { get; set; }
        public string ciudad7 { get; set; }
        public string ciudad8 { get; set; }
        public string ciudad9 { get; set; }
        public string ciudad10 { get; set; }
        public string ciudad_total { get; set; }
        public int Total { get; set; }
        public int Total2 { get; set; }
        public int Total3 { get; set; }
        public int Total4 { get; set; }
        public int Total5 { get; set; }
        public int Total6 { get; set; }
        public int Total7 { get; set; }
        public int Total8 { get; set; }
        public int Total9 { get; set; }
        public int Total10 { get; set; }
        public int Total11 { get; set; }
        public int zona_bogota { get; set; }
        public int zona_bogota_perimetral { get; set; }
        public int zona_boyaca { get; set; }
        public int zona_cauca_nariño { get; set; }
        public int zona_costa_atlantica { get; set; }
        public int zona_eje_cafetero { get; set; }
        public int zona_huila_caqueta { get; set; }
        public int zona_llanos_orientales { get; set; }
        public int zona_santanderes { get; set; }
        public int zona_tolima { get; set; }
        public int zona_valle_cauca { get; set; }
        public int zona_otros { get; set; }


    }

    #endregion

    #region ProyeccionReferenciaAgrupacion
    public class ProyeccionReferenciaAgrupacion
    {
        //public sp_ReporteProyeccionReferencia_Result agrupacion { get; set; }
        //public List<sp_ReporteProyeccionReferencia_Result> lista { get; set; }
    }
    #endregion

    #region Conversiones
    public class Conversiones
    {
        public static String NombreMes(string Fecha, string ValidarHora)
        {
            #region VARIABLES
            string FechaCreacion = "";
            string ValorMes = "";
            string Dia = "";
            string Anio = "";
            string Hora = "";
            string RecortarMes = "";
            int NumeroMes = 0;
            #endregion
            #region SEPARAR FECHA
            try
            {
                DateTime Mes = Convert.ToDateTime(Fecha);
                ValorMes = Convert.ToString(Mes.ToString("MM"));
                Dia = Convert.ToString(Mes.ToString("dd"));
                Anio = Convert.ToString(Mes.ToString("yyyy"));
                Hora = Convert.ToString(Mes.ToString("HH:mm"));
                NumeroMes = Convert.ToInt32(ValorMes);
            }
            catch (Exception)
            {
                //string ErrorFecha = "Viene la Fecha vacia";
            }
            #endregion
            #region CONSTRUIR FECHA
            try
            {

                DateTimeFormatInfo formatoFecha = CultureInfo.CurrentCulture.DateTimeFormat;
                string NombreMes = formatoFecha.GetMonthName(NumeroMes);
                RecortarMes = NombreMes.Substring(0, 3);
                if (ValidarHora == "Sin Hora")
                {
                    FechaCreacion = RecortarMes.ToUpper() + "-" + Anio;
                }
                else
                {
                    FechaCreacion = Dia + "-" + RecortarMes.ToUpper() + "-" + Anio + " " + Hora;
                }
                return FechaCreacion;
            }
            catch
            {
                return "" + NumeroMes;
            }
            #endregion
        }
    }
    #endregion

    #region listadoCartera
    public class listadoCartera
    {
        public string razonSocial { get; set; }
        public string telefono { get; set; }
        public decimal? valor { get; set; }
        public decimal? valorven { get; set; }
        public int cantidad { get; set; }
        public List<Models.BI_REYMON.Inf_CarteraCiente> listaDetalle { get; set; }
        public string mercaderis { get; set; }

        public string Onservaciones { get; set; }
    }
    #endregion

    #region estadosku
    public class estadosku
    {
        public int rowid_bod { get; set; }
        public string Descripcion { get; set; }
        public int rowid_ext { get; set; }
        public string referencia { get; set; }
        public string talla { get; set; }
        public string colorSinRayas { get; set; }
        public string color { get; set; }
        public string colorHex { get; set; }
        public string periodo { get; set; }
        public string periodoAnt { get; set; }
        public decimal? cant_op { get; set; }
        public decimal? cant_ped { get; set; }
        public decimal? cant_pedAnt { get; set; }
        public decimal? cant_fac { get; set; }
        public decimal? cant_facAnt { get; set; }
        public decimal? cant_dev { get; set; }
        public decimal? cant_devAnt { get; set; }
        public decimal? cant_ent { get; set; }
        public decimal? cant_inv { get; set; }
        public string mundo { get; set; }
        public string linea { get; set; }
        public string clasificacion { get; set; }
        public string marca { get; set; }
        public int? periodoint { get; set; }
        public decimal? cant_ven { get; set; }
        public decimal? costo { get; set; }
        public decimal? valores { get; set; }
        public decimal? utilidad { get; set; }
        public decimal? inventario { get; set; }
        public decimal? valorFac { get; set; }
        public decimal? valorDev { get; set; }
        public decimal? valorVen { get; set; }

    }
    #endregion

    #region cumplimientoGlobal
    public class cumplimientoGlobal
    {
        public int rowid { get; set; }
        public int periodo { get; set; }
        public string rmonth { get; set; }
        public string ryear { get; set; }
        public decimal? cant_pre { get; set; }
        public decimal? cant_ped { get; set; }
        public decimal? cant_fac { get; set; }
        public decimal? cant_pro { get; set; }
        public decimal? cant_ent { get; set; }
        public decimal? CANT_PPTOV { get; set; }
        public decimal? CANT_ENTV { get; set; }
        public decimal? cumplimiento { get; set; }
        public decimal? cumplimiento1 { get; set; }
        public decimal? cumplimiento2 { get; set; }
        public decimal? cumplimiento3 { get; set; }
        public decimal? cumplimiento4 { get; set; }
    }

    #endregion

    #region GraficaKPITVShow
    public class GraficaKPITVShow
    {
        public int[] datosSemana { get; set; }
        public string fecha { get; set; }
        public int? semana { get; set; }
        public double? proyeccion { get; set; }
        public double? pedido { get; set; }
        public double? facturado { get; set; }
    }
    #endregion

    #region listPreci
    public class listPreci
    {
        public int row_id { get; set; }
        public int row_ext { get; set; }
        public string referencia { get; set; }
        public string talla { get; set; }
        public string color { get; set; }
        public decimal? cant_ped { get; set; }
        public decimal cant_rem { get; set; }
        public decimal cant_com { get; set; }
        public decimal? cant_fac { get; set; }
        public string row_cliente { get; set; }
        public string clave { get; set; }
        public decimal idSucursal { get; set; }
        public decimal rowid_mer { get; set; }
        public decimal row_pun { get; set; }
        public decimal row_ven { get; set; }
    }
    #endregion

    #region listpedidos
    public class listpedidos
    {
        public int? dia { get; set; }
        public int? rowid { get; set; }
        public decimal? cantp { get; set; }
        public decimal? cantf { get; set; }
        public decimal? cantfr { get; set; }
        public decimal? por { get; set; }
        public decimal? porem { get; set; }
        public double? ont { get; set; }
        public string d { get; set; }
        public string pedido { get; set; }
        public string referencia { get; set; }
        public decimal? diaVC { get; set; }
        public decimal? mesVC { get; set; }
    }
    #endregion

    #region OpDetalle
    public class OpDetalle
    {
        public int RowID { get; set; }
        public string Referencia { get; set; }
        public string Color_Tela { get; set; }
        public string TipoTalla { get; set; }
        public string talla1 { get; set; }
        public string talla2 { get; set; }
        public string talla3 { get; set; }
        public string talla4 { get; set; }
        public string talla5 { get; set; }
        public string talla6 { get; set; }
        public string talla7 { get; set; }
        public string talla8 { get; set; }
        public Nullable<decimal> C1 { get; set; }
        public Nullable<decimal> C2 { get; set; }
        public Nullable<decimal> C3 { get; set; }
        public Nullable<decimal> C4 { get; set; }
        public Nullable<decimal> C5 { get; set; }
        public Nullable<decimal> C6 { get; set; }
        public Nullable<decimal> C7 { get; set; }
        public Nullable<decimal> C8 { get; set; }
        public string OP { get; set; }
        public string OP_Padre { get; set; }
        public string Tipo_de_Material { get; set; }
        public Nullable<int> Material { get; set; }
        public string Codigo_tela { get; set; }
        public string Estado { get; set; }
        public decimal Consumo { get; set; }
        public System.DateTime Fecha_creacion { get; set; }
        public string Descripcion_Referencia { get; set; }
        public Nullable<decimal> Total { get; set; }
        public string Marca { get; set; }
        public string Linea { get; set; }
        public string Mundo { get; set; }
        public string UM { get; set; }
        public string Color_SKU { get; set; }
        public string Agregados { get; set; }
    }
    #endregion

    #region VentasTotalesGrafica
    public class VentasTotalesGrafica
    {
        public decimal? a { get; set; }
        public decimal? b { get; set; }
        public int order { get; set; }
        public string Mes { get; set; }
    }
    #endregion

    #region vwPlaneacion

    public class vwPlaneacion
    {
        public int? rowid { get; set; }
        public string ryear { get; set; }
        public string rmonth { get; set; }
        public int? semana { get; set; }
        public string clave { get; set; }
        public string referencia { get; set; }
        public string talla { get; set; }
        public string color { get; set; }
        public string descripcion { get; set; }
        public string linea { get; set; }
        public string mundo { get; set; }
        public string confeccion { get; set; }
        public decimal? cant_inv { get; set; }
        public decimal? cant_op { get; set; }
        public decimal? cant_ped { get; set; }
    }
    #endregion

    #region ventasCatalogo
    public class ventasCatalogo
    {
        public int rowid { get; set; }
        public string asesor { get; set; }
        public string cliente { get; set; }
        public string co { get; set; }
        public string zona { get; set; }
        public string documento { get; set; }
        public string identificacion { get; set; }
        public int? fecha { get; set; }
        public decimal? cant { get; set; }
        public decimal? totalc { get; set; }
        public int periodo { get; set; }
        public string PVC { get; set; }
        public string ESTADO { get; set; }
    }
    #endregion

    #region pqrs
    public class pqrs
    {
        public int rowid { get; set; }
        public string tipo_tercero { get; set; }
        public string tipo { get; set; }
        public string titulo { get; set; }
        public string descripcion { get; set; }
        public string estado { get; set; }
        public string prioridad { get; set; }
        public string origen { get; set; }
        public string observacion { get; set; }
        public string usuariocreacion { get; set; }
        public string usuariomodificacion { get; set; }
        public string fechacreacion { get; set; }
        public string fechamodificacion { get; set; }
        public DateTime? fecha_suceso { get; set; }
        public string motivo { get; set; }
        public string responsable { get; set; }
        public string comercial { get; set; }
        public string correo { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
        public string ciudad { get; set; }
        public string nombrecomercial { get; set; }
        public string clientefinal { get; set; }
        public string solicitanteid { get; set; }
        public string companiaid { get; set; }
        public string color { get; set; }
    }
    #endregion

    #region pqrs1
    public class pqrs1
    {
        public int rowid { get; set; }
        public string tipo_tercero { get; set; }
        public string tipo { get; set; }
        public string motivo { get; set; }
        public string titulo { get; set; }
        public string descripcion { get; set; }
        public string estado { get; set; }
        public string prioridad { get; set; }
        public string origen { get; set; }
        public string observacion { get; set; }
        public string usuariocreacion { get; set; }
        public string usuariomodificacion { get; set; }
        public string fechacreacion { get; set; }
        public string fechamodificacion { get; set; }
        public DateTime? fecha_suceso { get; set; }
        public string responsable { get; set; }
        public string comercial { get; set; }
        public string correo { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
        public string ciudad { get; set; }
        public string nombrecomercial { get; set; }
        public string clientefinal { get; set; }
        public string solicitanteid { get; set; }
        public string companiaid { get; set; }
        public string color { get; set; }
    }
    #endregion

    #region tipo_tercero
    public class tipo_tercero
    {
        public string tercer { get; set; }
    }
    #endregion

    #region tip
    public class tip
    {
        public string tipo { get; set; }
    }
    #endregion

    #region grafica1
    public class grafica1
    {
        public string Motivo { get; set; }
        public int? cantidad { get; set; }
        public decimal? valor { get; set; }
        public string linea { get; set; }
        public int? mes { get; set; }
        public int? anio { get; set; }
        public DateTime? fecha { get; set; }
        public string color { get; set; }
        public string tipo { get; set; }
    }
    #endregion

    #region grafica12
    public class grafica12
    {
        public string Motivo { get; set; }
        public string tipo { get; set; }
        public int? cantidad { get; set; }
        public decimal? valor { get; set; }
        public string linea { get; set; }
        public int? mes { get; set; }
        public int? anio { get; set; }
        public DateTime? fecha { get; set; }
        public string color { get; set; }
    }
    #endregion

    #region grafica2
    public class grafica2
    {
        public string tipo { get; set; }
        public int? cantidad { get; set; }
        public decimal? valor { get; set; }
        public string linea { get; set; }
        public int? anio { get; set; }
        public int? mes { get; set; }
        public DateTime? fecha { get; set; }
    }
    #endregion

    #region listareferencia
    public class listareferencia
    {
        public int? id { get; set; }
    }
    #endregion

    #region lisremgrafica
    public class lisremgrafica
    {
        public string reff { get; set; }
        public string linea { get; set; }
        public decimal? valor { get; set; }
        public decimal? unidades { get; set; }
    }
    #endregion

    #region impresion
    public class impresion
    {
        public string codigo { get; set; }
        public string referencia { get; set; }
        public string descripcion { get; set; }
        public string talla { get; set; }
        public string color { get; set; }
        public string arancel { get; set; }
        public int? caja { get; set; }
        public int? cant { get; set; }
        public decimal? unitario { get; set; }
        public decimal? total { get; set; }
        public decimal? peso { get; set; }
        public decimal? volumen { get; set; }
    }
    #endregion

    #region detalleaser
    public class detalleaser
    {
        public decimal? pedid1 { get; set; }
        public string aser { get; set; }
        public decimal? factu1 { get; set; }
        public decimal? vent1 { get; set; }
        public string mes { get; set; }
        public decimal? presuti { get; set; }
        public decimal? presucat { get; set; }
        public decimal? ejeti { get; set; }
        public decimal? ejeca { get; set; }
        public decimal? pedret { get; set; }
        public decimal? conret { get; set; }
        public string id { get; set; }
    }
    #endregion

    #region devolucion
    public class devolucion
    {
        public string cliente { get; set; }
        public string asesor { get; set; }
        public string direccion { get; set; }
        public DateTime fecha { get; set; }
        public decimal? valor { get; set; }
        public decimal? cantidad { get; set; }
        public string documento { get; set; }
        public decimal? rowid { get; set; }
    }
    #endregion

    #region Detalledevolucion
    public class Detalledevolucion
    {
        public string referencia { get; set; }
        public string Talla { get; set; }
        public string Color { get; set; }
        public DateTime fecha { get; set; }
        public decimal? valor { get; set; }
        public decimal? cantidad { get; set; }
        public string documento { get; set; }
        public string motivo { get; set; }
        public string cliente { get; set; }
    }
    #endregion

    #region pedcontado
    public class pedcontado
    {
        public string pedido { get; set; }
        public string asesor { get; set; }
        public string cliente { get; set; }
        public string pvc { get; set; }
        public string remision { get; set; }
        public decimal? valor { get; set; }
        public int? fecha { get; set; }
        public int? fecha_impresion { get; set; }
        public int? fecha_rem { get; set; }
        public decimal? tiem_res { get; set; }
        public decimal? dias_pend { get; set; }
        public string ticket { get; set; }
        public decimal? cantidad { get; set; }
        public string Estado { get; set; }
        public decimal? valor_rem { get; set; }
        public decimal? rowid { get; set; }
        public int? fecha_factura { get; set; }
        public int? fecha_entrega { get; set; }
        public DateTime? fecha_pago { get; set; }
        public string usuario_reg { get; set; }
    }
    #endregion

    #region alisWMS
    public class alisWMS
    {
        public string pedido { get; set; }
        public DateTime? fecha { get; set; }
        public string reem { get; set; }
        public string refe { get; set; }
        public string talla { get; set; }
        public string color { get; set; }
        public int? cant { get; set; }
        public decimal? invent { get; set; }
        public decimal? ped_Siesa { get; set; }
        public decimal? com_siesa { get; set; }
        public decimal? rem_siesa { get; set; }
    }
    #endregion

    #region Pedaser
    public class Pedaser
    {
        public string asesor { get; set; }
        public string rowid { get; set; }
        public string rowid_vend { get; set; }
        public string zona { get; set; }
        public string numero { get; set; }
        public decimal? valor_net { get; set; }
        public decimal? valor_brut { get; set; }
        public decimal? cantidad { get; set; }
        public string pvc { get; set; }
        public int? fecha { get; set; }
        public int? fecha_ent { get; set; }
        public string estado { get; set; }
        public string cliente { get; set; }
    }
    #endregion

    #region det_pedid
    public class det_pedid
    {
        public string referencia { get; set; }
        public string talla { get; set; }
        public string color { get; set; }
    }
    #endregion

    #region VentasRefe 
    public class ventasxreferenci
    {
        public string zona { get; set; }
        public string cliente { get; set; }
        public string asesor { get; set; }
        public string sucursal { get; set; }
        public string referencia { get; set; }
        public string punto { get; set; }
        public string mundo { get; set; }
        public string clasificacion { get; set; }
        public string linea { get; set; }
        public string coleccion { get; set; }
        public string confeccion { get; set; }
        public string anio { get; set; }
        public decimal? proyenero { get; set; }
        public decimal? enero { get; set; }
        public decimal? proyfebre { get; set; }
        public decimal? febrero { get; set; }
        public decimal? proymarzo { get; set; }
        public decimal? marzo { get; set; }
        public decimal? proyabril { get; set; }
        public decimal? abril { get; set; }
        public decimal? proymayo { get; set; }
        public decimal? mayo { get; set; }
        public decimal? proyjunio { get; set; }
        public decimal? junio { get; set; }
        public decimal? proyjulio { get; set; }
        public decimal? julio { get; set; }
        public decimal? proyago { get; set; }
        public decimal? agosto { get; set; }
        public decimal? proysept { get; set; }
        public decimal? septi { get; set; }
        public decimal? proyoct { get; set; }
        public decimal? octubre { get; set; }
        public decimal? proynov { get; set; }
        public decimal? noviembre { get; set; }
        public decimal? proydici { get; set; }
        public decimal? diciem { get; set; }
        public string colec { get; set; }
    }
    #endregion

    #region TopModulos

    public partial class DPYP_Top_Modulos_Mes
    {
        public int MODULO { get; set; }
        public Nullable<int> TOTAL_HECHAS { get; set; }
        public Nullable<double> TOTAL_META { get; set; }
        public Nullable<double> EFICIENCIA { get; set; }
    }
    #endregion

    #region PersonalModulos

    public partial class DPYP_PersonalxModulo
    {
        public int MODULO { get; set; }
        public string IDENTIFICACION { get; set; }
        public string PERSONAL { get; set; }
        public string IMAGEN { get; set; }
    }
    #endregion

    #region PuntosDeEnvio
    public class ptoenvio
    {
        public int rowid { get; set; }
        public Nullable<int> rowid_ven { get; set; }
        public string id_vendedor { get; set; }
        public string vendedor { get; set; }
        public Nullable<int> rowid_mer { get; set; }
        public string id_mercaderista { get; set; }
        public string mercaderista { get; set; }
        public Nullable<int> rowid_tercero { get; set; }
        public string id_tercero { get; set; }
        public string tercero { get; set; }
        public string id_sucursal { get; set; }
        public string sucursal { get; set; }
        public Nullable<int> rowid_punto { get; set; }
        public string id_punto { get; set; }
        public string punto { get; set; }
        public string ean_punto { get; set; }
        public string contacto { get; set; }
        public string direccion { get; set; }
        public string pais { get; set; }
        public string depto { get; set; }
        public string ciudad { get; set; }
        public string lista_precio { get; set; }
        public string zona { get; set; }
        public string telefono { get; set; }
        public string fax { get; set; }
        public string cod_postal { get; set; }
        public string Correo_cli { get; set; }
        public Nullable<short> estado_punto { get; set; }
        public Nullable<short> estado_suc { get; set; }
    }


    #endregion

    #region Encabezado dahsboard
    public class Proyeccionencabezado
    {
        public int RowID { get; set; }
        public Nullable<int> PERIODO { get; set; }
        public string RYEAR { get; set; }
        public string RMONTH { get; set; }
        public Nullable<decimal> PROWEB { get; set; }
        public Nullable<decimal> PROYMERLIB { get; set; }
        public Nullable<decimal> PROLINIO { get; set; }
        public Nullable<decimal> PRODAFITI { get; set; }
        public Nullable<decimal> PROEXITO { get; set; }
        public Nullable<decimal> PROFALA { get; set; }
        public Nullable<decimal> VENWEB { get; set; }
        public Nullable<decimal> VENYMERLIB { get; set; }
        public Nullable<decimal> VENLINIO { get; set; }
        public Nullable<decimal> VENDAFITI { get; set; }
        public Nullable<decimal> VENEXITO { get; set; }
        public Nullable<decimal> VENFALA { get; set; }
        public Nullable<decimal> VENMAYOR { get; set; }
        public Nullable<decimal> PROMAYOR { get; set; }
    }
    #endregion

    #region Encabezado dahsboard ventas
    public class vwventasweb
    {
        public string CO { get; set; }
        public string DOCUMENTO { get; set; }
        public string ZONA { get; set; }
        public string ASESOR { get; set; }
        public string IDENTIFICACION { get; set; }
        public string CLIENTE { get; set; }
        public int PERIODO { get; set; }
        public Nullable<int> FECHA { get; set; }
        public Nullable<decimal> TOTALC { get; set; }
        public Nullable<decimal> CANT { get; set; }
    }
    #endregion

    #region Encabezado dahsboard inventario
    public class monitorinventario
    {
        public decimal Cantidad { get; set; }
        public string Id_Bodega { get; set; }
        public Nullable<decimal> valor { get; set; }
    }
    #endregion

    #region Lista De Asesores
    public class ListaDeAsesores
    {
        public string Vendedor { get; set; }
    }
    #endregion

    #region Costo Total Inv
    public class CostoTotInv
    {

        public Nullable<decimal> valorT { get; set; }

    }

    #endregion

    #region Valor Mes Fallabella
    public class ValorMesFalabella
    {
        public Nullable<long> ROWID { get; set; }
        public Nullable<int> VALOR_MES { get; set; }
    }
    #endregion

    #region Month
    public class Month
    {
        public int Mes1 { get; set; }

        public int Fechas { get; set; }
    }
    #endregion

    #region Mis Mercaderistas
    public class MisMercaderistasModel
    {
        public int? PERIODO { get; set; }
        public string ID_MERCADERISTA { get; set; }
        public string MERCADERISTA { get; set; }
        public string CLIENTE { get; set; }
        public string DIRECCION { get; set; }
        public decimal? PRESUPUESTO { get; set; }
        public decimal? VENTAS { get; set; }
        public int cantidad { get; set; }
        public List<Models.BI_REYMON.Sp_ReporteCumpPunto_Result> listaDetalle { get; set; }
    }
    #endregion

    #region PTO Por Cliente

    public class PresupuestoModel
    {
        public string Vendedor { get; set; }
        public int Id { get; set; }
        public string IdFiltro { get; set; }
        public decimal VentasAnt { get; set; }
        public decimal Presupuesto1 { get; set; }
        public decimal Pedido { get; set; }
        public decimal Ventas { get; set; }
    }

    #endregion

}