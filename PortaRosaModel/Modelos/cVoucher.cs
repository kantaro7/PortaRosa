using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    [Table("Voucher", Schema = "Inventario")]
    public class cVoucher
    {
        [Key]
        public long Cod_Voucher { get; set; }
        public int Cod_Cliente { get; set; }
        [ForeignKey("Cod_Cliente")]
        public virtual cCliente cliente { get; set; }
        public long idFactura{ get; set; }
        public decimal Monto { get; set; }
        public bool idCodigoRetorno { get; set; }
        public string Valor { get; set; }
        public string Descripcion { get; set; }
        public byte idTipoTarjeta { get; set; }
        public DateTime Fecha { get; set; }
        public bool IndLeido { get; set; }

        [NotMapped]
        public virtual cPedido pedido { get; set; }
    }
}
