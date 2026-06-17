using Microsoft.AspNet.Identity;
using Newtonsoft.Json;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace PortaRossa.Models
{
    public class MenuViewModels
    {
        _SVPortaRosaWeb.PortaRosaWebClient _SvPortaRosa = new _SVPortaRosaWeb.PortaRosaWebClient();


        #region IngredientesxProducto 
        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 01/10/2016
        /// @Descripción: Lista de ingredientes por productos
        /// /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns>Lista de ingredientes por productos</returns>
        public List<cProductosxIngredientes> ObtenerIngredientesxProducto(int pCod_Producto)
        {
            return JsonConvert.DeserializeObject<List<cProductosxIngredientes>>(_SvPortaRosa.ObtenerIngredientesxProductos(pCod_Producto));
        }



        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 01/10/2016
        /// @Descripción: Lista de ingredientes activos por productos 
        /// /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns>Lista de ingredientes activos por productos</returns>
        public List<cProductosxIngredientes> ObtenerIngredientesActivosxProductos(int pCod_Producto)
        {
            return JsonConvert.DeserializeObject<List<cProductosxIngredientes>>(_SvPortaRosa.ObtenerIngredientesActivosxProductos(pCod_Producto));
        }

        #endregion

        #region PatronesxProducto 

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 01/10/2016
        /// @Descripción: Lista de Patrones por productos
        /// /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns>Lista de Patrones por productos</returns>
        public List<cProductosxPatrones> ObtenerPatronesxProducto(int pCod_Producto)
        {
            return JsonConvert.DeserializeObject<List<cProductosxPatrones>>(_SvPortaRosa.ObtenerPatronesxProductos(pCod_Producto));
        }

        #endregion

        #region ingredientes
        public List<cIngredientes> ObtenerIngredientes()
        {
            List<cIngredientes> ingredientes = JsonConvert.DeserializeObject<List<cIngredientes>>(_SvPortaRosa.ObtenerIngredientes());
            if (ingredientes.Count() > 0)
            {
                ingredientes = ingredientes.OrderByDescending(x => x.Cod_Ingrediente).ToList();
            }
            return ingredientes;
        }

        //public cIngredientes ObtenerIngredienteVista(int Cod_Ingrediente)
        //{
        //    return JsonConvert.DeserializeObject<cIngredientes>(_SvPortaRosa.ObtenerIngredienteEspecifico(Cod_Ingrediente));
        //}

        //public bool ValidarIngredientes(cIngredientes pIngrediente)
        //{
        //    bool resultado = true;
        //    List<cIngredientes> ingredientes = ObtenerIngredientes();
        //    if (pIngrediente.Cod_Ingrediente == null)
        //    {
        //        if (ingredientes.Where(x => x.Descripcion == pIngrediente.Descripcion).Count() > 0)
        //            resultado = false;
        //    }
        //    else
        //    {
        //        if (ingredientes.Where(x => x.Descripcion == pIngrediente.Descripcion && x.Cod_Ingrediente != pIngrediente.Cod_Ingrediente).Count() > 0)
        //            resultado = false;
        //    }
        //    return resultado;
        //}

        //public cMensajes InsertarModificarIngredientes(cIngredientes pIngrediente)
        //{
        //    cMensajes Mensaje = new cMensajes();
        //    if (ValidarIngredientes(pIngrediente))
        //    {
        //        Mensaje.OperacionSatisfactoria = _SvPortaRosa.InsertarModificarPatronesxIngredientes(pIngrediente);
        //        if (Mensaje.OperacionSatisfactoria && (pIngrediente.Cod_Ingrediente == null || pIngrediente.Cod_Ingrediente == 0))
        //            Mensaje.Mensaje = "Ingrediente Insertado con éxito";
        //        if (Mensaje.OperacionSatisfactoria && pIngrediente.Cod_Ingrediente > 0)
        //            Mensaje.Mensaje = "Ingrediente Mofidicado con éxito";
        //    }
        //    else
        //    {
        //        Mensaje.OperacionSatisfactoria = false;
        //        Mensaje.Mensaje = "El ingrediente ya se encuentra en el sistema.";

        //    }

        //    return Mensaje;

        //}

        #endregion

        #region Carousel Productos
        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 29/09/2016
        /// @Descripción: Obtiene un producto en especifico
        /// /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns>Producto</returns>
        public cProductos ObtenerProducto(int pCod_Producto)
        {
            cProductos Producto = new cProductos();
            if (pCod_Producto != 0)
            {
                List<cIngredientes> Ingredientes = ObtenerIngredientes().Where(x => x.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).ToList();
                Producto = JsonConvert.DeserializeObject<cProductos>(_SvPortaRosa.ObtenerProducto(pCod_Producto));
                Producto.IngredientesAdicionales = Ingredientes;
                List<cProductosxIngredientes> ProductosxIngredientes = ObtenerIngredientesxProducto(pCod_Producto);
                List<cProductosxPatrones> ProductosxPatrones = ObtenerPatronesxProducto(pCod_Producto).Where(x => x.Patron.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).ToList();
                Producto.ProductosxIngredientes = ProductosxIngredientes;
                Producto.ProductosxPatrones = ProductosxPatrones;
            }
            return Producto;
        }

        public List<cProductos> ObtenerProductosCarousel()
        {
            return JsonConvert.DeserializeObject<List<cProductos>>(_SvPortaRosa.ObtenerProductosActivosCarousel());
        }
        #endregion

        #region PedidoDetallesAdicionalesTemporal

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 26/10/2016
        /// @Descripción: Lista de ingredientes por patrones temporal
        /// /// </summary>
        /// <param name="pCod_Patron"></param>
        /// <returns>Lista de  ingredientes por patrones temporal</returns>
        public List<cPedidoDetallesAdicionalesTemporal> ObtenerPedidoDetallesAdicionalesTemporal(int pCod_Patron)
        {
            return JsonConvert.DeserializeObject<List<cPedidoDetallesAdicionalesTemporal>>(_SvPortaRosa.ObtenerPedidoDetallesAdicionalesTemporal(pCod_Patron));
        }

        #endregion

        #region PedidoDetallesTemporal

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 28/03/2017
        /// @Descripción: Obtiene la cantidad de detalles pedido (productos) que el cliente tiene en el carrito
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>int</returns>
        public int ContadorDetallesPedidoTemporal(int pCod_Cliente)
        {
            return _SvPortaRosa.ContadorDetallesPedidoTemporal(pCod_Cliente);
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 31/10/2016
        /// @Descripción: Metodo que obtiene la lista de detalles pedidos temporal por medio de un sp spConsultarPedidosDetalles
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Liata de detalles pedido  temporal consulta(sp) </returns>
        public List<cPedidoDetallesConsultaTemporal> ObtenerListaPedidoDetallesTemporal(int pCod_Cliente)
        {
            return JsonConvert.DeserializeObject<List<cPedidoDetallesConsultaTemporal>>(_SvPortaRosa.ObtenerListaPedidoDetallesTemporal(pCod_Cliente));
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 01/11/2016
        /// @Descripción: Elimina un detalle temporal del pedido temporal
        /// </summary>
        /// <param name="pCod_PedidoDetalle"></param>
        /// <returns>booleano</returns>
        public bool EliminarDetallesPedidosTemporal(int pCod_PedidoDetalle)
        {
            return _SvPortaRosa.EliminarDetallesPedidosTemporal(pCod_PedidoDetalle);
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 03/11/2016
        /// @Descripción: Actualiza la cantidad en detalle pedido temporal
        /// </summary>
        /// <param name="pPedidoDetalleTemporal"></param>
        /// <returns>cMensaje</returns>
        public cMensajes ActualizarCantidadDetallePedidoTemporal(int pCantidad, long pCod_DetallePedido)
        {
            cMensajes Mensaje = new cMensajes();
            if ((pCantidad > 0) && (pCantidad < 99))
            {
                cPedidoDetallesTemporal Detalle = new cPedidoDetallesTemporal();
                Detalle.Cantidad = pCantidad;
                Detalle.Cod_PedidoDetalle = pCod_DetallePedido;
                Mensaje.OperacionSatisfactoria = _SvPortaRosa.ActualizarCantidadDetallePedidoTemporal(Detalle);
                Mensaje.Mensaje = "Cantidad actualizada";
            }
            else
            {
                Mensaje.OperacionSatisfactoria = false;
                Mensaje.Mensaje = "Cantidad no permitida";
            }
            return Mensaje;
        }

        #endregion

        #region PedidoTemporal


        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 04/11/2016
        /// @Descripción: Obtiene un detalle pedido temporal con un producto en especifico con los patrones, ingredientes por defecto y adicionales.
        /// /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <param name="pCod_DetallePedido"></param>
        /// <param name="pCod_Pedido"></param>
        /// <returns>Producto</returns>
        public cPedidoTemporal ObtenerDetallesProductosTemporal(int pCod_Producto, int pCod_DetallePedido, int pCod_Pedido)
        {
            return JsonConvert.DeserializeObject<cPedidoTemporal>(_SvPortaRosa.ObtenerDetallesProductosTemporal(pCod_Producto, pCod_DetallePedido, pCod_Pedido));
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 21/03/2017
        /// @Descripción: Lista de ingredientes por patrones temporal ligado al pedido temporal
        /// /// </summary>
        /// <param name="pCod_Patron"></param>
        /// <returns>Lista de  ingredientes por patrones temporal al pedido temporal</returns>
        public cEmpaque ObtenerEmpaquexPatron(int pCod_Patron)
        {

            cEmpaque Empaque = JsonConvert.DeserializeObject<List<cEmpaque>>(_SvPortaRosa.ObtenerListaEmpaques()).Where(x => x.Cod_Patron == pCod_Patron).FirstOrDefault();
            return Empaque;

        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 26/10/2016
        /// @Descripción: Lista de ingredientes por patrones temporal ligado al pedido temporal
        /// /// </summary>
        /// <param name="pCod_Patron"></param>
        /// <returns>Lista de  ingredientes por patrones temporal al pedido temporal</returns>
        public cPedidoTemporal ObtenerDetallesIngredientesAdicionales(int pCod_Patron)
        {
            cPedidoTemporal Pedido = new cPedidoTemporal();
            cPedidoDetallesTemporal DetallePedido = new cPedidoDetallesTemporal();
            DetallePedido.Empaque = ObtenerEmpaquexPatron(pCod_Patron);

            DetallePedido.PedidosDetallesAdicionales = ObtenerPedidoDetallesAdicionalesTemporal(pCod_Patron);
            Pedido.DetallesPedido = DetallePedido;
            return Pedido;
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 26/10/2016
        /// @Descripción: Lista de ingredientes adicionales del detalle temporal 
        /// /// </summary>
        /// <param name="pCod_Patron"></param>
        /// <returns>Lista de ingredientes adicionales del detalle temporal</returns>
        public cPedidoTemporal ObtenerDetallesIngredientesAdicionalesExistente(long pCod_DetallePedido, int pCod_Patron)
        {
            cPedidoTemporal Pedido = new cPedidoTemporal();
            cPedidoDetallesTemporal DetallePedido = new cPedidoDetallesTemporal();
            DetallePedido.PedidosDetallesAdicionales = JsonConvert.DeserializeObject<List<cPedidoDetallesAdicionalesTemporal>>(_SvPortaRosa.ObtenerIngredientesAdicionalesxDetalleTemporal(pCod_DetallePedido, pCod_Patron));
            Pedido.DetallesPedido = DetallePedido;
            return Pedido;
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 27/10/2016
        /// @Descripción: valida el detalle del pedido 
        /// </summary>
        /// <param name="pDetalles"></param>
        /// <returns>cMensaje</returns>
        public cMensajes ValidarDetallePedido(cPedidoTemporal pPedido)
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje.OperacionSatisfactoria = false;
            if (pPedido != null)
            {
                Mensaje.OperacionSatisfactoria = true;
                if (pPedido.DetallesPedido.Monto <= 0)
                {
                    Mensaje.Mensaje = "Monto invalido";
                    Mensaje.OperacionSatisfactoria = false;
                }
                if (pPedido.DetallesPedido.PedidosDetallesAdicionales != null)
                    pPedido.DetallesPedido.PedidosDetallesAdicionales = pPedido.DetallesPedido.PedidosDetallesAdicionales.Where(x => x.Ingrediente != null).ToList();

                if (pPedido.DetallesPedido.Cantidad < 0)
                {
                    Mensaje.Mensaje = "Debe ingresar una cantidad aceptable";
                    Mensaje.OperacionSatisfactoria = false;
                }
                if ((pPedido.DetallesPedido.Cod_Patron == 0) || (pPedido.DetallesPedido.Cod_Patron == null))
                {
                    Mensaje.Mensaje = "Debe seleccionar un patrón";
                    Mensaje.OperacionSatisfactoria = false;
                }
                if ((pPedido.DetallesPedido.IngredientesPedidoDetalle != null))
                {

                    //List<cPedidosDetalleIngredienteTemporal> listaActivos = pPedido.DetallesPedido.IngredientesPedidoDetalle.Where(x => x.Activo == true).ToList();
                    if (pPedido.DetallesPedido.IngredientesPedidoDetalle.Where(x => x.Activo == true).Count() <= 0)
                    {
                        Mensaje.Mensaje = "Debe seleccionar al menos un ingrediente principal";
                        Mensaje.OperacionSatisfactoria = false;
                    }
                    else
                    {
                        string observacion = " ";
                        bool isModificable = false;
                        List<cPedidosDetalleIngredienteTemporal> ListaIngreActivos = new List<cPedidosDetalleIngredienteTemporal>();
                        List<cProductosxIngredientes> IngredientesxProductos = ObtenerIngredientesActivosxProductos(pPedido.DetallesPedido.Cod_Producto);
                        foreach (var item in pPedido.DetallesPedido.IngredientesPedidoDetalle)
                        {
                            isModificable = IngredientesxProductos.Where(x => x.Cod_Ingrediente == item.Cod_Ingrediente).FirstOrDefault().IndModificable;
                            if ((!item.Activo) && (!isModificable))
                                observacion += "-Sin " + item.Ingrediente.Descripcion + " ";

                            else
                            {
                                item.Activo = true;
                                ListaIngreActivos.Add(item);
                            }

                        }
                        pPedido.DetallesPedido.IngredientesPedidoDetalle = ListaIngreActivos;
                        pPedido.DetallesPedido.Observacion = observacion;
                        //pPedido.DetallesPedido.IngredientesPedidoDetalle = listaActivos;
                    }
                }

            }
            return Mensaje;
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 27/10/2016
        /// @Descripción: Inserta o modifica un pedido temporal
        /// </summary>
        /// <param name="pDetalles"></param>
        /// <returns>cMensaje</returns>
        public cMensajes addPedidoTemporal(cPedidoTemporal pPedido)
        {
            cMensajes mensaje = new cMensajes();
            mensaje.OperacionSatisfactoria = _SvPortaRosa.InsertarPedidoTemporal(pPedido);
            if (mensaje.OperacionSatisfactoria && pPedido.DetallesPedido.Cod_PedidoDetalle == 0)
                mensaje.Mensaje = "Pizza agregada al carrito de compras";
            else
                  if (mensaje.OperacionSatisfactoria && pPedido.DetallesPedido.Cod_PedidoDetalle != 0)
                mensaje.Mensaje = "Pizza modificada";
            return mensaje;
        }

        public bool InsertarDireccionPedidoTemporal(cPedidoTemporal pPedido)
        {
            return _SvPortaRosa.InsertarDireccionPedidoTemporal(pPedido);
        }


        public cPedidoTemporal ObtenerPedidoTemporal(long pCodPedidoTemporal)
        {
            return _SvPortaRosa.ObtenerPedidoTemporal(pCodPedidoTemporal);
        }
        #endregion

        #region MisPedidos
        public List<cPedidoConsulta> ObtenerListaPedidoConsultaxCliente(int pCod_Cliente)
        {
            cFiltroPedido filtro = new cFiltroPedido();
            filtro.Cod_Cliente = pCod_Cliente;
            var fecha = "19000101";
            filtro.FechaDesde = DateTime.ParseExact(fecha, "yyyyMMdd", null);
            filtro.FechaHasta = DateTime.ParseExact(fecha, "yyyyMMdd", null);
            filtro.Cod_EstatusPedidos = 0;
            List<cPedidoConsulta> pedidoc = JsonConvert.DeserializeObject<List<cPedidoConsulta>>(_SvPortaRosa.ObtenerListaPedidoConsulta(filtro));
            return pedidoc.OrderByDescending(x => x.Pedido).ToList();
        }


        #region Direccion

        public cDireccion ObtenerDireccionCliente(int pCod_Cliente)
        {
            return JsonConvert.DeserializeObject<cDireccion>(_SvPortaRosa.ObtenerDireccionCliente(pCod_Cliente));
        }

        #endregion


        #region Pedido

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 06/10/2016
        /// @Descripción: Obtiene todos los estatus de un pedido
        /// </summary>
        /// <returns>Lista de estatus de un pedido</returns>
        public List<cPedido> ObtenerPedidos()
        {
            return JsonConvert.DeserializeObject<List<cPedido>>(_SvPortaRosa.ObtenerPedidos());
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 06/10/2016
        /// @Descripción: Obtiene un pedido en especifico
        /// </summary>
        /// <param name="pCod_Pedido"></param>
        /// <returns>Pedido</returns>
        public cPedido ObtenerPedido(int pCod_Pedido)
        {
            List<cPedido> p = ObtenerPedidos();
            cPedido Pedido = ObtenerPedidos().Where(x => x.Cod_Pedido == pCod_Pedido).FirstOrDefault();
            List<cDireccion> direciones = JsonConvert.DeserializeObject<List<cDireccion>>(_SvPortaRosa.ObtenerListaDireccionCliente((int)Pedido.Cod_Cliente)).ToList();
            if (Pedido != null)
            {
                Pedido.DetallesPedidoConsulta = ObtenerPedidoDetallesConsulta(pCod_Pedido);
                Pedido.ActualizacionesPedidos = ObtenerActualizacionesxPedido(pCod_Pedido);
                Pedido.Cliente.Direccion = direciones.Where(x => x.Cod_Direccion == Pedido.Cod_Direccion).FirstOrDefault();
                return Pedido;
            }
            return null;
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 06/10/2016
        /// @Descripción: Valida que los campos de pedido
        /// </summary>
        /// <param name="pPedido"></param>
        /// <returns>cMensaje</returns>
        public cMensajes ValidarPedido(cPedido pPedido)
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje.OperacionSatisfactoria = true;
            List<cPedido> Pedidos = ObtenerPedidos();
            if (Pedidos != null)
            {
                if ((pPedido.NumeroFactura == null) || (pPedido.NumeroFactura <= 0) && (pPedido.Cod_EstatusPedidos == (int)cEstatusPedidos.Tipo_Estatus.Enviado))
                {
                    Mensaje.Mensaje = "Para enviar el pedido se debe ingresar un número de factura valido.";
                    Mensaje.OperacionSatisfactoria = false;
                }
                else
                {
                    if (Pedidos.Where(x => x.NumeroFactura == pPedido.NumeroFactura && x.Cod_Pedido != pPedido.Cod_Pedido).Count() > 0)
                    {
                        Mensaje.Mensaje = "Ya se encuentra registrado ese número de factura.";
                        Mensaje.OperacionSatisfactoria = false;
                    }
                }
            }
            return Mensaje;
        }


        public cPedido ObtenerxPedido(long Cod_Pedido)
        {
            cPedido pedido = JsonConvert.DeserializeObject<cPedido>(_SvPortaRosa.ObtenerxPedido(Cod_Pedido));
            return pedido;
        }

        #endregion

        #endregion

        #region PedidoDetallesConsulta 

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Obtiene los detalles de un pedido (consulta SP)
        /// </summary>
        /// <param name="pCod_Pedido"></param>
        /// <returns>Lista de detalle pedidos consulta</returns>
        public List<cPedidoDetallesConsulta> ObtenerPedidoDetallesConsulta(int pCod_Pedido)
        {
            return JsonConvert.DeserializeObject<List<cPedidoDetallesConsulta>>(_SvPortaRosa.ObtenerListaPedidoDetallesConsulta(pCod_Pedido));
        }

        #endregion

        #region ActualizacionesPedidos

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Obtiene las actualizaciones de un pedido
        /// </summary>
        /// <param name="pCod_Pedido"></param>
        /// <returns>Lista con las actualizaciones de pedido</returns>
        public List<cActualizacionesPedidos> ObtenerActualizacionesxPedido(int pCod_Pedido)
        {
            return JsonConvert.DeserializeObject<List<cActualizacionesPedidos>>(_SvPortaRosa.ObtenerActualizacionesxPedido(pCod_Pedido));
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Agrega una actualizacion de un pedido
        /// </summary>
        /// <param name="pCod_Pedido"></param>
        /// <param name="pCod_EstatusPedidos"></param>
        /// <param name="pIdUsuario"></param>
        /// <returns>Boolenao</returns>
        public bool AgregarActualizacionesPedido(long pCod_Pedido, int pCod_EstatusPedidos, int pIdUsuario)
        {
            cActualizacionesPedidos Actualizaciones = new cActualizacionesPedidos();
            Actualizaciones.Cod_Pedido = pCod_Pedido;
            Actualizaciones.Cod_Usuario = pIdUsuario;
            Actualizaciones.Cod_EstatusPedidos = pCod_EstatusPedidos;
            Actualizaciones.Fecha = DateTime.Now;
            if (_SvPortaRosa.AgregarActualizacionesPedido(Actualizaciones))
                return true;

            return false;

        }
        #endregion

        #region PedidoDetalles

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Obtiene un detalle de un pedido en especifico
        /// </summary>
        /// <param name="pCod_PedidoDetalle"></param>
        /// <returns>Detalle pedido</returns>
        public cPedidoDetalle ObtenerPedidoDetallesEspecifico(int pCod_PedidoDetalle)
        {
            return JsonConvert.DeserializeObject<cPedidoDetalle>(_SvPortaRosa.ObtenerPedidoDetallesEspecifico(pCod_PedidoDetalle));
        }

        #region PedidosDetallesAdicionales

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Obtiene los adicionales de un detalle de un pedido
        /// </summary>
        /// <param name="pCod_PedidoDetalle"></param>
        /// <returns>Lista de adicionales de detalles pedido</returns>
        public List<cPedidosDetallesAdicionales> ObtenerPedidosDetallesAdicionales(int pCod_PedidoDetalles)
        {
            List<cPedidosDetallesAdicionales> p = JsonConvert.DeserializeObject<List<cPedidosDetallesAdicionales>>(_SvPortaRosa.ObtenerPedidosDetallesAdicionales(pCod_PedidoDetalles));
            return p;
        }

        #endregion

        #endregion

        #region Empresa
        public cEmpresa ObtenerEmpresa()
        {
            return JsonConvert.DeserializeObject<cEmpresa>(_SvPortaRosa.ObtenerEmpresa());
        }
        #endregion

        #region CarritoaPedido
        public bool InsertarPedidoxTemporal(long CodPedidoTemporal, int pCod_Direccion)
        {
            return _SvPortaRosa.InsertarPedidoxTemporal(CodPedidoTemporal, pCod_Direccion);
        }

        public bool InsertarPedidoxTemporalPP(long CodPedidoTemporal, decimal pAmount, bool pIdReturnCode, string pValue, string pDescription, Int16 pIdCardType)
        {
            return _SvPortaRosa.InsertarPedidoxTemporalPP(CodPedidoTemporal, pAmount, pIdReturnCode, pValue, pDescription, pIdCardType);
        }
        #endregion

        #region DireccionCliente

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 02/12/2016
        /// @Descripción: Metodo que obtiene lista de direccion de un cliente 
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Lista de direcciones de un cliente</returns>
        public List<cDireccion> ObtenerListaDireccionCliente(int pCod_Cliente)
        {
            List<cDireccion> lista = JsonConvert.DeserializeObject<List<cDireccion>>(_SvPortaRosa.ObtenerListaDireccionCliente(pCod_Cliente));
            lista = lista.Where(x => x.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).ToList();
            return lista;
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 02/12/2016
        /// @Descripción: Metodo que inserta la direccion de un cliente 
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Booleano</returns>
        public int AddDireccionCliente(cDireccion pDireccion)
        {
            return _SvPortaRosa.InsertarDireccionCliente(pDireccion);
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 02/12/2016
        /// @Descripción: Metodo que desactiva una direccion de un cliente 
        /// </summary>
        /// <param name="pCod_Direccion"></param>
        /// <returns>Booleano</returns>
        public bool DesactivarDireccionCliente(int pCod_Direccion)
        {
            return _SvPortaRosa.DesactivarDireccionCliente(pCod_Direccion);
        }
        /// <summary>
        /// @Autor: Yusmary Serrano
        /// @Fecha Creacion: 14/02/2018
        /// @Descripción: Metodo que devuelve una lista de las zonas activas
        /// </summary>
        /// <param name=""></param>
        /// <returns>lista</returns>
        public List<cSubDivisionTerritorial> ListaZonasactivas()
        {
            List<cSubDivisionTerritorial> LZonasactivas = JsonConvert.DeserializeObject<List<cSubDivisionTerritorial>>(_SvPortaRosa.ListaZonasactivas());
            return LZonasactivas;

        }

        /// <summary>
        /// @Autor: Yusmary Serrano
        /// @Fecha Creacion: 14/02/2018
        /// @Descripción: Metodo que devuelve una lista de las zonas activas y que tengan localidades asociadas
        /// </summary>
        /// <param name=""></param>
        /// <returns>lista</returns>
        public List<cSubDivisionTerritorial> ListaZonasConLocalidades()
        {
          var LZonasConlocalidades = JsonConvert.DeserializeObject<List<cSubDivisionTerritorial>>(_SvPortaRosa.ListaZonasConLocalidades());
            if (LZonasConlocalidades != null)
                LZonasConlocalidades = LZonasConlocalidades.OrderBy(x => x.Descripcion).ToList();
            return LZonasConlocalidades;

           

        }
        /// @Autor: Yusmary Serrano
        /// @Fecha Creacion: 14/02/2018
        /// @Descripción: Metodo que devuelve una lista de las las localidades segun una zona especifica
        /// </summary>
        /// <param name="">pIdZona</param>
        /// <returns>lista</returns>
        public List<cLocalidades> ObtenerListaLocalidades(int pIdZona)
        {
            List<cLocalidades> lista = JsonConvert.DeserializeObject<List<cLocalidades>>(_SvPortaRosa.ObtenerListaLocalidades(pIdZona));
            lista = lista.Where(x => x.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).ToList();
            return lista;
        }

        /// <summary>
        /// @Autor:  Yusmary serrano
        /// @Fecha Creacion 02/02/2018
        /// @Descripción: Método que devuelve una localidad en especifico.
        /// /// </summary>
        /// <param name="Pzonas></param>
        /// <returns>una zona</returns>
        public cLocalidades ObtenerLocalidadEspecifica(int pCod_Localidad)
        {
            return JsonConvert.DeserializeObject<cLocalidades>(_SvPortaRosa.ObtenerLocalidadEspecifica(pCod_Localidad));

        }

        /// <summary>
        /// @Autor:  Yusmary serrano
        /// @Fecha Creacion 02/02/2018
        /// @Descripción: Método que devuelve una zona en especifico.
        /// /// </summary>
        /// <param name="Pzonas></param>
        /// <returns>una zona</returns>
        public cSubDivisionTerritorial ObtenerZonaEspecifica(int Pzonas)
        {
            return JsonConvert.DeserializeObject<cSubDivisionTerritorial>(_SvPortaRosa.ObtenerZonaEspecifica(Pzonas));

        }

        ///// @Autor: Yusmary Serrano
        ///// @Fecha Creacion: 14/02/2018
        ///// @Descripción: Metodo que devuelve una lista de las las localidades y sus zonas 
        ///// </summary>
        ///// <param name=""></param>
        ///// <returns>lista</returns>
        //public List<cZonasdeAtencion> ObtenerListaLocalidadesZonas()
        //{
        //    List<cZonasdeAtencion> lista = JsonConvert.DeserializeObject<List<cZonasdeAtencion>>(_SvPortaRosa.ObtenerListaLocalidadesZonas());
        //    return lista;
        //}

        /// @Autor: Yusmary Serrano
        /// @Fecha Creacion: 14/02/2018
        /// @Descripción: Metodo que devuelve una lista de las las localidades y sus zonas 
        /// </summary>
        /// <param name=""></param>
        /// <returns>lista</returns>
        public List<cLocalidades> ListaActivaLocalidades()
        {
            List<cLocalidades> lista = JsonConvert.DeserializeObject<List<cLocalidades>>(_SvPortaRosa.ListaActivaLocalidades());
            return lista;
        }
        #endregion


        #region Envio

        public decimal ObtenerCostoEnvio(int cantidad)
        {
            return _SvPortaRosa.ObtenerCostoEnvio(cantidad);
        }

        #endregion


        #region Horario

        

        public cHorarioAtencion horarioDeAtencion()
        {

            using (var client = new _SVPortaRosaWeb.PortaRosaWebClient())
            {

                string temp = Path.GetTempPath();
                string dire = temp + @"ErrorPortaRossa\";

                if (!Directory.Exists(dire))
                {
                    Directory.CreateDirectory(dire);
                }
                string filePath2 = dire + @"Error.txt";

                using (StreamWriter writer = new StreamWriter(filePath2, true))
                {
                    writer.WriteLine("Entrando en MenuViewModels.cs horarioDeAtencion()" + ". Date :" + DateTime.Now.ToString());
                    writer.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                    writer.WriteLine("Date :" + DateTime.Now.ToString());
                    writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
                }

                try
                {
                    Console.WriteLine(client.horarioDeAtencion());
                }
                catch (ProtocolException e)
                {
                    var webException = e.InnerException as WebException;

                    if (webException == null || webException.Response == null)
                        return null;
                    
                    var responseStream = webException.Response.GetResponseStream() as MemoryStream;

                    if (responseStream == null)
                        return null;

                    var responseBytes = responseStream.ToArray();

                    var responseString = Encoding.UTF8.GetString(responseBytes);

                    if (string.IsNullOrEmpty(responseString))
                        Console.WriteLine(e);
                    else
                        Console.WriteLine(responseString);  




                    
                }
                catch (Exception exe)
                {

                    var properties = exe.GetType()
                            .GetProperties();
                    var fields = properties
                                     .Select(property => new {
                                         Name = property.Name,
                                         Value = property.GetValue(exe, null)
                                     })
                                     .Select(x => String.Format(
                                         "{0} = {1}",
                                         x.Name,
                                         x.Value != null ? x.Value.ToString() : String.Empty
                                     ));
                    String error = String.Join("\n", fields);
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
                        writer.WriteLine("Exception MenuViewModels.cs horarioDeAtencion()" + ". Date :" + DateTime.Now.ToString());
                        writer.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                        writer.WriteLine("Message :" + error + "Date :" + DateTime.Now.ToString());
                        writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
                    }

                    Console.WriteLine(exe);
                }
            }
            cHorarioAtencion Horario = JsonConvert.DeserializeObject<cHorarioAtencion>(_SvPortaRosa.horarioDeAtencion());

            if (Horario != null)
            {
                if (Horario.AtencionCliente != null)
                {
                    Horario.AtencionCliente.MensajeAMostrar = Horario.AtencionCliente.MensajeAMostrar.Replace(Environment.NewLine, "<br />");
                }
            }
            return Horario;
        }
        #endregion


        public cLlaves ObtenerLlaves(int a, int b)
        {
            return JsonConvert.DeserializeObject<cLlaves>(_SvPortaRosa.ObtenerLlaves(a, b));
        }

        public cCliente ObtenerxCliente(int pcod_cliente)
        {
            return JsonConvert.DeserializeObject<cCliente>(_SvPortaRosa.ObtenerxCliente(pcod_cliente));
        }

        public Boolean InsertarEnvioInstaPago(cInstaPago pInstaPago)
        {
            return _SvPortaRosa.InsertarEnvioInstaPago(pInstaPago);
        }

        public Boolean InsertarInstaPagoRS(cInstaPagoRS pInstaPagoRS)
        {
            return _SvPortaRosa.InsertarInstaPagoRS(pInstaPagoRS);
        }

        public cPedido BuscarPedidoVoucher(int voucher)
        {
            return JsonConvert.DeserializeObject<cPedido>(_SvPortaRosa.BuscarPedidoVoucher(voucher));
        }
        

    }
}