using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// @Autor:  Engel Lopez
/// @Fecha Creacion: 23/09/2016
/// @Descripción: Modelo de Clases cActualizacionesPedidos (ActualizacionesPedidos)
/// </summary>
 
namespace PortaRosaModel
{
    [Table("ActualizacionesPedidos", Schema = "Auditoria")]
    public class cActualizacionesPedidos
    {
        [Key]
        [Column("Cod_ActualizacionPedido")]
        public int Cod_ActualizacionPedido { get; set; }

        public long Cod_Pedido { get; set; }
        [ForeignKey("Cod_Pedido")]
        public virtual cPedido Pedido { get; set; }

        public int Cod_Usuario { get; set; } 
        [ForeignKey("Cod_Usuario")]
        public virtual cUsuario Usuario { get; set; }

        public int Cod_EstatusPedidos { get; set; }
        [ForeignKey("Cod_EstatusPedidos")]
        public virtual cEstatusPedidos EstatusPedidos { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime Fecha { get; set; }
        
    }
}
