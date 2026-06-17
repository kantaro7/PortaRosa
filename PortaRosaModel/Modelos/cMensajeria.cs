using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Net.Mail;

namespace PortaRosaModel
{
    public class cMensajeria
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public bool SSL { get; set; }

        public string ToEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public bool IsHtml { get; set; }

        public cMensajeria(string host, int port, Boolean ssl)
        {
            //Host = "smtp.gmail.com";
            //Host = "smtp.live.com";
            Host = host;
            Port = port; // Gmail can use ports 25, 465 & 587; but must be 25 for medium trust environment.
            //Port = 25;
            SSL = ssl;
        }

        public void Send()
        {
            SmtpClient smtp = new SmtpClient();
            smtp.Host = Host;
            smtp.Port = Port;
            smtp.EnableSsl = SSL;
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = new System.Net.NetworkCredential(Username, Password);
            var message = new MailMessage();
            MailAddress fromAddress = new MailAddress(Username, "Recuperar Clave");
            message.To.Add(new MailAddress(ToEmail));
            message.From = fromAddress;
            message.Subject = Subject;
            message.Body = Body;
            message.IsBodyHtml = IsHtml;
            smtp.Send(message);

            //using (var message = new MailMessage(Username, ToEmail))
            //{
            //    message.Subject = Subject;
            //    message.Body = Body;
            //    message.IsBodyHtml = IsHtml;
            //    smtp.Send(message);
            //}
        }
    }
}

