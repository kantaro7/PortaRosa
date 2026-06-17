
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    [Table("PedidosDetalleIngredienteTemporal", Schema = "Inventario")]
    public class cPedidosDetalleIngredienteTemporal
    {
        [Key]
        [Column("Cod_PedidosDetalleIngredientes")]
        public long? Cod_PedidosDetalleIngredientes { get; set; }

        public int Cod_Ingrediente { get; set; }
        [ForeignKey("Cod_Ingrediente")]
        public virtual cIngredientes Ingrediente { get; set; }
        
        public long Cod_PedidoDetalle { get; set; }
        [ForeignKey("Cod_PedidoDetalle")]
        public virtual cPedidoDetallesTemporal PedidoDetalle { get; set; }

        public bool Activo { get; set; }

        [NotMapped]
        public bool IndModificable { get; set; }

    }
}
