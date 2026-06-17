using PortaRosaModel;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    [Table("Usuario",Schema ="Seguridad")]
    public class cUsuario
    {
        /// <summary>
        /// @Autor:  Engel Lopez
        /// @Fecha Creacion: 23/09/2016
        /// @Descripción: Modelo de Clases cUsuario (Usuario)
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>

        [Key]
        [Column("Cod_Usuario")]
        public int? Cod_Usuario { get; set; }

        [Required(ErrorMessage = "Por favor seleccione un rol")]
        public int? Cod_Rol { get; set; }
        [ForeignKey("Cod_Rol")]
        [Display(Name ="Perfil")]
        public virtual cRoles Roles { get; set; }
        
        public int Cod_TipoUsuario { get; set; }
        [ForeignKey("Cod_TipoUsuario")]
        public virtual cTipoUsuario TipoUsuario { get; set; }

        [Required(ErrorMessage = "Por favor seleccione un estatus")]
        public int? Cod_Estatus { get; set; }
        [ForeignKey("Cod_Estatus")]
        public virtual cEstatus Estatus { get; set; }
        
        [Required(ErrorMessage = "Por favor ingrese su nombre de usuario")]
        [MaxLength(100, ErrorMessage = "No puede sobrepasar los 100 caracteres")]
        public string Usuario { get; set; }
        
        [Required(ErrorMessage = "Por favor ingrese la clave")]
        [MinLength(5, ErrorMessage = "No puede tener menos de {1} caracteres")]
        [MaxLength(800, ErrorMessage = "No puede sobrepasar los {1} caracteres")]
        public string Clave { get; set; }

        [NotMapped]
        [Display(Name = "Confirmar clave")]
        [Compare ("Clave", ErrorMessage ="Las claves no coinciden.")]
        [Required(ErrorMessage = "Por favor ingrese la clave de confirmación")]
        public virtual string ConfirmarClave { get; set; }
        
        [Display(Name = "Cédula")]
        [Required(ErrorMessage = "Por favor ingrese la cédula")]
        [RegularExpression("([0-9]+)", ErrorMessage = "El campo cédula no puede tener letras")]
        [MaxLength(9, ErrorMessage = "No puede sobrepasar los 9 caracteres")]
        public string Cedula { get; set; }
        
        [Required(ErrorMessage = "Por favor ingrese un nombre")]
        [RegularExpression(@"^[a-zA-Z]+[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$", ErrorMessage = "El campo solo puede contener letras")]
        [MaxLength(100, ErrorMessage = "No puede sobrepasar los 100 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Por favor ingrese un apellido")]
        [RegularExpression(@"^[a-zA-Z]+[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$", ErrorMessage = "El campo solo puede contener letras")]
        [MaxLength(100, ErrorMessage = "No puede sobrepasar los 100 caracteres")]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "Por favor ingrese el correo")]
        [RegularExpression("^[a-zA-Z0-9_\\+-]+(\\.[a-zA-Z0-9_\\+-]+)*@[a-zA-Z0-9-]+(\\.[a-zA-Z0-9]+)*\\.([a-zA-Z]{2,4})$", ErrorMessage = "Ingrese un Correo válido")]
        [MaxLength(100, ErrorMessage = "No puede sobrepasar los 100 caracteres")]
        public string Correo { get; set; }

        [Display(Name ="Correo secundario")]
        [RegularExpression("^[a-zA-Z0-9_\\+-]+(\\.[a-zA-Z0-9_\\+-]+)*@[a-zA-Z0-9-]+(\\.[a-zA-Z0-9]+)*\\.([a-zA-Z]{2,4})$", ErrorMessage = "Ingrese un Correo válido")]
        [MaxLength(100, ErrorMessage = "No puede sobrepasar los 100 caracteres")]
        public string CorreoSecundario { get; set; }

        [Display(Name = "Télefono")]
        [Required(ErrorMessage = "Por favor ingrese el télefono")]
        [MaxLength(15, ErrorMessage = "No puede sobrepasar los 15 caracteres")]
        public string Telefono { get; set; }

        [Display(Name = "Fecha creado")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FechaCreado { get; set; }


        public enum tipo_usuario
        {
            Externo= 1,
            Interno= 2
        }

    }
}
