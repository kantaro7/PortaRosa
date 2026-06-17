using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PortaRosaApp.Models;
using PortaRosaModel;
using System.IO;

namespace PortaRosaApp.Controllers
{
    public class UsuariosController : Controller
    {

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



        UsuariosViewModel objUsuario = new UsuariosViewModel();
        _SVSeguridadWeb.SeguridadWebClient _SvSeguridad = new _SVSeguridadWeb.SeguridadWebClient();

        #region Usuarios
        [Authorize(Roles = "M8A2, M8A3")]
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Inserta o modifica un usuario
        /// </summary>
        /// <param name="pUsuario"></param>
        /// <returns>Vista partial o un mensaje de error</returns>
        [HttpPost]
        public ActionResult addUsuario(cUsuario pUsuario)
        {
            cMensajes mensaje = objUsuario.addUsuario(pUsuario);
            if (mensaje.OperacionSatisfactoria)
                mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "Usuarios/_UsuariosTable", objUsuario.ListaUsuarios(), true);
            return Json(mensaje);
        } 

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Obtiene un usuario
        /// </summary>  
        /// <param name="pUsuario"></param>
        /// <returns>Vista partial con el usuario cargado si es que fue encontrado</returns>
        [HttpPost]
        public ActionResult getUsuario(int pCod_Usuario)
        {
            if(pCod_Usuario == 0)
            {
                return PartialView("Usuarios/_UsuariosForm", null);
            }
            cUsuario Usuario = objUsuario.ListaUsuarios().Where(x => x.Cod_Usuario == pCod_Usuario).FirstOrDefault();
            if (Usuario!=null)
                Usuario.Clave = "";

            return PartialView("Usuarios/_UsuariosForm", Usuario);
        }
        #endregion

        #region Perfiles
        [Authorize(Roles = "M9A2, M9A3")]
        public ActionResult Perfiles()
        {
            return View();
        }

        public ActionResult ObtenerPermisosxRol(int Cod_Rol)
        {
          return PartialView("Perfiles/_PerfilesForm", objUsuario.ObtenerPermisosxRol(Cod_Rol));
        }

        public ActionResult _addPermisoxRol(List<cPermiso> pPermiso)
        {
            cMensajes mensaje = objUsuario.InsertarModificarPermisosxRol(pPermiso);
            if(mensaje.OperacionSatisfactoria)              
            mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "~/Views/Usuarios/Perfiles/_PerfilesTable.cshtml", objUsuario.ObtenerRoles(), true);
            return Json(mensaje);
        }
        #endregion

    }
}