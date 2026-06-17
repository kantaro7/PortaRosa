using PortaRosaModel;
using PortaRosaModel.Modelos;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    [Table("SubDivisionTerritorial", Schema = "Maestro")]
    public class cSubDivisionTerritorial
    {
        [Key]
        [Column("Cod_SubDivisionTerritorial")]
        public int Cod_SubDivisionTerritorial { get; set; }
        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "Por favor ingrese una zona")]
        public string Descripcion { get; set; }

        public int Cod_Divisionterritorial{ get; set; }
        [ForeignKey("Cod_Divisionterritorial")]
        public virtual cDivisionTerritorial DivisionTerritorial { get; set; }        

        public int Cod_Estatus { get; set; }
        [ForeignKey("Cod_Estatus")]
        public virtual cEstatus Estatus { get; set; }
        [NotMapped]
        public string SubDivisionTerritorial { get; set; }
        
    }
}
