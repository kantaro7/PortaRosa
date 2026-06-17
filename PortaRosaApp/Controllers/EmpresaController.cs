using PortaRosaApp.Models;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PortaRosaApp.Controllers
{
    public class EmpresaController : Controller
    {
        EmpresaViewModel objEmpresa = new EmpresaViewModel();
        // GET: Empresa

        [Authorize(Roles = "M16A2, M16A3")]
        public ActionResult Index()
        {                   
            return View();
        }

        public FileResult GetImage()
        {
            cEmpresa Empresa = objEmpresa.ObtenerEmpresa();
            return File(Empresa.Logo, "image/png");
        }

        [HttpPost]
        public ActionResult Index(cEmpresa pEmpresa , HttpPostedFileBase files)
        {
            if (files != null && files.ContentLength > 0)
            {
                var file = Request.Files[0];
                var fileName = Path.GetFileName(file.FileName);

                BinaryReader binaryReader = new BinaryReader(file.InputStream);
                byte[] binData = binaryReader.ReadBytes(Int32.Parse(file.InputStream.Length.ToString()));

                pEmpresa.Logo = binData;
            }
            cMensajes mensaje = objEmpresa.ModificarEmpresa(pEmpresa);
            ViewBag.Estatus = mensaje.OperacionSatisfactoria;
    
            return View("Index",pEmpresa);
        }
    }
}