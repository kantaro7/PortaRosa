using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    /// <summary>
    /// @Autor:  Delvalle Marcano
    /// @Fecha Creacion: 17/03/2017
    /// @Descripción: Modelo de Clases cEmpaque (Empaque)
    /// </summary>
    [Table("Empaque", Schema = "Maestro")]
    public class cEmpaque
    {
        [Key]
        public long Cod_Empaque { get; set; }

        public int Cod_Patron { get; set; }
        [ForeignKey("Cod_Patron")]
        public cPatrones Patron { get; set; }

        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "La descripción es requerida")]
        [MaxLength(200, ErrorMessage = "No puede exceder de {1} carácteres")]
        public string Descripcion { get; set; }

        [Display(Name = "Precio")]
        [Required(ErrorMessage = "El campo precio es requerido")]
        public decimal Costo { get; set; }


        [Display(Name = "Medida")]
        [Required(ErrorMessage = "La medida es requerida")]
        [MaxLength(50, ErrorMessage = "No puede exceder de {1} carácteres")]
        public string Medidas { get; set; }

        //[NotMapped]
        //public List<cPatrones> ListaPatrones { get; set; }

    }
}
