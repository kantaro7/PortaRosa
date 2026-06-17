using PortaRosaModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// @Autor:  Engel Lopez
/// @Fecha Creacion: 23/09/2016
/// @Descripción: Modelo de Clases cPedidoDetalle (PedidoDetalle)
/// </summary>
/// <param name=""></param>
/// <returns></returns>
/// 

namespace PortaRosaModel
{
    [Table("PedidosDetalle", Schema = "Inventario")]
    public class cPedidoDetalle
    {
        [Key]
        [Column("Cod_PedidoDetalle")]
        public long Cod_PedidoDetalle { get; set; }

        public long Cod_Pedido { get; set; }
        [ForeignKey("Cod_Pedido")]
        public virtual cPedido Pedido { get; set; }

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
        [RegularExpression("([0-9]+)", ErrorMessage = "El campo precio no puede tener letras")]
        public decimal Precio { get; set; }
        
        [RegularExpression("([0-9]+)", ErrorMessage = "El campo precio no puede tener letras")]
        public decimal Impuesto { get; set; }

        [RegularExpression("([0-9]+)", ErrorMessage = "El campo monto no puede tener letras")]
        public decimal Monto { get; set; }

        public decimal CostoEmpaque { get; set; }

        [Display(Name = "Observación")]
        [MaxLength(500, ErrorMessage = "No puede exceder de {1} carácteres")]
        public string Observacion { get; set; }

        [NotMapped]
        public virtual List<cPedidosDetallesAdicionales> PedidosDetallesAdicionales { get; set; }
    }
}
