using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PortaRosaModel;
using Newtonsoft.Json;

namespace PortaRosaApp.Models
{
    public class ReportesViewModel
    {
        _SVPortaRosaWeb.PortaRosaWebClient _SvPortaRosa = new _SVPortaRosaWeb.PortaRosaWebClient();
        #region Reporte Pedidos
        public List<cReportePedidos> ObtenerReportePedidoxFiltro(cFiltroReporte pFiltroReporte)
        {
            return JsonConvert.DeserializeObject<List<cReportePedidos>>(_SvPortaRosa.ObtenerReportePedidoxFiltro(pFiltroReporte));
        }
        public List<cReportePedidos> ObtenerReportePedido()
        {
            return JsonConvert.DeserializeObject<List<cReportePedidos>>(_SvPortaRosa.ObtenerReportePedido());
        }

        #endregion

        #region Reporte Ventas
        public List<cReporteVentas> ObtenerReporteVentasxFiltro(cFiltroReporte pFiltroReporte)
        {
            return JsonConvert.DeserializeObject<List<cReporteVentas>>(_SvPortaRosa.ObtenerReporteVentasxFiltro(pFiltroReporte));
        }
        public List<cReporteVentas> ObtenerReporteVentas()
        {
            List<cReporteVentas> RV =  JsonConvert.DeserializeObject<List<cReporteVentas>>(_SvPortaRosa.ObtenerReporteVentas());
            return RV; 
        }
        #endregion
    }
}