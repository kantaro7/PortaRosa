using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PortaRossa.Models
{
    public class InstaPago
    {
        [Required(ErrorMessage = "Campo requerido")]
        public decimal monto { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        [MaxLength(16, ErrorMessage = "No puede sobrepasar los 16 caracteres")]
        [MinLength(15, ErrorMessage = "Se requieren mínimo 15 caracteres")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Solo números")]
        public string numero_tarjeta { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        [RegularExpression(@"^[a-zA-Z\sáéíóúñ''-'\s]{1,40}$", ErrorMessage = "No se permiten caracteres especiales")]
        public string titular { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        public int expMes { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        public int expAno { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        [MaxLength(3, ErrorMessage = "No puede sobrepasar los 3 caracteres")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Solo números")]
        public string codigo { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        [MaxLength(8, ErrorMessage = "No puede sobrepasar los 8 caracteres")]
        [MinLength(6, ErrorMessage = "Se requieren mínimo 6 caracteres")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Solo números")]
        public string cedula { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        public string pedido { get; set; }

        [Required(ErrorMessage = "Campo requerido")]
        public string ip { get; set; }
    }
}
