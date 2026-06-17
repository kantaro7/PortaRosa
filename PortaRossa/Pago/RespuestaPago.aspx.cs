using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PortaRossa.Pago
{
    public partial class RespuestaPago : System.Web.UI.Page
    {
        _SVPortaRosaWeb.PortaRosaWebClient service = new _SVPortaRosaWeb.PortaRosaWebClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Write("1");
            string idInvoice = Request.Form["idInvoice"];
            string Amount = Request.Form["Amount"];
            string idReturnCode = Request.Form["idReturnCode"];
            string Value = Request.Form["Value"];
            string Description = Request.Form["Description"];
            string idCardType = Request.Form["idCardType"];
            Boolean returcode = int.Parse(idReturnCode) == 0 ? false : true;
            string[] valores = Amount.Split(',');
            if (valores.Length > 1)
            {
                if (Amount.Split(',')[1].Length < 2)
                    Amount = Amount.Split(',')[0] + Amount.Split(',')[1].PadRight(2, '0');
            }else
            {
                Amount = Amount + ",00";
            }        


            decimal monto = int.Parse(Amount.Trim().Replace(",","").Replace(".","")) / 100M;

            string trama = idInvoice + ";" + Amount+";"+ monto.ToString() + ";" + idReturnCode + ";" + Value + ";" + Description + ";" + idCardType;
           // service.InsertarTrama(trama);

            //service.InsertarPedidoxTemporalPP(Convert.ToInt64(idInvoice), Convert.ToDecimal(16000), Convert.ToBoolean(returcode), "HOla mundo val", "prueba nuevo metodo", Convert.ToInt16(1));
            service.InsertarPedidoxTemporalPP(Convert.ToInt64(idInvoice.Trim()), Convert.ToDecimal(monto), Convert.ToBoolean(returcode), Value, Description, Convert.ToInt16(idCardType.Trim()));
        }
    }
}