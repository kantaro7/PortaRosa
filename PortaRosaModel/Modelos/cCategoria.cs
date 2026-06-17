using PortaRosaModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// @Autor:  Engel Lopez
/// @Fecha Creacion: 23/09/2016
/// @Descripción: Modelo de Clases cCategoria (Categoria)
/// </summary>
/// <param name=""></param>
/// <returns></returns>
/// 

namespace PortaRosaModel
{
    [Table("Categoria", Schema = "Maestro")]
    public class cCategoria
    {
        [Key]
        [Column("Cod_Categoria")]
        public int Cod_Categoria { get; set; }
        public int Cod_Estatus { get; set; } //Variable Virtual

        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "Por favor ingrese una Descripción")]
        [RegularExpression(@"^[a-zA-Z]+[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$", ErrorMessage = "El campo solo puede contener letras")]
        [MaxLength(100, ErrorMessage = "No puede sobrepasar los 100 caracteres")]
        public string Descripcion { get; set; }


        [ForeignKey("Cod_Estatus")]
        public virtual cEstatus Estatus { get; set; }

    }
}
