using System.ComponentModel.DataAnnotations;
/// <summary>
/// @Autor:  Delvalle Marcano
/// @Fecha Creacion: 07/10/2016
/// @Descripción: Modelo de Clases cPedidoDetallesConsulta (PedidoDetallesConsulta)
/// </summary>

namespace PortaRosaModel
{
    public class cPedidoDetallesConsulta
    {
        
        public long Cod_Pedido { get; set; }

        public long Cod_PedidoDetalle { get; set; }

        public string Imagen { get; set; }
        
        public string Producto { get; set; }

        [Display(Name ="Precio Base")]
        public decimal PrecioBase { get; set; }

        public int Cantidad { get; set; }

        [Display(Name = "Precio adicionales")]
        public decimal PrecioAdicional { get; set; }

        [Display(Name = "Monto total")]
        public decimal MontoTotal { get; set; }
        [Display(Name = "Costo Empaque")]
        public decimal CostoEmpaque { get; set; }
    }
}
