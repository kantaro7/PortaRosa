using Microsoft.AspNet.Identity;
using PortaRosaModel;
using PortaRossa.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace PortaRossa.Controllers
{
    public class LoginController : Controller
    {

        LoginViewModels objLogin = new LoginViewModels();

        static string RenderViewToString(ControllerContext context, string viewPath, object model = null, bool partial = false)
        {
            // first find the ViewEngine for this view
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



        #region Login

        public ActionResult Index()
        {
            ViewBag.IndicadorMenu = "Login";
            return View();
        }

        private void SetupFormsAuthTicket(int pCodCliente, bool persistanceFlag, string mail)
        {

            cCliente cliente = objLogin.ObtenerxCliente(pCodCliente);
            var nombreCliente = cliente.Nombre + " " + cliente.Apellido;
            FormsAuthenticationTicket authTicket = new FormsAuthenticationTicket(1,
                                    nombreCliente,
                                    DateTime.Now,
                                    DateTime.Now.AddMinutes(30),
                                    persistanceFlag,
                                    pCodCliente.ToString());

            string encTicket = FormsAuthentication.Encrypt(authTicket);
            this.Response.Cookies.Add(new HttpCookie(FormsAuthentication.FormsCookieName, encTicket));

        }

        #region Login Cliente


        public void CerrarSesion()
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
        }


        public ActionResult ValidarLoginCliente(cLogin pLogin)
        {
            CerrarSesion();
            cMensajes mensaje = new cMensajes();
            cCliente cliente = objLogin.ValidarLoginCliente(pLogin);
            mensaje.OperacionSatisfactoria = false;
            mensaje.Mensaje = "Correo o Contraseña incorrecto";
            if (cliente != null)
            {
                SetupFormsAuthTicket((int)cliente.Cod_Cliente, true, "");
                mensaje.OperacionSatisfactoria = true;
                mensaje.Mensaje = "Bienvenido " + cliente.Nombre + " " + cliente.Apellido + ".";

            }

            return Json(mensaje, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #endregion

        #region Registro
        public ActionResult Registro()
        {
            ViewBag.IndicadorMenu = "Login";
            return View();
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 20/10/2016
        /// @Descripción: Inserta o modifica un cliente
        /// </summary>
        /// <param name="pUsuario"></param>
        /// <returns>Vista partial o un mensaje de error</returns>
        [HttpPost]
        public ActionResult addCliente(cCliente pCliente)
        {
            cMensajes mensaje = objLogin.addCliente(pCliente);
            //if (mensaje.OperacionSatisfactoria)
            //    mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "Registro/_RegistroForm", null, true);
            return Json(mensaje);
        }

        #endregion

        #region Perfil

        [Authorize]
        public ActionResult Perfil()
         {
            if (User.Identity.AuthenticationType != null && User.Identity.AuthenticationType != "")
            {
                ViewBag.IndicadorMenu = "Login";
                cCliente cliente = objLogin.ObtenerxCliente(int.Parse(User.Identity.AuthenticationType));
                return View(cliente);
            }
            ViewBag.IndicadorMenu = "Index";
            return RedirectToAction("Index", "Home");
        }
        public ActionResult _ModificarCLiente(cCliente pCliente)
        {
            cMensajes mensaje = objLogin.ModificarCliente(pCliente);

            if (mensaje.OperacionSatisfactoria)
            {
                if (pCliente.Clave != null)
                {
                    CerrarSesion();
                    mensaje.Cod_Error = 1;
                    mensaje.Mensaje = "Contraseña Modificada, debe iniciar sesión nuevamente.";
                }
                else
                {
                    SetupFormsAuthTicket((int)pCliente.Cod_Cliente, true, "");
                }
            }
            return Json(mensaje, JsonRequestBehavior.AllowGet);

        }
        #endregion

        #region RecuperarClave
        public ActionResult RecuperarClave()
        {
            ViewBag.IndicadorMenu = "Login";
            return View();
        }

        public ActionResult ValidarClienteXCorreo(cRecuperacionClave pRecuperacionClave)
        {
            string bodySMTP = RenderViewToString(ControllerContext, "~/Views/SMTP/SMTPRecuperarClave.cshtml", null, true);
            cMensajes mensaje = objLogin.ValidarClienteRestablecerClave(pRecuperacionClave, bodySMTP);
            return Json(mensaje, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ValidarClienteXCorreoVivo(cRecuperacionClave pRecuperacionClave)
        {
            string bodySMTP = RenderViewToString(ControllerContext, "~/Views/SMTP/SMTPRecuperarClave.cshtml", null, true);
            cMensajes mensaje = objLogin.ValidarClienteRestablecerClaveVivo(pRecuperacionClave, bodySMTP);
            return Json(mensaje, JsonRequestBehavior.AllowGet);
        }

        public ActionResult RestablecerClave(string id)
        {
            if (id == null)
            {
                ViewBag.IndicadorMenu = "Index";
                return RedirectToAction("Index", "Home");
            }

            cRecuperacionClave temporal = objLogin.devolverRegistroClaveTemporal(id, "Cliente");
            if (temporal == null)
            {
                ViewBag.IndicadorMenu = "Index";
                return RedirectToAction("Index", "Home");
            }
            cConfirmacionDeClave ConfirmacionDeClave = new cConfirmacionDeClave();
            ConfirmacionDeClave.correo = temporal.Correo;
            ConfirmacionDeClave.codigoTablaRecuperacionClave = temporal.Cod_RecuperacionClave;
            return View(ConfirmacionDeClave);
        }

        public ActionResult InsertarNuevaClave(cConfirmacionDeClave confirmacionDeClave)
        {
            cMensajes Mensajes = objLogin.ActualizarClaveCliente(confirmacionDeClave);
            return Json(Mensajes, JsonRequestBehavior.AllowGet);
        }

        #endregion
    }
}