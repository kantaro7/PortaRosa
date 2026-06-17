using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace PortaRosaModel
{

    /// <summary>
    /// @Autor: Yusmary Serrano
    /// @Fecha Creacion: 17/03/2017
    /// @Descripción: Modelo de Clases cAgrupacion (Configuracion de Envio)
    /// </summary>
    /// <param name=""></param>
    /// <returns></returns>
    [Table("Agrupacion", Schema = "Maestro")]
    public class cAgrupacion
    {
        [Key]
        public long Cod_Agrupacion { get; set; }
        [Required(ErrorMessage = "El campo descripción es obligatorio")]
         [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
    }
}
