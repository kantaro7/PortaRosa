using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    public class cPasarela
    {
        public string idMerchant { get; set; }
        public string idInvoice { get; set; }
        public string Amount { get; set; }
        public string swTest { get; set; }
        public string strPostURL { get; set; }
        public string strReturnURL { get; set; }
        public string Hash { get; set; }

        [NotMapped]
        public string TotalPagar { get; set; }
    }
}
