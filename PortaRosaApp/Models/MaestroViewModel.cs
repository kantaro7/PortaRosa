using Newtonsoft.Json;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortaRosaApp.Models
{
    /// <summary>
    /// @Autor:  Delvalle Marcano
    /// @Fecha Creacion: 26/09/2016
    /// @Descripción: View  Model de la clase maestros
    /// </summary>
    public class MaestroViewModel
    {
        _SVPortaRosaWeb.PortaRosaWebClient _SvPortaRosa = new _SVPortaRosaWeb.PortaRosaWebClient();
        _SVSeguridadWeb.SeguridadWebClient _SvSeguridad = new _SVSeguridadWeb.SeguridadWebClient();



        #region Estatus
        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 26/09/2016
        /// @Descripción: Lista dinamica de lista maestros
        /// </summary>
        /// <returns>Lista de maestros</returns>
        public dynamic ListaMaestros()
        {
            List<cEstatus> Estatus = JsonConvert.DeserializeObject<List<cEstatus>>(_SvPortaRosa.ListaEstatus());
            List<cRoles> Roles = JsonConvert.DeserializeObject<List<cRoles>>(_SvSeguridad.ObtenerRoles());
            var lista = new
            {
                Estatus = Estatus,
                Roles = Roles
            };

            return lista;
        }


        public List<cEstatus> ObtenerEstatus()
        {
            return JsonConvert.DeserializeObject<List<cEstatus>>(_SvPortaRosa.ListaEstatus());
        }
        #endregion

        #region Impuesto
        public List<cImpuesto> ObtenerImpuesto()
        {
            return JsonConvert.DeserializeObject<List<cImpuesto>>(_SvPortaRosa.ObtenerImpuesto());
        }

        public dynamic ListaComboxProducto()
        {
            List<cEstatus> Estatus = ObtenerEstatus();
            List<cImpuesto> Impuesto = ObtenerImpuesto();
            var lista = new
            {
                Estatus = Estatus,
                Impuesto = Impuesto
            };

            return lista;
        }

        #endregion

        #region Cliente
        public List<cCliente> ListaClientes()
        {
            return JsonConvert.DeserializeObject<List<cCliente>>(_SvPortaRosa.ListaClientes());
        }


        public List<cCliente> ClientesSelect()
        {
            List<cCliente>  lista = ListaClientes();
            List<cCliente> clientes = new List<cCliente>();
            foreach (var item in lista)
            {
                item.Nombre = item.Nombre + " " + item.Apellido;
                clientes.Add(item);
            }
            return clientes;
        }
        #endregion

        #region Direccion

        public cDireccion ObtenerDireccionCliente (int pCod_Cliente)
        {
            return JsonConvert.DeserializeObject<cDireccion>(_SvPortaRosa.ObtenerDireccionCliente(pCod_Cliente));
        }

        #endregion

        #region Zonas

        public List<cSubDivisionTerritorial> ObtenerZonas()
        {
            return JsonConvert.DeserializeObject<List<cSubDivisionTerritorial>>(_SvPortaRosa.ObtenerZonas());
        }

       
        public List<cSubDivisionTerritorial> ListaZonasactivas()
        {
           var LZonasactivas = JsonConvert.DeserializeObject<List<cSubDivisionTerritorial>>(_SvPortaRosa.ListaZonasactivas());
            if (LZonasactivas != null)
                LZonasactivas = LZonasactivas.OrderBy(x => x.Descripcion).ToList();
            return LZonasactivas;

        }


        #endregion



        #region Localidades

        public List<cLocalidades> ObteneraLocalidades()
        {
            return JsonConvert.DeserializeObject<List<cLocalidades>>(_SvPortaRosa.ObtenerLocalidades());
        }
        


        #endregion
    }
}