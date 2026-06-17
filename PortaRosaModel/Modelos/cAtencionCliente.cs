using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
   [Table("AtencionCliente", Schema = "Horario")]
    public class cAtencionCliente
    {
        [Key]
        public long? Cod_HorarioAtencionCliente { get; set; }

        [Display(Name = "Descripción horario")]
        [Required(ErrorMessage = "Por favor ingrese la descripción")]
        public string Descripcion { get; set; }
        [Display(Name = "Mensaje de atención")]      
        public string MensajeAMostrar { get; set; }

        [Required(ErrorMessage = "Por favor ingrese el estatus del horario")]
        public bool Estatus { get; set; }
        [NotMapped]
        public virtual List<cDetalleAtencionCliente> DetalleAtencionCliente { get; set; }
    }
}
