using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel.Modelos
{
    public class cPasarelaRespuesta
    {
        public string idInvoice { get; set; }
        public decimal Amount { get; set; }
        public int idReturnCode { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public int idCardType { get; set; }

        public enum CardType
        {
            VISA = 1,
            MASTERCARD = 2,
            DEBITO = 3
        }

    }
}
