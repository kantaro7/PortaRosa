using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// @Autor:  Delvalle Marcano
/// @Fecha Creacion: 06/10/2016
/// @Descripción: Modelo de Clases cFiltroPedido 
/// </summary>
namespace PortaRosaModel
{
    public class cFiltroPedido
    {

        [Display(Name = "Estatus pedido")]
        public int? Cod_EstatusPedidos { get; set; }

        [Display(Name = "Fecha desde")]
        [DataType(DataType.Date)]
        //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? FechaDesde { get; set; }

        [Display(Name ="Fecha hasta")]
        [DataType(DataType.Date)]
        //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? FechaHasta { get; set; }

        [Display(Name = "Cliente")]
        public int? Cod_Cliente { get; set; }

        public enum FILTRO_PEDIDO
        {
            FechaDesde = -1
        }
    }
}
