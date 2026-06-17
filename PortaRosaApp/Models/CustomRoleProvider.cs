using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;

namespace PortaRosaApp.Models
{
    public class CustomRoleProvider : RoleProvider
    {
        _SVSeguridadWeb.SeguridadWebClient _SvSeguridad = new _SVSeguridadWeb.SeguridadWebClient();
        public override bool IsUserInRole(string username, string roleName)
        {
            return false;
        }

        public override string[] GetRolesForUser(string IdUsuario)
        {

            UsuariosViewModel objUsuario = new UsuariosViewModel();
            List<cPermiso> permisos = new List<cPermiso>();
            cUsuario Usuario = objUsuario.ObtenerxUsuario(int.Parse(IdUsuario));
            if (Usuario != null)
            {
                permisos = objUsuario.ObtenerPermisosxRol((int)Usuario.Roles.Cod_Rol);
            }
            List<string> Acciones = new List<string>();

            foreach (var item in permisos)
            {
                Acciones.Add("M" + item.Cod_Modulo + "A" + item.Cod_Accion);
            }
            return Acciones.ToArray();
        }

        public override string[] GetAllRoles()
        {
            string[] Ar = { };

            return Ar;
        }

        public override void AddUsersToRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException();
        }

        public override string ApplicationName
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public override void CreateRole(string roleName)
        {
            throw new NotImplementedException();
        }

        public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
        {
            throw new NotImplementedException();
        }

        public override string[] FindUsersInRole(string roleName, string usernameToMatch)
        {
            throw new NotImplementedException();
        }

        public override string[] GetUsersInRole(string roleName)
        {
            throw new NotImplementedException();
        }

        public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException();
        }

        public override bool RoleExists(string roleName)
        {
            throw new NotImplementedException();
        }
    }
}