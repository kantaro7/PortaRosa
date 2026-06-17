
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    /// <summary>
    /// @Autor:  Delvalle Marcano
    /// @Fecha Creacion: 20/10/2016
    /// @Descripción: Modelo de Clases cDireccion (Direccion)
    /// </summary>
    /// <param name=""></param>
    /// <returns></returns>
    [Table("Direccion", Schema = "Cliente")]
    public class cDireccion
    {
        [Key]
        public int? Cod_Direccion { get; set; }

        public int Cod_Cliente { get; set; }

        //Esta oculto porque da Error en Perfil 
        //[ForeignKey("Cod_Cliente")]//necesito estooooo en direcciones
        //public virtual cCliente Cliente { get; set; }

        [Required(ErrorMessage = "Debe llenar este campo")]
        [MaxLength(200, ErrorMessage = "No puede exceder de {1} caracteres")]
        public string Nombre { get; set; }

        [Display(Name = "Dirección")]
        [Required(ErrorMessage = "Falta la dirección")]
        [MaxLength(200, ErrorMessage = "No puede exceder de {1} caracteres")]
        public string Direccion { get; set; }
        [MinLength(11,ErrorMessage = "El teléfono debe tener una longitud mínima de {1} caracteres")]
        [Display(Name = "Teléfono")]
        [Required(ErrorMessage = "Por favor ingrese un teléfono")]
        public string Telefono { get; set; }

        [Display(Name = "Observación")]
        public string Observaciones { get; set; }

        public int Cod_Estatus { get; set; }
        [ForeignKey("Cod_Estatus")]
        public virtual cEstatus Estatus { get; set; }


        public int Cod_Localidad { get; set; }
        [ForeignKey("Cod_Localidad")]
        public virtual cLocalidades Localidades { get; set; }


        [NotMapped]  
        [ForeignKey("Cod_SubDivisionTerritorial ")]
        public virtual cSubDivisionTerritorial SubDivisionTerritorial { get; set; }
    }
}
