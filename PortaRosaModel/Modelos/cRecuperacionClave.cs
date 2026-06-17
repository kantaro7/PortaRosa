using PortaRosaModel;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
/// <summary>
/// @Autor:  Humberto Rodriguez
/// @Fecha Creacion: 25/10/2016
/// @Descripción: Modelo de Clases cRecuperacionClave (Cliente)

namespace PortaRosaModel
{
    [Table("RecuperacionClave", Schema = "Seguridad")]
    public class cRecuperacionClave
    {
        [Key]
        [Column("Cod_RecuperacionClave")]
        public int? Cod_RecuperacionClave { get; set; }

        [Display(Name = "Correo")]
        [Required(ErrorMessage = "Por favor ingrese un correo")]
        [RegularExpression("^[a-zA-Z0-9_\\+-]+(\\.[a-zA-Z0-9_\\+-]+)*@[a-zA-Z0-9-]+(\\.[a-zA-Z0-9]+)*\\.([a-zA-Z]{2,4})$", ErrorMessage = "Ingrese un Correo valido")]
        [Column("Correo")]
        public string Correo { get; set; }
        
        [Column("ClaveTemporal")]
        public string ClaveTemporal { get; set; }

        [Column("Activo")]
        public bool Activo { get; set; }

        [Column("TipoClave")]
        public string TipoClave { get; set; }
        /*
        [Display(Name = "Fecha creado")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FechaCreado { get; set; }
        */
    }
}

