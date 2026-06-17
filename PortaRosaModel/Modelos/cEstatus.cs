using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    [Table("Estatus",Schema ="Maestro")]
    public class cEstatus
    {
        /// <summary>
        /// @Autor:  Engel Lopez
        /// @Fecha Creacion: 23/09/2016
        /// @Descripción: Modelo de Clases cEstatus (Estatus)
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>

        [Key]
        [Column("Cod_Estatus")]
        public int? Cod_Estatus { get; set; }

        [Display(Name = "Estatus")]
        public string Descripcion { get; set; }

        public enum ESTATUS
        {
            ACTIVO = 1,
            INACTIVO = 2
        }
    }
}
