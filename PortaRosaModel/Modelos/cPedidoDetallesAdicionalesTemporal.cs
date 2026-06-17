
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// @Autor:  Delvalle Marcano
/// @Fecha Creacion: 28/10/2016
/// @Descripción: Modelo de Clases cPedidoDetallesAdicionalesTemporal (PedidoDetallesAdicionalesTemporal)
/// </summary>

namespace PortaRosaModel
{
    [Table("PedidoDetallesAdicionalesTemporal", Schema = "Inventario")]
    public class cPedidoDetallesAdicionalesTemporal
    {

        [Key]
        [Column("Cod_PedidoDetalleAdicional")]
        public long Cod_PedidoDetalleAdicional { get; set; }

        public long Cod_PedidoDetalle { get; set; }
        [ForeignKey("Cod_PedidoDetalle")]
        public virtual cPedidoDetallesTemporal PedidoDetalle { get; set; }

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

        [NotMapped]
        public bool Activo { get; set; }
    }
}
