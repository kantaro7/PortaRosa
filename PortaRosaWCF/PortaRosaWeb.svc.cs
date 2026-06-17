using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Runtime.Serialization;
using System.ServiceModel;
using PortaRosaAD.Maestro;
using PortaRosaModel;
using Newtonsoft.Json;
using PortaRosaAD.Seguridad;
using System.Web.Hosting;

namespace PortaRosaWCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "PortaRosaWeb" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select PortaRosaWeb.svc or PortaRosaWeb.svc.cs at the Solution Explorer and start debugging.
    public class PortaRosaWeb : IPortaRosaWeb
    {
        adMaestro Maestro = new adMaestro();
        adSeguridad Seguridad = new adSeguridad();

        #region Envio
        /// <summary>
        /// @Autor: Yusmary Serrano
        /// @Fecha Creacion: 17/03/2017
        /// @Descripción: Obtener Envios
        /// </summary>
        /// <returns>Obtener envios de un producto</returns>
        public string ObtenerEnvio()
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerEnvio());
        }

        /// <summary>
        /// @Autor: Raúl Meneses
        /// @Fecha Creacion: 29/09/2016
        /// @Descripción: Modificar Empresa PortaRossa
        /// </summary>
        /// <returns>booleano</returns>
        public bool ModificarEnvio(cConfiguracion pConfiguracion)
        {
            return Maestro.ModificarEnvio(pConfiguracion);
        }


        ///// <summary>
        ///// @Autor: Yusmary Serrano
        ///// @Fecha Creacion: 21/03/2017
        ///// @Descripción: Obtener el costo de envio del pedido
        ///// </summary>
        ///// <returns>decimal</returns>
        public decimal ObtenerCostoEnvio(int cantidad)
        {
            return Maestro.ObtenerCostoEnvio(cantidad);
        }
        #endregion  

        #region Empresa
        /// <summary>
        /// @Autor: Raúl Meneses
        /// @Fecha Creacion: 29/09/2016
        /// @Descripción: Obtener Empresa Porta Rossa
        /// </summary>
        /// <returns>Obtener empresa Porta Rossa</returns>
        public string ObtenerEmpresa()
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerEmpresa());
        }

        ///// <summary>
        ///// @Autor: Raúl Meneses
        ///// @Fecha Creacion: 29/09/2016
        ///// @Descripción: Modificar Empresa PortaRossa
        ///// </summary>
        ///// <returns>booleano</returns>
        public bool ModificarEmpresa(cEmpresa pEmpresa)
        {
            return Maestro.ModificarEmpresa(pEmpresa);
        }
        #endregion

        #region Maestros 
        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 26/09/2016
        /// @Descripción: Lista de estatus
        /// </summary>
        /// <returns></returns>
        public string ListaEstatus()
        {
            try
            {
                return JsonConvert.SerializeObject(Maestro.ListaEstatus());
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string ObtenerImpuesto()
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerImpuesto());
        }
        #endregion

        #region Patrones
        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Lista de patrones
        /// </summary>
        /// <returns>Lista de patrones </returns>

        public string ObtenerPatrones()
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerPatrones());
        }

        /// <summary>
        ///@Autor: Engel López
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Obtiene un patron especifico segun sea su codigo 
        /// </summary>
        /// <param name="Cod_Patron"></param>
        /// <returns></returns>

        public string ObtenerPatronEspecifico(int Cod_Patron)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerPatronEspecifico(Cod_Patron));
        }



        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Insertar Patron
        /// </summary>
        /// <param name="pPatron"></param>
        /// <returns></returns>
        public bool InsertarPatrones(cPatrones pPatron)
        {
            return Maestro.InsertarPatrones(pPatron);

        }

        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Modifica un patron
        /// </summary>
        /// <param name="pPatron"></param>
        /// <returns></returns>

        public bool ModificarPatrones(cPatrones pPatron)
        {

            return Maestro.ModificarPatrones(pPatron);
        }
        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Obtiene las Unidades de las Medidas
        /// </summary>
        /// <returns></returns>
        public string ObtenerUnidadesMedidas()
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerUnidadesMedidas());

        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Metodo para obtener los ingredientes por un determinado patron
        /// </summary>
        /// <param name="pCod_Patron"></param>
        /// <returns>Lista de ingredientes por patron serializada</returns>
        public string ObtenerPatronxIngredientes(int pCod_Patron)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerPatronxIngredientes(pCod_Patron));
        }

        #endregion

        #region Ingredientes

        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 28/09/2016
        /// @Descripción: Lista de ingredientes
        /// </summary>
        /// <returns>Lista de ingredientes </returns>
        public string ObtenerIngredientes()
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerIngredientes());
        }

        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 28/09/2016
        /// @Descripción: Obtiene un Ingrediente Especifico Segun su codigo
        /// </summary>
        /// <param name="Cod_Ingrediente"></param>
        /// <returns></returns>
        public string ObtenerIngredienteEspecifico(int Cod_Ingrediente)
        {
            cIngredientes Ingrediente = Maestro.ObtenerIngredienteEspecifico(Cod_Ingrediente);
            if (Ingrediente == null)
            {
                Ingrediente = new cIngredientes();
                Ingrediente.Cod_Ingrediente = 0;
                Ingrediente.Estatus = Maestro.ListaEstatus().FirstOrDefault();
            }
            Ingrediente.IngredientesxPatrones = null;
            Ingrediente.IngredientesxPatrones = new List<cIngredientesxPatrones>();
            List<cPatrones> Patrones = Maestro.ObtenerPatrones().Where(x => x.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).ToList();
            List<cIngredientesxPatrones> ingrxPatron = Maestro.ObtenerIngredientesxPatron((int)Ingrediente.Cod_Ingrediente);

            foreach (var Patron in Patrones)
            {
                Ingrediente.IngredientesxPatrones.Add(new cIngredientesxPatrones()
                {
                    Cod_IngredientexPatron = ingrxPatron.Where(x => x.Cod_Patron == Patron.Cod_Patron).Count() > 0 ? ingrxPatron.Where(x => x.Cod_Patron == Patron.Cod_Patron).First().Cod_IngredientexPatron : 0,
                    Cod_Ingrediente = (int)Ingrediente.Cod_Ingrediente,
                    Cod_Patron = (int)Patron.Cod_Patron,
                    PrecioBase = ingrxPatron.Where(x => x.Cod_Patron == Patron.Cod_Patron).Count() > 0 ? ingrxPatron.Where(x => x.Cod_Patron == Patron.Cod_Patron).First().PrecioBase : 0,
                    Patrones = Patron
                });
            }

            return JsonConvert.SerializeObject(Ingrediente);
        }


        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 28/09/2016
        /// @Descripción: Inserta O modifica un ingrediente segun sea la condicion. 
        /// </summary>
        /// <param name="pIngredientes"></param>
        /// <returns></returns>
        public bool InsertarModificarPatronesxIngredientes(cIngredientes pIngredientes)
        {
            bool resultado = false;
            cIngredientes ingredientes = pIngredientes;
            int Cod_Ingrediente = 0;

            if (ingredientes.Cod_Ingrediente == 0 || ingredientes.Cod_Ingrediente == null)
            {
                Cod_Ingrediente = (int)Maestro.InsertarIngredientes(ingredientes).Cod_Ingrediente;
                resultado = true;
            }
            else
            {
                resultado = Maestro.ModificarIngredientes(ingredientes);
                Cod_Ingrediente = (int)ingredientes.Cod_Ingrediente;
            }
            if (resultado)
            {
                for (int i = 0; i < ingredientes.IngredientesxPatrones.Count(); i++)
                {
                    ingredientes.IngredientesxPatrones[i].Cod_Ingrediente = Cod_Ingrediente;
                    if (ingredientes.IngredientesxPatrones[i].Cod_IngredientexPatron == 0)
                    {
                        if (!Maestro.InsertarPatronesxIngredientes(ingredientes.IngredientesxPatrones[i]))
                            return false;
                    }
                    else
                    {
                        if (!Maestro.ModificarPatronesxIngredientes(ingredientes.IngredientesxPatrones[i]))
                            return false;
                    }

                }
            }
            return resultado;
        }
        #endregion

        #region Productos


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 03/10/2016
        /// @Descripción: Metodo para obtener la lista de productos serializada
        /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns>Lista de productos serializada</returns>
        public string ObtenerProducto(int pCod_Producto)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerProducto(pCod_Producto));
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 03/10/2016
        /// @Descripción: Metodo para obtener la url de la imagen de un productos
        /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns>Url de la imagen de producto</returns>
        public string ObtenerImagenProducto(int pCod_Producto)
        {
            return Maestro.ObtenerImagenProducto(pCod_Producto);
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 03/10/2016
        /// @Descripción: Metodo para obtener lalista de productos serializada
        /// </summary>
        /// <returns>Lista de productos serializada</returns>
        public string ObtenerProductos()
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerProductos());
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 04/10/2016
        /// @Descripción: Metodo inserta producto
        /// </summary>
        /// <param name="pProductos"></param>
        /// <returns>booleano</returns>
        public bool InsertarProducto(cProductos pProductos)
        {
            if ((pProductos.Cod_Producto == 0) || (pProductos.Cod_Producto == null))
                return Maestro.InsertarProducto(pProductos);
            else
                return Maestro.ModificarProducto(pProductos);
        }

        /// <summary>
        /// @Autor: Raul Meneses
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Metodo para productos Activos para el Carousel
        /// </summary>
        /// <returns>Lista de productos Activos para el Carousel </returns>
        public string ObtenerProductosActivosCarousel()
        {


            string temp = Path.GetTempPath();
            string dire = temp + @"ErrorPortaRossa\";

            if (!Directory.Exists(dire))
            {
                Directory.CreateDirectory(dire);
            }
            string filePath2 = dire + @"Error.txt";

            using (StreamWriter writer = new StreamWriter(filePath2, true))
            {
                writer.WriteLine("Entrando en PortaRosaWeb.svc.cs ObtenerProductosActivosCarousel()" + ". Date :" + DateTime.Now.ToString());
                writer.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                writer.WriteLine("Date :" + DateTime.Now.ToString());
                writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
            }

            try
            {
                List<int> Activos = Maestro.ObtenerCodigosxProductosActivos();
                List<cProductos> Productos = new List<cProductos>();
                if (Activos.Count() > 0)
                {
                    foreach (var cod in Activos)
                    {
                        cProductosxIngredientesxPatron ProductosxIngredientesxPatron = Maestro.ObtenerDetallesProductos(cod);
                        if (ProductosxIngredientesxPatron != null)
                        {
                            if (ProductosxIngredientesxPatron.Ingredientes != null && ProductosxIngredientesxPatron.Patrones != null)
                            {

                                Productos.Add(new cProductos()
                                {
                                    Cod_Producto = ProductosxIngredientesxPatron.Cod_Producto,
                                    Imagen = ProductosxIngredientesxPatron.Imagen,
                                    Descripcion = ProductosxIngredientesxPatron.Producto
                                });
                            }
                        }

                    }
                }
                return JsonConvert.SerializeObject(Productos);
            }
            catch (Exception exe)
            {
                var properties = exe.GetType()
                            .GetProperties();
                var fields = properties
                                 .Select(property => new {
                                     Name = property.Name,
                                     Value = property.GetValue(exe, null)
                                 })
                                 .Select(x => String.Format(
                                     "{0} = {1}",
                                     x.Name,
                                     x.Value != null ? x.Value.ToString() : String.Empty
                                 ));
                String error = String.Join("\n", fields);
                //string filePath = @"Error.txt";
                string result = Path.GetTempPath();
                string dir = result + @"ErrorPortaRossa\";

                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                string filePath = dir + @"Error.txt";

                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    writer.WriteLine("Exception PortaRosaWeb.svc.cs ObtenerProductosActivosCarousel()" + ". Date :" + DateTime.Now.ToString());
                    writer.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                    writer.WriteLine("Message :" + error + "Date :" + DateTime.Now.ToString());
                    writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
                }
                return null;
            }
        }
        #region Validar Nueva Descripcion
        public bool VerificarDescripcion(string Descripcion)
        {
            return Maestro.VerificarDescripcion(Descripcion);
        }
        #endregion
        #endregion

        #region IngredientesxProducto 

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 03/10/2016
        /// @Descripción: Metodo para obtener la lista de ingredientes por productos serializada
        /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns>Lista de ingredientes por productos serializada</returns>
        public string ObtenerIngredientesxProductos(int pCod_Producto)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerIngredientesxProductos(pCod_Producto));
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 22/03/2017
        /// @Descripción: Metodo para obtener Lista de ingrendientes  activos x producto 
        /// </summary>
        /// <returns>Lista de ingredientes activos por productos </returns>
        public string ObtenerIngredientesActivosxProductos(int pCod_Producto)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerIngredientesActivosxProductos(pCod_Producto));
        }
        #endregion

        #region PatronesxProducto 
        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 28/09/2016
        /// @Descripción: Obtiene Los patrones de un producto segun su codigo.
        /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns></returns>
        public string ObtenerPatronesxProductos(int pCod_Producto)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerPatronesxProductos(pCod_Producto));
        }
        #endregion

        #region Reporte Pedido

        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 
        /// @Descripción: Lista de Pedidos Segun un filtro de busqueda para reporte
        /// </summary>
        /// <param name="pFiltroReporte"></param>
        /// <returns></returns>
        public string ObtenerReportePedidoxFiltro(cFiltroReporte pFiltroReporte)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerReportePedidoxFiltro(pFiltroReporte));

        }
        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 
        /// @Descripción: Lista de pedidos para reporte
        /// </summary>
        /// <returns></returns>
        public string ObtenerReportePedido()
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerReportePedido());
        }


        #endregion

        #region Pedido

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo para obtener la lista de Pedidos Consulta serializado
        /// </summary>
        /// <param name="pFiltroPedido"></param>
        /// <returns>Lista de Pedido consulta serializada</returns>
        public string ObtenerListaPedidoConsulta(cFiltroPedido pFiltroPedido)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerListaPedidoConsulta(pFiltroPedido));
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo para obtener un pedido serializado
        /// </summary>
        /// <returns>Pedido serializado</returns>
        public string ObtenerPedidos()
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerPedidos());
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 11/10/2016
        /// @Descripción: Metodo que actualiza un pedido
        /// </summary>
        /// <param name="pPedido"></param>
        /// <returns>Booleano</returns>
        public bool ActualizarPedido(cPedido pPedido)
        {
            return Maestro.ActualizarPedido(pPedido);
        }

        public string ObtenerxPedido(long Cod_Pedido)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerxPedido(Cod_Pedido));
        }
        #endregion

        #region EstatusPedidos

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 06/10/2016
        /// @Descripción: Metodo para obtener los estatus pedido
        /// </summary>
        /// <returns>Estatus del pedido serializado</returns>
        public string ListaEstatusPedidos()
        {
            return JsonConvert.SerializeObject(Maestro.ListaEstatusPedidos());
        }
        #endregion

        #region Cliente

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo para obtener todos los clientes
        /// </summary>
        /// <returns>Lista de clientes serializada</returns>
        public string ListaClientes()
        {
            return JsonConvert.SerializeObject(Maestro.ListaClientes());
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 10/10/2016
        /// @Descripción: Metodo para obtener la direccion de un cliente
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Direccion de un cliente serializada</returns>
        public string ObtenerDireccionCliente(int pCod_Cliente)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerDireccionCliente(pCod_Cliente));
        }

        #region Login CLiente
        /// <summary>
        /// @Autor: Engel Lopez
        /// @Fecha Creacion: 20/10/2016
        /// @Descripción: Metodo para Validar que un Cliente exista al loguearse 
        /// </summary>
        /// <param name="pLogin"></param>
        /// <returns></returns>
        public string ValidarLoginCliente(cLogin pLogin)
        {
            cCliente cliente = new cCliente();
            cliente = Maestro.ListaClientes().Where(x => x.Correo.ToLower() == pLogin.Usuario.ToLower() && x.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).FirstOrDefault();
            if (cliente != null)
            {
                var ClaveLogin = Seguridad.sha256Hash(cliente.Correo + pLogin.Clave);
                if (cliente.Clave != ClaveLogin)
                    cliente = null;
            }
            return JsonConvert.SerializeObject(cliente);

        }
        /// <summary>
        ///  Engel Lopez
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Obtiene un Cliente Especifico segun su Codigo
        /// </summary>
        /// <param name="pcod_Cliente"></param>
        /// <returns></returns>
        public string ObtenerxCliente(int pcod_Cliente)
        {
            cCliente cliente = new cCliente();
            cliente = Maestro.ObtenerxCliente(pcod_Cliente);
            if (cliente != null)
            {
                cliente.Direccion = Maestro.ObtenerDireccionxCliente((int)cliente.Cod_Cliente).OrderBy(x => x.Cod_Direccion).FirstOrDefault();
            }
            return JsonConvert.SerializeObject(cliente);

        }

        #endregion


        public bool RegistrarCliente(cCliente pCliente)
        {

            bool resultado = false;
            if (pCliente.Cod_Cliente == 0 || pCliente.Cod_Cliente == null)
            {
                pCliente.Clave = Seguridad.sha256Hash(pCliente.Correo + pCliente.Clave);
                pCliente.ConfirmarClave = pCliente.Clave;
                resultado = Maestro.RegistrarCliente(pCliente);
            }
            return resultado;
        }



        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 25/10/2016
        /// @Descripción: Modifica un Cliente
        /// </summary>
        /// <param name="pPatron"></param>
        /// <returns></returns>

        public bool ModificarCliente(cCliente Pcliente)
        {
            bool resultado = false;

            Pcliente.Clave = (Pcliente.Clave != null) ? Seguridad.sha256Hash(Pcliente.Correo + Pcliente.Clave) : null;
            Pcliente.ConfirmarClave = Pcliente.Clave;

            resultado = Maestro.ModificarCliente(Pcliente);
            //if (resultado)
            //{
            //    cDireccion direccion = Maestro.ObtenerDireccionxCliente((int)Pcliente.Cod_Cliente).OrderBy(x => x.Cod_Direccion).FirstOrDefault();
            //    if (direccion == null)
            //        direccion = new cDireccion();

            //    direccion.Cod_Cliente = (int)Pcliente.Cod_Cliente;
            //    direccion.Nombre = Pcliente.Nombre;
            //    direccion.Telefono = Pcliente.Telefono;
            //    direccion.Direccion = Pcliente.Direccion.Direccion;
            //    if (direccion.Cod_Direccion != null && direccion.Cod_Direccion != 0)
            //    {
            //        resultado = Maestro.ModificarDireccionxCliente(direccion);
            //    }
            //    else
            //    {
            //        resultado = Maestro.InsertarDireccionxCliente(direccion);

            //    }



            //}

            return resultado;
        }

        #endregion

        #region Direccion
        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo que obtiene la direccion de un cliente 
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Direccion de un cliente</returns>
        public string ObtenerDireccionxCliente(int pCod_Cliente)
        {

            return JsonConvert.SerializeObject(Maestro.ObtenerDireccionxCliente(pCod_Cliente));

        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 02/12/2016
        /// @Descripción: Metodo que obtiene lista de direccion de un cliente serealizada
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Lista de direcciones de un cliente</returns>
        public string ObtenerListaDireccionCliente(int pCod_Cliente)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerListaDireccionCliente(pCod_Cliente));

        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 02/12/2016
        /// @Descripción: Metodo que inserta una direccion de un cliente 
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Booleano</returns>
        public int InsertarDireccionCliente(cDireccion pDireccion)
        {

            if ((pDireccion.Cod_Direccion == 0) || (pDireccion.Cod_Direccion == null))

                return Maestro.InsertarDireccionCliente(pDireccion);
            else
                return Maestro.ModificarDireccionCliente(pDireccion);
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 02/12/2016
        /// @Descripción: Metodo que modifica una direccion de un cliente 
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Booleano</returns>
        public int ModificarDireccionCliente(cDireccion pDireccion)
        {
            return Maestro.ModificarDireccionCliente(pDireccion);
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 02/12/2016
        /// @Descripción: Metodo que desactiva una direccion de un cliente  
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Booleano</returns>
        public bool DesactivarDireccionCliente(int pCod_Direccion)
        {
            return Maestro.DesactivarDireccionCliente(pCod_Direccion);
        }
        #endregion

        #region PedidoDetalle

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo para obtener los detalles de un pedido
        /// </summary>
        /// <param name="pCod_Pedido"></param>
        /// <returns>Lista de detalles serializada</returns>
        public string ObtenerPedidoDetalles(int pCod_Pedido)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerPedidoDetalles(pCod_Pedido));
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo para obtener un detalle de pedido en especifico
        /// </summary>
        /// <param name="pCod_PedidoDetalle"></param>
        /// <returns>Detalle de pedido serializado</returns>
        public string ObtenerPedidoDetallesEspecifico(int pCod_PedidoDetalle)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerPedidoDetallesEspecifico(pCod_PedidoDetalle));
        }
        #endregion

        #region ActualizacionesPedido

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo para obtener un detalle de pedido en especifico
        /// </summary>
        /// <param name="pCod_Pedido"></param>
        /// <returns>Detalle de pedido serializado</returns>
        public string ObtenerActualizacionesxPedido(int pCod_Pedido)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerActualizacionesxPedido(pCod_Pedido));
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo para una actualizacion de pedido
        /// </summary>
        /// <param name="pActualizacionesPedidos"></param>
        /// <returns>Booleano</returns>
        public bool AgregarActualizacionesPedido(cActualizacionesPedidos pActualizacionesPedidos)
        {
            return Maestro.AgregarActualizacionesPedido(pActualizacionesPedidos);
        }
        #endregion

        #region PedidoDetallesConsulta

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo para obtener la lista de detalles pedido consulta
        /// </summary>
        /// <param name="pCod_Pedido"></param>
        /// <returns>Lista de detalles pedido consulta serializada </returns>
        public string ObtenerListaPedidoDetallesConsulta(int pCod_Pedido)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerListaPedidoDetallesConsulta(pCod_Pedido));
        }

        #endregion

        #region PedidosDetallesAdicionales 

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo para obtener la lista de adicionales de un detalle de un pedido
        /// </summary>
        /// <param name="pCod_PedidoDetalle"></param>
        /// <returns>Lista de adicionales de un detalle pedido</returns>
        public string ObtenerPedidosDetallesAdicionales(int pCod_PedidoDetalle)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerPedidosDetallesAdicionales(pCod_PedidoDetalle));
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 26/10/2016
        /// @Descripción: Lista de ingredientes por patrones añadido al detalle de los adicionales del pedido 
        /// /// </summary>
        /// <param name="pCod_Patron"></param>
        /// <returns>Lista de  ingredientes por Patrones añadido al detalle de los adicionales del pedido serializada</returns>
        public string ObtenerPedidoDetallesAdicionales(int pCod_Patron)
        {
            List<cIngredientesxPatrones> PatronxIngredientes = Maestro.ObtenerPatronxIngredientes(pCod_Patron).Where(x => x.Ingredientes.IndAdicional == true).ToList();
            List<cPedidosDetallesAdicionales> Lista = new List<cPedidosDetallesAdicionales>();
            foreach (var item in PatronxIngredientes)
            {
                cPedidosDetallesAdicionales Detalle = new cPedidosDetallesAdicionales();
                Detalle.Cod_Ingrediente = item.Cod_Ingrediente;
                Detalle.Cod_Patron = item.Cod_Patron;
                Detalle.Precio = item.PrecioBase;
                Detalle.Ingrediente = item.Ingredientes;
                Lista.Add(Detalle);
            }
            Lista = Lista.Where(x => x.Ingrediente.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).ToList();
            return JsonConvert.SerializeObject(Lista);
        }
        #endregion

        #region Reporte Ventas

        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 
        /// @Descripción: Lista de Ventas Segun un filtro de busqueda para reportes
        /// </summary>
        /// <param name="pFiltroReporte"></param>
        /// <returns></returns>
        public string ObtenerReporteVentasxFiltro(cFiltroReporte pFiltroReporte)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerReporteVentasxFiltro(pFiltroReporte));
        }

        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 
        /// @Descripción: Lista de Ventas para reportes
        /// </summary>
        /// <returns></returns>
        public string ObtenerReporteVentas()
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerReporteVentas());
        }
        #endregion

        #region ProductoxIngredientesxPatron
        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 28/10/2016
        /// @Descripción: Obtiene cada uno de los atributos de ProductosxIngredientesxPatron por medio de tratamiento de cadena se tranforma a cProductos serealizada
        /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <param name="pCod_DetallePedido"></param>
        /// <returns>Producto serealizado</returns>
        public string ObtenerDetallesProductos(int pCod_Producto, int pCod_DetallePedido)
        {
            try
            {
                cProductosxIngredientesxPatron ProductosxIngredientesxPatron = new cProductosxIngredientesxPatron();
                if (pCod_DetallePedido == 0)
                    ProductosxIngredientesxPatron = Maestro.ObtenerDetallesProductos(pCod_Producto);
                else
                    ProductosxIngredientesxPatron = Maestro.ObtenerDetallesProductosExistente(pCod_DetallePedido);

                cProductos Producto = new cProductos();
                if (ProductosxIngredientesxPatron != null)
                {
                    /*Detalles del productos*/
                    Producto.Descripcion = ProductosxIngredientesxPatron.Producto;
                    Producto.Imagen = ProductosxIngredientesxPatron.Imagen;
                    Producto.Cod_Producto = ProductosxIngredientesxPatron.Cod_Producto;

                    String[] ingredientes = ProductosxIngredientesxPatron.Ingredientes.Split('-');
                    List<cPedidosDetalleIngredienteTemporal> ListaIngredientes = new List<cPedidosDetalleIngredienteTemporal>();
                    foreach (string item in ingredientes)
                    {
                        String[] ingrediente = item.Split('*');
                        cPedidosDetalleIngredienteTemporal IngredientesxProducto = new cPedidosDetalleIngredienteTemporal();
                        IngredientesxProducto.Cod_Ingrediente = Convert.ToInt32(ingrediente[0]);
                        IngredientesxProducto.Ingrediente = new cIngredientes();
                        IngredientesxProducto.Ingrediente.Descripcion = ingrediente[1];
                        IngredientesxProducto.IndModificable = ingrediente[2] == "0" ? false : true;
                        IngredientesxProducto.Activo = true;
                        ListaIngredientes.Add(IngredientesxProducto);
                    }
                    Producto.ProductosxIngredientesTemporales = ListaIngredientes.OrderBy(x => x.IndModificable == true).ToList();

                    /*Se saca los patrones*/
                    String[] patrones = ProductosxIngredientesxPatron.Patrones.Split('-');
                    List<cProductosxPatrones> ListaPatrones = new List<cProductosxPatrones>();
                    foreach (string item in patrones)
                    {
                        String[] patron = item.Split('*');
                        cProductosxPatrones PatronesxProductos = new cProductosxPatrones();
                        PatronesxProductos.Cod_Patron = Convert.ToInt32(patron[0]);
                        PatronesxProductos.Patron = new cPatrones();
                        PatronesxProductos.Patron.Descripcion = patron[1];
                        PatronesxProductos.PrecioBase = Convert.ToDecimal(patron[2].Replace(".", string.Empty).Replace(",", string.Empty)) / 100; //Convert.ToDecimal(patron[2]);
                        ListaPatrones.Add(PatronesxProductos);
                    }
                    Producto.ProductosxPatrones = ListaPatrones;
                }
                return JsonConvert.SerializeObject(Producto);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerDetallesProductos", ex);
            }
        }

        #endregion

        #region   PedidoDetallesAdicionalesTemporal
        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 26/10/2016
        /// @Descripción: Convierte la lista de ingredientes adicionales por patron a lista de ingredientes adicionales por patron pero temporal
        /// /// </summary>
        /// <param name="pCod_Patron"></param>
        /// <returns>Lista de  ingredientes por patron temporal</returns>
        public string ObtenerPedidoDetallesAdicionalesTemporal(int pCod_Patron)
        {
            List<cPedidosDetallesAdicionales> DetallesAdicionales = JsonConvert.DeserializeObject<List<cPedidosDetallesAdicionales>>(ObtenerPedidoDetallesAdicionales(pCod_Patron));
            List<cPedidoDetallesAdicionalesTemporal> DetallesAdicionalesT = new List<cPedidoDetallesAdicionalesTemporal>();
            foreach (var item in DetallesAdicionales)
            {
                cPedidoDetallesAdicionalesTemporal Detalle = new cPedidoDetallesAdicionalesTemporal();
                cIngredientes Ingrediente = new cIngredientes();
                Detalle.Cod_Ingrediente = item.Cod_Ingrediente;
                Detalle.Cod_PedidoDetalleAdicional = item.Cod_PedidoDetalleAdicional;
                Ingrediente.Cod_Ingrediente = item.Cod_Ingrediente; ;
                Ingrediente.Descripcion = item.Ingrediente.Descripcion;
                Detalle.Ingrediente = Ingrediente;
                Detalle.Precio = item.Precio;
                Detalle.Cod_Patron = item.Cod_Patron;
                DetallesAdicionalesT.Add(Detalle);
            }
            return JsonConvert.SerializeObject(DetallesAdicionalesT);
        }

        #endregion

        #region PedidosDetalleIngredienteTemporal

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 28/10/2016
        /// @Descripción: Convierte la lista de ingredientes por productos a lista de pedidos detalles ingredientes temporal
        /// /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns>Lista de  pedidos detalle ingredientes por producto temporal</returns>
        public string ObtenerPedidosDetalleIngredienteTemporal(int pCod_Producto)
        {
            List<cProductosxIngredientes> Ingredientes = Maestro.ObtenerIngredientesxProductos(pCod_Producto);
            List<cPedidosDetalleIngredienteTemporal> IngredientesT = new List<cPedidosDetalleIngredienteTemporal>();

            foreach (var item in Ingredientes)
            {
                cPedidosDetalleIngredienteTemporal IngredienteT = new cPedidosDetalleIngredienteTemporal();
                cIngredientes Ingrediente = new cIngredientes();
                IngredienteT.Activo = true;
                IngredienteT.Cod_Ingrediente = (int)item.Cod_Ingrediente;
                Ingrediente.Descripcion = item.Ingrediente.Descripcion;
                IngredienteT.Ingrediente = Ingrediente;
                IngredientesT.Add(IngredienteT);
            }
            return JsonConvert.SerializeObject(IngredientesT);
        }

        #endregion

        #region PedidoTemporal

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 02/11/2016
        /// @Descripción: Inserta en pedido temporales con todas sus relaciones
        /// </summary>
        /// <param name="pPedido"></param>
        /// <returns>boleano</returns>
        public bool InsertarPedidoTemporal(cPedidoTemporal pPedido)
        {
            pPedido = CalcularTotales(pPedido); //se calcula el monto por el detalle del pedido segun los id y el costo del empaque

            if ((pPedido.DetallesPedido.Cod_PedidoDetalle == 0) || (pPedido.DetallesPedido.Cod_PedidoDetalle == null))
                return Maestro.InsertarPedidoTemporal(pPedido);
            else
                return Maestro.ModificaDetallePedidoTemporal(pPedido);
        }

        public bool InsertarDireccionPedidoTemporal(cPedidoTemporal pPedido)
        {
            return Maestro.InsertarDireccionPedidoTemporal(pPedido);
        }

        public cPedidoTemporal ObtenerPedidoTemporal(long pCodPedidoTemporal)
        {
            return Maestro.ObtenerPedidoTemporal(pCodPedidoTemporal);
        }
        private decimal CalcularTotal(cPedidoTemporal pPedido)
        {
            decimal totalxProductoxPatron = Maestro.ObtenerPatronesxProductos(pPedido.DetallesPedido.Cod_Producto).Where(x => x.Cod_Patron == pPedido.DetallesPedido.Cod_Patron).Sum(x => x.PrecioBase);
            pPedido.DetallesPedido.Precio = totalxProductoxPatron;

            //List<cPedidoDetallesAdicionalesTemporal> Adicionales = JsonConvert.DeserializeObject<List<cPedidoDetallesAdicionalesTemporal>>(ObtenerPedidoDetallesAdicionalesTemporal(pPedido.DetallesPedido.Cod_Patron));
            //decimal totalAdicionales = pPedido.DetallesPedido.PedidosDetallesAdicionales.Sum(x => x.Precio);
            return (totalxProductoxPatron * pPedido.DetallesPedido.Cantidad);
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 20/03/2017
        /// @Descripción: Calcula el monto del empaque yel del patron por las cantidades
        /// </summary>
        /// <param name="pPedido"></param>
        /// <returns>cPedidoTemporal</returns>
        private cPedidoTemporal CalcularTotales(cPedidoTemporal pPedido)
        {
            decimal totalxProductoxPatron = Maestro.ObtenerPatronesxProductos(pPedido.DetallesPedido.Cod_Producto).Where(x => x.Cod_Patron == pPedido.DetallesPedido.Cod_Patron).Sum(x => x.PrecioBase);
            decimal CostoEmpaque = 0;
            pPedido.DetallesPedido.Precio = totalxProductoxPatron;
            cEmpaque Empaque = Maestro.ObtenerListaEmpaques().Where(x => x.Cod_Patron == pPedido.DetallesPedido.Cod_Patron).FirstOrDefault();
            if (Empaque != null)
            {
                CostoEmpaque = (Empaque.Costo * pPedido.DetallesPedido.Cantidad);
                pPedido.DetallesPedido.CostoEmpaque = Empaque.Costo;
            }
            pPedido.DetallesPedido.Monto = (totalxProductoxPatron * pPedido.DetallesPedido.Cantidad) + CostoEmpaque;
            return pPedido;
        }
        #endregion

        #region PedidoDetallesConsulta

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 31/10/2016
        /// @Descripción: Metodo que obtiene la lista de detalles pedidos temporal por medio de un sp spConsultarPedidosDetalles
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Liata de detalles pedido  temporal consulta(sp) </returns>
        public string ObtenerListaPedidoDetallesTemporal(int pCod_Cliente)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerListaPedidoDetallesTemporal(pCod_Cliente));
        }
        #endregion

        #region PedidoDetalleTemporal

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 28/03/2017
        /// @Descripción: Obtiene la cantidad de detalles pedido (productos) que el cliente tiene en el carrito
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>int</returns>
        public int ContadorDetallesPedidoTemporal(int pCod_Cliente)
        {
            return Maestro.ContadorDetallesPedidoTemporal(pCod_Cliente);
        }


        public bool EliminarDetallesPedidosTemporal(int pCod_DetallePedido)
        {
            return Maestro.EliminarDetallesPedidosTemporal(pCod_DetallePedido);
        }

        public string ObtenerPedidoDetalleTemporal(int pCod_DetallePedido)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerPedidoDetalleTemporal(pCod_DetallePedido));
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 03/11/2016
        /// @Descripción: Actualiza la cantidad en detalle pedido temporal
        /// </summary>
        /// <param name="pPedidoDetalleTemporal"></param>
        /// <returns>boleano</returns>
        public bool ActualizarCantidadDetallePedidoTemporal(cPedidoDetallesTemporal pPedidoDetalleTemporal)
        {
            return Maestro.ActualizarCantidadDetallePedidoTemporal(pPedidoDetalleTemporal);
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 04/11/2016
        /// @Descripción: Obtiene un detalle pedido temporal con un producto en especifico con los patrones, ingredientes por defecto y adicionales.
        /// /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <param name="pCod_DetallePedido"></param>
        /// <param name="pCod_Pedido"></param>
        /// <returns>Producto</returns>
        public string ObtenerDetallesProductosTemporal(int pCod_Producto, int pCod_DetallePedido, int pCod_Pedido)
        {
            //se verifica si sera un pedido nuevo, es decir entra por inserccion, y se le asigna los datos del productos seleccionado
            if (pCod_DetallePedido == 0)
            {
                //se cargan el productos seleccionado
                cProductos Producto = JsonConvert.DeserializeObject<cProductos>(ObtenerDetallesProductos(pCod_Producto, 0));
                //luego se prepara el pedido temporal
                cPedidoTemporal Pedido = new cPedidoTemporal();
                //junto con el detalle pedido para poder asignarle el producto seleccionado
                cPedidoDetallesTemporal DetallePedido = new cPedidoDetallesTemporal();

                DetallePedido.Producto = Producto;
                DetallePedido.Cod_Producto = (int)Producto.Cod_Producto;
                //se le asigna un patron por defecto
                cProductosxPatrones ProductoxPatron = Producto.ProductosxPatrones.FirstOrDefault();
                DetallePedido.Cod_Patron = (int)ProductoxPatron.Cod_Patron;
                //se obtiene el empaque
                cEmpaque Empaque = JsonConvert.DeserializeObject<List<cEmpaque>>(ObtenerListaEmpaques()).Where(x => x.Cod_Patron == DetallePedido.Cod_Patron).FirstOrDefault();
                DetallePedido.Empaque = Empaque;
                //el precio base del productos
                DetallePedido.Precio = ProductoxPatron.PrecioBase;
                //Y se calcula el monto segun el precio base, el costo del envioy el costo del empaque todos con cantidad 1 .
                //primero el costo envio por defecto
                decimal CostoxEnvio = 0;// ObtenerCostoEnvio(1);
                DetallePedido.Monto = ProductoxPatron.PrecioBase + CostoxEnvio + Empaque.Costo;
                //tambien se la lista con todos los ingredientes por defectos de ese producto
                DetallePedido.IngredientesPedidoDetalle = Producto.ProductosxIngredientesTemporales.OrderByDescending(x => x.IndModificable).ToList();
                Pedido.DetallesPedido = DetallePedido;
                return JsonConvert.SerializeObject(Pedido);
            }
            //o por modificacion
            else
            {
                //producto con la lista que trae SOLO los ingredientes que fueron seleccionados por el cliente en el momento de la inserccion
                cProductos Producto = JsonConvert.DeserializeObject<cProductos>(ObtenerDetallesProductos(0, pCod_DetallePedido));
                //prodcto con TODOS sus ingredientes por defectgos, esto sirve para comparar y asi mostrar todos los ingredientes y chekear solo que el cliente seleccion anteriormente
                cProductos ProductoNuevo = JsonConvert.DeserializeObject<cProductos>(ObtenerDetallesProductos(pCod_Producto, 0));
                //se cargan todos los datos del cliente en pedido
                cPedidoTemporal Pedido = new cPedidoTemporal();
                Pedido.Cod_Pedido = pCod_Pedido;
                //luego el detalle pedido
                cPedidoDetallesTemporal DetallePedido = Maestro.ObtenerPedidoDetalleTemporal(pCod_DetallePedido);
                DetallePedido.Cod_PedidoDetalle = pCod_DetallePedido;
                //el patron
                DetallePedido.Cod_Patron = (int)Producto.ProductosxPatrones.SingleOrDefault().Cod_Patron;
                //
                cEmpaque Empaque = JsonConvert.DeserializeObject<List<cEmpaque>>(ObtenerListaEmpaques()).Where(x => x.Cod_Patron == DetallePedido.Cod_Patron).FirstOrDefault();
                DetallePedido.Empaque = Empaque;
                Producto.ProductosxPatrones = ProductoNuevo.ProductosxPatrones;
                //el producto asociado en ese detalle pedido junto con sus ingredientes por defecto
                DetallePedido.Producto = Producto;
                DetallePedido.Cod_Producto = (int)Producto.Cod_Producto;
                //se cargan todos los ingredientes seleccionados o no
                //por defecto todos NO estaran selecionado hasta que sean comparados con los que estan
                //en la lista de ingredientes (EN BASE DE DATO, YA QUE SOLO SE GUARDAN EN ProductosxIngredientesTemporales LOS ACTIVOS) 
                //asociados a este productos con este detalle pedido, pedido y cliente. 
                foreach (var item in ProductoNuevo.ProductosxIngredientesTemporales)
                {
                    item.Activo = false;
                    foreach (var item2 in Producto.ProductosxIngredientesTemporales)
                    {
                        if (item.Cod_Ingrediente == item2.Cod_Ingrediente)
                            item.Activo = true;
                    }
                }
                DetallePedido.IngredientesPedidoDetalle = ProductoNuevo.ProductosxIngredientesTemporales.OrderByDescending(x => x.IndModificable).ToList(); ;
                Pedido.DetallesPedido = DetallePedido;
                return JsonConvert.SerializeObject(Pedido);
            }
        }
        #endregion

        #region PedidoDetalleIngredienteTemporal

        public string ObtenerIngredientesAdicionalesxDetalleTemporal(long pCod_DetallePedido, int pCod_patron)
        {
            try
            {
                List<cPedidoDetallesAdicionalesTemporal> Lista = new List<cPedidoDetallesAdicionalesTemporal>();
                List<cPedidoDetallesAdicionalesTemporal> ListaCompleta = JsonConvert.DeserializeObject<List<cPedidoDetallesAdicionalesTemporal>>(ObtenerPedidoDetallesAdicionalesTemporal(pCod_patron));
                Lista = Maestro.ObtenerIngredientesAdicionalesxDetalleTemporal(pCod_DetallePedido);
                if (Lista != null)
                {
                    foreach (var itemListaCompleta in ListaCompleta)
                    {
                        itemListaCompleta.Activo = false;
                        foreach (var itemLista in Lista)
                        {
                            if (itemLista.Cod_Ingrediente == itemListaCompleta.Cod_Ingrediente)
                                itemListaCompleta.Activo = true;
                        }
                    }
                    return JsonConvert.SerializeObject(ListaCompleta);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerIngredientesAdicionalesxDetalleTemporal", ex);
            }
        }
        #endregion

        #region CarritoaPedido 
        public bool InsertarPedidoxTemporal(long CodPedidoTemporal, int pCod_Direccion)
        {
            return Maestro.InsertarPedidoxTemporal(CodPedidoTemporal, pCod_Direccion);
        }

        public bool InsertarPedidoxTemporalPP(long CodPedidoTemporal, decimal pAmount, bool pIdReturnCode, string pValue, string pDescription, Int16 pIdCardType)
        {
            return Maestro.InsertarPedidoxTemporalPP(CodPedidoTemporal, pAmount, pIdReturnCode, pValue, pDescription, pIdCardType);
        }

        public bool InsertarTrama(string trama)
        {
            return Maestro.InsertarTrama(trama);
        }
        #endregion

        #region Voucher
        public string ObtenerVoucher(int pCod_Cliente)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerVoucher(pCod_Cliente));
        }

        public bool ActualizarLeidoVoucher(long pCod_Voucher)
        {
            return Maestro.ActualizarLeidoVoucher(pCod_Voucher);
        }
        #endregion

        #region Empaque

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 20/03/2017
        /// @Descripción: Metodo que inserta el empaque del patron
        /// </summary>
        /// <param name="pListaEmpaque"></param>
        /// <returns>Booleano</returns>
        public bool InsertarEmpaque(List<cEmpaque> pListaEmpaque)
        {
            return Maestro.InsertarEmpaque(pListaEmpaque);
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 20/03/2017
        /// @Descripción: Metodo que obtiene todos los empaques
        /// </summary>
        /// <returns>Lista de empaques serializada</returns>
        public string ObtenerListaEmpaques()
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerListaEmpaques());
        }
        #endregion

        #region Horario   

        public string ObtenerListaAtencionCliente()
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerListaAtencionCliente());
        }

        public string ObtenerHorario(long pCod_HorarioAtencion)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerAtencionCliente(pCod_HorarioAtencion));
        }

        public bool InsertarAtencionCliente(cAtencionCliente pAtencionCliente)
        {
            return Maestro.InsertarAtencionCliente(pAtencionCliente);
        }

        public bool ModificarAtencionCliente(cAtencionCliente pAtencionCliente)
        {
            return Maestro.ModificarAtencionCliente(pAtencionCliente);
        }


        public string horarioDeAtencion()
        {
           
                return JsonConvert.SerializeObject(Maestro.horarioDeAtencion());
           
            
        }
        #endregion


        #region Zonas

        

        /// <summary>
        /// @Autor: Yusmary serrano
        /// @Fecha Creacion:09/02/2018
        /// @Descripción: Metodo que lista las zonas activas con localidades asociadas
        /// </summary>
        /// <param name=""></param>
        /// <returns>Lista de zonas activas</returns>
        public string ListaZonasConLocalidades()
        {
            try
            {
                List<cSubDivisionTerritorial> listazonasconlocalidades = Maestro.ListaZonasConLocalidades();

                return JsonConvert.SerializeObject(listazonasconlocalidades);
            }
            catch (Exception e)
            {
                return null;
            }

        }
        /// <summary>
        /// @Autor: Yusmary serrano
        /// @Fecha Creacion:09/02/2018
        /// @Descripción: Metodo que lista las zonas activas
        /// </summary>
        /// <param name=""></param>
        /// <returns>Lista de zonas activas</returns>
        public string ListaZonasactivas()
        {
            try
            {
                List<cSubDivisionTerritorial> listactivas = Maestro.ListaZonasactivas();

                return JsonConvert.SerializeObject(listactivas);
            }
            catch (Exception e)
            {
                return null;
            }

        }
        /// <summary>
        /// @Autor: Yusmary serrano
        /// @Fecha Creacion:09/02/2018
        /// @Descripción: Metodo que lista las zonas activas
        /// </summary>
        /// <param name=""></param>
        /// <returns>Lista de zonas activas</returns>
        public string ObtenerZonas()
        {
            try
            {
                List<cSubDivisionTerritorial> listazonas = Maestro.ObtenerZonas();

                return JsonConvert.SerializeObject(listazonas);
            }
            catch (Exception e)
            {
                return null;
            }

        }
        /// <summary>
        /// @Autor: Yusmary serrano
        /// @Fecha Creacion:09/02/2018
        /// @Descripción: Metodo que inserta una zona
        /// </summary>
        /// <param name=""></param>
        /// <returns>bool</returns>
        public int InsertarModificarZonas(cSubDivisionTerritorial Pzonas)
        {
            {
                return Maestro.InsertarModificarZonas(Pzonas);
            }

        }

        /// <summary>
        /// @Autor: Yusmary serrano
        /// @Fecha Creacion:09/02/2018
        /// @Descripción: Metodo que lista las zonas activas
        /// </summary>
        /// <param name=""></param>
        /// <returns>Lista de zonas activas</returns>
        public string ObtenerZonaEspecifica(int Pzonas)
        {
            try
            {
                return JsonConvert.SerializeObject(Maestro.ObtenerZonaEspecifica(Pzonas));
                          }
            catch (Exception e)
            {
                return null;
            }

        }

        
        #endregion

        #region Localidades
        /// <summary>
        /// @Autor: Yusmary serrano
        /// @Fecha Creacion:09/02/2018
        /// @Descripción: Metodo que lista las zonas activas
        /// </summary>
        /// <param name=""></param>
        /// <returns>Lista de zonas activas</returns>
        public int InsertarModificarLocalidades(cLocalidades Plocalidades)
        {
            {
                return Maestro.InsertarModificarLocalidades(Plocalidades);
            }

        }
        /// <summary>
        /// @Autor: Yusmary serrano
        /// @Fecha Creacion:09/02/2018
        /// @Descripción: Metodo que lista las zonas activas
        /// </summary>
        /// <param name=""></param>
        /// <returns>Lista de zonas activas</returns>
        public string ObtenerLocalidades()
        {
            try
            {
                List<cLocalidades> listactivas = Maestro.ListaLocalidadesactivas();

                return JsonConvert.SerializeObject(listactivas);
            }
            catch (Exception e)
            {
                return null;
            }


        }
        /// <summary>
        /// @Autor: Yusmary serrano
        /// @Fecha Creacion:09/02/2018
        /// @Descripción: Metodo que lista las zonas activas
        /// </summary>
        /// <param name=""></param>
        /// <returns>Lista de zonas activas</returns>
        public string ListaActivaLocalidades()
        {
            try
            {
                List<cLocalidades> listactivas = Maestro.ListaActivaLocalidades();

                return JsonConvert.SerializeObject(listactivas);
            }
            catch (Exception e)
            {
                return null;
            }

        }


        /// <summary>
        /// @Autor: Yusmary serrano
        /// @Fecha Creacion:09/02/2018
        /// @Descripción: Metodo que devuelve una localidad especifica
        /// </summary>
        /// <param name=""></param>
        /// <returns>datos de una localidad</returns>
        public string ObtenerLocalidadEspecifica(int pCod_Localidad)
        {
            try
            {
                return JsonConvert.SerializeObject(Maestro.ObtenerLocalidadEspecifica(pCod_Localidad));
            }
            catch (Exception e)
            {
                return null;
            }

        }
        ///// <summary>
        ///// @Autor: Yusmary serrano
        ///// @Fecha Creacion:09/02/2018
        ///// @Descripción: Metodo que lista de las localidades y las zonas
        ///// </summary>
        ///// <param name=""></param>
        ///// <returns>Lista de localidades y zonas</returns>
        //public string ObtenerListaLocalidadesZonas()
        //{
        //    try
        //    {
        //        List<cZonasdeAtencion> listalocalidades = Maestro.ObtenerListaLocalidadesZonas();

        //        return JsonConvert.SerializeObject(listalocalidades);
        //    }
        //    catch (Exception e)
        //    {
        //        return null;
        //    }

        //}

        /// <summary>
        /// @Autor: Yusmary serrano
        /// @Fecha Creacion:09/02/2018
        /// @Descripción: Metodo que lista de las localidades segun la zona
        /// </summary>
        /// <param name=""></param>
        /// <returns>Lista de localidades</returns>
        public string ObtenerListaLocalidades(int pIdZona)
        {
            try
            {
                List<cLocalidades> listalocalidades = Maestro.ObtenerListaLocalidades(pIdZona);

                return JsonConvert.SerializeObject(listalocalidades);
            }
            catch (Exception e)
            {
                return null;
            }


        }

        #endregion


        public string ObtenerLlaves(int a, int b)
        {
            return JsonConvert.SerializeObject(Maestro.ObtenerLlaves(a,b));
        }

        public bool InsertarEnvioInstaPago(cInstaPago pInstaPago)
        {
            return Maestro.InsertarEnvioInstaPago(pInstaPago);
        }

        public bool InsertarInstaPagoRS(cInstaPagoRS pInstaPagoRS)
        {
            return Maestro.InsertarInstaPagoRS(pInstaPagoRS);
        }

        public string BuscarPedidoVoucher(int pVoucher)
        {
            return JsonConvert.SerializeObject(Maestro.BuscarPedidoVoucher(pVoucher));
        }

    }
}