using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel.Modelos
{
    [Table("Paises", Schema = "Maestro")]
    public class cPaises
    {
        [Key]
        [Column("Cod_Pais")]
        public int Cod_Pais { get; set; }

        public string Descripcion { get; set; }

    }
}
