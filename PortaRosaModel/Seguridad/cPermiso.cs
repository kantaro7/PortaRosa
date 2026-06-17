using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    [Table("Permiso", Schema = "Seguridad")]
    public class cPermiso
    {
        /// <summary>
        /// @Autor:  Engel Lopez
        /// @Fecha Creacion: 23/09/2016
        /// @Descripción: Modelo de Clases cPermiso (Permiso)
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>

        [Key]
        [Column("Cod_Permiso")]
        public int? Cod_Permiso { get; set; }

        public int Cod_Modulo { get; set; }
        public int Cod_Accion { get; set; }

        public int Cod_Rol { get; set; }


        [NotMapped]
        public virtual cModulo Modulo { get; set; }

        [NotMapped]
        public virtual cRoles Roles { get; set; }

    }
}
