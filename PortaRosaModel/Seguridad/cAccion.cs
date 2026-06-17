using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    [Table("Accion", Schema = "Seguridad")]
    public class cAccion
    {
        [Key]
        [Column("Cod_Accion")]
        public int? Cod_Accion { get; set; }
        public string Descripcion { get; set; }

    }
}
