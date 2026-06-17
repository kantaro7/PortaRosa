using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    public class cReporteVentas
    {
        [Display(Name ="Producto")]
        public string Producto { get; set; }

        [Display(Name = "N° de voucher")]
        public int? NumeroVoucher { get; set; }

        [Display(Name = "Pedido")]
        public long Cod_Pedido { get; set; }

        [Display(Name = "Fecha compra")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime FechaCompra { get; set; }

        [Display(Name ="Patrón")]
        public string Patron { get; set; }

        [Display(Name = "Precio base")]
        public decimal PrecioBase { get; set; }

        [Display(Name = "Precio adicional")]
        public decimal PrecioAdicional { get; set; }

        [Display(Name = "Monto total")]
        public decimal MontoTotal { get; set; }

        [Display(Name = "Costo envio")]
        public decimal Costoenvio { get; set; }

        [Display(Name = "Costo empaque")]
        public decimal CostoEmpaque { get; set; }

        public enum REPORTE_VENTAS
        {
            FechaDesde = -7
        }

    }
}
