using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    [Table("EnvioPagoInstaPago", Schema = "Inventario")]
    public class cInstaPago
    {
        [Key]
        public int IdVoucher { get; set; }
        public int Cod_Pedido { get; set; }
        public string Cod_LlaveGenerada { get; set; }
        public string Cod_LlaveCompartida { get; set; }
        public decimal Monto { get; set; }
        public string NumeroTarjeta { get; set; }
        public string Cedula { get; set; }

        public string Titular { get; set; }

        public int EstatusTransaccion { get; set; }
        public string DireccionIpCliente { get; set; }
        public string Direccion { get; set; }
        public string Ciudad { get; set; }

        public string CodigoPostal { get; set; }
        public string Estado { get; set; }
    }
}
