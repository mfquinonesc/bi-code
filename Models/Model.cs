using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Entity;
using System.Linq;

namespace BI_REYMON.Models
{
    public class UsersContext : DbContext
    {
        public UsersContext()
          : base("name=BI_REYMONEntities")
        {
        }
    }
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Nombre de Usuario")]
        public string NombreUsuario { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contraseña { get; set; }
    }
    public class RecuperarCuentaModel
    {
        [Required(ErrorMessage = "Falta correo electronico !")]
        [Display(Name = "Correo Electronico")]
        [EmailAddress(ErrorMessage = "No es un correo electronico valido.")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
    }
    static class MenuFecha
    {
        public static Models.BI_REYMON.Menu Menu(string Metodo)
        {
            Models.BI_REYMON.BI_REYMONEntities DB = new Models.BI_REYMON.BI_REYMONEntities();

            Models.BI_REYMON.Menu Fecha = (from f in DB.Menu
                                           where f.Metodo == Metodo
                                           select f).FirstOrDefault();
            return Fecha;
        }
    }
    public class Falabella
    {
        public int Id { get; set; }
        public decimal? Valor { get; set; }
        public Falabella(int o, decimal? v)
        {
            Id = o;
            Valor = v;
        }
    }
    public class Devolucion
    {
        public int Cantidad { get; set; }
        public decimal? Valor { get; set; }

        public int Periodo { get; set; }

        public Devolucion(int c, decimal? v, int p)
        {
            Cantidad = c;
            Valor = v;
            Periodo = p;
        }
    }
    public class EstadoSendMail
    {
        public bool Estado { get; set; }
        public string Mensaje { get; set; }
    }
    public class Asesor
    {
        public string IdAsesor { get; set; }
        public string Name_Asesor { get; set; }

    }
    public class Zona
    {
        public string NomZona { get; set; }
        public string IdZona { get; set; }
    }
    public class Mercaderista
    {
        public string Id_Mer { get; set; }
        public string Nombre { get; set; }
    }
    public class Cliente
    {
        public string Id_Cliente { get; set; }
        public string Nombre_Cliente { get; set; }

    }
    public class Cliente2
    {
        public int idinit { get; set; }
        public string Label { get; set; }
    }
    public class Sucursal
    {
        public string Id_Sucu { get; set; }
        public string Sucu { get; set; }

    }
    public class Direccion
    {
        public string direccion { get; set; }
        public string Depto { get; set; }
        public string Ciudad { get; set; }
        public int? Punto { get; set; }




    }

}