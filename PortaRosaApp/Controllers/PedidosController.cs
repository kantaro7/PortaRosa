using Newtonsoft.Json;
using PortaRosaApp.Models;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace PortaRosaApp.Controllers
{
    /// <summary>
    /// @Autor:  Raul Meneses
    /// @Fecha Creacion: 26/09/2016
    /// @Descripción: Controlador de la clase pedidos
    /// </summary>
    public class PedidosController : Controller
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


        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 06/10/2016
        /// @Descripción: Referencia al view model de pedidos
        /// </summary>
        PedidosViewModel objPedidos = new PedidosViewModel();

        // GET: Pedidos
        [Authorize]
        public ActionResult Index()
        {
            return View();
        }


        public FileResult ExportarComanda(long codPedido)
        {

            int pedido = Convert.ToInt32(codPedido);

            cPedido model = objPedidos.ObtenerPedido(pedido);
            /*
            * Obtener detalle del pedido
            */
            List<cPedidoDetalle> detalles = objPedidos.ObtenerPedidoDetalles(pedido);
            string fechaServidor = DateTime.Now.ToString();
            string nombreCliente = model.Cliente.Nombre + " " + model.Cliente.Apellido;

            MemoryStream ms = new MemoryStream();
            ExcelPackage pck = new ExcelPackage();

            ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Pedido");

            ws.Cells[5, 2].Value = "Orden de Pedido";
            ws.Cells["B2"].Style.Font.Bold = true;

            ws.Cells["A5:C5"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells["A5:C5"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 255));
            //Cliente
            ws.Cells[7, 1].Value = "Cliente:";
            ws.Cells["A7"].Style.Font.Bold = true;
            ws.Cells[7, 2].Value = nombreCliente;
            //Fecha
            ws.Cells[8, 1].Value = "Fecha Impresión: ";
            ws.Cells["A8"].Style.Font.Bold = true;
            ws.Cells[8, 2].Value = fechaServidor;
            //Numero de Pedido
            ws.Cells[9, 1].Value = "Pedido Número: ";
            ws.Cells["A9"].Style.Font.Bold = true;
            ws.Cells[9, 2].Value = model.Cod_Pedido;

            ws.Cells[11, 1].Value = "Producto";
            ws.Cells[11, 2].Value = "Cantidad";
            ws.Cells[11, 3].Value = "Empaque";
            ws.Cells["A11:C11"].Style.Font.Bold = true;
            int n = 11;
            int i = 1;
            ColorConverter cc = new ColorConverter();
            foreach (var item in model.DetallesPedidoConsulta)
            {

                if (item.PrecioAdicional == 0)
                {
                    cPedidoDetalle adicionales = new cPedidoDetalle();
                    adicionales = objPedidos.ObtenerPedidoDetallesEspecifico(Convert.ToInt32(item.Cod_PedidoDetalle));
                    adicionales.PedidosDetallesAdicionales = objPedidos.ObtenerPedidosDetallesAdicionales(Convert.ToInt32(item.Cod_PedidoDetalle));
                    i++;
                    ws.Cells[i + n, 1].Value = item.Producto;
                    ws.Cells[i + n, 2].Value = item.Cantidad;
                    if(item.CostoEmpaque == 0)
                    {
                        ws.Cells[i + n, 3].Value = "NO";
                        ws.Cells[i + n, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    }
                    else
                    {
                        ws.Cells[i + n, 3].Value = "SI";
                        ws.Cells[i + n, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    }
                }  
            }

            foreach (var item in model.DetallesPedidoConsulta)
            {


                if (item.PrecioAdicional != 0)
                {
                    cPedidoDetalle adicionales = new cPedidoDetalle();
                    adicionales = objPedidos.ObtenerPedidoDetallesEspecifico(Convert.ToInt32(item.Cod_PedidoDetalle));
                    adicionales.PedidosDetallesAdicionales = objPedidos.ObtenerPedidosDetallesAdicionales(Convert.ToInt32(item.Cod_PedidoDetalle));
                    i++;
                    ws.Cells[i + n, 1].Value = item.Producto;
                    ws.Cells[i + n, 2].Value = item.Cantidad;
                    if (item.CostoEmpaque == 0)
                    {
                        ws.Cells[i + n, 3].Value = "NO";
                        ws.Cells[i + n, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    }
                    else
                    {
                        ws.Cells[i + n, 3].Value = "SI";
                        ws.Cells[i + n, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    }



                    i++;
                    ws.Cells[i + n, 1].Value = "Adicionales:";
                    ws.Cells[i + n, 2].Value = "Nombre";
                    ws.Cells[i + n, 3].Value = "Cantidad";
                    string row = Convert.ToString(i + n);
                    row = "A" + row + ":K" + row;
                    ws.Cells[row].Style.Font.Bold = true;
                    foreach (var adic in adicionales.PedidosDetallesAdicionales)
                    {
                        i++;
                        ws.Cells[i + n, 2].Value = adic.Ingrediente.Descripcion;
                        ws.Cells[i + n, 3].Value = adic.Cantidad;
                    }
                    i++;

                }


            }

            var path = Server.MapPath(Url.Content("~/Content/img/Logo-Portarossa-png-B-N.png"));
            ws.Cells["A1:C8"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells["A1:C8"].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 255, 255));
            var picture = ws.Drawings.AddPicture("logo", System.Drawing.Image.FromFile(path));
            picture.SetPosition(0, 2, 0, 2);
            ws.Cells[ws.Dimension.Address].AutoFitColumns();
            pck.SaveAs(ms);

            ms.Position = 0;
            return new FileStreamResult(ms, "application/xlsx")
            {
                FileDownloadName = "Reporte_Pedido" + DateTime.Now.ToString() + ".xlsx"
            };

        }

        



        #region Pedido

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 11/10/2016
        /// @Descripción: Metodo que actualiza un pedido
        /// </summary>
        /// <param name="pPedido"></param>
        /// <returns>Json</returns>
        public ActionResult ActualizarPedido (cPedido pPedido)
        {
            int pIdUsuario = int.Parse( User.Identity.AuthenticationType);
            cMensajes mensaje =objPedidos.ActualizarPedido(pPedido, pIdUsuario);
            if (mensaje.OperacionSatisfactoria)
                mensaje.VistaParcial1 = RenderViewToString(ControllerContext, "Pedidos/_PedidosTable", objPedidos.ObtenerListaPedidoConsulta(null) , true);
            return Json(mensaje);
        }
        #endregion

        #region PedidoConsulta

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 06/10/2016
        /// @Descripción: Obtiene la consulta de un pedido
        /// </summary>
        /// <param name="pCod_Productos"></param>
        /// <returns>Lista de pedido consulta</returns>
        public ActionResult ObtenerPedidosConsulta(cFiltroPedido pFiltroPedido)
        {
            return PartialView("Pedidos/_PedidosTable", objPedidos.ObtenerListaPedidoConsulta(pFiltroPedido));
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 04/10/2016
        /// @Descripción: Metodo que obtiene la lista de pedidos consulta
        /// </summary>
        /// <returns>Partial View</returns>
        public ActionResult ObtenerPedidosView()
        {
            return PartialView("Pedidos/_PedidosTable", objPedidos.ObtenerListaPedidoConsulta(null));
        }
        #endregion

        #region DetallesPedidos


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 04/10/2016
        /// @Descripción: Metodo que obtiene la lista de detalles pedidos
        /// </summary>
        /// <returns>Partial View</returns>
        public ActionResult ObtenerDetallePedidos (int pCod_Pedido)
        {
            return PartialView("DetallesPedido/_DetallesPedidosForm", objPedidos.ObtenerPedido(pCod_Pedido));
        }
        #endregion

        #region PedidosDetallesAdicionales

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 04/10/2016
        /// @Descripción: Metodo que obtiene la lista de adicionales de detalle pedidos
        /// </summary>
        /// <param name="pCod_PedidoDetalles"></param>
        /// <returns>Partial View</returns>
        public ActionResult ObtenerPedidosDetallesAdicionales(int pCod_PedidoDetalles)
        {
            cPedidoDetalle p =objPedidos.ObtenerPedidoDetallesEspecifico(pCod_PedidoDetalles);
            p.PedidosDetallesAdicionales = objPedidos.ObtenerPedidosDetallesAdicionales(pCod_PedidoDetalles);
            return PartialView("DetallesPedido/_DetalleAdicionales", p);//, 
        }
        #endregion
    }
}