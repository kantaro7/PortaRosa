using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace PortaRosaWCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IPortaRosaWeb" in both code and config file together.
    [ServiceContract]
    public interface IPortaRosaWeb
    {
        
        #region Configuracion
        [OperationContract]
        string ObtenerEnvio();
        [OperationContract]
        bool ModificarEnvio(cConfiguracion pConfiguracion);
        [OperationContract]
        decimal ObtenerCostoEnvio(int cantidad);
        #endregion
        #region Empresa
        [OperationContract]
        string ObtenerEmpresa();
        [OperationContract]
        bool ModificarEmpresa(cEmpresa pEmpresa);
        #endregion

        #region Maestros

        [OperationContract]
        string ObtenerImpuesto();

        [OperationContract]
        string ListaEstatus();
        #endregion

        #region Patrones

        [OperationContract]
        string ObtenerPatrones();

        [OperationContract]
        string ObtenerPatronEspecifico(int Cod_Patron);

        [OperationContract]
        bool InsertarPatrones(cPatrones pPatron);

        [OperationContract]
        bool ModificarPatrones(cPatrones pPatron);
        [OperationContract]
        string ObtenerUnidadesMedidas();

        [OperationContract]
        string ObtenerPatronxIngredientes(int pCod_Patron);

        #endregion

        #region Ingredientes

        [OperationContract]
        string ObtenerIngredientes();

        [OperationContract]
        string ObtenerIngredienteEspecifico(int Cod_Ingrediente);

        [OperationContract]
        bool InsertarModificarPatronesxIngredientes(cIngredientes pIngredientes);

        #endregion

        #region Productos 

        [OperationContract]
        string ObtenerProducto(int pCod_Producto);

        [OperationContract]
        string ObtenerProductos();

        [OperationContract]
        bool InsertarProducto(cProductos pProductos);

        [OperationContract]
        string ObtenerImagenProducto(int pCod_Producto);

        [OperationContract]
        string ObtenerProductosActivosCarousel();

        [OperationContract]
        bool VerificarDescripcion(string Descripcion);
        #endregion

        #region IngredientesxProducto 
        [OperationContract]
        string ObtenerIngredientesxProductos(int pCod_Producto);

        [OperationContract]
        string ObtenerIngredientesActivosxProductos(int pCod_Producto);
        #endregion

        #region PatronesxProducto 
        [OperationContract]
        string ObtenerPatronesxProductos(int pCod_Producto);
        #endregion

        #region Reporte Pedido
        [OperationContract]
        string ObtenerReportePedidoxFiltro(cFiltroReporte pFiltroReporte);

        [OperationContract]
        string ObtenerReportePedido();
        #endregion

        #region Pedido
        [OperationContract]
        string ObtenerListaPedidoConsulta(cFiltroPedido pFiltroPedido);

        [OperationContract]
        string ObtenerPedidos();

        [OperationContract]
        bool ActualizarPedido(cPedido pPedido);

        [OperationContract]
        string ObtenerxPedido(long Cod_Pedido);
        #endregion
       
        #region EstatusPedidos
        [OperationContract]
        string ListaEstatusPedidos();
        #endregion

        #region Cliente 
        [OperationContract]
        string ListaClientes();

       

        #region Login Cliente

        [OperationContract]
        string ValidarLoginCliente(cLogin pLogin);

        [OperationContract]
        string ObtenerxCliente(int pcod_Cliente);

        #endregion


        [OperationContract]
        bool RegistrarCliente(cCliente pCliente);

        [OperationContract]
        bool ModificarCliente(cCliente Pcliente);

        #endregion

        #region Direccion

        [OperationContract]
        string ObtenerDireccionCliente(int pCod_Cliente);

        [OperationContract]
        string ObtenerListaDireccionCliente(int pCod_Cliente);

        [OperationContract]
        int InsertarDireccionCliente(cDireccion pDireccion);

        [OperationContract]
        int ModificarDireccionCliente(cDireccion pDireccion);

        [OperationContract]
        bool DesactivarDireccionCliente(int pCod_Direccion);

        #endregion

        #region PedidoDetalle
        [OperationContract]
        string ObtenerPedidoDetalles(int pCod_Pedido);

        [OperationContract]
        string ObtenerPedidoDetallesEspecifico(int pCod_PedidoDetalle);
        #endregion

        #region ActualizacionesPedido
        [OperationContract]
        string ObtenerActualizacionesxPedido(int pCod_Pedido);

        [OperationContract]
        bool AgregarActualizacionesPedido(cActualizacionesPedidos pActualizacionesPedidos);
        #endregion

        #region PedidoDetallesConsulta
        [OperationContract]
        string ObtenerListaPedidoDetallesConsulta(int pCod_Pedido);
        #endregion

        #region PedidosDetallesAdicionales
        [OperationContract]
        string ObtenerPedidosDetallesAdicionales(int pCod_PedidoDetalle);

        [OperationContract]
        string ObtenerPedidoDetallesAdicionales(int pCod_Patron);
        #endregion

        #region Reporte Venta
        [OperationContract]
        string ObtenerReporteVentasxFiltro(cFiltroReporte pFiltroReporte);

        [OperationContract]
        string ObtenerReporteVentas();
        #endregion

        #region ProductoxIngredientesxPatron
        [OperationContract]
        string ObtenerDetallesProductos(int pCod_Producto, int pCod_DetallePedido);
        #endregion

        #region PedidoTemporal
        [OperationContract]
        bool InsertarPedidoTemporal(cPedidoTemporal pPedido);
        [OperationContract]
        bool InsertarDireccionPedidoTemporal(cPedidoTemporal pPedido);
        [OperationContract]
        cPedidoTemporal ObtenerPedidoTemporal(long pCodPedidoTemporal);
        #endregion


        #region PedidoDetallesAdicionalesTemporal
        [OperationContract]
        string ObtenerPedidoDetallesAdicionalesTemporal(int pCod_Patron);
        #endregion

        #region PedidosDetalleIngredienteTemporal
        [OperationContract]
        string ObtenerPedidosDetalleIngredienteTemporal(int pCod_Producto);
        #endregion
        
        #region PedidoDetallesConsulta
        [OperationContract]
        string ObtenerListaPedidoDetallesTemporal(int pCod_Cliente);
        #endregion

        #region PedidoDetalleTemporal

        [OperationContract]
        bool EliminarDetallesPedidosTemporal(int pCod_DetallePedido);

        [OperationContract]
        string ObtenerPedidoDetalleTemporal(int pCod_DetallePedido);

        [OperationContract]
        bool ActualizarCantidadDetallePedidoTemporal(cPedidoDetallesTemporal pPedidoDetalleTemporal);

        [OperationContract]
        string ObtenerDetallesProductosTemporal(int pCod_Producto, int pCod_DetallePedido, int pCod_Pedido);

        [OperationContract]
        int ContadorDetallesPedidoTemporal(int pCod_Cliente);
        #endregion

        #region PedidoDetalleIngredienteTemporal

        [OperationContract]
        string ObtenerIngredientesAdicionalesxDetalleTemporal(long pCod_DetallePedido, int pCod_patron);
        #endregion

        #region CarritoaPedido
        [OperationContract]
        bool InsertarPedidoxTemporal(long CodPedidoTemporal, int pCod_Direccion);
        [OperationContract]
        bool InsertarPedidoxTemporalPP(long CodPedidoTemporal, decimal pAmount, bool pIdReturnCode, string pValue, string pDescription, Int16 pIdCardType);
        [OperationContract]
        bool InsertarTrama(string trama);
        #endregion

        #region Voucher
        [OperationContract]
        string ObtenerVoucher(int pCod_Cliente);

        [OperationContract]
        bool ActualizarLeidoVoucher(long pCod_Voucher);
        #endregion

        #region Empaque

        [OperationContract]
        bool InsertarEmpaque(List<cEmpaque> pListaEmpaque);

        [OperationContract]
        string ObtenerListaEmpaques();
        #endregion

        #region Horario
        [OperationContract]
        string ObtenerListaAtencionCliente();

        [OperationContract]
        string ObtenerHorario(long pCod_HorarioAtencion);
        [OperationContract]
        bool InsertarAtencionCliente(cAtencionCliente pAtencionCliente);
        [OperationContract]
        bool ModificarAtencionCliente(cAtencionCliente pAtencionCliente);
        [OperationContract]
        string horarioDeAtencion();
        #endregion

        #region zonas
        [OperationContract]
        string ObtenerZonaEspecifica(int Pzonas);
        [OperationContract]
        string ObtenerZonas();
        [OperationContract]
        string ListaZonasactivas();       
        [OperationContract]
        int InsertarModificarZonas(cSubDivisionTerritorial Pzonas);

        #endregion

        #region zonas
        [OperationContract]
      string ListaActivaLocalidades();
        [OperationContract]
        string ListaZonasConLocalidades();
        [OperationContract]
        int InsertarModificarLocalidades(cLocalidades Plocalidades);

        [OperationContract]
        string ObtenerLocalidades();
        [OperationContract]
        string ObtenerLocalidadEspecifica(int pCod_Localidad);
        [OperationContract]
        string ObtenerListaLocalidades(int pIdZona);
        #endregion

        [OperationContract]
        string ObtenerLlaves(int a, int b);

        [OperationContract]
        bool InsertarEnvioInstaPago(cInstaPago pInstaPago);

        [OperationContract]
        bool InsertarInstaPagoRS(cInstaPagoRS pInstaPagoRS);

        [OperationContract]
        string BuscarPedidoVoucher(int pVoucher);
    }
}
