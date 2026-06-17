using PortaRosaModel;
using PortaRossa.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PortaRossa.Controllers
{
    public class PagoController : Controller
    {

        
        [Authorize]
        public ActionResult Index()
        {
            pagoViewModels objPago = new pagoViewModels();
            MenuViewModels objMenu = new MenuViewModels();
            cPedido pedido = new cPedido();
            cVoucher voucher = new cVoucher();

            voucher = objPago.ObtenerVoucher(Convert.ToInt32(@User.Identity.AuthenticationType));
            if (voucher != null)
            {
                //Se busca el pedido del voucher

                pedido = objMenu.ObtenerPedido((int)voucher.idFactura);

                if (voucher != null && pedido != null)
                {
                    voucher.pedido = pedido;
                    if (voucher.Monto == pedido.MontoVoucher)
                    {
                        //Pedido pagado correctamente
                         //objPago.ActualizarLeidoVoucher(voucher.Cod_Voucher);
                        ViewBag.Respuesta = 0;
                    }
                    else
                    {
                        ViewBag.Respuesta = 1;
                    }
                }
                else
                {
                    //Error: No hay pedido de ese voucher
                    ViewBag.Respuesta = 0;
                }
            }
            else
            {
                //No hay voucher, no hay pago
                ViewBag.Respuesta = 0;
            }
            if (voucher == null)
                return RedirectToAction("Index", "Home");
            else
                return View(voucher);
        }
    }
}