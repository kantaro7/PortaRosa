
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// @Autor:  Delvalle Marcano
/// @Fecha Creacion: 06/10/2016
/// @Descripción: Modelo de Clases cPedidoConsulta (spConsultarPedidos)
/// </summary>
namespace PortaRosaModel
{
    public class cPedidoConsulta
    {
       
        public long Pedido { get; set; }

        public string Cliente { get; set; }

        public string Estatus { get; set; }

        public DateTime FechaCompra { get; set; }

        public string HoraPreparacion { get; set; }

        public string HoraEnvio { get; set; }

        public string CanceladoPor { get; set; }

        public decimal? Monto { get; set; }

        public int Cod_EstatusPedidos { get; set; }

        public string NumeroFactura { get; set; }

        public string FechaEnvio { get; set; }

    }
}
