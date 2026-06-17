using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel.Modelos
{
    [Table("DivisionTerritorial", Schema = "Maestro")]
    public class cDivisionTerritorial
    {

        [Key]
        [Column("Cod_DivisionTerritorial")]
        public int Cod_DivisionTerritorial { get; set; }

        public string Descripcion { get; set; }
        public int Cod_Pais { get; set; }
        [ForeignKey("Cod_Pais")]
        public virtual cPaises Paises { get; set; }


    }
}
