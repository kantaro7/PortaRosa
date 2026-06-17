using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PortaRossa.Controllers
{
    public class HomeController : Controller
    {

        #region Home
  
        public ActionResult Index()
        {
            ViewBag.IndicadorMenu = "Index";
            return View();
        }
        #endregion

        #region Contacto
        public ActionResult contacto()
        {
            ViewBag.IndicadorMenu = "Contacto";
            return View();
        }

        
        
       

        #endregion

    }
}