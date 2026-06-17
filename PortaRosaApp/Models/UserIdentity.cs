using System.Security.Principal;
using System.Web.Security;

namespace PortaRosaApp.Models
{
    public class UserIdentity : IIdentity, IPrincipal
    {
        private FormsAuthenticationTicket ticket;

        public UserIdentity(FormsAuthenticationTicket _ticket)
        {
            ticket = _ticket;
        }

        public string AuthenticationType
        {
            get { return ticket.UserData; }
        }

        public bool IsAuthenticated
        {
            get { return true; }
        }

        public string Name
        {
            get { return ticket.Name; }
        }

        public string CodUsuario
        {
            get { return ticket.UserData; }
        }

        public bool IsInRole(string role)
        {
            return Roles.IsUserInRole(role);
        }

        public IIdentity Identity
        {
            get { return this; }
        }

    }
}