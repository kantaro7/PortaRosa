using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace PortaRosaWCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "ISeguridadWeb" in both code and config file together.
    [ServiceContract]
    public interface ISeguridadWeb
    {

        #region Acciones
        [OperationContract]
        string ObtenerAcciones();
        #endregion
        
        #region Roles
        [OperationContract]
        string ObtenerRoles();
        #endregion

        #region Permisos
        [OperationContract]
        string ObtenerPermisosxRol(int pCod_Rol);

        [OperationContract]
        bool InsertarModificarPermisosxRol(string pPermiso);
        #endregion

        #region Usuario 

        [OperationContract]
        bool InsertarUsuario(cUsuario pUsuario);

        [OperationContract]
        string ObtenerUsuarios();

        [OperationContract]
        string ValidarUsuario(cLogin pLogin);
        [OperationContract]
        string ObtenerxUsuario(int pCod_Usuario);
        #endregion

        #region Recuperar Clave Usuario

        [OperationContract]
        string ObtenerRecuperacionClave();
        [OperationContract]
        string devolverRegistroClaveTemporal(string ClaveTemporal, string procedencia);

        [OperationContract]
        Boolean InsertarRegistroRestablecerClave(cRecuperacionClave pRecuperacionClave);

        
        [OperationContract]
        cMensajes enviarMensajeRecuperacionClave(cRecuperacionClave pRecuperacionClave, string body);

        [OperationContract]
        Boolean ActualizarClaveCliente(cConfirmacionDeClave pConfirmacionDeClave);

        [OperationContract]
        Boolean ActualizarClaveClienteVivo(cConfirmacionDeClave pConfirmacionDeClave);

        [OperationContract]
        Boolean ActualizarClaveUsuario(cConfirmacionDeClave pConfirmacionDeClave);

        [OperationContract]
        Boolean ActualizarClaveUsuarioVivo(cConfirmacionDeClave pConfirmacionDeClave);


        #endregion
    }
}
