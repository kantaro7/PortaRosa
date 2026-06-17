using PortaRosaApp.Models;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Mvc;
using System.Web;
using System.Linq;

namespace PortaRosaApp.Controllers
{
    /// <summary>
    /// @Autor:  Raul Meneses
    /// @Fecha Creacion: 26/09/2016
    /// @Descripción: Controlador de la clase productos
    /// </summary>
    public class ProductosController : Controller
    {
        ProductosViewModel objProductos = new ProductosViewModel();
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


        #region Productos
        [Authorize(Roles = "M5A2, M5A3")]
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 30/09/2016
        /// @Descripción: Obtiene los datos de un producto determinado si lo encuentra
        /// </summary>
        /// <param name="pCod_Productos"></param>
        /// <returns>Vista formulario con el producto o no</returns>
        public ActionResult ObtenerProducto(int pCod_Productos)
        {
            return PartialView("Productos/_ProductosForm", objProductos.ObtenerProducto(pCod_Productos));
        }
        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 30/09/2016
        /// @Descripción: Inserta o modifica un producto
        /// </summary>
        /// <param name="pProducto"></param>
        /// <returns>Vista partial o un mensaje de error</returns>
        [HttpPost]
        public ActionResult Index(cProductos pProducto, HttpPostedFileBase Imagen)
        {
         
            if (Imagen != null && Imagen.ContentLength > 0)
            {
                if (pProducto.Cod_Producto != null)
                {
                    string rutaimagen = System.Configuration.ConfigurationManager.AppSettings["RutaImagenServidor"];
                    string filePath = rutaimagen+objProductos.ObtenerImagenProducto((int)pProducto.Cod_Producto);
                    if (filePath != null)
                    {
                        string fullPath = Request.MapPath(filePath);
                        if (System.IO.File.Exists(fullPath))
                        {
                            System.IO.File.Delete(fullPath);
                        }
                    }
                }
                var fileName = "Producto_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "." + Path.GetFileName(Imagen.ContentType);
                var path = Path.Combine(Server.MapPath("Images/"), fileName);
                Imagen.SaveAs(path);
                pProducto.Imagen = "Images/" + fileName;
            }
            cMensajes mensaje = objProductos.addProducto(pProducto);
            ViewBag.Estatus = mensaje.OperacionSatisfactoria;
            ViewBag.Mensaje = mensaje.Mensaje;
            return View("Index", pProducto);
        }

        #region validar Descripcion
        public ActionResult VerificarDescripcion(string descripcion)
        {


            bool resultado = objProductos.VerificarDescripcion(descripcion);
            return Json(resultado, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #endregion

        #region Ingredientes
        [Authorize(Roles = "M6A2, M6A3")]
        public ActionResult Ingredientes()
        {
            return View();
        }

        public ActionResult ModificarIngredientes(int Cod_Ingrediente)
        {
            return PartialView("Ingredientes/_IngredientesForm", objProductos.ObtenerIngredienteVista(Cod_Ingrediente));
        }

        public ActionResult _addIngredientes(cIngredientes pIngredientes)
        {
            cMensajes mensaje = objProductos.InsertarModificarIngredientes(pIngredientes);
            if (mensaje.OperacionSatisfactoria)
                mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "~/Views/Productos/Ingredientes/_IngredientesTable.cshtml", objProductos.ObtenerIngredientes(), true);
            return Json(mensaje, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Patrones
        [Authorize(Roles = "M7A2, M7A3")]
        public ActionResult Patrones()
        {
            return View();
        }

        public ActionResult ObtenerPatrones(int Cod_Patron)
        {
            return PartialView("Patrones/_PatronesForm", Cod_Patron==0? null: objProductos.ObtenerPatronEspecifico(Cod_Patron));
        }
        public ActionResult _addPatrones(cPatrones pPatron)
        {
            cMensajes Mensaje = objProductos.InsertarModificarPatrones(pPatron);
            if (Mensaje.OperacionSatisfactoria)
                Mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "~/Views/Productos/Patrones/_PatronesTable.cshtml", objProductos.ObtenerPatrones(), true);
            return Json(Mensaje, JsonRequestBehavior.AllowGet);
        }
        #endregion

       

    }
}