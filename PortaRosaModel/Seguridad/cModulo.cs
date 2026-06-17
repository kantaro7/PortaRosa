using PortaRosaModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    [Table("Modulo",Schema="Maestro") ]
   public class cModulo
    {
        /// <summary>
        /// @Autor:  Engel Lopez
        /// @Fecha Creacion: 23/09/2016
        /// @Descripción: Modelo de Clases cModulo (Modulo)
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        
        [Key]
        [Column("Cod_Modulo")]
        public int? Cod_Modulo { get; set; }

        public int? Cod_Estatus { get; set; }  //Variable Virtual
        public int? Cod_ModulosPadre { get; set; }
        public int? Nivel { get; set; }
        public int? Ordinal { get; set; }
        public string Descripcion { get; set; }


        [ForeignKey("Cod_Estatus")]
        public virtual cEstatus Estatus { get; set; }

    }
}
