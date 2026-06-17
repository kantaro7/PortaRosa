using PortaRosaApp.Models;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PortaRosaApp.Controllers
{
    public class ReportesController : Controller
    {
        ReportesViewModel objReportes = new ReportesViewModel(); 

        #region Ventas
        [Authorize(Roles = "M10A2, M10A3")]
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ObtenerReporteVentasxFiltro(cFiltroReporte pFiltroReporte)
        {
            return PartialView("Ventas/_VentasTable",objReportes.ObtenerReporteVentasxFiltro(pFiltroReporte));
        }

        public ActionResult ObtenerReporteVentas()
        {
            return PartialView("Ventas/_VentasTable", objReportes.ObtenerReporteVentas());
        }

        #endregion

        #region Pedidos
        [Authorize(Roles = "M11A2, M11A3")]
        public ActionResult Pedidos()
        {
            return View();
        }

        public ActionResult ObtenerReportePedidoxFiltro(cFiltroReporte pFiltroReporte)
        {      

            return PartialView("Pedidos/_PedidosTable",objReportes.ObtenerReportePedidoxFiltro(pFiltroReporte));
        }
        
        public ActionResult ObtenerReportePedido()
        {
            return PartialView("Pedidos/_PedidosTable", objReportes.ObtenerReportePedido());
        }
        #endregion
    }
}