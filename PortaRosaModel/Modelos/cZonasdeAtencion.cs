using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    public class cZonasdeAtencion  {


        public List<string> Descripcion { get; set; }
        public virtual List<cLocalidades> LocalidadesxZonas { get; set; }


    }
}
