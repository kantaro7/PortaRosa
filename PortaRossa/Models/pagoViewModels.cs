using Newtonsoft.Json;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortaRossa.Models
{
    public class pagoViewModels
    {
        _SVPortaRosaWeb.PortaRosaWebClient _SvPortaRosa = new _SVPortaRosaWeb.PortaRosaWebClient();
        public cVoucher ObtenerVoucher(int pCod_Cliente)
        {
            cVoucher voucher = JsonConvert.DeserializeObject<cVoucher>(_SvPortaRosa.ObtenerVoucher(pCod_Cliente));
            return voucher;
        }

        public bool ActualizarLeidoVoucher(long pCod_Voucher)
        {
            return _SvPortaRosa.ActualizarLeidoVoucher(pCod_Voucher);
        }


        public int RespuestaVoucher(int pCod_Cliente)
        {
            pagoViewModels objPago = new pagoViewModels();
            MenuViewModels objMenu = new MenuViewModels();
            cPedido pedido = new cPedido();
            cVoucher voucher = new cVoucher();

            voucher = JsonConvert.DeserializeObject<cVoucher>(_SvPortaRosa.ObtenerVoucher(pCod_Cliente));
            if (voucher != null)
            {
                //Se busca el pedido del voucher
                pedido = objMenu.ObtenerPedido((int)voucher.idFactura);

                if (voucher != null && pedido != null)
                {
                    voucher.pedido = pedido;
                    if (voucher.Monto >= pedido.MontoVoucher)
                    {
                        //Pedido pagado correctamente
                        objPago.ActualizarLeidoVoucher(voucher.Cod_Voucher);//se asigna como leido el voucher
                        return 0;
                    }
                    else
                    {
                        return 1;
                    }
                }
                else
                {
                    //Error: No hay pedido de ese voucher
                    return 2;
                }
            }
            else
            {
                //No hay voucher, no hay pago
                return 3;
            }
        }
    }
}