using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    [Table("UnidadesMedidas", Schema = "Maestro")]
    public class cUnidadesMedidas
    {
        [Key]
        [Column("Cod_UnidadMedida")]
        public int Cod_UnidadMedida { get; set; }

        public string Descripcion { get; set; }
    }
}
