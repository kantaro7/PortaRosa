
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
/// <summary>
/// @Autor:  Delvalle Marcano
/// @Fecha Creacion: 01/11/2016
/// @Descripción: Modelo de Clases cPedidoDetallesConsultaTemporal (PedidoDetallesConsulta Temporal)
/// </summary>

namespace PortaRosaModel
{
    public class cPedidoDetallesConsultaTemporal
    {

        public long Cod_Pedido { get; set; }

        public long Cod_PedidoDetalle { get; set; }

        public string Imagen { get; set; }

        public string Producto { get; set; }

        [Display(Name = "Precio Base")]
        public decimal PrecioBase { get; set; }

        public int Cantidad { get; set; }

        [Display(Name = "Precio adicionales")]
        public decimal PrecioAdicional { get; set; }

        [Display(Name = "Monto total")]
        public decimal MontoTotal { get; set; }
        
        public int Cod_Producto { get; set; }
        [Display(Name = "Total Empaque")]
        public decimal CostoEmpaque { get; set; }

        public decimal PrecioEmpaque{ get; set; }
    }
}
