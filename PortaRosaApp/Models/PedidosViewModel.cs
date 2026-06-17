using Newtonsoft.Json;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortaRosaApp.Models
{
    /// <summary>
    /// @Autor:  Raul Meneses
    /// @Fecha Creacion: 26/09/2016
    /// @Descripción: View  Model de la clase Pedidos
    /// </summary>
    public class PedidosViewModel
    {
        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 06/10/2016
        /// @Descripción: Referencia al servicio Porta Rossa.
        /// </summary>
        _SVPortaRosaWeb.PortaRosaWebClient _SvPortaRosa = new _SVPortaRosaWeb.PortaRosaWebClient();

        MaestroViewModel objMaestro = new MaestroViewModel();

        #region EstatusPedidos

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 06/10/2016
        /// @Descripción: Obtiene todos los estatus de un pedido
        /// </summary>
        /// <returns>Lista de estatus de un pedido</returns>
        public List<cEstatusPedidos> ListaEstatusPedidos()
        {
            List<cEstatusPedidos> ListaEstatus =JsonConvert.DeserializeObject<List<cEstatusPedidos>>(_SvPortaRosa.ListaEstatusPedidos());
            
            return ListaEstatus;
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 11/11/2016
        /// @Descripción: Obtiene todos los estatus de un pedido FILTRADO, depende del estatus actual del pedido
        /// </summary>
        /// <returns>Lista de estatus de un pedido</returns>
        public List<cEstatusPedidos> ListaEstatusPedidosFiltrado(int pCod_EstatuPedido)
        {
            List<cEstatusPedidos> ListaEstatus = JsonConvert.DeserializeObject<List<cEstatusPedidos>>(_SvPortaRosa.ListaEstatusPedidos());
            if (pCod_EstatuPedido == (int)cEstatusPedidos.Tipo_Estatus.xPreparar) ListaEstatus = ListaEstatus.Where(x => x.Cod_EstatusPedidos == (int)cEstatusPedidos.Tipo_Estatus.xEnviar || x.Cod_EstatusPedidos == (int)cEstatusPedidos.Tipo_Estatus.Cancelado).ToList();

            if (pCod_EstatuPedido == (int)cEstatusPedidos.Tipo_Estatus.xEnviar)
                ListaEstatus = ListaEstatus.Where(x => x.Cod_EstatusPedidos == (int)cEstatusPedidos.Tipo_Estatus.Enviado || x.Cod_EstatusPedidos == (int)cEstatusPedidos.Tipo_Estatus.Cancelado).ToList();

            if (pCod_EstatuPedido == (int)cEstatusPedidos.Tipo_Estatus.Enviado)
                ListaEstatus = ListaEstatus.Where(x => x.Cod_EstatusPedidos == (int)cEstatusPedidos.Tipo_Estatus.Enviado).ToList();

            if (pCod_EstatuPedido == (int)cEstatusPedidos.Tipo_Estatus.Cancelado)
                ListaEstatus = ListaEstatus.Where(x => x.Cod_EstatusPedidos == (int)cEstatusPedidos.Tipo_Estatus.Cancelado).ToList();

            return ListaEstatus;
        }


        #endregion

        #region PedidoConsulta
        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 06/10/2016
        /// @Descripción: Obtiene los pedidos según un filtro o no (consulta).
        /// </summary>
        /// <param name="pFiltroPedido"></param>
        /// <returns>Lista de pedido consulta</returns>
        public List<cPedidoConsulta> ObtenerListaPedidoConsulta(cFiltroPedido pFiltroPedido)
        {
            if (pFiltroPedido == null)
            {
                pFiltroPedido = new cFiltroPedido();
                pFiltroPedido.FechaHasta = DateTime.Now;
                pFiltroPedido.FechaDesde = DateTime.Now.AddDays((int)cFiltroPedido.FILTRO_PEDIDO.FechaDesde);
                pFiltroPedido.Cod_Cliente = 0;
                pFiltroPedido.Cod_EstatusPedidos = 0;
            }
            else
            {
                pFiltroPedido.Cod_Cliente = 0;
                if (pFiltroPedido.Cod_EstatusPedidos == null)
                    pFiltroPedido.Cod_EstatusPedidos = 0;
            }
            List<cPedidoConsulta> pc = JsonConvert.DeserializeObject<List<cPedidoConsulta>>(_SvPortaRosa.ObtenerListaPedidoConsulta(pFiltroPedido));
            return pc.OrderBy(x => x.Pedido).ToList();

        }
        #endregion

        #region PedidoDetalle

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 06/10/2016
        /// @Descripción: Obtiene todos los detalles de un pedido
        /// </summary>
        /// <param name="pCod_Pedido"></param>
        /// <returns>Lista de detalles de un pedido</returns>
        public List<cPedidoDetalle> ObtenerPedidoDetalles(int pCod_Pedido)
        {
            return JsonConvert.DeserializeObject<List<cPedidoDetalle>>(_SvPortaRosa.ObtenerPedidoDetalles(pCod_Pedido));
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
            if (Pedido != null)
            {
                List<cDireccion> direciones = JsonConvert.DeserializeObject<List<cDireccion>>(_SvPortaRosa.ObtenerListaDireccionCliente((int)Pedido.Cod_Cliente)).ToList();
                Pedido.DetallesPedidoConsulta = ObtenerPedidoDetallesConsulta(pCod_Pedido);
                Pedido.ActualizacionesPedidos = ObtenerActualizacionesxPedido(pCod_Pedido);
                Pedido.Cliente.Direccion = objMaestro.ObtenerDireccionCliente((int)Pedido.Cod_Cliente);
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
                if ( ((pPedido.NumeroFactura== null) || (pPedido.NumeroFactura<=0)) && (pPedido.Cod_EstatusPedidos== (int)cEstatusPedidos.Tipo_Estatus.Enviado))
                {
                    Mensaje.Mensaje = "Para enviar el pedido se debe ingresar un número de factura válido.";
                    Mensaje.OperacionSatisfactoria = false;
                }else
                {
                    if (pPedido.NumeroFactura!=null)
                    {
                        if (Pedidos.Where(x => x.NumeroFactura == pPedido.NumeroFactura && x.Cod_Pedido != pPedido.Cod_Pedido).Count() > 0)
                        {
                            Mensaje.Mensaje = "Ya se encuentra registrado ese número de factura.";
                            Mensaje.OperacionSatisfactoria = false;
                        }
                    }
                    if (pPedido.NumeroFactura <= 0)
                    {
                        Mensaje.Mensaje = "Debe ingresar un número de factura valido.";
                        Mensaje.OperacionSatisfactoria = false;
                    }
                }
            }
            return Mensaje;
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 06/10/2016
        /// @Descripción: Actualiza o modifica un pedido
        /// </summary>
        /// <param name="pPedido"></param>
        /// <param name="pIdUsuario"></param>
        /// <returns>cMensaje</returns>
        public cMensajes ActualizarPedido(cPedido pPedido, int pIdUsuario)
        {
            cMensajes Mensaje = ValidarPedido(pPedido);
            if (Mensaje.OperacionSatisfactoria)
            {
                if (_SvPortaRosa.ActualizarPedido(pPedido))
                    AgregarActualizacionesPedido(pPedido.Cod_Pedido, (int)pPedido.Cod_EstatusPedidos, pIdUsuario);
                
                Mensaje.Mensaje = "Pedido guardado con éxito";
            }
            return Mensaje;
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
        public bool AgregarActualizacionesPedido (long pCod_Pedido, int pCod_EstatusPedidos, int pIdUsuario)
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

        #endregion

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
    }
}