using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaAD.Seguridad
{
    public class adSeguridad
    {
        PortaRosaContext bd = new PortaRosaContext();
            
        #region Sha256HASH 

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Funcion que devuelve la clave y el salt del usuario en un string en hexadecimal
        /// </summary>
        /// <param name="value"></param>
        /// <returns>Funcion que devuelve un string en hexadecimal</returns>
        public string sha256Hash(String value)
        {
            StringBuilder Sb = new StringBuilder();

            using (SHA256 hash = SHA256Managed.Create())
            {
                Encoding enc = Encoding.UTF8;
                Byte[] result = hash.ComputeHash(enc.GetBytes(value));

                foreach (Byte b in result)
                    Sb.Append(b.ToString("x2"));
            }

            return Sb.ToString();
        }

        #endregion

        #region Acciones
        /// <summary>
        /// @Autor:  Raul Meneses
        /// @Fecha Creacion: 22/09/2016
        /// @Descripción: Método para Obtener Acciones
        /// </summary>
        /// <param name=""></param>
        /// <returns>  Lista de Acciones </returns>
        public List<cAccion> ObtenerAcciones()
        {
            try
            {
                return bd.Accion.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerAcciones", ex);
            }
        }
        #endregion

        #region Modulos
        /// <summary>
        /// @Autor:  Raul Meneses
        /// @Fecha Creacion: 26/09/2016
        /// @Descripción: Método para Obtener Modulos
        /// </summary>
        /// <param name=""></param>
        /// <returns>  Lista de Modulos </returns>
        public List<cModulo> ObtenerModulos()
        {
            try
            {
                return bd.Modulo.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerModulos", ex);
            }
        }
        #endregion

        #region Roles
        /// <summary>
        /// @Autor:  Raul Meneses
        /// @Fecha Creacion: 26/09/2016
        /// @Descripción: Método para Obtener Roles
        /// </summary>
        /// <param name=""></param>
        /// <returns>  Lista de Roles </returns>
        public List<cRoles> ObtenerRoles()
        {
            try
            {
                return bd.Roles.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerRoles", ex);
            }
        }

        /// <summary>
        /// @Autor:  Raul Meneses
        /// @Fecha Creacion: 26/09/2016
        /// @Descripción: Método para Insertar Roles
        /// </summary>
        /// <param name=""></param>
        /// <returns>  Entero: Cod_Rol </returns>
        public cRoles InsertarRoles(cRoles pRol)
        {
            try
            {
                pRol.FechaCreado = DateTime.Now;
                bd.Roles.Add(pRol);
                bd.SaveChanges();
                return bd.Roles.OrderByDescending(x => x.Cod_Rol).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerRoles", ex);
            }
        }
        /// <summary>
        /// @Autor:  Raul Meneses
        /// @Fecha Creacion: 26/09/2016
        /// @Descripción: Método para Modificar Roles
        /// </summary>
        /// <param name=""></param>
        /// <returns>  booleano </returns>
        public bool ModificarRoles(cRoles pRol)
        {
            try
            {
                var Rol = bd.Roles.Find(pRol.Cod_Rol);
                Rol.Descripcion = pRol.Descripcion;
                Rol.Cod_Estatus = pRol.Cod_Estatus;
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerRoles", ex);
            }
        }
        #endregion

        #region PermisosxRol
        /// <summary>
        /// @Autor:  Raul Meneses
        /// @Fecha Creacion: 26/09/2016
        /// @Descripción: Método para Obtener Permisos x Rol
        /// </summary>
        /// <param name=""></param>
        /// <returns>  Lista de Permisos x Rol </returns>
        public List<cPermiso> ObtenerPermisosxRol(int pCod_Rol)
        {
            try
            {
                List<cPermiso> permisos = bd.Database.SqlQuery<cPermiso>("[Seguridad].[spConsultarPermisoRol] {0}", pCod_Rol).ToList();
                cRoles Rol = ObtenerRoles().Where(x => x.Cod_Rol == pCod_Rol).FirstOrDefault();
                if (Rol == null)
                {
                    Rol = new cRoles();
                    Rol.Estatus = new cEstatus()
                    {
                        Cod_Estatus = 1,
                        Descripcion = ""
                    };
                }
                if (permisos.Count() > 0)
                {
                    List<cModulo> modulos = ObtenerModulos();
                    foreach (var item in permisos)
                    {
                        item.Modulo = modulos.Where(x => x.Cod_Modulo == item.Cod_Modulo).Count() > 0 ? modulos.Where(x => x.Cod_Modulo == item.Cod_Modulo).First() : null;
                        item.Roles = Rol;
                    }
                }
                return permisos;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerPermisosxRol", ex);
            }
        }

        /// <summary>
        /// @Autor:  Raul Meneses
        /// @Fecha Creacion: 26/09/2016
        /// @Descripción: Método para Insertar Permisos x Rol
        /// </summary>
        /// <param name=""></param>
        /// <returns>  Booleano </returns>
        public bool InsertarPermisoxRol(cPermiso pPermiso)
        {
            try
            {
                bd.Permiso.Add(pPermiso);
                bd.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        /// <summary>
        /// @Autor:  Raul Meneses
        /// @Fecha Creacion: 26/09/2016
        /// @Descripción: Método para Modificar Permisos x Rol
        /// </summary>
        /// <param name=""></param>
        /// <returns>  Booleano </returns>
        public bool ModificarPermisoxRol(cPermiso pPermiso)
        {
            try
            {
                var permiso = bd.Permiso.Find(pPermiso.Cod_Permiso);
                permiso.Cod_Accion = pPermiso.Cod_Accion;
                bd.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        #endregion

        #region Usuario 

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Inserta un usuario
        /// </summary>
        /// <param name="pUsuario"></param>
        /// <returns>Booleano</returns>
        public bool InsertarUsuario(cUsuario pUsuario)
        {
            try
            {
                //pUsuario.Clave = sha256Hash(pUsuario.Usuario + pUsuario.Clave);
                //pUsuario.ConfirmarClave = pUsuario.Clave;
                pUsuario.Cod_Estatus = (int)cEstatus.ESTATUS.ACTIVO;
                pUsuario.FechaCreado = DateTime.Now;
                pUsuario.Cod_TipoUsuario = (int)cUsuario.tipo_usuario.Interno;
                bd.Usuario.Add(pUsuario);
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo InsertarUsuario", ex);
            }
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Modifica un usuario
        /// </summary>
        /// <param name="pUsuario"></param>
        /// <returns>Booleano</returns>
        public bool ModificarUsuario(cUsuario pUsuario)
        {
            try
            {
                cUsuario Usuario = bd.Usuario.Find(pUsuario.Cod_Usuario);
                Usuario.Clave = (pUsuario.Clave != null) ? pUsuario.Clave : Usuario.Clave;
                Usuario.ConfirmarClave = Usuario.Clave;
                Usuario.Nombre = pUsuario.Nombre;
                Usuario.Apellido = pUsuario.Apellido;
                Usuario.Telefono = pUsuario.Telefono;
                Usuario.Correo = pUsuario.Correo;
                Usuario.CorreoSecundario = pUsuario.CorreoSecundario;
                Usuario.Cod_Rol = pUsuario.Cod_Rol;
                Usuario.Cod_Estatus = pUsuario.Cod_Estatus;

                bd.SaveChanges();
                return true;
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                Exception raise = dbEx;
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        string message = string.Format("{0}:{1}",
                            validationErrors.Entry.Entity.ToString(),
                            validationError.ErrorMessage);
                        // raise a new exception nesting
                        // the current instance as InnerException
                        raise = new InvalidOperationException(message, raise);
                    }
                }
                throw raise;
                //catch (Exception ex)
                //{
                //    throw new Exception("Error en el metodo ModificarUsuario", ex);
            }
        }


        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Obtiene todos los usuarios
        /// </summary>
        /// <returns>Lista de usuarios</returns>
        public List<cUsuario> ObtenerUsuarios()
        {
            try
            {
                return bd.Usuario.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        /// <summary>
        /// @Autor: Raúl Meneses
        /// @Fecha Creacion: 04/10/2016
        /// @Descripción: Metodo para obtener un usuarios especifico
        /// <param name="pCod_Usuario"></param>
        /// </summary>
        /// <returns> Usuario Especifico </returns>
        public cUsuario ObtenerxUsuario(int pCod_Usuario)
        {
            try
            {
                return bd.Usuario.Find(pCod_Usuario);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerxUsuario", ex);
            }
        }
        #endregion


        #region MD5

        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Generar MD5
        /// </summary>
        /// <param name="valor"></param>
        /// <returns>hash</returns>
        public string GenerarMD5(string valor)
        {
            MD5 md5Hash = MD5.Create();
            string hash = GetMd5Hash(md5Hash, valor);
            return hash;

        }

        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Create string a string el MD5
        /// </summary>
        /// <param name="md5Hash"></param>
        /// <param name="input"></param>
        /// <returns>hash</returns>
        private string GetMd5Hash(MD5 md5Hash, string input)
        {

            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data 
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }
        #endregion
        #region Recuperar Clave

        public List<cRecuperacionClave> RecuperacionClaves() {
            try
            {
                return bd.RecuperacionClave.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 14/11/2016
        /// @Descripción: Verificar si el correo pertenece a un cliente/usuario 
        /// </summary>
        /// <param name="Cliente_correo"></param>
        /// <param name="tipo"></param>
        /// <returns>Boolean</returns>
        public Boolean ValidarClienteXCorreo(string Cliente_correo, string tipo)
        {
            try
            {
                int cont = 0;
                if(tipo == "Administrativo")
                {
                    cont = bd.Usuario.Where(x => x.Correo.ToLower() == Cliente_correo.ToLower() && x.Cod_Estatus == 1).Count();
                }
                else
                {
                    cont = bd.Cliente.Where(x => x.Correo.ToLower() == Cliente_correo.ToLower() && x.Cod_Estatus == 1).Count();
                }
                
                return cont == 1;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 14/11/2016
        /// @Descripción: Insertar un registro de restablecer la clave
        /// </summary>
        /// <param name="cRecuperacionClave"></param>
        /// <returns>Boolean</returns>
        public bool InsertarRegistroRestablecerClave(cRecuperacionClave cRecuperacionClave)
        {
            try
            {
                cRecuperacionClave.ClaveTemporal = GenerarMD5(cRecuperacionClave.ClaveTemporal);
                bd.RecuperacionClave.Add(cRecuperacionClave);
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 14/11/2016
        /// @Descripción: Consultar si un correo tiene una solicitud de restablecer clave
        /// </summary>
        /// <param name="Cliente_correo"></param>
        /// <returns>cRecuperacionClave</returns>
        public cRecuperacionClave verificarPreviaSolicitudRecuperacionClave(string Cliente_correo, string procedencia)
        {
            try
            {
                cRecuperacionClave pRecuperacionClave = bd.RecuperacionClave.Where(x => x.Correo.ToLower() == Cliente_correo.ToLower() && x.TipoClave == procedencia).OrderByDescending(x => x.Cod_RecuperacionClave).FirstOrDefault();
                return pRecuperacionClave;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 14/11/2016
        /// @Descripción: Buscar el revistro segun procedencia y la claveTemporal
        /// </summary>
        /// <param name="claveTemporal"></param>
        /// <param name="procedencia"></param>
        /// <returns>cRecuperacionClave</returns>
        public cRecuperacionClave devolverRegistroClaveTemporal(string claveTemporal, string procedencia)
        {
            try
            {
                cRecuperacionClave registroTemporal = bd.RecuperacionClave.Where(x => x.ClaveTemporal == claveTemporal && x.Activo == true && x.TipoClave==procedencia).FirstOrDefault();
                return registroTemporal;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 17/11/2016
        /// @Descripción: actualizar resblecer clave
        /// </summary>
        /// <param name="pRecuperacionClave"></param>
        /// <returns>Boolean</returns>
        public Boolean ActualizarRegistroRestablecerClave(cRecuperacionClave pRecuperacionClave)
        {
            try
            {
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
                //throw new Exception("Error en el metodo RegistrarCliente", ex);
            }
        }

        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Cambiar el estatus de un registro de resblecer clave
        /// </summary>
        /// <param name="pConfirmacionDeClave"></param>
        ///  <param name="Activo"></param>
        /// <returns>Boolean</returns>
        public bool CambiarEstadoRecuperacionClave(cConfirmacionDeClave pConfirmacionDeClave, Boolean Activo)
        {
            try
            {
                cRecuperacionClave pRecueracionClave = bd.RecuperacionClave.Where(x => x.Cod_RecuperacionClave == pConfirmacionDeClave.codigoTablaRecuperacionClave && x.Activo == true).FirstOrDefault();
                pRecueracionClave.Activo = Activo;
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
                //throw new Exception("Error en el metodo RegistrarCliente", ex);
            }
        }
        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 8/11/2016
        /// @Descripción: Buscar el ultimo ID ultilizado
        /// </summary>
        /// <param name="pConfirmacionDeClave"></param>
        ///  <param name="Activo"></param>
        /// <returns>Boolean</returns>
        public int? ultimoIDRecuperarClave()
        {
            try
            {
                int? ultimoRegistro = bd.RecuperacionClave.Max(x => x.Cod_RecuperacionClave);
                if (ultimoRegistro == null)
                {
                    return null;
                }
                return ultimoRegistro;
            }
            catch (Exception ex)
            {
                return 1;
                //throw new Exception("Error en el metodo RegistrarCliente", ex);
            }
        }

        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Cambiar la clave de un cliente
        /// </summary>
        /// <param name="pConfirmacionDeClave"></param>
        /// <returns>Boolean</returns>
        public bool ActualizarClaveCliente(cConfirmacionDeClave pConfirmacionDeClave)
        {
            try
            {
                cCliente pCliente = bd.Cliente.Where(x => x.Correo.ToLower() == pConfirmacionDeClave.correo.ToLower() && x.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).FirstOrDefault();
                if (pCliente == null)
                {
                    return false;
                }
                pCliente.Clave = pConfirmacionDeClave.Clave;
                pCliente.ConfirmarClave = pConfirmacionDeClave.Clave;
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
                //throw new Exception("Error en el metodo RegistrarCliente", ex);
            }
        }

        /// <summary>
        /// @Autor: Humberto Rodríguez
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Cambiar la clave de un usuario
        /// </summary>
        /// <param name="pConfirmacionDeUsuario"></param>
        /// <returns>Boolean</returns>
        public bool ActualizarClaveUsuario(cConfirmacionDeClave pConfirmacionDeUsuario)
        {
            try
            {
                cUsuario pUsuario= bd.Usuario.Where(x => x.Correo.ToLower() == pConfirmacionDeUsuario.correo.ToLower() && x.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).FirstOrDefault();
                if (pUsuario == null)
                {
                    return false;
                }
                pUsuario.Clave = pConfirmacionDeUsuario.Clave;
                pUsuario.ConfirmarClave = pConfirmacionDeUsuario.Clave;
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
                //throw new Exception("Error en el metodo RegistrarCliente", ex);
            }
        }
        #endregion
    }
}
