using PortaRosaModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// @Autor:  Delvalle Marcano
/// @Fecha Creacion: 27/10/2016
/// @Descripción: Modelo de Clases cPedidoDetallesTemporal (PedidoDetallesTemporal)
/// </summary>
/// <param name=""></param>
/// <returns></returns>
/// 

namespace PortaRosaModel
{
    [Table("PedidosDetalleTemporal", Schema = "Inventario")]
    public class cPedidoDetallesTemporal
    {
        [Key]
        [Column("Cod_PedidoDetalle")]
        public long Cod_PedidoDetalle { get; set; }

        public long Cod_Pedido { get; set; }
        [ForeignKey("Cod_Pedido")]
        public virtual cPedidoTemporal Pedido { get; set; }

        public int Cod_Producto { get; set; }
        //[NotMapped]
        [ForeignKey("Cod_Producto")]
        public virtual cProductos Producto { get; set; }

        public int Cod_Patron { get; set; }
        [ForeignKey("Cod_Patron")]
        public virtual cPatrones Patron { get; set; }

        [Required(ErrorMessage = "Por favor ingrese una cantidad")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "Por favor ingrese un Precio")]
        public decimal Precio { get; set; }

        [RegularExpression("([0-9]+)", ErrorMessage = "El campo precio no puede tener letras")]
        public decimal Impuesto { get; set; }
        
        public decimal Monto { get; set; }

        [Display(Name = "Observación")]
        [MaxLength(500, ErrorMessage = "No puede exceder de {1} carácteres")]
        public string Observacion { get; set; }

        [Display(Name = "Costo empaque")]
        public decimal CostoEmpaque { get; set; }

        [NotMapped]
        public virtual List<cPedidoDetallesAdicionalesTemporal> PedidosDetallesAdicionales { get; set; }


        [NotMapped]
        public virtual List<cPedidosDetalleIngredienteTemporal> IngredientesPedidoDetalle { get; set; }

        [NotMapped]

        public virtual cEmpaque Empaque { get; set; }
    }
}
