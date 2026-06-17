
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// @Autor:  Delvalle Marcano
/// @Fecha Creacion: 29/09/2016
/// @Descripción: Modelo de Clases cProductosxPatrones (ProductosxPatrones)
/// </summary>
namespace PortaRosaModel
{
    [Table("ProductosxPatrones", Schema = "Inventario")]
    public class cProductosxPatrones
    {
        [Key]
        public int Cod_ProductoxPatron { get; set; }
        
        [Required(ErrorMessage = "Por favor seleccione un producto")]
        public int? Cod_Producto { get; set; }
        [ForeignKey("Cod_Producto")]
        public virtual cProductos Producto { get; set; }

        [Required(ErrorMessage = "Por favor seleccione un patrón")]
        public int? Cod_Patron { get; set; }
        [ForeignKey("Cod_Patron")]
        public virtual cPatrones Patron { get; set; }

        [Required(ErrorMessage = "Por favor ingrese un precio base")]
        public decimal PrecioBase { get; set; }

    }
}
