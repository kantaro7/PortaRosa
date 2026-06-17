using PortaRosaAD.Seguridad;
using PortaRosaAD.Maestro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using Newtonsoft.Json;
using PortaRosaModel;
using System.Security.Cryptography;
using System.Net.Mail;
using System.IO;
using System.Configuration;

namespace PortaRosaWCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "SeguridadWeb" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select SeguridadWeb.svc or SeguridadWeb.svc.cs at the Solution Explorer and start debugging.
    public class SeguridadWeb : ISeguridadWeb
    {
           
        adSeguridad Seguridad = new adSeguridad();
        adMaestro Maestro = new adMaestro();
        #region Acciones
        /// <summary>
        /// @Autor:  Raul Meneses
        /// @Fecha Creacion: 22/09/2016
        /// @Descripción: Método para Obtener Acciones Serializado en String
        /// </summary>
        /// <param name=""></param>
        /// <returns>  Lista de Acciones </returns>
        public string ObtenerAcciones()
        {
            return JsonConvert.SerializeObject(Seguridad.ObtenerAcciones());
        }
        #endregion

        #region Roles
        /// <summary>
        /// @Autor:  Raul Meneses
        /// @Fecha Creacion: 22/09/2016
        /// @Descripción: Método para Obtener Roles Serializado en String
        /// </summary>
        /// <param name=""></param>
        /// <returns>  Lista de Roles </returns>
        public string ObtenerRoles()
        {
            return JsonConvert.SerializeObject(Seguridad.ObtenerRoles());
        }
        #endregion

        #region Permisos
        /// <summary>
        /// @Autor:  Raul Meneses
        /// @Fecha Creacion: 22/09/2016
        /// @Descripción: Método para Obtener Permisos x Rol Serializado en String
        /// </summary>
        /// <param name=""></param>
        /// <returns>  Lista de Permisos x Rol </returns>
        public string ObtenerPermisosxRol(int pCod_Rol)
        {
            return JsonConvert.SerializeObject(Seguridad.ObtenerPermisosxRol(pCod_Rol));
        }

        /// <summary>
        /// @Autor:  Raul Meneses
        /// @Fecha Creacion: 22/09/2016
        /// @Descripción: Método para Insertar o Modificar Permisos x Rol
        /// </summary>
        /// <param name=""></param>
        /// <returns>  Booleano </returns>
        public bool InsertarModificarPermisosxRol(string pPermiso)
        {
            bool resultado = false;
            List<cPermiso> permisos = JsonConvert.DeserializeObject<List<cPermiso>>(pPermiso);
            cRoles Rol = permisos[0].Roles;
            if (Rol.Cod_Rol == 0 || Rol.Cod_Rol == null)
            {
                Rol = Seguridad.InsertarRoles(Rol);
                resultado = true;
            }
            else
            {
                resultado = Seguridad.ModificarRoles(Rol);
            }
            if (resultado)
            {
                for (int i = 0; i < permisos.Count(); i++)
                {
                    permisos[i].Cod_Rol = (int)Rol.Cod_Rol;

                    if (permisos[i].Cod_Permiso == 0 && permisos[i].Cod_Accion!=0)
                    {
                        if (!Seguridad.InsertarPermisoxRol(permisos[i]))
                            return false;
                    }
                    else
                    {
                        if (permisos[i].Cod_Permiso != 0 && permisos[i].Cod_Accion != 0)
                            if (!Seguridad.ModificarPermisoxRol(permisos[i]))
                            return false;
                    }
                }
            }

            return resultado;

        }
        #endregion

        #region Usuario 
        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Inserta un usuario desde el acceso a datos en seguridad
        /// </summary>
        /// <param name="pUsuario"></param>
        /// <returns>Booleano</returns>
        public bool InsertarUsuario(cUsuario pUsuario)
        {

            bool resultado = false;
            if (pUsuario.Cod_Usuario == 0 || pUsuario.Cod_Usuario == null)
            {
                pUsuario.Clave = Seguridad.sha256Hash(pUsuario.Usuario + pUsuario.Clave);
                pUsuario.ConfirmarClave = pUsuario.Clave;
                resultado = Seguridad.InsertarUsuario(pUsuario);
            }
            else
            {
                pUsuario.Clave = (pUsuario.Clave != null) ? Seguridad.sha256Hash(pUsuario.Usuario + pUsuario.Clave) : null;
                pUsuario.ConfirmarClave = pUsuario.Clave;
                resultado = Seguridad.ModificarUsuario(pUsuario);
            }
            return resultado;
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Obtiene todos los usuarios
        /// </summary>
        /// <returns>Lista de usuarios serializada</returns>
        public string ObtenerUsuarios()
        {
            return JsonConvert.SerializeObject(Seguridad.ObtenerUsuarios());

        }

        /// <summary>
        /// @Autor: Raúl Meneses
        /// @Fecha Creacion: 04/10/2016
        /// @Descripción: Metodo para Validar el login de usuario
        /// <param name="pLogin"></param>
        /// </summary>
        /// <returns> devuelve el usuario serializado en string </returns>
        public string ValidarUsuario(cLogin pLogin)
        {
            cUsuario usuario = new cUsuario();
             usuario = Seguridad.ObtenerUsuarios().Where(x => x.Usuario == pLogin.Usuario || x.Correo.ToLower() == pLogin.Usuario.ToLower() && x.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).FirstOrDefault();
            if (usuario != null)
            {
                var ClaveLogin = Seguridad.sha256Hash(usuario.Usuario + pLogin.Clave);

                if (usuario.Clave != ClaveLogin)
                    usuario = null;
            }
            return JsonConvert.SerializeObject(usuario);
        }

        /// <summary>
        /// @Autor: Raúl Meneses
        /// @Fecha Creacion: 04/10/2016
        /// @Descripción: Metodo para obtener un usuarios especifico
        /// <param name="pCod_Usuario"></param>
        /// </summary>
        /// <returns> Usuario serializado en string </returns>
        public string ObtenerxUsuario(int pCod_Usuario)
        {
            return JsonConvert.SerializeObject(Seguridad.ObtenerxUsuario(pCod_Usuario));
        }
        #endregion

        #region Recuperacion Clave
        
        public string ObtenerRecuperacionClave() {
            return JsonConvert.SerializeObject(Seguridad.RecuperacionClaves());
        }
       
        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 17/11/2016
        /// @Descripción: enviar email
        /// <param name="pRecuperacionClave"></param>
        /// <param name="body"></param>
        /// </summary>
        /// <returns> Mensaje </returns>
        public cMensajes enviarMensajeRecuperacionClave(cRecuperacionClave pRecuperacionClave, string body)
        {
            cMensajes Mensajes = new cMensajes();
            try {
                cEmpresa Empresa = Maestro.ObtenerEmpresa();
                //_Mensajeria Mensajeria = new _Mensajeria("smtp-mail.outlook.com", 587, true);
                cMensajeria Mensajeria = new cMensajeria(Empresa.ServidorSMTP, 465, true);
                //cMensajeria Mensajeria = new cMensajeria("smtp.gmail.com", 25, true);
                //falta la clave SMTP

                Mensajeria.Username = Empresa.LoginSMTP;
                Mensajeria.Password = Empresa.Password;
                //Mensajeria.Username = "norkutpruebas@gmail.com";
                //Mensajeria.Password = "#2018Norkut";

                body = body.Replace("ViewBag.Pass", pRecuperacionClave.ClaveTemporal);


                Mensajeria.ToEmail = pRecuperacionClave.Correo;
                Mensajeria.Subject = "Restablecer Contraseña";
                Mensajeria.Body = body;
                Mensajeria.IsHtml = true;
                Mensajeria.Send();

            }
            catch(Exception ex)
            {
                Mensajes.OperacionSatisfactoria = false;
                Mensajes.Mensaje = "El correo no pudo ser enviado, intente nuevamente.";
                return Mensajes;
            }
            Mensajes.OperacionSatisfactoria = true;
            Mensajes.Mensaje = "Se ha Enviado un correo electrónico con el código de recuperación de contraseña.";
            return Mensajes;
        }

        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 17/11/2016
        /// @Descripción: Actualizar clave de un cliente
        /// <param name="pConfirmacionDeClave"></param>
        /// </summary>
        /// <returns> Booleano </returns>
     


        public Boolean ActualizarClaveCliente(cConfirmacionDeClave pConfirmacionDeClave)
        {
            pConfirmacionDeClave.Clave = (pConfirmacionDeClave.Clave != null) ? Seguridad.sha256Hash(pConfirmacionDeClave.correo + pConfirmacionDeClave.Clave) : null;
            pConfirmacionDeClave.ConfirmacionClave = pConfirmacionDeClave.Clave;
            Boolean respuestaActualizarCliente = Seguridad.ActualizarClaveCliente(pConfirmacionDeClave);
            if (!respuestaActualizarCliente)
            {
                return false;
            }
            Boolean respuestaActualizarRescuperacionClave = Seguridad.CambiarEstadoRecuperacionClave(pConfirmacionDeClave, false);
            return (respuestaActualizarCliente && respuestaActualizarRescuperacionClave);
        }


        public Boolean ActualizarClaveClienteVivo(cConfirmacionDeClave pConfirmacionDeClave)
        {
            pConfirmacionDeClave.Clave = (pConfirmacionDeClave.Clave != null) ? Seguridad.sha256Hash(pConfirmacionDeClave.correo + pConfirmacionDeClave.Clave) : null;
            pConfirmacionDeClave.ConfirmacionClave = pConfirmacionDeClave.Clave;
            Boolean respuestaActualizarCliente = Seguridad.ActualizarClaveCliente(pConfirmacionDeClave);
            if (!respuestaActualizarCliente)
            {
                return false;
            }
            return (respuestaActualizarCliente);
        }

        public Boolean ActualizarClaveUsuarioVivo(cConfirmacionDeClave pConfirmacionDeClave)
        {
            
            cUsuario Usuario = Seguridad.ObtenerUsuarios().Where(x => x.Correo == pConfirmacionDeClave.correo).FirstOrDefault();
            if (Usuario == null)
            {
                return false;
            }
            pConfirmacionDeClave.Clave = (pConfirmacionDeClave.Clave != null) ? Seguridad.sha256Hash(Usuario.Usuario + pConfirmacionDeClave.Clave) : null;
            pConfirmacionDeClave.ConfirmacionClave = pConfirmacionDeClave.Clave;
            Boolean respuestaActualizarUsuario = Seguridad.ActualizarClaveUsuario(pConfirmacionDeClave);
            return (respuestaActualizarUsuario);
        }
        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 17/11/2016
        /// @Descripción: Actualizar clave de un usuario
        /// <param name="pConfirmacionDeClave"></param>
        /// </summary>
        /// <returns> Booleano </returns>
        public Boolean ActualizarClaveUsuario(cConfirmacionDeClave pConfirmacionDeClave)
        {
            Boolean respuestaActualizarRescuperacionClave = Seguridad.CambiarEstadoRecuperacionClave(pConfirmacionDeClave, false);
            if (!respuestaActualizarRescuperacionClave)
            {
                return false;
            }
            cUsuario Usuario = Seguridad.ObtenerUsuarios().Where(x => x.Correo == pConfirmacionDeClave.correo).FirstOrDefault();
            if (Usuario == null)
            {
                return false;
            }
            pConfirmacionDeClave.Clave = (pConfirmacionDeClave.Clave != null) ? Seguridad.sha256Hash(Usuario.Usuario + pConfirmacionDeClave.Clave) : null;
            pConfirmacionDeClave.ConfirmacionClave = pConfirmacionDeClave.Clave;
            Boolean respuestaActualizarUsuario = Seguridad.ActualizarClaveUsuario(pConfirmacionDeClave);
            return (respuestaActualizarUsuario );
        }

        

        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 17/11/2016
        /// @Descripción: Devolver tabla de registro de clave temporal
        /// <param name="ClaveTemporal"></param>
        /// <param name="procedencia"></param>
        /// </summary>
        /// <returns> Registro serializado  </returns>
        public string devolverRegistroClaveTemporal(string ClaveTemporal, string procedencia)
        {
            return JsonConvert.SerializeObject(Seguridad.devolverRegistroClaveTemporal(ClaveTemporal, procedencia));
        }

        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 17/11/2016
        /// @Descripción: Crear tabla de registro de clave temporal
        /// <param name="pRecuperacionClave"></param>
        /// </summary>
        /// <returns> Registro serializado  </returns>
        public Boolean InsertarRegistroRestablecerClave(cRecuperacionClave pRecuperacionClave)
        {


            return Seguridad.InsertarRegistroRestablecerClave(pRecuperacionClave);
        }

        #endregion
    }
}
