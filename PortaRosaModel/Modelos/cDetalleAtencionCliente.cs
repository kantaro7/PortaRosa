using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    [Table("DetalleAtencionCliente", Schema = "Horario")]
    public class cDetalleAtencionCliente
    {
        [Key]
        public long? Cod_HorarioDetalleAtencionCliente { get; set; }

        public long Cod_HorarioAtencionCliente { get; set; }
        public int Cod_Dia { get; set; }          
        [Display(Name = "Hora entrada")]
        public DateTime? HoraInicio { get; set; }
        [Display(Name = "Hora salida")]
        public DateTime? HoraFin { get; set; }
        public bool Estatus { get; set; }


        [NotMapped]
        public string HoraInicioString { get; set; }
        [NotMapped]
        public string HoraFinString { get; set; }
        [NotMapped]
        public virtual cDia Dia { get; set; }
    }
}
