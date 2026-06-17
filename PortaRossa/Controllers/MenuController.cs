using PortaRosaModel;
using PortaRossa.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace PortaRossa.Controllers
{
    public class MenuController : Controller
    {
        MenuViewModels objMenu = new MenuViewModels();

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


        #region Menu
        public ActionResult Index()
        {
            ViewBag.IndicadorMenu = "Menu";
            return View();
        }

        [HttpPost]
        public ActionResult Index(string respuesta /*idInvoice, decimal Amount, int idReturnCode, string Value, string Description, int idCardType*/)
        {
            cEmpresa empresa = objMenu.ObtenerEmpresa();
            //if (idReturnCode == 0)
            //{
            List<cPedidoDetallesConsultaTemporal> Pedido = objMenu.ObtenerListaPedidoDetallesTemporal(Convert.ToInt16(@User.Identity.AuthenticationType));

            if (Pedido.Count() > 0)
            {
                var codigoPedido = Pedido.FirstOrDefault().Cod_Pedido;
                cPedidoTemporal pedidoTemp = objMenu.ObtenerPedidoTemporal(codigoPedido);
                var pCod_Direccion = pedidoTemp.NumeroFactura;
                var BanderaTemporal = objMenu.InsertarPedidoxTemporal(codigoPedido, (int)pCod_Direccion);
                return RedirectToAction(empresa.UrlRecibirParametrosSalida);
            }
            //}


            return RedirectToAction(empresa.UrlRedireccionarRespuesta);
        }
        public ActionResult Partial_Carousel()
        {
            List<cProductos> producto = null;
            string temp = Path.GetTempPath();
            string dire = temp + @"ErrorPortaRossa\";

            if (!Directory.Exists(dire))
            {
                Directory.CreateDirectory(dire);
            }
            string filePath2 = dire + @"Error.txt";

            using (StreamWriter writer = new StreamWriter(filePath2, true))
            {
                writer.WriteLine("Entrando en MenuControllers Partial_Carousel()" + ". Date :" + DateTime.Now.ToString());
                writer.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                writer.WriteLine("Date :" + DateTime.Now.ToString());
                writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
            }

            try
            {
                producto = objMenu.ObtenerProductosCarousel();
            }
            catch(Exception exe)
            {
                String error = GetExceptionDetails(exe);
                //string filePath = @"Error.txt";
                string result = Path.GetTempPath();
                string dir = result + @"ErrorPortaRossa\";

                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                string filePath = dir + @"Error.txt";

                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    writer.WriteLine("Exception MenuControllers Partial_Carousel() "+ result + ". Date :" + DateTime.Now.ToString());
                    writer.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                    writer.WriteLine("Message :" + error + "Date :" + DateTime.Now.ToString());
                    writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
                }
                return PartialView("Carousel/_error", error);
            }

            return PartialView("Carousel/_Carousel", producto);
        }

        #endregion

        #region Pedidos


        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Obtiene todos los detalles de producto
        /// /// </summary>
        /// <returns>Vista parcial de detalles pedido</returns>
        public ActionResult ObtenerProductoDetalles(int pCod_Producto)
        {
            return PartialView("Pedido/_DetallesProducto", objMenu.ObtenerDetallesProductosTemporal(pCod_Producto, 0, 0));
        }


        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 01/11/2016
        /// @Descripción: Obtiene todos los detalles de producto   ----existente
        /// /// </summary>
        /// <returns>Vista parcial de detalles pedido</returns>
        public ActionResult ObtenerProductoDetallesExistente(int pCod_Producto, int pCod_DetallePedido, int pCod_Pedido)
        {
            return PartialView("Carrito/_DetalleCarrito", objMenu.ObtenerDetallesProductosTemporal(pCod_Producto, pCod_DetallePedido, pCod_Pedido));

        }


        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Obtiene todos los ingredientes segun un patron
        /// /// </summary>
        /// <returns>Vista parcial de ingredientes adicionales</returns>
        public ActionResult ObtenerIngredientesAdicionales(int pCodPatron, string pPartialView)
        {
            cMensajes Mensaje = new cMensajes();

            decimal Empaque = objMenu.ObtenerEmpaquexPatron(pCodPatron).Costo;
            Mensaje.Mensaje = Convert.ToString(Empaque);            //esto es para obtenr el costo del empaque cada vez que se cambie el patron
            Mensaje.VistaParcial1 = (RenderViewToString(ControllerContext, pPartialView, objMenu.ObtenerDetallesIngredientesAdicionales(pCodPatron), true));

            return Json(Mensaje);
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Inserta en pedido temporal
        /// /// </summary>
        /// <returns>Vista parcial de pedido temporal</returns>
        public ActionResult addPedidoTemporal(cPedidoTemporal pPedido)
        {
            cMensajes Mensaje = new cMensajes();
            cHorarioAtencion Horario = objMenu.horarioDeAtencion();
            if (Horario == null)
            {
                Mensaje.OperacionSatisfactoria = false;
                Mensaje.Mensaje = "No hay horario de atención";
                return Json(Mensaje);
            }
            else
            {
                if (Horario.Indicador == 0)
                {
                    Mensaje.Cod_Error = 3;
                    Mensaje.OperacionSatisfactoria = false;
                    Mensaje.Mensaje = Horario.AtencionCliente.MensajeAMostrar;
                    return Json(Mensaje);
                }                  
            }


            Mensaje.Mensaje = "Debe iniciar sesión";
            if (@User.Identity.AuthenticationType != "")
            {
                Mensaje = objMenu.ValidarDetallePedido(pPedido);
                if (Mensaje.OperacionSatisfactoria)
                {
                  
                    pPedido.CostoEnvio = objMenu.ObtenerCostoEnvio(pPedido.DetallesPedido.Cantidad);
                    pPedido.CostoEmpaque = (pPedido.DetallesPedido.Cantidad * pPedido.DetallesPedido.Empaque.Costo);

                    pPedido.Cod_Cliente = Convert.ToInt16(@User.Identity.AuthenticationType);
                    Mensaje = objMenu.addPedidoTemporal(pPedido);
                    //se calcula la nueva cantidad de detalles pedido temporal para el numero sobre el carrito
                    int cant = objMenu.ContadorDetallesPedidoTemporal(Convert.ToInt32(@User.Identity.AuthenticationType));
                    Mensaje.VistaParcial2 = Convert.ToString(cant);// La cantidad se envia en esta variable para no crear otra.
                    Mensaje.VistaParcial1 = (RenderViewToString(ControllerContext, "Carrito/_CarritoCompra", objMenu.ObtenerListaPedidoDetallesTemporal((int)pPedido.Cod_Cliente), true));
                }
            }
            return Json(Mensaje);
        }


        #endregion

        #region Carrito
        [Authorize]
        public ActionResult Carrito()
        {
            ViewBag.IndicadorMenu = "Carrito";
            return View();
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 02/11/2016
        /// @Descripción: Elimina un detalle pedido 
        /// /// </summary>
        /// <returns>Vista parcial</returns>
        public ActionResult EliminarDetallesPedidosTemporal(int pCod_PedidoDetalle)
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje.Mensaje = "Error al eliminar el detalle";
            Mensaje.OperacionSatisfactoria = objMenu.EliminarDetallesPedidosTemporal(pCod_PedidoDetalle);
            if (Mensaje.OperacionSatisfactoria)
                return PartialView("Carrito/_CarritoCompra", objMenu.ObtenerListaPedidoDetallesTemporal(Convert.ToInt16(@User.Identity.AuthenticationType)));

            return Json(Mensaje);

        }


        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 03/11/2016
        /// @Descripción: Actualiza la cantidad de un detalle pedido temporal en especifico 
        /// /// </summary>
        /// <returns>Vista parcial</returns>
        public ActionResult ActualizarCantidadDetallePedidoTemporal(int pCantidad, long pCod_DetallePedido)
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje.Mensaje = "Debe iniciar sesion";
            if (@User.Identity.AuthenticationType != "")
            {
                Mensaje = objMenu.ActualizarCantidadDetallePedidoTemporal(pCantidad, pCod_DetallePedido);
                int Cod_Cliente = Convert.ToInt16(@User.Identity.AuthenticationType);
                Mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "Carrito/_CarritoCompra", objMenu.ObtenerListaPedidoDetallesTemporal(Cod_Cliente), true);

            }
            return Json(Mensaje);
        }
        #endregion

        #region MisPedidos

        [Authorize]
        public ActionResult MisPedidos()
        {
            return View();
        }

        public ActionResult ListaPedidosxCliente()
        {
            if (User.Identity.AuthenticationType != null)
            {
                return PartialView("MisPedidos/_MisPedidosTable", objMenu.ObtenerListaPedidoConsultaxCliente(int.Parse(User.Identity.AuthenticationType)));
            }
            return RedirectToAction("Index", "Home");

        }

        public ActionResult ObtenerDetallePedidos(int pCod_Pedido)
        {
            return PartialView("MisPedidos/_MisPedidosDetalle", objMenu.ObtenerPedido(pCod_Pedido));
        }

        public ActionResult ObtenerPedidosDetallesAdicionales(int pCod_PedidoDetalles)
        {
            cPedidoDetalle p = objMenu.ObtenerPedidoDetallesEspecifico(pCod_PedidoDetalles);
            p.PedidosDetallesAdicionales = objMenu.ObtenerPedidosDetallesAdicionales(pCod_PedidoDetalles);
            return PartialView("MisPedidos/_MisPedidosDetalleAdicionales", p);//, 
        }
        #endregion

        #region Pasarela de Pago
        public string GenerarDataSha(string idMerchant, string idInvoice, string Amount, string swTest)
        {
            //AreaMerchantId
            string pidMerchant = completData(idMerchant, true, 9);

            //AreaInvoice
            string pidInvoice = completData(idInvoice, false, 15);

            //AreaMonto
            decimal montoDecimal = Convert.ToDecimal(Amount);

            string monto = ((int)montoDecimal).ToString();
            var regex = new System.Text.RegularExpressions.Regex("[\\,.][0-9]+");
            //var regex = new System.Text.RegularExpressions.Regex("(?<=[\\.])[0-9]+");
            string decimalPart = regex.Match(montoDecimal.ToString()).Value;
            monto += (String.IsNullOrEmpty(decimalPart)) ? "00" : decimalPart;
            string pAmount = completData(monto.Replace(",", "").Replace(".", ""), true, 15);

            //AreaCardType
            string idCardType = "0";

            //AreaCardNumber
            string CardNumber = completData("", true, 16);

            //dtExpiration
            string dtExpiration = completData("", true, 6);

            //AccountType
            string AccountType = completData("", true, 2);

            //CardHolder
            string CardHolder = completData("", false, 50);

            //IDCardHolder
            string IDCardHolder = completData("", true, 9);

            //swTest
            string pswTest = swTest;

            string allParameters = pidMerchant + pidInvoice + pAmount + idCardType + CardNumber + dtExpiration + AccountType + CardHolder + IDCardHolder + pswTest;
            string sha = generateSha1(allParameters);

            return sha;
        }

        //Completar Data segun especificaciones Bancarias.
        public string completData(string data, bool isInteger, int longitud)
        {
            string characterToComplete = (isInteger) ? "0" : " ";
            int actualLong = (data != null) ? data.Length : 0;

            for (int i = actualLong; i < longitud; i++)
                data = (isInteger) ? characterToComplete + data : data + characterToComplete;

            return data;
        }

        //Generar Sha1 y retornar String Hexadecimal 
        public static string generateSha1(string data)
        {
            try
            {
                byte[] result = null;
                byte[] dataBytes = Encoding.ASCII.GetBytes(data);
                SHA1 sha = new SHA1CryptoServiceProvider();
                result = sha.ComputeHash(dataBytes);
                return BitConverter.ToString(result).Replace("-", string.Empty).ToLower();
            }
            catch (Exception ex)
            {
                return null;
                throw ex;
            }
        }

        public ActionResult Pago(int pCod_Direccion)
        {
            cMensajes Mensaje = new cMensajes();
            cHorarioAtencion Horario = objMenu.horarioDeAtencion();
            if (Horario == null)
            {
                Mensaje.OperacionSatisfactoria = false;
                Mensaje.Mensaje = "No hay horario de atención";
                return Json(Mensaje);
            }
            else
            {
                if (Horario.Indicador == 0)
                {
                    Mensaje.Cod_Error = 3;
                    Mensaje.OperacionSatisfactoria = false;
                    Mensaje.Mensaje = Horario.AtencionCliente.MensajeAMostrar;
                    return Json(Mensaje);
                }
            }

            Mensaje.OperacionSatisfactoria = false;
            cEmpresa empresa = objMenu.ObtenerEmpresa();
            List<cPedidoDetallesConsultaTemporal> Pedido = objMenu.ObtenerListaPedidoDetallesTemporal(Convert.ToInt16(@User.Identity.AuthenticationType));
            if (Pedido.Count() > 0)
            {
                var cantidad = Pedido.Sum(x => x.Cantidad);
                var MontoEnvio = objMenu.ObtenerCostoEnvio(cantidad);
                var codigoPedido = Pedido.FirstOrDefault().Cod_Pedido;
                var montoTotal = Pedido.Sum(x => x.MontoTotal ) + MontoEnvio;

                InstaPago insta = new InstaPago()
                {
                    monto = montoTotal,
                    pedido = codigoPedido.ToString(),

                };

                

                cPedidoTemporal pedidoTemp = new cPedidoTemporal();
                pedidoTemp.Cod_Pedido = codigoPedido;
                pedidoTemp.NumeroFactura = pCod_Direccion;
                //objMenu.InsertarDireccionPedidoTemporal(pedidoTemp);

                //RedirectToAction("Pagar", "Instapagos", new { instapago = insta });
                if (objMenu.InsertarDireccionPedidoTemporal(pedidoTemp))
                {


                //    var Test = empresa.CambiarTest ? "1" : "0";
                //    var sha = GenerarDataSha(empresa.IdentidadMerchant.ToString(), codigoPedido.ToString(), montoTotal.ToString(), Test);
                    Mensaje.OperacionSatisfactoria = true;
                //    cPasarela pasarela = new cPasarela()
                //    {
                //        idMerchant = empresa.IdentidadMerchant.ToString(),
                //        idInvoice = codigoPedido.ToString(),
                //        Amount = montoTotal.ToString().Replace(".", string.Empty).Replace(",", string.Empty),
                //        swTest = empresa.CambiarTest ? "1" : "0",
                //        Hash = sha,
                //        strPostURL = empresa.UrlRecibirParametrosSalida,
                //        strReturnURL = empresa.UrlRedireccionarRespuesta,
                //        TotalPagar = montoTotal.ToString()
                //    };
                    Mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "Carrito/_PagoDetalle", insta, true);

                }
                //Este Codigo va Despues de la respuesta de la pasarela de pago
                // VALIDO PARA PRUEBAS EN DESARROLLO
                //int montoInt = int.Parse("1020");
                //decimal monto = montoInt / 100M;
                //_SVPortaRosaWeb.PortaRosaWebClient _SvPortaRosa = new _SVPortaRosaWeb.PortaRosaWebClient();
                //_SvPortaRosa.InsertarTrama("hola mundo");
                //_SvPortaRosa.InsertarPedidoxTemporalPP(Convert.ToInt64(codigoPedido), Convert.ToDecimal(montoTotal), Convert.ToBoolean(false), "000000", "prueba nuevo metodo", Convert.ToInt16(1));

                //var Amount = "150";
                //string[] valores = Amount.Split(',');
                //if (valores.Length > 1)
                //{
                //    if (Amount.Split(',')[1].Length < 2)
                //        Amount = Amount.Split(',')[0] + Amount.Split(',')[1].PadRight(2, '0');
                //}
                //else
                //{
                //    Amount = Amount + ",00";
                //}
                //Este Codigo va Despues de la respuesta de la pasarela de pago 
                // VALIDO PARA PRUEBAS EN DESARROLLO
                //int montoInt = int.Parse("1020");
                //decimal monto = montoInt / 100M;
                //_SVPortaRosaWeb.PortaRosaWebClient _SvPortaRosa = new _SVPortaRosaWeb.PortaRosaWebClient();
                //_SvPortaRosa.InsertarTrama("hola mundo");
                //_SvPortaRosa.InsertarPedidoxTemporalPP(Convert.ToInt64(codigoPedido), Convert.ToDecimal(montoTotal), Convert.ToBoolean(false), "000000", "prueba nuevo metodo", Convert.ToInt16(1));
            }
            return Json(Mensaje);
        }     
        #endregion

        #region Direccion

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 02/12/2016
        /// @Descripción: Inserta la direccion d eun cliente
        /// /// </summary>
        /// <returns>cMensaje</returns>
        public ActionResult addDireccionCliente(cDireccion pDireccion)
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje.OperacionSatisfactoria = false;
            Mensaje.Mensaje = "Error";
            if (@User.Identity.AuthenticationType != "")
            {
                pDireccion.Cod_Cliente = Convert.ToInt16(@User.Identity.AuthenticationType);
             int res  = objMenu.AddDireccionCliente(pDireccion);
                if (res == 1)                   
                {
                    Mensaje.Mensaje = "Operación satisfactoria";
                    Mensaje.OperacionSatisfactoria = true;
                    Mensaje.VistaParcial1 = (RenderViewToString(ControllerContext, "Direccion/_DireccionEnvioTable", objMenu.ObtenerListaDireccionCliente(Convert.ToInt16(@User.Identity.AuthenticationType)), true));
                }
                 else
                {
                    if (res == 0)
                    {
                        Mensaje.Mensaje = "Debe llenar todos los campos";
                    }
                    else
                    {
                        Mensaje.Mensaje = "Error";
                    }

                }
                   
            }
            return Json(Mensaje);
        }


        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 02/12/2016
        /// @Descripción: obtiene la direccion de un cliente segun el codigo de direccion
        /// /// </summary>
        /// <returns>cMensaje</returns>
        public ActionResult ObtenerDireccionCliente(int pCod_Direccion)
        {
            cMensajes Mensaje = new cMensajes();
            cDireccion Direccion = objMenu.ObtenerListaDireccionCliente(Convert.ToInt16(@User.Identity.AuthenticationType)).Find(x => x.Cod_Direccion == pCod_Direccion);
            Mensaje.VistaParcial1 = (RenderViewToString(ControllerContext, "Direccion/_DireccionEnvioForm", Direccion, true));


            return Json(Mensaje);
        }
        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 02/12/2016
        /// @Descripción: Desactiva la direccion de un cliente
        /// /// </summary>
        /// <returns>cMensaje</returns>
        public ActionResult DesactivarDireccionCliente(int pCod_Direccion)
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje.OperacionSatisfactoria = false;
            Mensaje.Mensaje = "Error";
            if (@User.Identity.AuthenticationType != "")
            {
                Mensaje.OperacionSatisfactoria = objMenu.DesactivarDireccionCliente(pCod_Direccion);
                if (Mensaje.OperacionSatisfactoria)
                {
                    Mensaje.Mensaje = "Dirección eliminada Satisfactoriamente";
                    Mensaje.VistaParcial1 = (RenderViewToString(ControllerContext, "Direccion/_DireccionEnvioTab", null, true));

                    //Mensaje.VistaParcial1 = (RenderViewToString(ControllerContext, "Direccion/_DireccionEnvioTable", objMenu.ObtenerListaDireccionCliente(Convert.ToInt16(@User.Identity.AuthenticationType)), true));
                }

                else
                    Mensaje.Mensaje = "La dirección no pudo ser eliminada";
            }
            return Json(Mensaje);
        }
        #endregion

        #region Horario
        public ActionResult Horario()
        {
            cHorarioAtencion result = null;


            string tempo = Path.GetTempPath();
            string dire = tempo + @"ErrorPortaRossa\";

            if (!Directory.Exists(dire))
            {
                Directory.CreateDirectory(dire);
            }
            string filePath2 = dire + @"Error.txt";

            using (StreamWriter writer = new StreamWriter(filePath2, true))
            {
                writer.WriteLine("Entrando en Menu Controller Horario" + ". Date :" + DateTime.Now.ToString());
                writer.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                writer.WriteLine("Date :" + DateTime.Now.ToString());
                writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
            }


            try
            {
                MenuViewModels objMenu = new MenuViewModels();
                result = objMenu.horarioDeAtencion();
            }
            catch (Exception exe)
            {
                String error = GetExceptionDetails(exe);
                //string filePath = @"Error.txt";
                return Json(error, JsonRequestBehavior.AllowGet);
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public static string GetExceptionDetails(Exception exception)
        {
            var properties = exception.GetType()
                            .GetProperties();
            var fields = properties
                             .Select(property => new {
                                 Name = property.Name,
                                 Value = property.GetValue(exception, null)
                             })
                             .Select(x => String.Format(
                                 "{0} = {1}",
                                 x.Name,
                                 x.Value != null ? x.Value.ToString() : String.Empty
                             ));
            return String.Join("\n", fields);
        }


        public ActionResult ZonasAtencion()
        {
            MenuViewModels objMenu = new MenuViewModels();
            List<cSubDivisionTerritorial> result1 = objMenu.ListaZonasConLocalidades();
            List<cLocalidades> result2 = objMenu.ListaActivaLocalidades();
            return Json(new { Error = false, Listazonas = result1, ListaLocalidades = result2,});
            //return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Envio

        /// <summary>
        /// @Autor:  
        /// @Fecha Creacion: 03/11/2016
        /// @Descripción: Actualiza la cantidad de un detalle pedido temporal en especifico 
        /// /// </summary>
        /// <returns>Vista parcial</returns>
        public decimal ObtenerCostosdeEnvios(int pCantidad)
        {
           var costo= objMenu.ObtenerCostoEnvio(pCantidad);
            return costo;

        }

        #endregion


        #region localidades


        public ActionResult CargarLocalidades(int pIdZona)
        {
           var ListaLocalidades = objMenu.ObtenerListaLocalidades(pIdZona);

            ListaLocalidades = ListaLocalidades.OrderBy(x => x.descripcion).ToList();
            return Json(new { Error = false, ListaLocalidades = ListaLocalidades });
        }
        #endregion

    }
}