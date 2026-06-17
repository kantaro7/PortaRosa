using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    public class cLogin
    {
        [Required(ErrorMessage = "El campo es requerido")]
        public string Usuario { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Clave { get; set; }
    }
}
