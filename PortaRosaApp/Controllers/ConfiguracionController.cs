using PortaRosaApp.Models;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PortaRosaApp.Controllers
{
    public class ConfiguracionController : Controller
    {
        ConfiguracionViewModel objConfiguracion = new ConfiguracionViewModel();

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


        // GET: Configuracion
        [Authorize(Roles = "M13A2, M13A3")]
        public ActionResult Index()
        {
            return View();
        }
        [Authorize(Roles = "M14A2, M14A3")]

        public ActionResult Envio()
        {
            return View();
        }
        [Authorize(Roles = "M15A2, M15A3")]

        public ActionResult Horario()
        {
            return View();
        }


        [Authorize(Roles = "M16A2, M16A3")]

        public ActionResult Zonas()
        {
            return View();
        }
        [Authorize(Roles = "M17A2, M17A3")]

        public ActionResult Localidades()
        {
            return View();
        }
        #region Zonas
        /// <summary>
        /// @Autor: Yusmary Serrano
        /// @Fecha Creacion: 02/02/2018
        /// @Descripción: Inserta o modifica una zona
        /// </summary>
        /// <param name="Pzonas"></param>
        /// <returns>Vista partial o un mensaje de error</returns>
        [HttpPost]
        public ActionResult _addZonas(cSubDivisionTerritorial Pzonas)
        {
            
            cMensajes mensaje = new cMensajes();
            mensaje.OperacionSatisfactoria = false;

            if (Pzonas.Descripcion != null)
            {
                int result = objConfiguracion.InsertarModificarZonas(Pzonas);
                if (result == 0)
                {
                    mensaje.OperacionSatisfactoria = false;
                    mensaje.Mensaje = "Ya existe una zona con este nombre";
                    mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "~/Views/Configuracion/Zonas/_ZonasTable.cshtml", objConfiguracion.ObtenerZonas(), true);

                }
                else
                {
                    if (result == 1)
                    {
                        mensaje.OperacionSatisfactoria = true;
                        mensaje.Mensaje = "Zona registrada exitosamente";
                        mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "~/Views/Configuracion/Zonas/_ZonasTable.cshtml", objConfiguracion.ObtenerZonas(), true);

                    }
                    else
                    {
                        if (result == 2)
                        {
                            mensaje.OperacionSatisfactoria = true;
                            mensaje.Mensaje = "Zona modificada exitosamente";
                            mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "~/Views/Configuracion/Zonas/_ZonasTable.cshtml", objConfiguracion.ObtenerZonas(), true);

                        }
                    }

                }

            }else
            {
                mensaje.OperacionSatisfactoria = false;
                mensaje.Mensaje = "Por favor ingrese una zona";
                mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "~/Views/Configuracion/Zonas/_ZonasTable.cshtml", objConfiguracion.ObtenerZonas(), true);
            }

            return Json(mensaje);



        }

   
        /// <summary>
        /// @Autor:  Yusmary Serrano
        /// @Fecha Creacion: 02/02/2018
        /// @Descripción: Obtiene los datos de una zona  determinada si la encuentra
        /// </summary>
        /// <param name="PCod_zona"></param>
        /// <returns>Vista formulario con el producto o no</returns>
        public ActionResult ObtenerZonaEspecifica(int PCod_zona)
        {
            return PartialView("Zonas/_ZonasForm", objConfiguracion.ObtenerZonaEspecifica(PCod_zona));
        }




        #endregion


        #region localidades

        /// <summary>
        /// @Autor: Yusmary Serrano
        /// @Fecha Creacion: 02/02/2018
        /// @Descripción: Inserta o modifica una zona
        /// </summary>
        /// <param name="Plocalidades"></param>
        /// <returns>Vista partial o un mensaje de error</returns>
        [HttpPost]
        public ActionResult _addLocalidades(cLocalidades Plocalidades)
        {

            cMensajes mensaje = new cMensajes();
            mensaje.OperacionSatisfactoria = false;
            if (Plocalidades.descripcion != null) {
                int result = objConfiguracion.InsertarModificarLocalidades(Plocalidades);
                if (result == 0)
                {
                    mensaje.OperacionSatisfactoria = false;
                    mensaje.Mensaje = "Ya existe una localidad con este nombre asociada a la zona";
                    mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "~/Views/Configuracion/Localidades/_LocalidadesTable.cshtml", objConfiguracion.ObtenerLocalidades(), true);

                }
                else
                {
                    if (result == 1)
                    {
                        mensaje.OperacionSatisfactoria = true;
                        mensaje.Mensaje = "Localidad registrada exitosamente";
                        mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "~/Views/Configuracion/Localidades/_LocalidadesTable.cshtml", objConfiguracion.ObtenerLocalidades(), true);

                    }
                    else
                    {
                        if (result == 2)
                        {
                            mensaje.OperacionSatisfactoria = true;
                            mensaje.Mensaje = "Localidad modificada exitosamente";
                            mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "~/Views/Configuracion/Localidades/_LocalidadesTable.cshtml", objConfiguracion.ObtenerLocalidades(), true);

                        }
                    }

                }
            }else
            {
                mensaje.Mensaje = " Por favor ingrese un nombre para la localidad";
                mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "~/Views/Configuracion/Localidades/_LocalidadesTable.cshtml", objConfiguracion.ObtenerLocalidades(), true);


            }

            return Json(mensaje);

           

        }


        

        // <summary>
        /// @Autor:  Yusmary Serrano
        /// @Fecha Creacion: 02/02/2018
        /// @Descripción: Obtiene los datos de una localidad determinada si la encuentra
        /// </summary>
        /// <param name="pCod_Localidad"></param>
        /// <returns>Vista formulario con el producto o no</returns>
        public ActionResult ObtenerLocalidadEspecifica(int pCod_Localidad)
        {
            return PartialView("Localidades/_LocalidadesForm", objConfiguracion.ObtenerLocalidadEspecifica(pCod_Localidad));
        }
        #endregion



        #region Envio

        /// <summary>
        /// @Autor: Yusmary Serrano
        /// @Fecha Creacion: 17/03/2017
        /// @Descripción: Inserta o modifica envio
        /// </summary>
        /// <param name="pConfiguracion"></param>
        /// <returns>Vista partial o un mensaje de error</returns>

        public ActionResult _addEnvio(cConfiguracion pConfiguracion)
        {
            cMensajes Mensaje = new cMensajes();
            if (pConfiguracion.Valor == 0 || pConfiguracion.Variable==0)
            {
                Mensaje.Mensaje = "La cantidad de productos o el costo de envío no pueden ser cero";
                Mensaje.OperacionSatisfactoria = false;

            }
            else
            {
                Mensaje = objConfiguracion.ModificarEnvio(pConfiguracion);
                // Mensaje.OperacionSatisfactoria = true;
            }

            return Json(Mensaje, JsonRequestBehavior.AllowGet);
        }
        #endregion


        #region Empaque
        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 17/03/2017
        /// @Descripción: Inserta o modifica empaque
        /// </summary>
        /// <param name="pEmpaque"></param>
        /// <returns>Vista partial o un mensaje de error</returns>
        [HttpPost]
        public ActionResult AddEmpaques (List<cEmpaque> pEmpaque)
        {
            cMensajes Mensaje = objConfiguracion.AddEmpaques(pEmpaque);
            if (Mensaje.OperacionSatisfactoria)
            {
                List<cEmpaque> emp = objConfiguracion.ObtenerEmpaque();
                Mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "~/Views/Configuracion/Empaque/_EmpaqueForm.cshtml", emp, true);
            }
            return Json(Mensaje, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Horario

        public ActionResult _addHorario(cAtencionCliente pAtencionCliente)
        {
            cMensajes Mensaje = objConfiguracion.InsertarHorario(pAtencionCliente);
            if (Mensaje.OperacionSatisfactoria)
                Mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "~/Views/Configuracion/Horario/_HorarioTable.cshtml", objConfiguracion.ObtenerListaAtencionCliente(), true);

            return Json(Mensaje, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ModificarAtencionCliente(long Cod_HorarioAtencionCliente)
        {
            return PartialView("Horario/_HorarioForm", objConfiguracion.ObtenerHorario(Cod_HorarioAtencionCliente));
        }
        #endregion
    }
}