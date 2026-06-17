using Newtonsoft.Json;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortaRosaApp.Models
{
    /// <summary>
    /// @Autor:  Raul Meneses
    /// @Fecha Creacion: 26/09/2016
    /// @Descripción: View  Model de la clase productos
    /// </summary>
    public class ProductosViewModel
    {
        _SVPortaRosaWeb.PortaRosaWebClient _SvPortaRosa = new _SVPortaRosaWeb.PortaRosaWebClient();

        #region Productos

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 04/10/2016
        /// @Descripción: Obtiene la ruta de la imagen de un producto
        /// /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns></returns>
        public string ObtenerImagenProducto(int pCod_Producto)
        {
            return _SvPortaRosa.ObtenerImagenProducto(pCod_Producto);
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 29/09/2016
        /// @Descripción: Obtiene todos los productos
        /// /// </summary>
        /// <returns>Lista con todos los productos</returns>
        public List<cProductos> ObtenerProductos()
        {

            return JsonConvert.DeserializeObject<List<cProductos>>(_SvPortaRosa.ObtenerProductos());
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 29/09/2016
        /// @Descripción: Obtiene un producto en especifico
        /// /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns>Producto</returns>
        public cProductos ObtenerProducto(int pCod_Producto)
        {
            cProductos Producto = new cProductos();
            List<cPatrones> Patrones = ObtenerPatrones().Where(x => x.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).ToList();
            List<cIngredientes> Ingredientes = ObtenerIngredientes().Where(x => x.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).OrderBy(x => x.Descripcion).ToList();
            if (pCod_Producto == 0)
            {
                List<cProductosxPatrones> ProductosxPatrones = new List<cProductosxPatrones>();
                List<cProductosxIngredientes> ProductosxIngredientes = new List<cProductosxIngredientes>();
                foreach (var patron in Patrones)
                {
                    ProductosxPatrones.Add(new cProductosxPatrones() { Cod_Patron = patron.Cod_Patron, Patron = patron });
                }
                Producto.ProductosxPatrones = ProductosxPatrones;
                foreach (var ingrediente in Ingredientes)
                {
                    ProductosxIngredientes.Add(new cProductosxIngredientes() { Cod_Ingrediente = ingrediente.Cod_Ingrediente, Ingrediente = ingrediente });
                }
                Producto.ProductosxIngredientes = ProductosxIngredientes;
            }
            else
            {
                Producto = JsonConvert.DeserializeObject<cProductos>(_SvPortaRosa.ObtenerProducto(pCod_Producto));
                List<cProductosxIngredientes> ProductosxIngredientesAux = new List<cProductosxIngredientes>();
                List<cProductosxIngredientes> ProductosxIngredientes = ObtenerIngredientesxProducto(pCod_Producto);
                List<cProductosxPatrones> ProductosxPatronesAux = new List<cProductosxPatrones>();
                List<cProductosxPatrones> ProductosxPatrones = ObtenerPatronesxProducto(pCod_Producto).Where(x => x.Patron.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).ToList();
                cProductosxIngredientes ProductoxIngredient = new cProductosxIngredientes();
                foreach (var Ingrediente in Ingredientes)
                {
                    ProductosxIngredientesAux.Add(new cProductosxIngredientes() { Cod_Ingrediente = Ingrediente.Cod_Ingrediente, Ingrediente = Ingrediente });

                }
                foreach (var Ingrediente in ProductosxIngredientesAux)
                {
                    if (ProductosxIngredientes.Where(x => x.Cod_Ingrediente == Ingrediente.Cod_Ingrediente).ToList().Count > 0)
                        Ingrediente.activo = true;

                    ProductoxIngredient = ProductosxIngredientes.Where(x => x.Cod_Ingrediente == Ingrediente.Cod_Ingrediente).FirstOrDefault();
                    if (ProductoxIngredient != null)
                    {
                        Ingrediente.Cod_ProductosxIngredientes = ProductoxIngredient.Cod_ProductosxIngredientes;
                        Ingrediente.IndModificable = ProductoxIngredient.IndModificable;
                    }
                }

                foreach (var patron in Patrones)
                {
                    cProductosxPatrones itemNuevo = new cProductosxPatrones();
                    itemNuevo.Patron = patron;
                    itemNuevo.Cod_Patron = patron.Cod_Patron;
                    foreach (var PatronxProducto in ProductosxPatrones)
                    {
                        if (patron.Cod_Patron == PatronxProducto.Cod_Patron)
                        {
                            itemNuevo.Cod_ProductoxPatron = PatronxProducto.Cod_ProductoxPatron;
                            itemNuevo.PrecioBase = PatronxProducto.PrecioBase;
                        }
                    }
                    ProductosxPatronesAux.Add(itemNuevo);
                }
                Producto.ProductosxIngredientes = ProductosxIngredientesAux;
                Producto.ProductosxPatrones = ProductosxPatronesAux;
            }
            return Producto;
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Modificado Por:  Engel Lopez
        /// @Fecha Creacion: 30/09/2016
        /// @Descripción: Verifica la existencia de un producto según su descripción
        /// /// </summary>
        /// <param name="pUsuario"></param>
        /// <returns>cMensaje</returns>
        public cMensajes ValidarProductos(cProductos pProductos)
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje.OperacionSatisfactoria = true;
            List<cProductos> Productos = ObtenerProductos();
            bool bandera = false;
            Mensaje.Mensaje = "";
            if (Productos != null)
            {
                if (pProductos.Descripcion != null)
                {

                    if ((pProductos.ProductosxIngredientes == null) && (pProductos.ProductosxPatrones == null))
                    {
                        Mensaje.Mensaje += "Por favor, antes de ingresar un producto debe ingresar patrones e ingredientes";
                        Mensaje.OperacionSatisfactoria = false;
                    }
                    else
                    {
                        if (pProductos.ProductosxPatrones != null)
                        {
                            if (pProductos.ProductosxIngredientes != null)
                            {
                                pProductos.ProductosxIngredientes = pProductos.ProductosxIngredientes.Where(x => x.activo == true).ToList();

                                if (pProductos.Cod_Interno != null)
                                {
                                    if (Productos.Where(x => x.Cod_Interno == pProductos.Cod_Interno && x.Cod_Producto != pProductos.Cod_Producto).Count() > 0)
                                    {
                                        Mensaje.Mensaje += "El código interno ya se encuentra registrado";
                                        Mensaje.OperacionSatisfactoria = false;
                                    }
                                }
                                if (Productos.Where(x => x.Descripcion.ToLower() == pProductos.Descripcion.ToLower() && x.Cod_Producto != pProductos.Cod_Producto).Count() > 0)
                                {
                                    Mensaje.Mensaje += "La descripción ya existe";
                                    Mensaje.OperacionSatisfactoria = false;
                                }
                                if (pProductos.ProductosxIngredientes.Count() == 0)
                                {
                                    Mensaje.Mensaje += "Debe seleccionar al menos un ingrediente";
                                    Mensaje.OperacionSatisfactoria = false;
                                }
                                if (pProductos.ProductosxPatrones == null && pProductos.ProductosxPatrones.Count() == 0)
                                {
                                    Mensaje.Mensaje += "No se puede registrar un producto sin patrones";
                                    Mensaje.OperacionSatisfactoria = false;
                                }
                                else
                                {
                                    foreach (var patron in pProductos.ProductosxPatrones)
                                    {
                                        bandera = true;
                                        if (patron.PrecioBase == 0)
                                        {
                                            Mensaje.Mensaje += "Los patrones deben tener un precios mayor a cero";
                                            Mensaje.OperacionSatisfactoria = false;
                                            break;
                                        }
                                    }
                                }
                                if (!bandera)
                                {
                                    Mensaje.Mensaje += "No puede registrar un producto sin patrones";
                                    Mensaje.OperacionSatisfactoria = false;
                                }
                            }
                            else
                            {
                                Mensaje.Mensaje += "Por favor, antes de ingresar un producto debe ingresar ingredientes";
                                Mensaje.OperacionSatisfactoria = false;
                            }
                        }
                        else
                        {
                            Mensaje.Mensaje += "Por favor, antes de ingresar un producto debe ingresar patrones";
                            Mensaje.OperacionSatisfactoria = false;
                        }
                    }

                }
                else
                {
                    Mensaje.Mensaje += "Por favor ingrese una descripción";
                    Mensaje.OperacionSatisfactoria = false;
                }
            }

            return Mensaje;

        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 01/10/2016
        /// @Descripción: Agrega o modifica un producto
        /// /// </summary>
        /// <param name="pProductos"></param>
        /// <returns>cMensaje</returns>
        public cMensajes addProducto(cProductos pProductos)
        {
            cMensajes mensaje = ValidarProductos(pProductos);
            if (mensaje.OperacionSatisfactoria)
            {
                mensaje.OperacionSatisfactoria = _SvPortaRosa.InsertarProducto(pProductos);
                if (mensaje.OperacionSatisfactoria && pProductos.Cod_Producto == null)
                    mensaje.Mensaje = "Producto registrado exitosamente";
                if (mensaje.OperacionSatisfactoria && pProductos.Cod_Producto != null)
                    mensaje.Mensaje = "Producto modificado exitosamente";
            }
            return mensaje;
        }
        #endregion

        #region validarDescripcion Producto
        public bool VerificarDescripcion(string Descripcion)
        {

            return _SvPortaRosa.VerificarDescripcion(Descripcion);
        }
        #endregion

        #region Patrones

        public List<cUnidadesMedidas> ObtenerUnidadesMedidas()
        {
            return JsonConvert.DeserializeObject<List<cUnidadesMedidas>>(_SvPortaRosa.ObtenerUnidadesMedidas());
        }

        public List<cPatrones> ObtenerPatrones()
        {
            List<cPatrones> lista = JsonConvert.DeserializeObject<List<cPatrones>>(_SvPortaRosa.ObtenerPatrones());
            lista = lista.OrderBy(x => x.Descripcion).ToList();
            return lista;
        }

        public cPatrones ObtenerPatronEspecifico(int Cod_Patron)
        {
            return JsonConvert.DeserializeObject<cPatrones>(_SvPortaRosa.ObtenerPatronEspecifico(Cod_Patron));
        }

        public cMensajes ValidarPatron(cPatrones pPatrones)
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje.OperacionSatisfactoria = true;
            List<cPatrones> patrones = ObtenerPatrones();
            if (patrones != null)
            {
                if (patrones.Where(x => x.Descripcion.ToLower() == pPatrones.Descripcion.ToLower() && x.Cod_Patron != pPatrones.Cod_Patron).Count() > 0)
                {
                    Mensaje.Mensaje = "La descripción ya existe";
                    Mensaje.OperacionSatisfactoria = false;

                }
            }
            return Mensaje;
        }

        public cMensajes InsertarModificarPatrones(cPatrones pPatron)
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje = ValidarPatron(pPatron);
            if (Mensaje.OperacionSatisfactoria)
            {
                if (pPatron.Cod_Patron == null || pPatron.Cod_Patron == 0)
                {

                    Mensaje.OperacionSatisfactoria = _SvPortaRosa.InsertarPatrones(pPatron);
                    if (Mensaje.OperacionSatisfactoria)
                    {
                        Mensaje.Mensaje = "Patrón agregado con éxito";
                    }
                }
                else
                {
                    Mensaje.OperacionSatisfactoria = _SvPortaRosa.ModificarPatrones(pPatron);
                    Mensaje.Mensaje = "Patrón Modificado con éxito";
                }
            }
            return Mensaje;

        }


        #endregion

        #region ingredientes
        public List<cIngredientes> ObtenerIngredientes()
        {
            return JsonConvert.DeserializeObject<List<cIngredientes>>(_SvPortaRosa.ObtenerIngredientes());
        }

        public cIngredientes ObtenerIngredienteVista(int Cod_Ingrediente)
        {
            return JsonConvert.DeserializeObject<cIngredientes>(_SvPortaRosa.ObtenerIngredienteEspecifico(Cod_Ingrediente));
        }

        //public bool ValidarIngredientes(cIngredientes pIngrediente)
        //{
        //    bool resultado = true;
        //    List<cIngredientes> ingredientes = ObtenerIngredientes();
        //    if (pIngrediente.Cod_Ingrediente == null)
        //    {
        //        if (ingredientes.Where(x => x.Descripcion == pIngrediente.Descripcion).Count() > 0)
        //            resultado = false;

        //    }
        //    else
        //    {
        //        if (ingredientes.Where(x => x.Descripcion == pIngrediente.Descripcion && x.Cod_Ingrediente != pIngrediente.Cod_Ingrediente).Count() > 0)
        //            resultado = false;
        //    }
        //    return resultado;
        //}

        public cMensajes ValidarIngredientes(cIngredientes pIngredientes)
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje.OperacionSatisfactoria = true;
            List<cIngredientes> ingredientes = ObtenerIngredientes();
            bool bandera = false;

            if (ingredientes != null)
            {
                if (pIngredientes.Cod_Interno != null)
                {
                    if (ingredientes.Where(x => x.Cod_Interno == pIngredientes.Cod_Interno && x.Cod_Ingrediente != pIngredientes.Cod_Ingrediente).Count() > 0)
                    {
                        Mensaje.Mensaje = "El código interno ya se encuentra registrado";
                        Mensaje.OperacionSatisfactoria = false;
                    }
                }
                if (ingredientes.Where(x => x.Descripcion.ToLower() == pIngredientes.Descripcion.ToLower() && x.Cod_Ingrediente != pIngredientes.Cod_Ingrediente).Count() > 0)
                {
                    Mensaje.Mensaje = "La descripción ya existe";
                    Mensaje.OperacionSatisfactoria = false;
                }

                if (pIngredientes.IngredientesxPatrones == null && pIngredientes.IngredientesxPatrones.Count() == 0)
                {
                    Mensaje.Mensaje = "No puede guardar registrar un ingrediente sin patrones";
                    Mensaje.OperacionSatisfactoria = false;
                }
                else
                {
                    foreach (var patron in pIngredientes.IngredientesxPatrones)
                    {
                        bandera = true;
                        if (patron.PrecioBase == 0)
                        {
                            Mensaje.Mensaje = "Los patrones deben tener precios mayor a cero";
                            Mensaje.OperacionSatisfactoria = false;
                            break;
                        }
                    }
                }

                if (!bandera)
                {
                    Mensaje.Mensaje = "No puede registrar un ingrediente sin patrones";
                    Mensaje.OperacionSatisfactoria = false;
                }
            }

            return Mensaje;
        }

        public cMensajes InsertarModificarIngredientes(cIngredientes pIngrediente)
        {
            cMensajes Mensaje = new cMensajes();
            if (pIngrediente.IngredientesxPatrones != null)
            {
                Mensaje = ValidarIngredientes(pIngrediente);
                if (Mensaje.OperacionSatisfactoria)
                {
                    Mensaje.OperacionSatisfactoria = _SvPortaRosa.InsertarModificarPatronesxIngredientes(pIngrediente);
                    if (Mensaje.OperacionSatisfactoria && (pIngrediente.Cod_Ingrediente == null || pIngrediente.Cod_Ingrediente == 0))
                        Mensaje.Mensaje = "Ingrediente agregado con éxito";
                    if (Mensaje.OperacionSatisfactoria && pIngrediente.Cod_Ingrediente > 0)
                        Mensaje.Mensaje = "Ingrediente Modificado con éxito";
                }
            }else
            {
                Mensaje.OperacionSatisfactoria = false;
                Mensaje.Mensaje = "Por favor, debe ingresar patrones antes de agregar ingredientes";
            }
        
            return Mensaje;

        }

        #endregion

        #region IngredientesxProducto 
        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 01/10/2016
        /// @Descripción: Lista de ingredientes por productos
        /// /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns>Lista de ingredientes por productos</returns>
        public List<cProductosxIngredientes> ObtenerIngredientesxProducto(int pCod_Producto)
        {
            return JsonConvert.DeserializeObject<List<cProductosxIngredientes>>(_SvPortaRosa.ObtenerIngredientesxProductos(pCod_Producto));
        }

        #endregion

        #region PatronesxProducto 

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 01/10/2016
        /// @Descripción: Lista de Patrones por productos
        /// /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns>Lista de Patrones por productos</returns>
        public List<cProductosxPatrones> ObtenerPatronesxProducto(int pCod_Producto)
        {
            return JsonConvert.DeserializeObject<List<cProductosxPatrones>>(_SvPortaRosa.ObtenerPatronesxProductos(pCod_Producto));
        }

        #endregion
    }
}