using BI_REYMON.Models;
using BI_REYMON.Models.BI_REYMON;
using BI_REYMON.Utilidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BI_REYMON.Controllers
{
    public class CuentaController : Controller
    {
        public BI_REYMONEntities Db = new BI_REYMONEntities();

        #region Login

        private bool ValidateLogin(string username, string passwd)
        {

            string con = "Reymon";
            string passw1 = Seguridad.Encriptar(con);
            string passw2 = Seguridad.Encriptar(passwd);

            if (passw2 == passw1)
            {
                passw2 = "";
            }

            //Comentar la Table Parametro Y RolMenu...y a su vez Menu, Modulo, Rol y Usuario dentro el Rol de WMS al Mapear el ORM.
            //Ruta para Comentar BdWMS.Context.cs y sus public partial class, para evitar Ambiguedad.
            Models.BI_REYMON.Usuario User = Db.Usuario.FirstOrDefault((Models.BI_REYMON.Usuario f) => f.NombreUsuario == username && f.Contraseña == passw2);

            ///*VER CONTRASEÑA DEBUGGEAR*/

            //string passwordDesifrar = "SgBkAGYAZABjACsANwA2AA==";
            //string contraseña = Seguridad.DesEncriptar(passwordDesifrar);

            List<Models.BI_REYMON.Rol> RolVerif = new List<Models.BI_REYMON.Rol>();
            List<Tipo> ModulosMenu = new List<Tipo>();
            List<Models.BI_REYMON.Menu> MenuUsuario = new List<Models.BI_REYMON.Menu>();
            base.ViewBag.ser = MenuUsuario;

            if (User != null)
            {
                if (User.Rol.Nombre.ToUpper() != "ADMINISTRADOR")
                {
                    List<Models.BI_REYMON.RolMenu> menuxRol = (from f in Db.RolMenu
                                                               where (int?)f.Rol.RowID == User.RolID && f.Menu.Activo == (bool?)true && f.Activo == (bool?)true
                                                               select f).ToList();
                    foreach (Models.BI_REYMON.RolMenu item in menuxRol)
                    {
                        MenuUsuario.Add(item.Menu);
                        if ((from f in ModulosMenu
                             where f.RowID == item.Menu.Tipo.RowID
                             select f).Count() == 0)
                        {
                            ModulosMenu.Add(item.Menu.Tipo);
                        }
                    }
                    RolVerif = (from f in Db.Rol
                                where f.RowID == User.RolID
                                select f).ToList();
                }
                else
                {
                    ModulosMenu = (from f in Db.Tipo
                                   where f.Agrupacion.Nombre == "TipoMenu"
                                   select f).ToList();
                    MenuUsuario = (from f in Db.Menu
                                   where f.Activo == (bool?)true
                                   select f).ToList();
                    RolVerif = (from f in Db.Rol
                                where f.Nombre.ToUpper() == "ADMINISTRADOR"
                                select f).ToList();
                }
                base.Session["curUser"] = User;
                base.Session["rolUser"] = RolVerif;
                base.ViewBag.Rol = RolVerif;
                base.Session["Modulo"] = ModulosMenu;
                base.Session["Menu"] = MenuUsuario;
                return true;
            }


            return false;

        }

        public ActionResult Login(int? Ind)
        {
            ViewBag.ind = Ind == null ? 0 : Ind;
            if (base.Session["curUser"] != null)
            {
                if (((((Models.BI_REYMON.Usuario)Session["curUser"])).RolID).ToString() == "23")
                {
                    return RedirectToAction("IndexWeb", "PaginaWeb");
                }
                else if (((((Models.BI_REYMON.Usuario)Session["curUser"])).RolID).ToString() != "21")
                {
                    return RedirectToAction("Index", "Inicio");
                }
                else
                {
                    return RedirectToAction("InicioCliente", "Inicio");
                }
            }
            base.Session.Clear();
            base.Session.RemoveAll();
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            String contraseña = "Reymon";
            DateTime? fechaMod = DateTime.Now;
            DateTime? Fecha_actual = DateTime.Now;
            if (ValidateLogin(model.NombreUsuario, model.Contraseña))
            {
                fechaMod = Db.Usuario.Where(f => f.NombreUsuario == model.NombreUsuario).FirstOrDefault().fechaModificacion != null ? Db.Usuario.Where(f => f.NombreUsuario == model.NombreUsuario).FirstOrDefault().fechaModificacion : DateTime.Now;
            }

            DateTime fecha = DateTime.Now.Date.AddDays(-60);
            if (fechaMod <= fecha)
            {

                Models.BI_REYMON.Usuario usu = Db.Usuario.Where(f => f.NombreUsuario == model.NombreUsuario).FirstOrDefault();
                if (usu.Contraseña != "" && usu.fechaModificacion == usu.FechaActualizacion || usu.Contraseña != "")
                {
                    usu.fechaModificacion = Fecha_actual;
                    usu.FechaActualizacion = usu.fechaModificacion;
                    usu.Contraseña = BI_REYMON.Seguridad.Encriptar(contraseña);
                    Db.SaveChanges();
                }
                return RedirectToAction("Contraseña_expirada", 1);
            }
            else
            {
                if (base.ModelState.IsValid)
                {
                    if (ValidateLogin(model.NombreUsuario, model.Contraseña))
                    {




                        List<Objeto> nombre = (from f in Db.Usuario
                                               where f.NombreUsuario == model.NombreUsuario
                                               select new BI_REYMON.Utilidades.Objeto
                                               {
                                                   Label = f.Nombre + "   " + f.Apellido,
                                                   idint2 = f.RolID
                                               }).ToList();




                        List<Objeto> nombreRol = new List<Objeto>();
                        foreach (Objeto reg in nombre)
                        {
                            nombreRol = (from f in Db.Rol
                                         where f.RowID == reg.idint2
                                         select new BI_REYMON.Utilidades.Objeto
                                         {
                                             Label = f.Nombre
                                         }).ToList();
                        }
                        ViewBag.nombre = nombre;
                        ViewBag.nombreRol = nombreRol;
                        string nombree = "";
                        string nombreRolInicio = "";
                        foreach (BI_REYMON.Utilidades.Objeto f in ViewBag.nombre)
                        {
                            nombree = f.Label;
                        }
                        foreach (BI_REYMON.Utilidades.Objeto f in ViewBag.nombreRol)
                        {
                            nombreRolInicio = f.Label;
                        }

                        if (nombreRolInicio.ToUpper() == "MERCADEO")
                        {
                            return RedirectToAction("IndexWeb", "PaginaWeb");
                        }
                        else
                        {
                            return RedirectToAction("Index", "Inicio");
                        }
                    }
                    base.ModelState.AddModelError("", "El usuario o la contraseña ingresados son incorrectos.");
                }
                return View();
            }
        }

        public ActionResult Contraseña_expirada()
        {
            return View();
        }

        public ActionResult LoginOut(string usuario, string password)
        {
            if (ValidateLogin(usuario, password))
            {
                return RedirectToAction("Index", "Inicio");
            }
            return RedirectToAction("Login", "Cuenta");
        }

        public ActionResult LimpiarSession()
        {
            base.Session.Clear();
            base.Session.RemoveAll();
            return RedirectToAction("Login", "Cuenta");
        }

        #endregion

        #region CambiarContraseña

        [CheckSessionOut]
        public ActionResult CambioContraseña()
        {
            return View();
        }

        public JsonResult ValidarContraseñaActual(string ContraseñaActual)
        {

            JsonResult jsonResult = new JsonResult();
            ViewBag.ValoresSesion = Session["curUser"];
            bool Boleano = true;

            string nombre = ViewBag.ValoresSesion.Nombre;

            ContraseñaActual = BI_REYMON.Seguridad.Encriptar(ContraseñaActual);
            List<Usuario> ContraseñaValidada = (from f in Db.Usuario
                                                where f.Contraseña == ContraseñaActual && f.Nombre == nombre
                                                select f).ToList();


            //Aqui tengo mi duda
            if (ContraseñaValidada.Count > 0)
            {
                Boleano = false;
            }
            else
            {
                Boleano = true;
            }

            string InputHidden = "<input type='hidden' id='Validacion' value='" + Boleano + "'>";

            jsonResult.Data = new
            {
                success = true,
                Validacion = InputHidden,
                MaxJsonLength = 86753090


            };

            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;
        }

        public JsonResult CambiarContraseña(string nuevaContraseña)
        {
            JsonResult jsonResult = new JsonResult();
            ViewBag.ValoresSesion = Session["curUser"];

            int RowID = ViewBag.ValoresSesion.RowID;

            var query = (from f in Db.Usuario
                         where f.RowID == RowID
                         select f);
            foreach (Usuario usu in query)
            {
                usu.Contraseña = BI_REYMON.Seguridad.Encriptar(nuevaContraseña);
            }
            try
            {
                Db.SaveChanges();
            }
            catch (Exception)
            {

            }

            jsonResult.Data = new
            {
                success = true,
                MaxJsonLength = 86753090

            };

            jsonResult.MaxJsonLength = 86753090;
            jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
            return jsonResult;
        }

        #endregion

        #region RecuperarContraseña
        public ActionResult Recuperarclave()
        {
            return View();
        }

        [HttpPost]
        public string RecuperarClave(string email)
        {
            Models.BI_REYMON.Usuario usuario = Db.Usuario.Where(f => f.Correo.Trim() == email.Trim()).FirstOrDefault();
            if (usuario == null)
            {
                return "No existe usuario registrado con el email indicado";
            }
            else
            {
                try
                {
                    string nueva_clave = UtilTool.ClaveRandomString(8);
                    usuario.Contraseña = Seguridad.Encriptar(nueva_clave);
                    usuario.fechaModificacion = DateTime.Now;
                    usuario.FechaActualizacion = DateTime.Now;
                    usuario.ind_cambiarClave = true;
                    Db.SaveChanges();
                    EnvioCorreos.EnviarMail_Recuperacion(usuario, nueva_clave);
                    return "OK";
                }
                catch (Exception e)
                {
                    return "Error" + e;
                }
            }
        }

        public ActionResult CloseSession()
        {
            ResetCurSession();
            return RedirectToAction("Login", "Cuenta");
        }

        private void ResetCurSession()
        {
            Session.Clear();
            Session.RemoveAll();
        }

        #endregion

        #region Editar Perfil

        [CheckSessionOut]
        public ActionResult EditarPerfil(int? rowid)
        {
            Models.BI_REYMON.Usuario obj = new Models.BI_REYMON.Usuario();

            obj = (from f in Db.Usuario
                   where (int?)f.RowID == rowid
                   select f).FirstOrDefault();
            base.ViewBag.listaRol = (from f in Db.Rol
                                     where f.Activo == (bool?)true
                                     select f).ToList();
            return View(obj);
        }

        [HttpPost]
        [CheckSessionOut]
        public ActionResult ActualizarDatos()
        {
            Models.BI_REYMON.Usuario obj = new Models.BI_REYMON.Usuario();
            ViewBag.ValoresSesion = Session["curUser"];
            int row = ViewBag.ValoresSesion.RowID;

            string Usuario = base.Request.Params["usuario"];
            string Nombre = base.Request.Params["nombre"];
            string Apellido = base.Request.Params["apellido"];
            string Correo = base.Request.Params["correo"];

            obj = (from f in Db.Usuario
                   where f.RowID == row
                   select f).FirstOrDefault();

            obj.NombreUsuario = Usuario;
            obj.Nombre = Nombre;
            obj.Apellido = Apellido;
            obj.Correo = Correo;
            obj.FechaActualizacion = DateTime.Now;
            obj.UsuarioActualizacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
            Db.SaveChanges();
            base.Session.Clear();
            base.Session.RemoveAll();
            return RedirectToAction("Login", "Cuenta");
        }

        #endregion

    }

}
