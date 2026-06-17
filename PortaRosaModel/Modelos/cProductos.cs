using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


/// <summary>
/// @Autor:  Engel Lopez
/// @Fecha Creacion: 23/09/2016
/// @Descripción: Modelo de Clases cProductos (Productos)
/// </summary>
/// <param name=""></param>
/// <returns></returns>
/// 

namespace PortaRosaModel
{
    [Table("Productos", Schema = "Inventario")]
    public class cProductos
    {
        [Key]
        [Column("Cod_Producto")]
        public int? Cod_Producto { get; set; }
        
        [Display(Name = "Código interno")]
        [MaxLength(15, ErrorMessage = "No puede sobrepasar los 15 caracteres")]
        public string Cod_Interno { get; set; }


        public string Imagen { get; set; }

        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "Por favor ingrese una descripción")]
        //[RegularExpression(@"^[a-zA-Z]+[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$", ErrorMessage = "El campo solo puede contener letras")]
        [MinLength(3, ErrorMessage ="Ingrese una descripción con mayor longitud.")]
        public string Descripcion { get; set; }

        [Display(Name = "Fecha Creado")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FechaCreado { get; set; }

        public int Cod_Estatus { get; set; }
        [ForeignKey("Cod_Estatus")]
        public virtual cEstatus Estatus { get; set; }

        public int Cod_Impuesto { get; set; }
        [ForeignKey("Cod_Impuesto")]
        public virtual cImpuesto Impuesto { get; set; }

        [NotMapped]
        public virtual List<cProductosxPatrones> ProductosxPatrones { get; set; }

        [NotMapped]
        public virtual List<cProductosxIngredientes> ProductosxIngredientes { get; set; }

        [NotMapped]
        public virtual List<cIngredientes> IngredientesAdicionales { get; set; }


        [NotMapped]
        public virtual List<cPedidosDetalleIngredienteTemporal> ProductosxIngredientesTemporales { get; set; }

    }
}
