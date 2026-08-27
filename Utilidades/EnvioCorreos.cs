using BI_REYMON.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;

namespace BI_REYMON.Utilidades
{
    public class EnvioCorreos
    {
        private static String Server { get; set; }
        private static String User { get; set; }
        private static String Password { get; set; }
        private static String Domain { get; set; }
        private static String HtmlEnvelope { get; set; }
        private static String Port { get; set; }
        private static bool EnableSSL { get; set; }
        private static String MailFrom { get; set; }
        private static bool SendMailEnabled { get; set; }

        private static Models.BI_REYMON.BI_REYMONEntities Db;

        #region Recuperar Contraseña
        private static void SetMailOptions()
        {
            if (Db == null) Db = new Models.BI_REYMON.BI_REYMONEntities();
            List<Models.BI_REYMON.Parametro> listParametros = Db.Parametro.ToList();

            Server = listParametros.Where(f => f.Codigo.Contains("MAILSERVER")).First().Valor;
            User = listParametros.Where(f => f.Codigo.Contains("MAILUSER")).First().Valor;
            Password = listParametros.Where(f => f.Codigo == "MAILPASSWD").First().Valor;

            try
            {
                MailFrom = listParametros.Where(f => f.Codigo == "MAILUSER").First().Valor;
            }
            catch { }
            try
            {
                EnableSSL = listParametros.Where(f => f.Codigo == "MAILSSL").First().Valor.Equals("T");
            }
            catch { EnableSSL = false; }
            try
            {
                Port = listParametros.Where(f => f.Codigo == "MAILPORT").First().Valor;
            }
            catch { }
            try
            {
                SendMailEnabled = true;
                SendMailEnabled = bool.Parse(listParametros.Where(f => f.Codigo == "SEND.MAIL").First().Valor);
            }
            catch { }

        }
        public static EstadoSendMail En(string Cuerpo, MailMessage mail, string correo)
        {
            EstadoSendMail estado = new EstadoSendMail();
            estado.Estado = false;
            estado.Mensaje = "";

            try
            {
                SetMailOptions();

                if (string.IsNullOrEmpty(Cuerpo))
                {
                    estado.Estado = false;
                    estado.Mensaje = "Cuerpo Vacio.";
                    Models.BI_REYMON.LogEstadoEnvioCorreos Log = new Models.BI_REYMON.LogEstadoEnvioCorreos();
                    Log.estado = estado.Estado.ToString();
                    Log.Fecha = DateTime.Now.ToString();
                    Log.Datos = estado.Mensaje;
                    Db.LogEstadoEnvioCorreos.Add(Log);
                    Db.SaveChanges();
                    return estado;

                }


                //EnvioCorreos.SetMailOptions();

                if (!SendMailEnabled)
                {
                    estado.Estado = false;
                    estado.Mensaje = "SendMailEnabled Vacio.";
                    Models.BI_REYMON.LogEstadoEnvioCorreos Log = new Models.BI_REYMON.LogEstadoEnvioCorreos();
                    Log.estado = estado.Estado.ToString();
                    Log.Fecha = DateTime.Now.ToString();
                    Log.Datos = estado.Mensaje;
                    Db.LogEstadoEnvioCorreos.Add(Log);
                    Db.SaveChanges();
                    return estado;
                }

                if (!string.IsNullOrEmpty(HtmlEnvelope))
                    //message.Mensaje = HtmlEnvelope.Replace("__CONTENT", message.Mensaje);
                    Cuerpo = Cuerpo;

                MailMessage objMessage = mail;

                objMessage.From = new MailAddress(MailFrom);
                objMessage.CC.Add("tecnologia@reymon.com.co"); //cc fijo
                //var Copy = message.CC.Replace(" ", ";");
                correo = "tecnologia@reymon.com.co";
                if (correo != null)
                {
                    //objMessage.CC.Add(item.CorreoComercial.Trim());
                    objMessage.CC.Add("tecnologia@reymon.com.co"); //cc dinamico
                }

                //objMessage.To.Add(item.Correo.Trim());
                objMessage.To.Add("tecnologia@reymon.com.co"); //correo principal


                objMessage.Subject = "";
                objMessage.Body = Cuerpo;


                objMessage.IsBodyHtml = true;

                SmtpClient smtpClient = new SmtpClient(Server);
                smtpClient.EnableSsl = true;

                if (string.IsNullOrEmpty(User))
                    smtpClient.UseDefaultCredentials = true;

                else
                {
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new NetworkCredential(User, Password, Domain);
                }

                if (!string.IsNullOrEmpty(Port))
                    smtpClient.Port = int.Parse(Port);

                if (EnableSSL)
                    smtpClient.EnableSsl = true;

                smtpClient.Send(objMessage);
                {
                    estado.Estado = true;
                    estado.Mensaje = "Enviado Correctamente.";

                    Models.BI_REYMON.LogEstadoEnvioCorreos Log = new Models.BI_REYMON.LogEstadoEnvioCorreos();
                    Log.estado = estado.Estado.ToString();
                    Log.Fecha = DateTime.Now.ToString();
                    Log.Datos = estado.Mensaje;
                    Db.LogEstadoEnvioCorreos.Add(Log);
                    smtpClient.Send(objMessage);
                    Db.SaveChanges();
                    return estado;
                }

            }
            catch (Exception ex)
            {
                estado.Estado = false;
                estado.Mensaje = "Error no controlado " + ex.Message.ToString();
                Models.BI_REYMON.LogEstadoEnvioCorreos Log = new Models.BI_REYMON.LogEstadoEnvioCorreos();
                Log.estado = estado.Estado.ToString();
                Log.Fecha = DateTime.Now.ToString();
                Log.Datos = estado.Mensaje;
                Db.LogEstadoEnvioCorreos.Add(Log);


                Db.SaveChanges();

                return estado;

            }
        }
        public static void SendEmail(Models.BI_REYMON.EnvioMail message)
        {
            IList<string> toAddress = new List<string>();

            try
            {

                if (string.IsNullOrEmpty(message.MTo))
                    return;

                SetMailOptions();

                if (!SendMailEnabled)
                    return;

                if (!string.IsNullOrEmpty(HtmlEnvelope))
                    message.Mensaje = HtmlEnvelope.Replace("__CONTENT", message.Mensaje);

                MailMessage objMessage = new MailMessage();

                objMessage.From = new MailAddress(MailFrom);
                objMessage.CC.Add("cartera@reymon.com.co");
                var Copy = message.CC.Replace("", ";");
                objMessage.CC.Add(Copy);
                foreach (String address in message.MTo.Replace(" ", ";").Split(';'))
                {
                    if (string.IsNullOrEmpty(address.Trim()))
                        continue;

                    if (toAddress.Contains(address.Trim()))
                        continue;

                    try
                    {
                        objMessage.To.Add(address.Trim());
                        toAddress.Add(address.Trim());
                    }
                    catch { }
                }

                try
                {
                    foreach (string adj in message.Adjunto.Split(';'))
                    {
                        if (string.IsNullOrEmpty(adj))
                            continue;

                        objMessage.Attachments.Add(new Attachment(adj));
                    }
                }
                catch (Exception) { }

                objMessage.Subject = message.Asunto;
                objMessage.Body = message.Mensaje;


                objMessage.IsBodyHtml = true;

                SmtpClient smtpClient = new SmtpClient(Server);

                if (string.IsNullOrEmpty(User))
                    smtpClient.UseDefaultCredentials = true;

                else
                {
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new NetworkCredential(User, Password, Domain);
                }

                if (!string.IsNullOrEmpty(Port))
                    smtpClient.Port = int.Parse(Port);

                if (EnableSSL)
                    smtpClient.EnableSsl = true;

                smtpClient.Send(objMessage);
            }
            catch (Exception)
            {
                throw;
            }

        }
        public static void EnviarFacturasVencidad(int? PlantillaID, DataTable Correos)
        {
            if (Db == null)
                Db = new Models.BI_REYMON.BI_REYMONEntities();

            string Nombre = "";
            var Correo = "";
            var ID = "";
            var CC = "";

            Models.BI_REYMON.PlantillasCliente Plantilla = Db.PlantillasCliente.Where(f => f.RowID == PlantillaID).FirstOrDefault();
            var FormatoCorreo = "";//Plantilla.FormatoCorreo;
            for (int i = 0; i < Correos.Rows.Count; i++)
            {

                Correo = Correos.Rows[i][0].ToString();
                Nombre = Correos.Rows[i][1].ToString();
                ID = Correos.Rows[i][2].ToString();
                CC = Correos.Rows[i][3].ToString();
                FormatoCorreo = FormatoCorreo.Replace("__ClienteNombre", Nombre);
                FormatoCorreo = FormatoCorreo.Replace("__ClienteCedula", ID);



                Models.BI_REYMON.EnvioMail SendMail = new Models.BI_REYMON.EnvioMail
                {

                    MTo = Correo,
                    Mensaje = FormatoCorreo,
                    CreadoPor = "admin",
                    Asunto = Plantilla.Asunto,
                    FechaCreacion = DateTime.Now,
                    FechaEnviado = DateTime.Now,
                    ModuloID = 0,
                    TipoID = 0,
                    Cliente = Nombre,
                    CC = CC,
                    sent = 0

                };
                Db.EnvioMail.Add(SendMail);

                Db.SaveChanges();
                SendPendingMessages();

            }

        }
        public static void SendPendingMessages()
        {
            if (Db == null)
                Db = new Models.BI_REYMON.BI_REYMONEntities();

            IList<Models.BI_REYMON.EnvioMail> msgList = Db.EnvioMail.Where(f => f.sent == 0).ToList();

            if (msgList == null || msgList.Count == 0)
                return;

            foreach (Models.BI_REYMON.EnvioMail msg in msgList)
            {
                try
                {
                    EnvioCorreos.SendEmail(msg);
                    msg.sent = 1;
                    msg.FechaEnviado = DateTime.Now;
                }
                catch (Exception)
                {
                    msg.sent = 3;
                }
            }

            Db.SaveChanges();

        }
        public static EstadoSendMail EnviarCorreoFinal(string Cuerpo, MailMessage mail, Models.BI_REYMON.Correos item, Models.BI_REYMON.PlantillasCliente plant)
        {
            EstadoSendMail estado = new EstadoSendMail();
            estado.Estado = false;
            estado.Mensaje = "";

            try
            {
                SetMailOptions();

                if (string.IsNullOrEmpty(Cuerpo))
                {
                    estado.Estado = false;
                    estado.Mensaje = "Cuerpo Vacio.";
                    Models.BI_REYMON.LogEstadoEnvioCorreos Log = new Models.BI_REYMON.LogEstadoEnvioCorreos();
                    Log.estado = estado.Estado.ToString();
                    Log.Fecha = DateTime.Now.ToString();
                    Log.Datos = estado.Mensaje;
                    Db.LogEstadoEnvioCorreos.Add(Log);
                    Db.SaveChanges();
                    return estado;

                }


                //EnvioCorreos.SetMailOptions();

                if (!SendMailEnabled)
                {
                    estado.Estado = false;
                    estado.Mensaje = "SendMailEnabled Vacio.";
                    Models.BI_REYMON.LogEstadoEnvioCorreos Log = new Models.BI_REYMON.LogEstadoEnvioCorreos();
                    Log.estado = estado.Estado.ToString();
                    Log.Fecha = DateTime.Now.ToString();
                    Log.Datos = estado.Mensaje;
                    Db.LogEstadoEnvioCorreos.Add(Log);
                    Db.SaveChanges();
                    return estado;
                }

                if (!string.IsNullOrEmpty(HtmlEnvelope))
                    //message.Mensaje = HtmlEnvelope.Replace("__CONTENT", message.Mensaje);
                    Cuerpo = Cuerpo;

                MailMessage objMessage = mail;

                objMessage.From = new MailAddress(MailFrom);
                //objMessage.CC.Add("cristhianf@pangea.com.co"); //cc fijo
                //var Copy = message.CC.Replace(" ", ";");
                int entro = 0;

                if (!string.IsNullOrEmpty(item.CorreoComercial))
                {
                    objMessage.To.Add(item.CorreoComercial.Trim());
                    entro = 1;
                    //cc dinamico
                }
                if (!string.IsNullOrEmpty(item.Correo))
                {

                    objMessage.To.Add(item.Correo.Trim());
                    entro = 1;
                }
                if (entro == 0)
                {
                    objMessage.To.Add("cartera@reymon.com.co"); //cc dinamico
                    objMessage.Subject = "Sin Correo Valido | " + plant.Asunto;
                }

                objMessage.CC.Add("cartera@reymon.com.co");

                //objMessage.To.Add(item.Correo.Trim());
                //objMessage.To.Add("reymonpruebas@gmail.com"); //correo principal


                objMessage.Subject = plant.Asunto;
                objMessage.Body = Cuerpo;


                objMessage.IsBodyHtml = true;

                SmtpClient smtpClient = new SmtpClient(Server);
                smtpClient.EnableSsl = true;

                if (string.IsNullOrEmpty(User))
                    smtpClient.UseDefaultCredentials = true;

                else
                {
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new NetworkCredential(User, Password, Domain);
                }

                if (!string.IsNullOrEmpty(Port))
                    smtpClient.Port = int.Parse(Port);

                if (EnableSSL)
                    smtpClient.EnableSsl = true;

                smtpClient.Send(objMessage);
                {
                    estado.Estado = true;
                    estado.Mensaje = "Enviado Correctamente.";

                    Models.BI_REYMON.LogEstadoEnvioCorreos Log = new Models.BI_REYMON.LogEstadoEnvioCorreos();
                    Log.estado = estado.Estado.ToString();
                    Log.Fecha = DateTime.Now.ToString();
                    Log.Datos = estado.Mensaje + ", " + item.Correo.Trim() + " | " + item.TerceroID.Trim() + " | " + item.SucursalID + ", enviado a:" + objMessage.To.FirstOrDefault().Address;
                    Db.LogEstadoEnvioCorreos.Add(Log);
                    Db.SaveChanges();
                    return estado;
                }

            }
            catch (Exception ex)
            {
                estado.Estado = false;
                estado.Mensaje = "Error no controlado " + ex.Message.ToString() + ", " + item.Correo.Trim() + "|" + item.TerceroID.Trim() + " | " + item.SucursalID + ".";
                Models.BI_REYMON.LogEstadoEnvioCorreos Log = new Models.BI_REYMON.LogEstadoEnvioCorreos();
                Log.estado = estado.Estado.ToString();
                Log.Fecha = DateTime.Now.ToString();
                Log.Datos = estado.Mensaje;
                Db.LogEstadoEnvioCorreos.Add(Log);
                Db.SaveChanges();

                return estado;

            }
        }
        public static void EnviarMail_Recuperacion(object registro, string clave)
        {
            if (Db == null) Db = new Models.BI_REYMON.BI_REYMONEntities();

            Models.BI_REYMON.PlantillasCliente plantilla = Db.PlantillasCliente.Where(f => f.RowID == 5).FirstOrDefault();

            string mensaje = "", subject = "", emailAprobador = "", usuariocreacion = "";
            Models.BI_REYMON.Usuario usuarios_ = ((Models.BI_REYMON.Usuario)registro);

            emailAprobador = usuarios_.Correo;

            mensaje = ReemplazarPlantilla(plantilla.Encabezado, usuarios_, clave);
            usuariocreacion = usuarios_.UsuarioCreacion;

            string mto = "", seperador = "";
            if (!string.IsNullOrEmpty(emailAprobador))
            {
                mto += seperador + emailAprobador;
                seperador = ";";
            }
            SetMailOptions();

            MailMessage obj = new MailMessage();
            obj.From = new MailAddress("<" + MailFrom + ">");
            obj.To.Add("<" + emailAprobador + subject + ">");
            obj.Sender = new MailAddress("<" + MailFrom + ">");
            obj.Subject = "Recuperar Contraseña";
            obj.Body = mensaje;
            obj.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient(Server, int.Parse(Port));


            if (string.IsNullOrEmpty(User))
            {
                smtp.UseDefaultCredentials = true;
            }
            else
            {
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                /// Actualizar datos en la base de datos tabla Maestro.Parametro
                smtp.Credentials = new System.Net.NetworkCredential(User, Password);
                smtp.EnableSsl = true;
            }

            smtp.Timeout = 99999999;
            smtp.Send(obj);


        }
        public static string ReemplazarPlantilla(string mensaje, Models.BI_REYMON.Usuario usuario, string clave)
        {
            try
            {
                string dirLogo = "<img src='http://190.255.35.130:8088//Content/img/logo.png'/><br>";
                string empresa = "Manufacturas Reymon";
                string url = "BI.reymon.com.co";

                mensaje = mensaje.Replace("__USUARIO", usuario.NombreUsuario);
                mensaje = mensaje.Replace("__LOGO", dirLogo);
                mensaje = mensaje.Replace("__EMPRESA", empresa);
                mensaje = mensaje.Replace("__LINK", url);
                mensaje = mensaje.Replace("__CLAVE", clave);
                return mensaje;
            }
            catch (Exception ex)
            {
                return ex.ToString();

            }
        }
        #endregion

    }

}
