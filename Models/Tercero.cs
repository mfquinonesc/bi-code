
using System;
using System.ComponentModel;
using System.Data.Linq.Mapping;

namespace BI_REYMON.Models
{
    [Table(Name = "Erp.Tercero")]
    public class Tercero : INotifyPropertyChanging, INotifyPropertyChanged
    {
        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(string.Empty);
        private int _RowID;
        private int? _RowIDERP;
        private string _Identificacion;
        private int? _TipoIdentificacion;
        private string _RazonSocial;
        private string _NombreComercial;
        private short? _Vendedor;
        private short? _Cliente;
        private short? _Proveedor;
        private short? _Accionista;
        private string _CodigoVendedorERP;
        private int? _ContactoERPID;
        private bool? _Activo;
        private DateTime _FechaCreacion;
        private string _UsuarioCreacion;
        private DateTime? _FechaModificacion;
        private string _UsuarioModificacion;
        private short? _Planificador;

        [Column(Storage = "_RowID", AutoSync = AutoSync.OnInsert, DbType = "Int NOT NULL IDENTITY", IsPrimaryKey = true, IsDbGenerated = true)]
        public int RowID
        {
            get => this._RowID;
            set
            {
                if (this._RowID == value)
                    return;
                this.SendPropertyChanging();
                this._RowID = value;
                this.SendPropertyChanged(nameof(RowID));
            }
        }

        [Column(Storage = "_RowIDERP", DbType = "Int")]
        public int? RowIDERP
        {
            get => this._RowIDERP;
            set
            {
                int? rowIderp = this._RowIDERP;
                int? nullable = value;
                if ((rowIderp.GetValueOrDefault() == nullable.GetValueOrDefault() ? (rowIderp.HasValue != nullable.HasValue ? 1 : 0) : 1) == 0)
                    return;
                this.SendPropertyChanging();
                this._RowIDERP = value;
                this.SendPropertyChanged(nameof(RowIDERP));
            }
        }

        [Column(Storage = "_Identificacion", DbType = "VarChar(25)")]
        public string Identificacion
        {
            get => this._Identificacion;
            set
            {
                if (!(this._Identificacion != value))
                    return;
                this.SendPropertyChanging();
                this._Identificacion = value;
                this.SendPropertyChanged(nameof(Identificacion));
            }
        }

        [Column(Storage = "_TipoIdentificacion", DbType = "Int")]
        public int? TipoIdentificacion
        {
            get => this._TipoIdentificacion;
            set
            {
                int? tipoIdentificacion = this._TipoIdentificacion;
                int? nullable = value;
                if ((tipoIdentificacion.GetValueOrDefault() == nullable.GetValueOrDefault() ? (tipoIdentificacion.HasValue != nullable.HasValue ? 1 : 0) : 1) == 0)
                    return;
                this.SendPropertyChanging();
                this._TipoIdentificacion = value;
                this.SendPropertyChanged(nameof(TipoIdentificacion));
            }
        }

        [Column(Storage = "_RazonSocial", DbType = "VarChar(500)")]
        public string RazonSocial
        {
            get => this._RazonSocial;
            set
            {
                if (!(this._RazonSocial != value))
                    return;
                this.SendPropertyChanging();
                this._RazonSocial = value;
                this.SendPropertyChanged(nameof(RazonSocial));
            }
        }

        [Column(Storage = "_NombreComercial", DbType = "VarChar(500)")]
        public string NombreComercial
        {
            get => this._NombreComercial;
            set
            {
                if (!(this._NombreComercial != value))
                    return;
                this.SendPropertyChanging();
                this._NombreComercial = value;
                this.SendPropertyChanged(nameof(NombreComercial));
            }
        }

        [Column(Storage = "_Vendedor", DbType = "SmallInt")]
        public short? Vendedor
        {
            get => this._Vendedor;
            set
            {
                short? vendedor = this._Vendedor;
                int? nullable1 = vendedor.HasValue ? new int?((int)vendedor.GetValueOrDefault()) : new int?();
                short? nullable2 = value;
                int? nullable3 = nullable2.HasValue ? new int?((int)nullable2.GetValueOrDefault()) : new int?();
                if ((nullable1.GetValueOrDefault() == nullable3.GetValueOrDefault() ? (nullable1.HasValue != nullable3.HasValue ? 1 : 0) : 1) == 0)
                    return;
                this.SendPropertyChanging();
                this._Vendedor = value;
                this.SendPropertyChanged(nameof(Vendedor));
            }
        }

        [Column(Storage = "_Cliente", DbType = "SmallInt")]
        public short? Cliente
        {
            get => this._Cliente;
            set
            {
                short? cliente = this._Cliente;
                int? nullable1 = cliente.HasValue ? new int?((int)cliente.GetValueOrDefault()) : new int?();
                short? nullable2 = value;
                int? nullable3 = nullable2.HasValue ? new int?((int)nullable2.GetValueOrDefault()) : new int?();
                if ((nullable1.GetValueOrDefault() == nullable3.GetValueOrDefault() ? (nullable1.HasValue != nullable3.HasValue ? 1 : 0) : 1) == 0)
                    return;
                this.SendPropertyChanging();
                this._Cliente = value;
                this.SendPropertyChanged(nameof(Cliente));
            }
        }

        [Column(Storage = "_Proveedor", DbType = "SmallInt")]
        public short? Proveedor
        {
            get => this._Proveedor;
            set
            {
                short? proveedor = this._Proveedor;
                int? nullable1 = proveedor.HasValue ? new int?((int)proveedor.GetValueOrDefault()) : new int?();
                short? nullable2 = value;
                int? nullable3 = nullable2.HasValue ? new int?((int)nullable2.GetValueOrDefault()) : new int?();
                if ((nullable1.GetValueOrDefault() == nullable3.GetValueOrDefault() ? (nullable1.HasValue != nullable3.HasValue ? 1 : 0) : 1) == 0)
                    return;
                this.SendPropertyChanging();
                this._Proveedor = value;
                this.SendPropertyChanged(nameof(Proveedor));
            }
        }

        [Column(Storage = "_Accionista", DbType = "SmallInt")]
        public short? Accionista
        {
            get => this._Accionista;
            set
            {
                short? accionista = this._Accionista;
                int? nullable1 = accionista.HasValue ? new int?((int)accionista.GetValueOrDefault()) : new int?();
                short? nullable2 = value;
                int? nullable3 = nullable2.HasValue ? new int?((int)nullable2.GetValueOrDefault()) : new int?();
                if ((nullable1.GetValueOrDefault() == nullable3.GetValueOrDefault() ? (nullable1.HasValue != nullable3.HasValue ? 1 : 0) : 1) == 0)
                    return;
                this.SendPropertyChanging();
                this._Accionista = value;
                this.SendPropertyChanged(nameof(Accionista));
            }
        }

        [Column(Storage = "_CodigoVendedorERP", DbType = "VarChar(25)")]
        public string CodigoVendedorERP
        {
            get => this._CodigoVendedorERP;
            set
            {
                if (!(this._CodigoVendedorERP != value))
                    return;
                this.SendPropertyChanging();
                this._CodigoVendedorERP = value;
                this.SendPropertyChanged(nameof(CodigoVendedorERP));
            }
        }

        [Column(Storage = "_ContactoERPID", DbType = "Int")]
        public int? ContactoERPID
        {
            get => this._ContactoERPID;

        }

        [Column(Storage = "_Activo", DbType = "Bit")]
        public bool? Activo
        {
            get => this._Activo;
            set
            {
                bool? activo = this._Activo;
                bool? nullable = value;
                if ((activo.GetValueOrDefault() == nullable.GetValueOrDefault() ? (activo.HasValue != nullable.HasValue ? 1 : 0) : 1) == 0)
                    return;
                this.SendPropertyChanging();
                this._Activo = value;
                this.SendPropertyChanged(nameof(Activo));
            }
        }

        [Column(Storage = "_FechaCreacion", DbType = "Date NOT NULL")]
        public DateTime FechaCreacion
        {
            get => this._FechaCreacion;
            set
            {
                if (!(this._FechaCreacion != value))
                    return;
                this.SendPropertyChanging();
                this._FechaCreacion = value;
                this.SendPropertyChanged(nameof(FechaCreacion));
            }
        }

        [Column(Storage = "_UsuarioCreacion", DbType = "VarChar(50) NOT NULL", CanBeNull = false)]
        public string UsuarioCreacion
        {
            get => this._UsuarioCreacion;
            set
            {
                if (!(this._UsuarioCreacion != value))
                    return;
                this.SendPropertyChanging();
                this._UsuarioCreacion = value;
                this.SendPropertyChanged(nameof(UsuarioCreacion));
            }
        }

        [Column(Storage = "_FechaModificacion", DbType = "Date")]
        public DateTime? FechaModificacion
        {
            get => this._FechaModificacion;
            set
            {
                DateTime? fechaModificacion = this._FechaModificacion;
                DateTime? nullable = value;
                if ((fechaModificacion.HasValue == nullable.HasValue ? (fechaModificacion.HasValue ? (fechaModificacion.GetValueOrDefault() != nullable.GetValueOrDefault() ? 1 : 0) : 0) : 1) == 0)
                    return;
                this.SendPropertyChanging();
                this._FechaModificacion = value;
                this.SendPropertyChanged(nameof(FechaModificacion));
            }
        }

        [Column(Storage = "_UsuarioModificacion", DbType = "VarChar(50)")]
        public string UsuarioModificacion
        {
            get => this._UsuarioModificacion;
            set
            {
                if (!(this._UsuarioModificacion != value))
                    return;
                this.SendPropertyChanging();
                this._UsuarioModificacion = value;
                this.SendPropertyChanged(nameof(UsuarioModificacion));
            }
        }

        [Column(Storage = "_Planificador", DbType = "SmallInt")]
        public short? Planificador
        {
            get => this._Planificador;
            set
            {
                short? planificador = this._Planificador;
                int? nullable1 = planificador.HasValue ? new int?((int)planificador.GetValueOrDefault()) : new int?();
                short? nullable2 = value;
                int? nullable3 = nullable2.HasValue ? new int?((int)nullable2.GetValueOrDefault()) : new int?();
                if ((nullable1.GetValueOrDefault() == nullable3.GetValueOrDefault() ? (nullable1.HasValue != nullable3.HasValue ? 1 : 0) : 1) == 0)
                    return;
                this.SendPropertyChanging();
                this._Planificador = value;
                this.SendPropertyChanged(nameof(Planificador));
            }
        }

        public event PropertyChangingEventHandler PropertyChanging;

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void SendPropertyChanging()
        {
            if (this.PropertyChanging == null)
                return;
            this.PropertyChanging((object)this, Tercero.emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged == null)
                return;
            this.PropertyChanged((object)this, new PropertyChangedEventArgs(propertyName));
        }


    }
}
