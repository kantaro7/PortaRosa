using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    [Table("Llaves", Schema = "Maestro")]
    public class cLlaves
    {
        [Key]
        public int Id_Llave { get; set; }
        public int Cod_Ambiente { get; set; }

        public string Cod_LlaveGenerada { get; set; }
        public string Cod_LlaveCompartida { get; set; }

        public Boolean Estatus { get; set; }
        public DateTime FechaExpiracion { get; set; }
    }
}
