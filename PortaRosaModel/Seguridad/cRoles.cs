using PortaRosaModel;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{

    [Table("Roles",Schema ="Seguridad")]
    
    public class cRoles
    {
        /// <summary>
        /// @Autor:  Engel Lopez
        /// @Fecha Creacion: 23/09/2016
        /// @Descripción: Modelo de Clases cRoles (Roles)
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>

        [Key]
        [Column("Cod_Rol")]
        public int? Cod_Rol { get; set; }
        public int Cod_Estatus { get; set; }

        [Required(ErrorMessage = "El dato es requerido")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [ForeignKey("Cod_Estatus")]
        public virtual cEstatus Estatus { get; set; }

        [Display(Name = "Fecha Inicio")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FechaCreado { get; set; }

    }
}
