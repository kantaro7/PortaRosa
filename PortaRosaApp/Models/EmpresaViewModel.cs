using Newtonsoft.Json;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortaRosaApp.Models
{
    public class EmpresaViewModel
    {
        _SVPortaRosaWeb.PortaRosaWebClient _SvPortaRosa = new _SVPortaRosaWeb.PortaRosaWebClient();
        public cEmpresa ObtenerEmpresa()
        {
            return JsonConvert.DeserializeObject<cEmpresa>(_SvPortaRosa.ObtenerEmpresa());
        }

        public cMensajes ModificarEmpresa(cEmpresa pEmpresa)
        {
            cMensajes mensaje = new cMensajes();

            mensaje.OperacionSatisfactoria = _SvPortaRosa.ModificarEmpresa(pEmpresa);
            if (mensaje.OperacionSatisfactoria)
                mensaje.Mensaje = "Datos Modificados";
            else
                mensaje.Mensaje = "Hubo un error al intentar Modificar los datos";

            return mensaje;
        }


    }
}