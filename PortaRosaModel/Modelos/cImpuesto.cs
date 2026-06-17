using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    [Table("Impuesto", Schema = "Maestro")]
    public class cImpuesto
    {
        [Key]
        [Column("Cod_Impuesto")]
        public int Cod_Impuesto { get; set; }

        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "Por favor ingrese una Descripción")]
        [RegularExpression(@"^[a-zA-Z]+[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$", ErrorMessage = "El campo solo puede contener letras")]
        public string Descripcion { get; set; }
        public decimal Tasa { get; set; }
    }
}
