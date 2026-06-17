using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    [Table("IngredientesxPatrones", Schema = "Inventario")]
    public class cIngredientesxPatrones
    {
        [Key]
        [Column("Cod_IngredientexPatron")]
        public int Cod_IngredientexPatron { get; set; }

        public int Cod_Ingrediente { get; set; }
        public int Cod_Patron { get; set; }

        public Decimal PrecioBase { get; set; }

        [NotMapped]
        public virtual cPatrones Patrones { get; set; }

        public virtual cIngredientes Ingredientes { get; set; }

        [NotMapped]
        public bool activo { get; set; }
    }
}
