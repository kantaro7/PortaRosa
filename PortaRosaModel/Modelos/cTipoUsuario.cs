using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    [Table("TipoUsuario", Schema = "Maestro")]
    public class cTipoUsuario
    {
        [Key]
        [Column("Cod_TipoUsuario")]
        public int? Cod_TipoUsuario { get; set; }
        public string Descripcion { get; set; }
    }
}
