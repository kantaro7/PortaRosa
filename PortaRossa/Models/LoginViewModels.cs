using Newtonsoft.Json;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace PortaRossa.Models
{
    /// <summary>
    /// @Autor:  Delvalle Marcano
    /// @Fecha Creacion: 20/10/2016
    /// @Descripción: View  Model de login
    /// </summary>
    public class LoginViewModels
    {
        ///Variables
        _SVPortaRosaWeb.PortaRosaWebClient _SvPortaRosa = new _SVPortaRosaWeb.PortaRosaWebClient();
        _SVSeguridadWeb.SeguridadWebClient _SvSeguridad = new _SVSeguridadWeb.SeguridadWebClient();


        #region Registro


        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 29/09/2016
        /// @Descripción: Verifica la existencia de un cliente con el correo, cedula y validacion de contraseña
        /// </summary>
        /// <param name="pCliente"></param>
        /// <returns>cMensaje</returns>
        public cMensajes ValidarClientes(cCliente pCliente)
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje.OperacionSatisfactoria = true;
            int contError = 0;
            List<cCliente> Clientes = ListaClientes();

            if (pCliente != null)
            {
                if ((pCliente.Clave != null) && (!pCliente.Clave.Equals(pCliente.ConfirmarClave)))
                {
                    Mensaje.Mensaje = "Las contraseñas no coinciden";
                    Mensaje.OperacionSatisfactoria = false;
                    return Mensaje;
                }
                else
                {
                    if (!esClaveSegura(pCliente.Clave,5))
                    {
                        Mensaje.OperacionSatisfactoria = false;
                        Mensaje.Mensaje = "La clave no es segura, revise los criterios de seguridad.";
                        return Mensaje;
                    }
                    if (Clientes.Where(x => x.Correo == pCliente.Correo && x.Cod_Cliente != pCliente.Cod_Cliente).Count() > 0)
                    {
                        Mensaje.Mensaje = "El correo ya existe";
                        contError++;
                        Mensaje.OperacionSatisfactoria = false;
                    }

                    if (Clientes.Where(x => x.Cedula == pCliente.Cedula && x.Cod_Cliente != pCliente.Cod_Cliente).Count() > 0)
                    {
                        Mensaje.Mensaje = "La cédula pertenece a otro cliente";
                        contError++;
                        Mensaje.OperacionSatisfactoria = false;
                    }

                    if (contError == 2)
                        Mensaje.Mensaje = "La cédula y el correo ya se encuentran registrados";
                }
            }
            else
            {
                Mensaje.Mensaje = "Faltan campos";
                Mensaje.OperacionSatisfactoria = false;
            }
            return Mensaje;

        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 29/09/2016
        /// @Descripción: Inserta o modifica un usuario
        /// </summary>
        /// <param name="pUsuario"></param>
        /// <returns>Vista partial o un mensaje de error</returns>
        public cMensajes addCliente(cCliente pCliente)
        {
            cMensajes mensaje = ValidarClientes(pCliente);

            if (mensaje.OperacionSatisfactoria)
            {
                mensaje.OperacionSatisfactoria = _SvPortaRosa.RegistrarCliente(pCliente);
                if (mensaje.OperacionSatisfactoria && pCliente.Cod_Cliente == null)
                    mensaje.Mensaje = "Registro  exitoso";
                //if (mensaje.OperacionSatisfactoria && pCliente.Cod_Usuario != null)
                //    mensaje.Mensaje = "El usuario modificado exitosamente";

            }
            return mensaje;
        }


        #endregion

        #region Cliente 
        
        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 20/10/2016
        /// @Descripción:Lista de clientes
        /// </summary>
        /// <returns>Lista de clientes</returns>
        public List<cCliente> ListaClientes()
        {
            return JsonConvert.DeserializeObject<List<cCliente>>(_SvPortaRosa.ListaClientes());
        }

        public cMensajes ModificarCliente(cCliente pCliente)
        {
            cMensajes Mensaje = new cMensajes();
            if (pCliente.Clave!=null &&  !esClaveSegura(pCliente.Clave,5))
            {
                Mensaje.OperacionSatisfactoria = false;
                Mensaje.Mensaje = "La clave no es segura, revise los criterios de seguridad.";
                return Mensaje;
            }
            Mensaje.OperacionSatisfactoria = _SvPortaRosa.ModificarCliente(pCliente);
            Mensaje.Mensaje = Mensaje.OperacionSatisfactoria ? "Cliente Modificado con éxito." : "Error al realizar la Modificación";
            return Mensaje;
        }

    

        #region Login CLiente
        public cCliente ValidarLoginCliente(cLogin pLogin)
        {

            return JsonConvert.DeserializeObject<cCliente>(_SvPortaRosa.ValidarLoginCliente(pLogin));
        }

        public cCliente ObtenerxCliente(int pCod_Cliente)
        {
            return JsonConvert.DeserializeObject<cCliente>(_SvPortaRosa.ObtenerxCliente(pCod_Cliente));
        }
        #endregion



        #endregion


        #region RecuperacionClave
        public List<cRecuperacionClave> obtenerRecuperacionClave()
        {
            return JsonConvert.DeserializeObject<List<cRecuperacionClave>>(_SvSeguridad.ObtenerRecuperacionClave());
        }

        public cMensajes ValidarClienteRestablecerClaveVivo(cRecuperacionClave pRecuperacionClave, string bodySMTP)
        {
            cMensajes Mensajes = new cMensajes();
            Mensajes.OperacionSatisfactoria = false;
            pRecuperacionClave.TipoClave = "Cliente";
            List<cCliente> clientes = JsonConvert.DeserializeObject<List<cCliente>>(_SvPortaRosa.ListaClientes());
            int count = clientes.Where(x => x.Correo.ToLower() == pRecuperacionClave.Correo.ToLower()).Count();
            if (count != 1)
            {
                Mensajes.OperacionSatisfactoria = false;
                Mensajes.Mensaje = "La información suministrada no es válida para identificarlo.";
                return Mensajes;
            }

            int longitud = 12;
            Guid miGuid = Guid.NewGuid();
            string token = Convert.ToBase64String(miGuid.ToByteArray());
            token = token.Replace("=", "").Replace("+", "").Replace("/","");
            token = token.Substring(0, longitud);

            pRecuperacionClave.ClaveTemporal = token;
            pRecuperacionClave.Activo = true;


            /*Enviar correo here!*/
            cMensajes mensajito = _SvSeguridad.enviarMensajeRecuperacionClave(pRecuperacionClave, bodySMTP);

            if (mensajito.OperacionSatisfactoria)
            {
                cConfirmacionDeClave item = new cConfirmacionDeClave();
                item.Clave = token;
                item.ConfirmacionClave = token;
                item.correo = pRecuperacionClave.Correo;

                mensajito.OperacionSatisfactoria = _SvSeguridad.ActualizarClaveClienteVivo(item);
                if (mensajito.OperacionSatisfactoria)
                {
                    mensajito.Mensaje = "La clave nueva ha sido enviada a su correo con éxito.";
                }
                else
                {
                    mensajito.Mensaje = "La clave temporal no se logro asignar, vuelva a intentarlo.";
                }

                return mensajito;

            }
            else
            {
                return mensajito;
            }

            
        }

        public cMensajes ValidarClienteRestablecerClave(cRecuperacionClave pRecuperacionClave, string bodySMTP)
        {
            cMensajes Mensajes = new cMensajes();
            Mensajes.OperacionSatisfactoria = false;
            pRecuperacionClave.TipoClave = "Cliente";
            List<cCliente> clientes = JsonConvert.DeserializeObject<List<cCliente>>(_SvPortaRosa.ListaClientes());
            int count = clientes.Where(x => x.Correo.ToLower() == pRecuperacionClave.Correo.ToLower()).Count();
            if (count != 1)
            {
                Mensajes.OperacionSatisfactoria = false;
                Mensajes.Mensaje = "La información suministrada no es valida para identificarlo.";
                return Mensajes;
            }
            List<cRecuperacionClave> tablaRecupearacionClave = obtenerRecuperacionClave();
            cRecuperacionClave previaSolicitud = tablaRecupearacionClave.Where(x => x.Correo.ToLower() == pRecuperacionClave.Correo.ToLower() && x.TipoClave == pRecuperacionClave.TipoClave && x.Activo == true).OrderByDescending(x => x.Cod_RecuperacionClave).FirstOrDefault();
            if (previaSolicitud != null)
            {
                pRecuperacionClave.ClaveTemporal = previaSolicitud.ClaveTemporal;
                /*Enviar correo here!*/
                return _SvSeguridad.enviarMensajeRecuperacionClave(pRecuperacionClave, bodySMTP);
            }
            int? Nuevo_Cod_RecuperacionClave = tablaRecupearacionClave.Max(x => x.Cod_RecuperacionClave);
            Nuevo_Cod_RecuperacionClave = (Nuevo_Cod_RecuperacionClave == null ? 1 : Nuevo_Cod_RecuperacionClave++);

            pRecuperacionClave.Cod_RecuperacionClave = Nuevo_Cod_RecuperacionClave;
            string encriptar = (Nuevo_Cod_RecuperacionClave).ToString();

            pRecuperacionClave.ClaveTemporal = encriptar;
            pRecuperacionClave.Activo = true;

            Boolean respuestaInsertar = _SvSeguridad.InsertarRegistroRestablecerClave(pRecuperacionClave);
            if (!respuestaInsertar)
            {
                Mensajes.OperacionSatisfactoria = false;
                Mensajes.Mensaje = "No se puede acceder al sistema, intente nuevamente.";
            }
            /*Enviar correo here!*/
            return _SvSeguridad.enviarMensajeRecuperacionClave(pRecuperacionClave, bodySMTP);
        }

        public cRecuperacionClave devolverRegistroClaveTemporal(string claveTemporal, string procedencia)
        {
            return JsonConvert.DeserializeObject<cRecuperacionClave>(_SvSeguridad.devolverRegistroClaveTemporal(claveTemporal, procedencia));
        }
        public cMensajes ActualizarClaveCliente(cConfirmacionDeClave pConfirmacionDeClave)
        {
            cMensajes Mensaje = new cMensajes();
            if (!esClaveSegura(pConfirmacionDeClave.Clave, 5))
            {

                Mensaje.OperacionSatisfactoria = false;
                Mensaje.Mensaje = "La clave no es segura, revise los criterios de seguridad.";
                return Mensaje;
            }
            Mensaje.OperacionSatisfactoria = _SvSeguridad.ActualizarClaveCliente(pConfirmacionDeClave);
            if(Mensaje.OperacionSatisfactoria)
            {
                Mensaje.Mensaje = "La clave ha sido restablecida con éxito.";
            }
            else
            {
                Mensaje.Mensaje = "La clave ha no se restablecio, vuelva a intentarlo.";
            }
            return Mensaje;
        }
        #endregion

        #region Clave segura

        public bool esClaveSegura(object value, int MinLongitud)
        {
            if (value == null)
                return false;
            string posibleClave = Convert.ToString(value);
            int length = posibleClave.Length;
            if (posibleClave.Length < MinLongitud)
            {
                return false;
            }
            List<bool> rules = new List<bool>();
            rules.Add(false); //Mayuscula
            rules.Add(false); //Minuscula
            rules.Add(false); //numero
            rules.Add(false); //Caracter Especial
            int rulesCompletadas = 0;
            for (int i = 0; i < length; i++)
            {
                MatchCollection matchesMA = Regex.Matches(posibleClave[i].ToString(), "[A-Z_ÁÉÍÓÚÑ]");
                if (matchesMA.Count > 0 && rules[0] == false)
                {
                    rules[0] = true;
                    rulesCompletadas++;
                }
                MatchCollection matchesMi = Regex.Matches(posibleClave[i].ToString(), "[a-z_áéíóúñ]");
                if (matchesMi.Count > 0 && rules[1] == false)
                {
                    rules[1] = true;
                    rulesCompletadas++;
                }
                MatchCollection matchesN = Regex.Matches(posibleClave[i].ToString(), "[0-9]");
                if (matchesN.Count > 0 && rules[2] == false)
                {
                    rules[2] = true;
                    rulesCompletadas++;
                }
                if (matchesMA.Count + matchesN.Count + matchesMi.Count == 0 && rules[3] == false)
                {
                    rules[3] = true;
                    rulesCompletadas++;
                }
                if (rulesCompletadas == rules.Count())
                {
                    return true;
                }
            }
            return false;
        }
        #endregion
    }
}