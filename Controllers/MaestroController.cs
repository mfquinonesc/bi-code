using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace BI_REYMON.Controllers
{
    public class MaestroController : Controller
    {
        public Models.BI_REYMON.BI_REYMONEntities Db = new Models.BI_REYMON.BI_REYMONEntities();
        [CheckSessionOut]
        public ActionResult Permiso(int? RowID)
        {
            if (!RowID.HasValue)
            {
                return ListaRol();
            }
            if (base.Request.Params["oper"] == "add")
            {
                Models.BI_REYMON.RolMenu newrol_user = new Models.BI_REYMON.RolMenu();
                newrol_user.MenuID = int.Parse(base.Request.Params["MenuID"]);
                newrol_user.RolID = RowID.Value;
                newrol_user.Activo = true;
                newrol_user.FechaCreacion = DateTime.Now;
                newrol_user.UsuarioCreacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
                Db.RolMenu.Add(newrol_user);
                Db.SaveChanges();
            }
            if (base.Request.Params["oper"] == "delete")
            {
                try
                {
                    int MenuID = int.Parse(base.Request.Params["MenuID"]);
                    Models.BI_REYMON.RolMenu ru = Db.RolMenu.FirstOrDefault((Models.BI_REYMON.RolMenu f) => f.RolID == (int?)RowID.Value && f.MenuID == (int?)MenuID);
                    if (ru != null)
                    {
                        Db.RolMenu.Remove(ru);
                        Db.SaveChanges();
                    }
                }
                catch (Exception)
                {
                }
            }
            Models.BI_REYMON.Rol ROL = Db.Rol.FirstOrDefault((Models.BI_REYMON.Rol f) => (int?)f.RowID == RowID);
            List<Models.BI_REYMON.RolMenu> MenusDelRol = (from f in Db.RolMenu
                                                          where f.RolID == (int?)ROL.RowID
                                                          select f).ToList();
            List<Models.BI_REYMON.Menu> MenusDisponibles = new List<Models.BI_REYMON.Menu>();
            foreach (Models.BI_REYMON.Menu curMenu in (IEnumerable<Models.BI_REYMON.Menu>)Db.Menu)
            {
                if (!MenusDelRol.Any((Models.BI_REYMON.RolMenu f) => f.MenuID == curMenu.RowID))
                {
                    MenusDisponibles.Add(curMenu);
                }
            }
            base.ViewBag.Rol = ROL;
            base.ViewBag.listaRol = MenusDelRol;
            base.ViewBag.listaDisponible = MenusDisponibles;
            return View();
        }

        [CheckSessionOut]
        public ActionResult ListaRol()
        {
            base.ViewBag.lista = Db.Rol;
            List<Models.BI_REYMON.Menu> menu = (from f in Db.Menu
                                                where f.Metodo == "listaRol"
                                                select f).ToList();
            ViewBag.me = menu;
            base.ViewBag.lista = Db.Rol;
            return View();
        }

        [CheckSessionOut]
        public ActionResult Rol(int? rowid)
        {
            Models.BI_REYMON.Rol obj = new Models.BI_REYMON.Rol();
            if (rowid.HasValue && rowid > 0)
            {
                obj = (from f in Db.Rol
                       where (int?)f.RowID == rowid
                       select f).FirstOrDefault();
            }
            base.ViewBag.listaRol = (from f in Db.Rol
                                     where f.Activo == (bool?)true
                                     select f).ToList();
            return View(obj);
        }

        [HttpPost]
        [CheckSessionOut]
        public JsonResult GuardarRol()
        {
            Models.BI_REYMON.Rol obj = new Models.BI_REYMON.Rol();
            if (base.Request.Params["rowid"] != null && base.Request.Params["rowid"] != "0")
            {
                int row = int.Parse(base.Request.Params["rowid"]);
                obj = (from f in Db.Rol
                       where f.RowID == row
                       select f).FirstOrDefault();
            }
            obj.Nombre = base.Request.Params["nombre"];
            obj.Descripcion = base.Request.Params["descripcion"];
            if (obj.RowID == 0)
            {
                obj.Activo = true;
                obj.FechaCreacion = DateTime.Now;
                obj.UsuarioCreacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
                Db.Rol.Add(obj);
            }
            else
            {
                obj.FechaActualizacion = DateTime.Now;
                obj.UsuarioActualizacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
            }
            Db.SaveChanges();
            return Json(obj.RowID.ToString());
        }

        [CheckSessionOut]
        public ActionResult ListaUsuario()
        {
            base.ViewBag.lista = Db.Usuario;
            List<Models.BI_REYMON.Menu> menu = (from f in Db.Menu
                                                where f.Metodo == "lista"
                                                select f).ToList();
            ViewBag.me = menu;
            return View();
        }

        [CheckSessionOut]
        public ActionResult Usuario(int? rowid)
        {
            Models.BI_REYMON.Usuario obj = new Models.BI_REYMON.Usuario();
            if (rowid.HasValue && rowid > 0)
            {
                obj = (from f in Db.Usuario
                       where (int?)f.RowID == rowid
                       select f).FirstOrDefault();
            }
            base.ViewBag.listaRol = (from f in Db.Rol
                                     where f.Activo == (bool?)true
                                     select f).ToList();
            return View(obj);
        }

        [HttpPost]
        [CheckSessionOut]
        public JsonResult GuardarUsuario()
        {

            Models.BI_REYMON.Usuario obj = new Models.BI_REYMON.Usuario();
            if (base.Request.Params["rowid"] != null && base.Request.Params["rowid"] != "0")
            {
                int row = int.Parse(base.Request.Params["rowid"]);
                obj = (from f in Db.Usuario
                       where f.RowID == row
                       select f).FirstOrDefault();
            }
            obj.NombreUsuario = base.Request.Params["usuario"];

            string login_pass = Request.Params["contraseña"];
            //par que usar hash si se vuelve a tomar la clave como si nada
            //MD5 md5 = MD5.Create();
            //byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(login_pass);      
            //byte[] hash = md5.ComputeHash(inputBytes);        
            //login_pass = BitConverter.ToString(hash).Replace("-", "").ToLower();

            if (!string.IsNullOrEmpty(login_pass))
            {

                obj.Contraseña = BI_REYMON.Seguridad.Encriptar(Request.Params["contraseña"]);
            }
            obj.Correo = base.Request.Params["correo"];
            obj.Identificacion = int.Parse(base.Request.Params["identificacion"]);
            obj.Nombre = base.Request.Params["nombre"];
            obj.Apellido = base.Request.Params["apellido"];
            obj.RolID = int.Parse(base.Request.Params["rol"]);
            if (obj.RowID == 0)
            {
                obj.Activo = true;
                obj.FechaCreacion = DateTime.Now;
                obj.UsuarioCreacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
                Db.Usuario.Add(obj);
            }
            else
            {
                obj.FechaActualizacion = DateTime.Now;
                obj.UsuarioActualizacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
            }
            Db.SaveChanges();
            return Json(obj.RowID.ToString());
        }

        [CheckSessionOut]
        public ActionResult ListaTipo()
        {
            base.ViewBag.lista = Db.Tipo;
            List<Models.BI_REYMON.Menu> menu = (from f in Db.Menu
                                                where f.Metodo == "listatipo"
                                                select f).ToList();
            ViewBag.me = menu;
            return View();
        }

        [CheckSessionOut]
        public ActionResult Tipo(int? rowid)
        {
            Models.BI_REYMON.Tipo obj = new Models.BI_REYMON.Tipo();
            if (rowid.HasValue && rowid > 0)
            {
                obj = (from f in Db.Tipo
                       where (int?)f.RowID == rowid
                       select f).FirstOrDefault();
            }
            base.ViewBag.listaAgrupacion = (from f in Db.Agrupacion
                                            where f.Activo == (bool?)true
                                            select f).ToList();
            return View(obj);
        }

        [HttpPost]
        public JsonResult GuardarTipo()
        {
            Models.BI_REYMON.Tipo obj = new Models.BI_REYMON.Tipo();
            if (base.Request.Params["rowid"] != null && base.Request.Params["rowid"] != "0")
            {
                int row = int.Parse(base.Request.Params["rowid"]);
                obj = (from f in Db.Tipo
                       where f.RowID == row
                       select f).FirstOrDefault();
            }
            obj.Nombre = base.Request.Params["nombre"];
            obj.Codigo = base.Request.Params["nombre"].ToUpper();
            obj.Descripcion = base.Request.Params["descripcion"];
            obj.AgrupacionID = int.Parse(base.Request.Params["agrupacionID"]);
            if (obj.RowID == 0)
            {
                obj.Activo = true;
                obj.FechaCreacion = DateTime.Now;
                obj.UsuarioCreacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
                Db.Tipo.Add(obj);
            }
            else
            {
                obj.FechaActualizacion = DateTime.Now;
                obj.UsuarioActualizacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
            }
            Db.SaveChanges();
            return Json(obj.RowID.ToString());
        }

        [CheckSessionOut]
        public ActionResult ListaMenu()
        {
            base.ViewBag.lista = Db.Menu;
            List<Models.BI_REYMON.Menu> menu = (from f in Db.Menu
                                                where f.Metodo == "listatipo"
                                                select f).ToList();
            ViewBag.me = menu;
            return View();
        }

        [CheckSessionOut]
        public ActionResult Menu(int? rowid)
        {
            Models.BI_REYMON.Menu obj = new Models.BI_REYMON.Menu();
            if (rowid.HasValue && rowid > 0)
            {
                obj = (from f in Db.Menu
                       where (int?)f.RowID == rowid
                       select f).FirstOrDefault();
            }
            base.ViewBag.listaTipo = (from f in Db.Tipo
                                      where f.Activo == (bool?)true
                                      select f).ToList();
            return View(obj);
        }

        [HttpPost]
        public JsonResult GuardarMenu()
        {
            Models.BI_REYMON.Menu obj = new Models.BI_REYMON.Menu();
            if (base.Request.Params["rowid"] != null && base.Request.Params["rowid"] != "0")
            {
                int row = int.Parse(base.Request.Params["rowid"]);
                obj = (from f in Db.Menu
                       where f.RowID == row
                       select f).FirstOrDefault();
            }
            obj.Nombre = base.Request.Params["nombre"];
            obj.Descripcion = base.Request.Params["descripcion"];
            obj.Controlador = base.Request.Params["controlador"];
            obj.Metodo = base.Request.Params["metodo"];
            obj.Imagen = base.Request.Params["imagen"];
            obj.TipoMenuID = int.Parse(base.Request.Params["tipoMenuID"]);
            if (obj.RowID == 0)
            {
                obj.Activo = true;
                obj.FechaCreacion = DateTime.Now;
                obj.CreadoPor = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
                Db.Menu.Add(obj);
            }
            else
            {
                obj.FechaModificacion = DateTime.Now;
                obj.ModificadoPor = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
            }
            Db.SaveChanges();
            return Json(obj.RowID.ToString());
        }

        [CheckSessionOut]
        public ActionResult ListaAgrupacion()
        {
            base.ViewBag.lista = Db.Agrupacion;
            List<Models.BI_REYMON.Menu> menu = (from f in Db.Menu
                                                where f.Metodo == "listatipo"
                                                select f).ToList();
            ViewBag.me = menu;
            return View();
        }

        [CheckSessionOut]
        public ActionResult Agrupacion(int? rowid)
        {
            Models.BI_REYMON.Agrupacion obj = new Models.BI_REYMON.Agrupacion();
            if (rowid.HasValue && rowid > 0)
            {
                obj = (from f in Db.Agrupacion
                       where (int?)f.RowID == rowid
                       select f).FirstOrDefault();
            }
            return View(obj);
        }

        [HttpPost]
        public JsonResult GuardarAgrupacion()
        {
            Models.BI_REYMON.Agrupacion obj = new Models.BI_REYMON.Agrupacion();
            if (base.Request.Params["rowid"] != null && base.Request.Params["rowid"] != "0")
            {
                int row = int.Parse(base.Request.Params["rowid"]);
                obj = (from f in Db.Agrupacion
                       where f.RowID == row
                       select f).FirstOrDefault();
            }
            obj.Nombre = base.Request.Params["nombre"];
            obj.Descripcion = base.Request.Params["descripcion"];
            if (obj.RowID == 0)
            {
                obj.Activo = true;
                obj.FechaCreacion = DateTime.Now;
                obj.UsuarioCreacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
                Db.Agrupacion.Add(obj);
            }
            else
            {
                obj.FechaActualizacion = DateTime.Now;
                obj.UsuarioActualizacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
            }
            Db.SaveChanges();
            return Json(obj.RowID.ToString());
        }

        [CheckSessionOut]
        public ActionResult ListadoCorreos()
        {
            base.ViewBag.ListadoCorreos = Db.Correos.ToList();
            base.ViewBag.ListadoPlantillas = (from f in Db.PlantillasCliente
                                              where f.Estado == true
                                              select f).Distinct().ToList();
            base.ViewBag.Plantilla = Db.Correos.FirstOrDefault().PlantillaID;
            return View();
        }

        public JsonResult GuardarDatos(string datos, string datos2, string Plantilla)
        {
            List<Models.BI_REYMON.Correos> Des = new List<Models.BI_REYMON.Correos>();
            string Resultado2 = "";
            try
            {
                JavaScriptSerializer js = new JavaScriptSerializer();
                int r = datos.Count();
                int s = datos2.Count();
                object obj = js.Deserialize<object>(datos2);
                IEnumerable enumerable = obj as IEnumerable;
                int id = 0;
                List<Models.BI_REYMON.Correos> lista = (from f in this.Db.Correos
                                                        where f.EnviarCorreo != (long?)0L
                                                        select f into o
                                                        orderby o.Nombre
                                                        select o).ToList();
                int con = lista.Count();
                foreach (KeyValuePair<string, object> keyValuePair in enumerable)
                {
                    id = int.Parse(keyValuePair.Key);
                    string value = keyValuePair.Value.ToString();
                    if (value == "True")
                    {
                        using (Models.BI_REYMON.BI_REYMONEntities rEYMONBIEntities = new Models.BI_REYMON.BI_REYMONEntities())
                        {
                            Models.BI_REYMON.Correos correos2 = (from f in rEYMONBIEntities.Correos
                                                                 where f.RowID == id
                                                                 select f).FirstOrDefault();
                            correos2.PlantillaID = Convert.ToInt32(Plantilla);
                            correos2.EnviarCorreo = 1L;
                            correos2.FechaModificacion = DateTime.Now;
                            correos2.UsuarioModificacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
                            rEYMONBIEntities.SaveChanges();
                        }
                    }
                    else
                    {
                        using (Models.BI_REYMON.BI_REYMONEntities db = new Models.BI_REYMON.BI_REYMONEntities())
                        {
                            Models.BI_REYMON.Correos correos = (from f in Db.Correos
                                                                where f.RowID == id
                                                                select f).FirstOrDefault();
                            correos.PlantillaID = Convert.ToInt32(Plantilla);
                            correos.EnviarCorreo = 0L;
                            correos.FechaModificacion = DateTime.Now;
                            correos.UsuarioModificacion = ((Models.BI_REYMON.Usuario)base.Session["curUser"]).NombreUsuario;
                            Db.SaveChanges();
                            Db.SaveChanges();
                        }
                    }
                }
                Resultado2 = "ok";
            }
            catch (Exception e)
            {
                Resultado2 = (e.Message ?? "");
            }
            return Json(Resultado2, JsonRequestBehavior.AllowGet);
        }

        [CheckSessionOut]
        public ActionResult ListadoPlantillas()
        {
            List<Models.BI_REYMON.PlantillasCliente> Listado = Db.PlantillasCliente.Distinct().ToList();
            base.ViewBag.ListadoPlantillas = Listado;
            return View();
        }

        [CheckSessionOut]
        public ActionResult Plantilla(int? RowID)
        {
            Models.BI_REYMON.PlantillasCliente Pl = new Models.BI_REYMON.PlantillasCliente();
            if (RowID.HasValue && RowID != 0)
            {
                Pl = (from f in Db.PlantillasCliente
                      where (int?)f.RowID == RowID
                      select f).FirstOrDefault();
            }
            return View(Pl);
        }

        [CheckSessionOut]
        public JsonResult RutaArchivo()
        {
            string ruta = "";
            try
            {
                HttpPostedFileBase file = base.Request.Files[0];
                if (file != null && file.ContentLength > 0)
                {
                    string Guid_Img2 = Guid.NewGuid().ToString();
                    Guid_Img2 = Guid_Img2.Substring(1, 7);
                    string nombreArchivo = "Recurso_" + Guid_Img2.Trim() + Path.GetExtension(file.FileName);
                    ruta = "/Content/img/Recursos/" + nombreArchivo;
                    try
                    {
                        Directory.CreateDirectory(base.Server.MapPath("~/Content/img/Recursos"));
                    }
                    catch (Exception)
                    {
                    }
                    string path = Path.Combine(base.Server.MapPath("~/Content/img/Recursos"), nombreArchivo);
                    file.SaveAs(path);
                }
                if (string.IsNullOrEmpty(ruta))
                {
                    base.Response.StatusCode = 500;
                }
            }
            catch
            {
            }
            return Json(ruta, JsonRequestBehavior.AllowGet);
        }

        [ValidateInput(false)]
        [CheckSessionOut]
        public JsonResult Registrar_formatoCorreo(FormCollection formulario, int? rowid_formato, string ruta)
        {
            string mensaje = "";
            Models.BI_REYMON.PlantillasCliente ObjPlantillasCliente = new Models.BI_REYMON.PlantillasCliente();
            try
            {
                if (rowid_formato == 0)
                {
                    formulario = DeSerialize(formulario);
                    ObjPlantillasCliente.Asunto = formulario["AsuntoCorreo"];
                    ObjPlantillasCliente.Descripcion = formulario["DescCorreo"];
                    if (formulario["activo"] == null)
                    {
                        ObjPlantillasCliente.Estado = false;
                    }
                    else
                    {
                        ObjPlantillasCliente.Estado = true;
                    }
                    ObjPlantillasCliente.Encabezado = formulario["EncabCorreo"];
                    if ((!string.IsNullOrEmpty(ruta)) ? true : false)
                    {
                        ObjPlantillasCliente.ImagenFondo = ruta;
                    }
                    else
                    {
                        ObjPlantillasCliente.ImagenFondo = "";
                    }
                    ObjPlantillasCliente.URLPersonalizado = formulario["URLCorreo"];
                    ObjPlantillasCliente.PiePagina = formulario["PieCorreo"];
                    ObjPlantillasCliente.FechaCreacion = DateTime.Now;
                    ObjPlantillasCliente.UsuarioCreacion = ((Models.BI_REYMON.Usuario)base.Session["CurUser"]).NombreUsuario;
                    Db.PlantillasCliente.Add(ObjPlantillasCliente);
                    Db.SaveChanges();
                    mensaje = "Plantilla generada correctamente.";
                }
                else
                {
                    ObjPlantillasCliente = (from le in Db.PlantillasCliente
                                            where (int?)le.RowID == rowid_formato
                                            select le).FirstOrDefault();
                    formulario = DeSerialize(formulario);
                    ObjPlantillasCliente.Asunto = formulario["AsuntoCorreo"];
                    ObjPlantillasCliente.Descripcion = formulario["DescCorreo"];
                    if (formulario["activo"] == null)
                    {
                        ObjPlantillasCliente.Estado = false;
                    }
                    else
                    {
                        ObjPlantillasCliente.Estado = true;
                    }
                    ObjPlantillasCliente.Encabezado = formulario["EncabCorreo"];
                    if ((!string.IsNullOrEmpty(ruta)) ? true : false)
                    {
                        ObjPlantillasCliente.ImagenFondo = ruta;
                    }
                    else
                    {
                        ObjPlantillasCliente.ImagenFondo = "";
                    }
                    ObjPlantillasCliente.URLPersonalizado = formulario["URLCorreo"];
                    ObjPlantillasCliente.PiePagina = formulario["PieCorreo"];
                    ObjPlantillasCliente.FechaModificacion = DateTime.Now;
                    ObjPlantillasCliente.UsuarioModificacion = ((Models.BI_REYMON.Usuario)base.Session["CurUser"]).NombreUsuario;
                    Db.SaveChanges();
                    mensaje = "Se ha actualizado correctamente";
                }
            }
            catch (DbEntityValidationException e)
            {
                mensaje = "No se ha podido guardar los datos, error : " + e.Message;
                foreach (DbEntityValidationResult eve in e.EntityValidationErrors)
                {
                    Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    mensaje = mensaje + "Entity of type " + eve.Entry.Entity.GetType().Name + " in state " + eve.Entry.State + " has the following validation errors:";
                    foreach (DbValidationError ve in eve.ValidationErrors)
                    {
                        Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                        mensaje = mensaje + "-Property: " + ve.PropertyName + " Error: " + ve.ErrorMessage + ".";
                    }
                }
            }
            var data = new
            {
                mensaje = mensaje,
                rowid = ObjPlantillasCliente.RowID
            };
            return Json(data, JsonRequestBehavior.AllowGet);
        }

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
        [CheckSessionOut]
        private FormCollection DeSerialize(FormCollection FormData)
        {
            FormCollection collection = new FormCollection();
            string querystring = Uri.UnescapeDataString(FormData[0]).Replace("+", " ");
            string[] split = querystring.Split(new char[1]
            {
            '&'
            }, StringSplitOptions.RemoveEmptyEntries);
            Dictionary<string, string> items = new Dictionary<string, string>();
            string[] array = split;
            foreach (string s in array)
            {
                string text = s.Substring(0, s.IndexOf("="));
                string value = s.Substring(s.IndexOf("=") + 1);
                if (items.Keys.Contains(text))
                {
                    items[text] = items[text] + "," + value;
                }
                else
                {
                    items.Add(text, value);
                }
            }
            foreach (KeyValuePair<string, string> i in items)
            {
                collection.Add(i.Key, i.Value);
            }
            return collection;
        }

    }
}
