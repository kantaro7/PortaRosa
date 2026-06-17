using System;
using System.ComponentModel.DataAnnotations;

namespace PortaRosaModel
{
    public class cReportePedidos
    {
        [Display(Name ="Patrón de Pizza")]
        public string Patron { get; set; }

        public long Pedido { get; set; }
        public int Cantidad { get; set; }

        [Display(Name = "Fecha Compra")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FechaCompra { get; set; }

        public string Producto { get; set; }

        public string Cliente { get; set; }

        public enum REPORTE_PEDIDOS{
            FechaDesde = -7
        }
    }
}
