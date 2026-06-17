
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// @Autor:  Delvalle Marcano
/// @Fecha Creacion: 06/10/2016
/// @Descripción: Modelo de Clases cPedidosDetallesAdicionales (PedidosDetallesAdicionales)
/// </summary>

namespace PortaRosaModel
{
    [Table("PedidosDetallesAdicionales", Schema = "Inventario")]
    public class cPedidosDetallesAdicionales
    {

        [Key]
        [Column("Cod_PedidoDetalleAdicional")]
        public long Cod_PedidoDetalleAdicional { get; set; }

        public long Cod_PedidoDetalle { get; set; }
        [ForeignKey("Cod_PedidoDetalle")]
        public virtual cPedidoDetalle PedidoDetalle { get; set; }

        public int Cod_Ingrediente { get; set; }
        [ForeignKey("Cod_Ingrediente")]
        public virtual cIngredientes Ingrediente { get; set; }

        public int Cod_Patron { get; set; }
        [ForeignKey("Cod_Patron")]
        public virtual cPatrones Patron { get; set; }

        public int Cantidad { get; set; }

        public decimal Impuesto { get; set; }

        public decimal Precio { get; set; }
        
        public decimal Monto { get; set; }
    }
}
