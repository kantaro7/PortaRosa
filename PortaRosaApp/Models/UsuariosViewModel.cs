using Newtonsoft.Json;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace PortaRosaApp.Models
{
    public class UsuariosViewModel
    {
        _SVSeguridadWeb.SeguridadWebClient _SvSeguridad = new _SVSeguridadWeb.SeguridadWebClient();

      


        #region Acciones
        public List<cAccion> ObtenerAcciones()
        {
            return JsonConvert.DeserializeObject<List<cAccion>>(_SvSeguridad.ObtenerAcciones());
        }
        #endregion

        #region Roles
        public List<cRoles> ObtenerRoles()
        {
            return JsonConvert.DeserializeObject<List<cRoles>>(_SvSeguridad.ObtenerRoles());
        }
        #endregion

        #region Permisos

        public List<cPermiso> ObtenerPermisosxRol(int pCod_Rol)
        {
          return JsonConvert.DeserializeObject<List<cPermiso>>(_SvSeguridad.ObtenerPermisosxRol(pCod_Rol));
        }

        public bool ValidarRol(cRoles pRol) {
            bool resultado = true;
            List<cRoles> roles = ObtenerRoles();
            if(pRol.Cod_Rol == null)
            {
                if (roles.Where(x => x.Descripcion == pRol.Descripcion).Count() > 0)
                    resultado = false;
            }else
            {
                if (roles.Where(x => x.Descripcion == pRol.Descripcion && x.Cod_Rol != pRol.Cod_Rol).Count() > 0)
                    resultado = false;
            }
            return resultado;
        }

        public cMensajes InsertarModificarPermisosxRol(List<cPermiso> pPermiso){
            cMensajes mensaje = new cMensajes();
            if (ValidarRol(pPermiso[0].Roles)){        
                  mensaje.OperacionSatisfactoria = _SvSeguridad.InsertarModificarPermisosxRol(JsonConvert.SerializeObject(pPermiso));
                if (mensaje.OperacionSatisfactoria && pPermiso[0].Roles.Cod_Rol == null)
                    mensaje.Mensaje = "Perfil de usuario registrado exitosamente";
                if (mensaje.OperacionSatisfactoria && pPermiso[0].Roles.Cod_Rol != null)
                    mensaje.Mensaje = "Perfil de usuario modificado exitosamente";
            }
            else
            {
                mensaje.OperacionSatisfactoria = false;
                mensaje.Mensaje = "El Perfil de usuario ya se encuentra en el sistema.";
            }
            return mensaje;
        }
        #endregion

        #region Usuarios

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 26/09/2016
        /// @Descripción: Lista de usuarios
        /// </summary>
        /// <returns>Lista con todos usuarios</returns>
        public List<cUsuario> ListaUsuarios()
        {
            return JsonConvert.DeserializeObject<List<cUsuario>>(_SvSeguridad.ObtenerUsuarios());
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 29/09/2016
        /// @Descripción: Verifica la existencia de un usuario con el correo, cedula y nombre de usuario
        /// </summary>
        /// <param name="pUsuario"></param>
        /// <returns>cMensaje</returns>
        public cMensajes ValidarUsuarios(cUsuario pUsuario)
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje.OperacionSatisfactoria = true;
            int contError = 0;
            List<cUsuario> Usuarios = ListaUsuarios();
            if (pUsuario != null)
            {
                if ((pUsuario.Clave!=null)&&(!pUsuario.Clave.Equals(pUsuario.ConfirmarClave)))
                {
                    Mensaje.Mensaje = "Las contraseñas no coinciden";
                    Mensaje.OperacionSatisfactoria = false;
                    return Mensaje;
                }
                else
                {
                    
                    if (Usuarios.Where(x => x.Correo.ToLower() == pUsuario.Correo.ToLower() && x.Cod_Usuario != pUsuario.Cod_Usuario).Count() > 0)
                    {
                        Mensaje.Mensaje = "El correo electrónico ya existe, debe ingresar un correo diferente";
                        contError++;
                        Mensaje.OperacionSatisfactoria = false;
                    }
                    if (Usuarios.Where(x => x.Usuario == pUsuario.Usuario && x.Cod_Usuario != pUsuario.Cod_Usuario).Count() > 0)
                    {
                        Mensaje.Mensaje = "Ya existe el nombre de usuario";
                        contError++;
                        Mensaje.OperacionSatisfactoria = false;
                    }
                    if (Usuarios.Where(x => x.Cedula == pUsuario.Cedula && x.Cod_Usuario != pUsuario.Cod_Usuario).Count() > 0)
                    {
                        Mensaje.Mensaje = "La cédula pertenece a otro usuario";
                        contError++;
                        Mensaje.OperacionSatisfactoria = false;
                    }

                    if (contError == 3)
                        Mensaje.Mensaje = "El nombre de usuario, la cédula y el correo ya existen";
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
        [HttpPost]
        public cMensajes addUsuario(cUsuario pUsuario)
        {
            cMensajes mensaje = ValidarUsuarios(pUsuario);
            if (pUsuario.Clave != null)
            {
                if (!esClaveSegura(pUsuario.Clave, 5))
                {
                    mensaje.OperacionSatisfactoria = false;
                    mensaje.Mensaje = "La clave no es segura, revise los criterios de seguridad.";
                    return mensaje;
                }
            }
            if (mensaje.OperacionSatisfactoria)
            {
                mensaje.OperacionSatisfactoria = _SvSeguridad.InsertarUsuario(pUsuario);
                if (mensaje.OperacionSatisfactoria && pUsuario.Cod_Usuario == null)
                    mensaje.Mensaje = " Usuario registrado  exitosamente";
                if (mensaje.OperacionSatisfactoria && pUsuario.Cod_Usuario != null)
                    mensaje.Mensaje = " Usuario modificado exitosamente";
            }
            return mensaje;
        }

        public cUsuario AutenticarUsuario(cLogin pLogin)
        {
            return JsonConvert.DeserializeObject<cUsuario>(_SvSeguridad.ValidarUsuario(pLogin));
        }

        public cUsuario ObtenerxUsuario(int pCod_Usuario)
        {
            return JsonConvert.DeserializeObject<cUsuario>(_SvSeguridad.ObtenerxUsuario(pCod_Usuario));
        }

        #region validarClave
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

        #region RecuperarClave
        public List<cRecuperacionClave> obtenerRecuperacionClave()
        {
            return JsonConvert.DeserializeObject<List<cRecuperacionClave>>(_SvSeguridad.ObtenerRecuperacionClave());
        }
        public cMensajes ValidarUsuarioRestablecerClave(cRecuperacionClave pRecuperacionClave, string bodySMTP)
        {
            cMensajes Mensajes = new cMensajes();
            Mensajes.OperacionSatisfactoria = false;
            pRecuperacionClave.TipoClave = "Administrativo";
            List<cUsuario> usuarios = JsonConvert.DeserializeObject<List<cUsuario>>(_SvSeguridad.ObtenerUsuarios());
            int count = usuarios.Where(x => x.Correo.ToLower() == pRecuperacionClave.Correo.ToLower()).Count();
            if (count!=1) {
                Mensajes.OperacionSatisfactoria = false;
                Mensajes.Mensaje = "La información suministrada no es válida para identificarlo.";
                return Mensajes;
            }
            List<cRecuperacionClave> tablaRecupearacionClave = obtenerRecuperacionClave();
            cRecuperacionClave previaSolicitud = tablaRecupearacionClave.Where(x => x.Correo.ToLower() == pRecuperacionClave.Correo.ToLower() && x.TipoClave == pRecuperacionClave.TipoClave && x.Activo==true).OrderByDescending(x => x.Cod_RecuperacionClave).FirstOrDefault();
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


        public cMensajes ValidarUsuarioRestablecerClaveVivo(cRecuperacionClave pRecuperacionClave, string bodySMTP)
        {
            cMensajes Mensajes = new cMensajes();
            Mensajes.OperacionSatisfactoria = false;
            pRecuperacionClave.TipoClave = "Administrativo";
            List<cUsuario> usuarios = JsonConvert.DeserializeObject<List<cUsuario>>(_SvSeguridad.ObtenerUsuarios());
            int count = usuarios.Where(x => x.Correo.ToLower() == pRecuperacionClave.Correo.ToLower()).Count();
            if (count != 1)
            {
                Mensajes.OperacionSatisfactoria = false;
                Mensajes.Mensaje = "La información suministrada no es valida para identificarlo.";
                return Mensajes;
            }

            int longitud = 12;
            Guid miGuid = Guid.NewGuid();
            string token = Convert.ToBase64String(miGuid.ToByteArray());
            token = token.Replace("=", "").Replace("+", "").Replace("/", "");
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

                mensajito.OperacionSatisfactoria = _SvSeguridad.ActualizarClaveUsuarioVivo(item);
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


        public cRecuperacionClave devolverRegistroClaveTemporal(string claveTemporal, string procedencia)
        {
            return JsonConvert.DeserializeObject<cRecuperacionClave>(_SvSeguridad.devolverRegistroClaveTemporal(claveTemporal, procedencia));
        }
        public cMensajes ActualizarClaveUsuario(cConfirmacionDeClave pConfirmacionDeClave)
        {
            cMensajes Mensaje = new cMensajes();
            if (!esClaveSegura(pConfirmacionDeClave.Clave,5))
            {
                Mensaje.OperacionSatisfactoria = false;
                Mensaje.Mensaje = "La clave no es segura, revise los criterios de seguridad.";
                return Mensaje;
            }
            Mensaje.OperacionSatisfactoria = _SvSeguridad.ActualizarClaveUsuario(pConfirmacionDeClave);
            if (Mensaje.OperacionSatisfactoria)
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
        #endregion
    }
}