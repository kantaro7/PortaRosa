using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    [Table("Dia", Schema = "Maestro")]
    public class cDia
    {
        [Key]
        public int? Cod_Dia { get; set; }
        public  string Descripcion { get; set; }
    }
}
