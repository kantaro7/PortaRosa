using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    public class cHorarioAtencion
    {
        public long? Cod_HorarioAtencioncliente { get; set; }
        public DateTime? HoraInicio { get; set; }
        public DateTime? HoraFin { get; set; }
        public string Dia { get; set; }
        public int Indicador { get; set; }

        [NotMapped]
        public virtual cAtencionCliente AtencionCliente { get; set; }
    }
}
