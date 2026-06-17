using PortaRosaModel;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
/// <summary>
/// @Autor:  Engel Lopez
/// @Fecha Creacion: 23/09/2016
/// @Descripción: Modelo de Clases cCliente (Cliente)
/// </summary>
/// <param name=""></param>
/// <returns></returns>
/// 
namespace PortaRosaModel
{
    

    [Table("Clientes", Schema = "Cliente")]
    public class cCliente
    {
        [Key]
        [Column("Cod_Cliente")]
        public int? Cod_Cliente { get; set; }

        public int? Cod_Estatus { get; set; }
        [ForeignKey("Cod_Estatus")]
        public virtual cEstatus Estatus { get; set; }

       
        [Required(ErrorMessage = "Por favor ingrese una clave")]
        public string Clave { get; set; }
        
        [NotMapped]
        [Display(Name = "Confirmar clave")]
        [Compare("Clave", ErrorMessage = "Las claves no coinciden.")]
        [Required(ErrorMessage = "Por favor ingrese la clave de confirmación")]
        public virtual string ConfirmarClave { get; set; }
        [Display(Name = "Cédula")]
        [Required(ErrorMessage = "Por favor ingrese una cédula")]
        [RegularExpression("([0-9]+)", ErrorMessage = "El campo cédula no puede tener letras")]
        [MaxLength(9, ErrorMessage = "No puede sobrepasar los 9 caracteres")]
        public string Cedula { get; set; }

        [Required(ErrorMessage = "Por favor ingrese un nombre")]
        [RegularExpression(@"^[a-zA-Z]+[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$", ErrorMessage = "El campo nombre solo puede contener letras")]
        [MaxLength(20, ErrorMessage = "No puede sobrepasar los 15 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Por favor ingrese un apellido")]
        [RegularExpression(@"^[a-zA-Z]+[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$", ErrorMessage = "El campo apellido solo puede contener letras")]
        [MaxLength(20, ErrorMessage = "No puede sobrepasar los 15 caracteres")]
        public string Apellido { get; set; }

        [Display(Name = "Correo")]
        [Required(ErrorMessage = "Por favor ingrese un correo electrónico")]
        [RegularExpression("^[a-zA-Z0-9_\\+-]+(\\.[a-zA-Z0-9_\\+-]+)*@[a-zA-Z0-9-]+(\\.[a-zA-Z0-9]+)*\\.([a-zA-Z]{2,4})$", ErrorMessage = "Ingrese un Correo valido")]
        public string Correo { get; set; }

        [Display(Name = "Correo secundario")]
        [RegularExpression("^[a-zA-Z0-9_\\+-]+(\\.[a-zA-Z0-9_\\+-]+)*@[a-zA-Z0-9-]+(\\.[a-zA-Z0-9]+)*\\.([a-zA-Z]{2,4})$", ErrorMessage = "Ingrese un Correo valido")]
        public string CorreoSecundario { get; set; }
        [MinLength(11, ErrorMessage = "El teléfono debe tener una longitud mínima de {1} caracteres")]
        [Display(Name = "Teléfono")]
        [Required(ErrorMessage = "Por favor ingrese un teléfono")]
        public string Telefono { get; set; }

        [Display(Name = "Fecha creado")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FechaCreado { get; set; }

        [NotMapped]
        public virtual cDireccion Direccion { get; set; }
    }
}
