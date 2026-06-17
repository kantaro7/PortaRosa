using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// @Autor:  Delvalle Marcano
/// @Fecha Creacion: 29/09/2016
/// @Descripción: Modelo de Clases cProductosxIngredientes (ProductosxIngredientes)
/// </summary>
namespace PortaRosaModel
{
    [Table("ProductosxIngredientes", Schema = "Inventario")]
    public class cProductosxIngredientes
    {
        [Key]
        public int Cod_ProductosxIngredientes { get; set; }
        
        public int? Cod_Producto { get; set; }
        [ForeignKey("Cod_Producto")]
        public virtual cProductos Producto { get; set; }

        public int? Cod_Ingrediente { get; set; }
        [ForeignKey("Cod_Ingrediente")]
        public virtual cIngredientes Ingrediente { get; set; }

        [NotMapped]
        public bool activo { get; set; }


        public bool IndModificable { get; set; }
    }
}
