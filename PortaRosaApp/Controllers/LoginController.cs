using PortaRosaApp.Models;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace PortaRosaApp.Controllers
{
    public class LoginController : Controller
    {
        private UsuariosViewModel objUsuario = new UsuariosViewModel();
        public ActionResult Index()
        {
            return View();
        }

        private void SetupFormsAuthTicket(int pCodUsuario, bool persistanceFlag, string mail)
        {

            cUsuario Usuario = objUsuario.ObtenerxUsuario(pCodUsuario);
            var nombreUsuario = Usuario.Nombre + " " + Usuario.Apellido;
            FormsAuthenticationTicket authTicket = new FormsAuthenticationTicket(1,
                                    nombreUsuario,
                                    DateTime.Now,
                                    DateTime.Now.AddMinutes(30),
                                    persistanceFlag,
                                    pCodUsuario.ToString());

            string encTicket = FormsAuthentication.Encrypt(authTicket);
            this.Response.Cookies.Add(new HttpCookie(FormsAuthentication.FormsCookieName, encTicket));

        }

        public ActionResult AutenticarUsuario(cLogin pLogin)
        {
            cMensajes mensaje = new cMensajes();
            cUsuario usuario = objUsuario.AutenticarUsuario(pLogin);
            if (usuario != null)
            {
                SetupFormsAuthTicket((int)usuario.Cod_Usuario, true, "");
                mensaje.OperacionSatisfactoria = true;
            }
            else
            {
                mensaje.OperacionSatisfactoria = false;
                mensaje.Mensaje = "Usuario o contraseña incorrecta";
            }           
             return Json(mensaje, JsonRequestBehavior.AllowGet);
        }


        public ActionResult CerrarSesion()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();

            // clear authentication cookie
            HttpCookie cookie1 = new HttpCookie(FormsAuthentication.FormsCookieName, "");
            cookie1.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(cookie1);

            // clear session cookie (not necessary for your current problem but i would recommend you do it anyway)
            HttpCookie cookie2 = new HttpCookie(".ASPXAUTH", "");
            cookie2.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(cookie2);

            return RedirectToAction("Index", "Login");
        }


        #region RecuperarClave
        public ActionResult RecuperarClave()
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje.OperacionSatisfactoria = true;
            Mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "Login/_RecuperarClave", null, true);
            return Json(Mensaje);
        }

        static string RenderViewToString(ControllerContext context, string viewPath, object model = null, bool partial = false)
        {
            ViewEngineResult viewEngineResult = null;
            if (partial)
                viewEngineResult = ViewEngines.Engines.FindPartialView(context, viewPath);
            else
                viewEngineResult = ViewEngines.Engines.FindView(context, viewPath, null);

            if (viewEngineResult == null)
                throw new FileNotFoundException("View cannot be found.");

            // get the view and attach the model to view data
            var view = viewEngineResult.View;
            context.Controller.ViewData.Model = model;

            string result = null;

            using (var sw = new StringWriter())
            {
                var ctx = new ViewContext(context, view,
                                            context.Controller.ViewData,
                                            context.Controller.TempData,
                                            sw);
                view.Render(ctx, sw);
                result = sw.ToString();
            }

            return result;
        }
        public ActionResult ValidarUsuarioXCorreo(cRecuperacionClave pRecuperacionClave)
        {
            string bodySMTP = RenderViewToString(ControllerContext, "~/Views/SMTP/SMTPRecuperarClave.cshtml", null, true);
            cMensajes mensaje = objUsuario.ValidarUsuarioRestablecerClave(pRecuperacionClave, bodySMTP);
            return Json(mensaje, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ValidarUsuarioXCorreoVivo(cRecuperacionClave pRecuperacionClave)
        {
            string bodySMTP = RenderViewToString(ControllerContext, "~/Views/SMTP/SMTPRecuperarClave.cshtml", null, true);
            cMensajes mensaje = objUsuario.ValidarUsuarioRestablecerClaveVivo(pRecuperacionClave, bodySMTP);
            return Json(mensaje, JsonRequestBehavior.AllowGet);
        }


        public ActionResult RestablecerClave(string id)
        {
            if (id == null)
            {
                return RedirectToAction("Index", "Login");
            }
            cRecuperacionClave temporal = objUsuario.devolverRegistroClaveTemporal(id, "Administrativo");
            if (temporal == null)
            {
                return RedirectToAction("Index", "Login");
            }
            cConfirmacionDeClave ConfirmacionDeClave = new cConfirmacionDeClave();
            ConfirmacionDeClave.correo = temporal.Correo;
            ConfirmacionDeClave.codigoTablaRecuperacionClave = temporal.Cod_RecuperacionClave;
            return View(ConfirmacionDeClave);
        }

        public ActionResult InsertarNuevaClave(cConfirmacionDeClave confirmacionDeClave)
        {
            cMensajes Mensajes =  objUsuario.ActualizarClaveUsuario(confirmacionDeClave);
            return Json(Mensajes, JsonRequestBehavior.AllowGet);
        }

        #endregion
    }
}