using PortaRosaModel;
using PortaRosaModel.Modelos;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
      [Table("Localidades", Schema = "Maestro")]
        public class cLocalidades
        {
        [Key]
        [Column("Cod_Localidad")]
        public int Cod_Localidad { get; set; }
        public int Cod_Estatus { get; set; }
        [ForeignKey("Cod_Estatus")]
        public virtual cEstatus Estatus { get; set; }
       
        [Required(ErrorMessage = "Por favor ingrese un nombre para la localidad")]
        public string descripcion { get; set; }
        public int Cod_SubDivisionTerritorial { get; set; }
        [ForeignKey("Cod_SubDivisionTerritorial")]
        //[Required(ErrorMessage = "Por favor seleccione una zona")]
        public virtual cSubDivisionTerritorial SubDivisionTerritorial { get; set; }

        


    }
}
