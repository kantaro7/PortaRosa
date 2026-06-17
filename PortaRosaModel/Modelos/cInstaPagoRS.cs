using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    [Table("InstaPagoRS", Schema = "Inventario")]
    public class cInstaPagoRS
    {
        [Key]
        public int Id_InstaPago { get; set; }
        public int Cod_Pedido { get; set; }
        public Boolean Procesado { get; set; }
        public string Respuesta { get; set; }
        public string CodigoPago { get; set; }
        public string CodigoRespuestaPago { get; set; }
        public string Referencia { get; set; }
        public string Voucher { get; set; }
        public string NumeroIdentificadorBancario { get; set; }
        public string AprobacionBancaria { get; set; }
        public string Lote { get; set; }
        public string CodigoRespuestaTransaccion { get; set; }
        public Boolean TransaccionDiferida { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
    }
}
