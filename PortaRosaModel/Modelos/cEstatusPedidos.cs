using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
/// <summary>
/// @Autor:  Delvalle Marcano
/// @Fecha Creacion: 04/10/2016
/// @Descripción: Modelo de Clases cEstatusPedidos (EstatusPedidos)
/// </summary>
namespace PortaRosaModel
{
    [Table("EstatusPedidos", Schema = "Maestro")]
    public class cEstatusPedidos
    {
        [Key]
        [Display(Name = "Estatus pedido")]
        public int? Cod_EstatusPedidos {get; set;}
        
        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "Por favor ingrese una Descripción")]
        [RegularExpression(@"^[a-zA-Z]+[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$", ErrorMessage = "El campo solo puede contener letras")]
        public string Descripcion { get; set; }


        public enum Tipo_Estatus
        {
            xPreparar = 1,
            xEnviar = 2,
            Enviado = 3,
            Cancelado = 4
        }
    }
}
