using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortaRossa.Models
{
    public class RespuestaPago
    {
        public string idInvoice { get; set; }
        public decimal Amount { get; set; }
        public int idReturnCode { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public int idCardType { get; set; }   
    }
}