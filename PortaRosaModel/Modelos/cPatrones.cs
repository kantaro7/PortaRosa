using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    [Table("Patrones", Schema = "Maestro")]
    public class cPatrones
    {
        [Key]
        [Column("Cod_Patron")]
        public int? Cod_Patron { get; set; }

        [Display(Name = "Unidad de medida")]
        public int Cod_UnidadMedida { get; set; }

        public int Cod_Estatus { get; set; }
        [Required(ErrorMessage = "El nombre del patrón es requerido ")]
        [Display(Name = "Nombre del patrón")]
        [RegularExpression(@"^[a-zA-Z]+[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$", ErrorMessage = "El campo nombre solo puede contener letras")]
        [MaxLength(50, ErrorMessage = "No puede exceder de {1} caracteres")]
        public string Descripcion { get; set; }


        [RegularExpression("([0-9]+)", ErrorMessage = "El campo medida no puede tener letras")]
        [Required(ErrorMessage = "La medida es requerida")]
        public int Medida { get; set; }

        [Display(Name = "Fecha Creado")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FechaCreado { get; set; }


        [ForeignKey("Cod_UnidadMedida")]
        public virtual cUnidadesMedidas UnidadesMedidas { get; set; }

        [ForeignKey("Cod_Estatus")]
        public virtual cEstatus Estatus { get; set; }

        [NotMapped]
        public virtual cIngredientes Ingrediente { get; set; }

    }
}
