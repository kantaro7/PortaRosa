using PortaRossa.Models;
using System;
using System.Net;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PortaRosaModel;
using Newtonsoft.Json;
using System.Text;
using System.IO;
using System.Web.Script.Serialization;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net.Mail;
using System.Web.Hosting;
using System.Web.Security;
using System.Globalization;

namespace PortaRossa.Controllers
{
    public class InstaPagosController : Controller
    {

        MenuViewModels objMenu = new MenuViewModels();

        // GET: Pago/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Pago/Create
        [HttpPost]
        public ActionResult Pagar(decimal monto, string pedido, int forma)
        {
            if(forma == 1)
            {
                List<Meses> ListMeses = new List<Meses>();
                ListMeses.Add(new Meses(1, "Enero"));
                ListMeses.Add(new Meses(2, "Febrero"));
                ListMeses.Add(new Meses(3, "Marzo"));
                ListMeses.Add(new Meses(4, "Abril"));
                ListMeses.Add(new Meses(5, "Mayo"));
                ListMeses.Add(new Meses(6, "Junio"));
                ListMeses.Add(new Meses(7, "Julio"));
                ListMeses.Add(new Meses(8, "Agosto"));
                ListMeses.Add(new Meses(9, "Septiembre"));
                ListMeses.Add(new Meses(10, "Octubre"));
                ListMeses.Add(new Meses(11, "Noviembre"));
                ListMeses.Add(new Meses(12, "Diciembre"));
                List<int> ListAnos = new List<int>();
                int ano = Convert.ToInt32(DateTime.Now.Year.ToString());
                for (int i = ano; i < 2050; i++)
                {
                    ListAnos.Add(i);
                }

                //decimal total = 80000000;

                ViewBag.ListMeses = ListMeses;
                ViewBag.ListAnos = ListAnos;
                ViewBag.Monto = monto;
                ViewBag.Pedido = pedido;

                return View();
            }
            else if(forma == 2)
            {
                ViewBag.Monto = monto;
                ViewBag.Pedido = pedido;
                return View("~/Views/InstaPagos/Transferencia.cshtml");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

            
        }

        public static string GetCompCode()  // Get Computer Name
        {
            string strHostName = "";
            strHostName = Dns.GetHostName();
            return strHostName;
        }
        public static string GetIpAddress()  // Get IP Address
        {
            string ip = "";
            IPHostEntry ipEntry = Dns.GetHostEntry(GetCompCode());
            IPAddress[] addr = ipEntry.AddressList;
            ip = addr[1].ToString();
            return ip;
        }

        public static async Task<string> GetIp()  // Get IP Address
        {
            var httpClient = new HttpClient();
            var ip = await httpClient.GetStringAsync("https://api.ipify.org");
            return ip;
        }


        // POST: Pagar
        [HttpPost]
        public JsonResult PagarPagar(InstaPago datos)
        {
            try
            {
                cLlaves llaves = objMenu.ObtenerLlaves(1, 1);
                int cod_cliente = Convert.ToInt16(@User.Identity.AuthenticationType);
                cCliente cliente = objMenu.ObtenerxCliente(cod_cliente);




                string PostData =
                    "KeyId=" + llaves.Cod_LlaveGenerada +
                    //"KeyId=3E9D597F-ADE5-4C5F-8FEE-406C0D05205B" +
                    "&PublicKeyId=" + llaves.Cod_LlaveCompartida +
                    //"&PublicKeyId=7c3ae34cb0fa03ae13a43cf61707f050" +
                    "&Amount=" + datos.monto.ToString() +
                    "&Description=pago" +
                    "&CardHolder=" + datos.titular +
                    "&CardHolderId=" + datos.cedula +
                    "&CardNumber=" + datos.numero_tarjeta +
                    "&CVC=" + datos.codigo +
                    "&ExpirationDate=" + datos.expMes.ToString("D2") + "/" + datos.expAno +
                    "&StatusId=2" +
                    "&IP=" + datos.ip +
                    "&OrderNumber=" + datos.pedido;


                InstaPagoRS _instaRs = InstaPagoCall(PostData);


                if (_instaRs.success == true)
                {
                    _instaRs.voucher = HttpUtility.HtmlDecode(_instaRs.voucher).Replace("'", "\"");
                    //metodo pago del pedido
                    var pagar = objMenu.InsertarPedidoxTemporalPP(Convert.ToInt64(datos.pedido), datos.monto, false, _instaRs.reference, _instaRs.message, 1);

                    cPedido nuevo = objMenu.BuscarPedidoVoucher(Convert.ToInt32(_instaRs.reference));

                    
                    if (nuevo == null)
                    {
                        //metodo de envio de voucher al cliente
                        SendEmailClient(_instaRs.voucher, cliente.Correo, true, Convert.ToInt64(datos.pedido), _instaRs.amount);
                        //metodo de envio de voucher a tavares
                        SendEmailClient(_instaRs.voucher, "vart01@gmail.com", false, Convert.ToInt64(datos.pedido), _instaRs.amount);

                    }
                    else
                    {
                        //metodo de envio de voucher al cliente
                        SendEmailClient(_instaRs.voucher, cliente.Correo, true, nuevo.Cod_Pedido, _instaRs.amount);
                        //metodo de envio de voucher a tavares
                        SendEmailClient(_instaRs.voucher, "vart01@gmail.com", false, nuevo.Cod_Pedido, _instaRs.amount);

                    }
                    


                    



                }
                else
                {
                    if (_instaRs.responsecode != null)
                    {
                        _instaRs.message = MensajeError(_instaRs.responsecode);
                    }
                }




                //metodo de guardado del envio
                cInstaPago parametro = new cInstaPago
                {
                    Cedula = datos.cedula,
                    Cod_LlaveCompartida = llaves.Cod_LlaveCompartida,
                    Cod_LlaveGenerada = llaves.Cod_LlaveGenerada,
                    Cod_Pedido = Int32.Parse(datos.pedido),
                    DireccionIpCliente = datos.ip,
                    EstatusTransaccion = 2,
                    Monto = datos.monto,
                    NumeroTarjeta = datos.numero_tarjeta,
                    Titular = datos.titular
                };

                Boolean Envio = objMenu.InsertarEnvioInstaPago(parametro);

                cInstaPagoRS parametro2 = new cInstaPagoRS
                {
                    Cod_Pedido = Int32.Parse(datos.pedido),
                    Procesado = _instaRs.success,
                    Respuesta = _instaRs.message,
                    CodigoPago = _instaRs.id,
                    CodigoRespuestaPago = _instaRs.code,
                    Referencia = _instaRs.reference,
                    Voucher = _instaRs.voucher,
                    NumeroIdentificadorBancario = _instaRs.ordernumber,
                    AprobacionBancaria = _instaRs.approval,
                    Lote = _instaRs.lote,
                    CodigoRespuestaTransaccion = _instaRs.responsecode,
                    TransaccionDiferida = _instaRs.deferred,
                    Fecha = _instaRs.datetime == null ? DateTime.Now : Convert.ToDateTime(_instaRs.datetime),
                    Monto = _instaRs.amount == null ? 0 : Decimal.Parse(_instaRs.amount.Replace(",", ""))
                };
                Boolean Recibo = objMenu.InsertarInstaPagoRS(parametro2);



                _instaRs.enviado = Envio;
                _instaRs.recibido = Recibo;






                return Json(_instaRs);
            }
            catch (Exception ex)
            {
                //return Json(false);
                throw (ex);
            }
        }

        public static InstaPagoRS InstaPagoCall(string PostData)
        {
            WebRequest _webrequest = WebRequest.Create("https://api.instapago.com/payment") as HttpWebRequest;

            byte[] _postDataStream = Encoding.UTF8.GetBytes(PostData);

            _webrequest.Method = "POST";
            _webrequest.ContentType = "application/x-www-form-urlencoded";
            _webrequest.ContentLength = _postDataStream.Length;
            Stream _requestStream = _webrequest.GetRequestStream();
            _requestStream.Write(_postDataStream, 0, _postDataStream.Length);
            _requestStream.Close();

            //Response
            WebResponse _webresponse = _webrequest.GetResponse();
            Stream dataStream = _webresponse.GetResponseStream();
            StreamReader reader = new StreamReader(dataStream);
            string responseFromServer = reader.ReadToEnd();

            JavaScriptSerializer _serializer = new JavaScriptSerializer();
            InstaPagoRS _instaRs = _serializer.Deserialize(responseFromServer, typeof(InstaPagoRS)) as InstaPagoRS;

            return _instaRs;
        }


        public static string MensajeError(string code)
        {
            switch (code)
            {
                case "00": return "Transacción Aprobada";
                case "01": return "Llame al emisor";
                case "02": return "Cédula Invalida";
                case "03": return "Comercio Invalido";
                case "04": return "Retenga y Llame";
                case "05": return "Transacción Rechazada";
                case "06": return "Error";
                case "07": return "Retenga y Llame";
                case "12": return "Transacción Inválida";
                case "13": return "Monto Inválido";
                case "14": return "Tarjeta Inválida";
                case "15": return "Emisor Inválido";
                case "19": return "Reintente la Transacción";
                case "21": return "Llame al emisor";
                case "25": return "Reg. No Localizado";
                case "28": return "Archivo no Disponible";
                case "30": return "Error en Formato";
                case "39": return "No es Cuenta Crédito";
                case "40": return "Función no Soportada";
                case "41": return "Tarjeta Extraviada";
                case "43": return "Tarjeta Robada";
                case "51": return "Fondo Insuficiente";
                case "52": return "No es Cuenta Corriente";
                case "53": return "No es Cuenta Ahorro";
                case "54": return "Tarjeta Vencida";
                case "55": return "Clave Inválida";
                case "57": return "Transacción No Permitida";
                case "58": return "Transacción No Permitida";
                case "61": return "Excedido Monto Retiro";
                case "62": return "Tarjeta Restringida";
                case "63": return "Falla Seguridad";
                case "65": return "Excede Retiros";
                case "68": return "Sin Respuesta del Host";
                case "71": return "Excepción Inválida";
                case "72": return "Contracargo Inválido";
                case "75": return "Exc. Clace Inválida";
                case "76": return "Cuenta Inválida";
                case "77": return "Cuenta Inválida";
                case "78": return "Cuenta Inválida";
                case "79": return "Fecha Inválida";
                case "80": return "Sistema no Disponible";
                case "81": return "Error de Clave";
                case "82": return "Tarjeta Inválida";
                case "83": return "Código de Seguridad Inválido";
                case "84": return "Autorización Inválida";
                case "85": return "No Rechazada";
                case "86": return "Clave no Verificada";
                case "87": return "Concil. Detenida";
                case "88": return "Totales no Disponibles";
                case "89": return "Información No Autorizada";
                case "90": return "Servicio Inactivo";
                case "91": return "Emisor Inactivo";
                case "92": return "Servicio No Disponible";
                case "93": return "Transacción Incompleta";
                case "94": return "Transacción Duplicada";
                case "95": return "Enviando Detalle";
                case "96": return "Sistema Inactivo";
                case "97": return "Sin Respuesta del Host";
                case "99": return "Rechazada";
                default: return "No se pudo Establecer el Origen del Error";
            }
        }

        public Boolean SendEmailClient(string voucher, string email, Boolean cliente, long pedido, string monto)
        {
            try
            {
                int cod_cliente = Convert.ToInt16(@User.Identity.AuthenticationType);
                cCliente client = objMenu.ObtenerxCliente(cod_cliente);

                var bodymessage = EMailTemplate();
                bodymessage = bodymessage.Replace("@ViewBag.Codigo", pedido.ToString());
                bodymessage = bodymessage.Replace("@ViewBag.Nombre", client.Nombre);
                bodymessage = bodymessage.Replace("@ViewBag.Apellido", client.Apellido);
                bodymessage = bodymessage.Replace("@ViewBag.Cedula", client.Cedula);
                bodymessage = bodymessage.Replace("@ViewBag.Correo", client.Correo);
                bodymessage = bodymessage.Replace("@ViewBag.Monto", monto);

                string contenido = "";

                if (cliente)
                {
                    contenido = "A continuación se presenta el voucher correspondiente a su pedido realizado en la plataforma de pago web";
                }
                else
                {
                    contenido = "A continuación se presenta el voucher del pedido realizado por el cliente en la plataforma de pago web";
                }

                bodymessage = bodymessage.Replace("@ViewBag.Contenido", contenido);
                bodymessage = bodymessage.Replace("@ViewBag.Voucher", voucher);
                bodymessage = bodymessage.Replace("@ViewBag.Fecha", DateTime.Now.Year.ToString());


                cEmpresa empresa = objMenu.ObtenerEmpresa();
                string smtpServer = empresa.ServidorSMTP;
                string smtpLogin = empresa.LoginSMTP;
                string smtpPassword = empresa.Password;

                var message = new MailMessage();
                MailAddress fromAddress = new MailAddress(empresa.Email.Trim(), "Tavares Pedido Nro. " + pedido);
                //MailAddress fromAddress = new MailAddress("norkutpruebas@gmail.com", "Norkut Gmail Prueba");
                message.From = fromAddress;


                message.To.Add(new MailAddress(email));
                if (cliente)
                {
                    message.Subject = "Recibo de Voucher de su Compra PortaRossa";
                }
                else
                {
                    message.Subject = "Recibo de Voucher de una Compra Realizada en el Sistema";
                }

                message.Body = bodymessage;
                message.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient();
                //smtp.Credentials = new System.Net.NetworkCredential("norkutpruebas@gmail.com", "#2018Norkut");
                smtp.Credentials = new System.Net.NetworkCredential(smtpLogin, smtpPassword);
                //smtp.Host = "mail.nefos.com.ve";
                //smtp.Host = "smtp.gmail.com";
                smtp.Host = smtpServer;
                //smtp.Port = smtpPort;
                //smtp.EnableSsl = smtpSsl;
                //smtp.Port = 25;
                smtp.Port = 465;
                smtp.Timeout = 100000;
                //smtp.EnableSsl = false;
                smtp.EnableSsl = true;

                //enviando correo
                smtp.Send(message);

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                // return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "naughty");

            }
        }

        private static string EMailTemplate()
        {
            var templateFilePath = HostingEnvironment.MapPath("~/Views/InstaPagos/Voucher.cshtml");
            StreamReader objstreamreaderfile = new StreamReader(templateFilePath);
            var body = objstreamreaderfile.ReadToEnd();
            objstreamreaderfile.Close();
            return body;
        }



    }
}
