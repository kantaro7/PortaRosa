using PortaRosaModel;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
/// <summary>
/// @Autor:  Humberto Rodriguez
/// @Fecha Creacion: 25/10/2016
/// @Descripción: Modelo de Clases cRecuperacionClave (Cliente)

namespace PortaRosaModel
{
    public class cConfirmacionDeClave
    {
        [Display(Name = "Clave")]
        [Required(ErrorMessage = "Por favor ingrese una clave.")]
        public string Clave{ get; set; }

        [Display(Name = "Confirmar clave")]
        [Required(ErrorMessage = "Por favor ingrese una confirmación de clave.")]
        [Compare("Clave", ErrorMessage = "Las claves no coinciden.")]
        public string ConfirmacionClave { get; set; }
        
        public string correo { get; set; }
        public int? codigoTablaRecuperacionClave { get; set; } 
    }
}

