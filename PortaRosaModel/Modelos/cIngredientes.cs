using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    [Table("Ingredientes", Schema = "Inventario")]
    public class cIngredientes
    {
       [Key]
       [Column("Cod_Ingrediente")]
        public int? Cod_Ingrediente { get; set; }


        public int Cod_Estatus { get; set; }


        //[Required(ErrorMessage = "El dato es requerido")]
        [Display(Name = "Código")]
        [MaxLength(15, ErrorMessage = "No puede exceder de {1} caracteres")]
        public string Cod_Interno { get; set; }


        [Required(ErrorMessage = "La descripción del ingrediente es requerida")]
        [Display(Name = "Descripción")]
        [MaxLength(200, ErrorMessage = "No puede exceder de {1} caracteres")]
        public string Descripcion { get; set; }

        public bool IndAdicional { get; set; }


        [Display(Name = "Fecha Creado")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FechaCreado { get; set; }

        [ForeignKey("Cod_Estatus")]
        public virtual cEstatus Estatus { get; set; }

        [NotMapped]
        public virtual List<cIngredientesxPatrones> IngredientesxPatrones { get; set; }

    }
}
