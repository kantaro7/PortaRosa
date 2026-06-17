using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// @Autor:  Engel Lopez
/// @Fecha Creacion: 23/09/2016
/// @Descripción: Modelo de Clases cEmpresa (Empresa)
/// </summary>
/// <param name=""></param>
/// <returns></returns>
/// 
namespace PortaRosaModel
{
    [Table("Empresa",Schema ="Maestro")]
    public class cEmpresa
    {
        [Key]
        [Column("Cod_Empresa")]
        public int Cod_Empresa { get; set; }


        [MaxLength(12, ErrorMessage = "No puede sobrepasar los 12 caracteres")]
        public string RIF { get; set; }


        [Display(Name = "Razón social")]
        [Required(ErrorMessage = "Por favor ingrese una Razón social")]
        //[RegularExpression(@"^[a-zA-Z]+[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$", ErrorMessage = "El campo solo puede contener letras")]
        [MaxLength(200, ErrorMessage = "No puede sobrepasar los 200 caracteres")]
        public string RazonSocial { get; set; }


        [Display(Name = "Dirección fiscal")]
        [Required(ErrorMessage = "Por favor ingrese una Dirección fiscal")]
        [MaxLength(300, ErrorMessage = "No puede sobrepasar los 300 caracteres")]
        //[RegularExpression(@"^[a-zA-Z]+[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$", ErrorMessage = "El campo solo puede contener letras")]
        public string DireccionFiscal { get; set; }


        [Display(Name = "Código Postal")]
        [Required(ErrorMessage = "Por favor ingrese un Código Postal")]
        [RegularExpression("([0-9]+)", ErrorMessage = "El campo Código Postal no puede tener letras")]
        public int? CodigoPostal { get; set; }


        [Display(Name = "Teléfono")]
        [Required(ErrorMessage = "Por favor ingrese un teléfono")]
        //[RegularExpression("([0-9]+)", ErrorMessage = "El campo teléfono no puede tener letras")]
        public string Telefono { get; set; }


        [Display(Name = "Correo Electrónico")]
        [Required(ErrorMessage = "Por favor ingrese un Correo Electrónico")]
        [RegularExpression("^[a-zA-Z0-9_\\+-]+(\\.[a-zA-Z0-9_\\+-]+)*@[a-zA-Z0-9-]+(\\.[a-zA-Z0-9]+)*\\.([a-zA-Z]{2,4})$", ErrorMessage = "Ingrese un Correo válido")]
         public string Email { get; set; }

        public byte[] Logo { get; set; }

        [MaxLength(120)]
        [Display(Name = "Servidor SMTP")]
        public string ServidorSMTP { get; set; }
        [Display(Name = "Login SMTP")]
        [MaxLength(100)]
        public string LoginSMTP { get; set; }
        [Display(Name = "Contraseña SMTP")]
        [MaxLength(50)]
        public string Password { get; set; }
        [Display(Name = "Código merchant")]
        public int? IdentidadMerchant { get; set; }
        [Display(Name = "Ambiente de prueba")]
        public bool CambiarTest { get; set; }
        [Display(Name = "Url de salida")]
        public string UrlRecibirParametrosSalida { get; set; }
        [Display(Name = "Url de respuesta")]
        public string UrlRedireccionarRespuesta { get; set; }

    }
}
