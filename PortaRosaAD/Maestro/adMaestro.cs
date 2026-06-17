using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PortaRosaAD.Maestro
{
    /// <summary>
    /// @Autor: Delvalle Marcano
    /// @Fecha Creacion: 26/09/2016
    /// @Descripción: Acceso a datos de maestros
    /// </summary>
    /// 
    public class adMaestro
    {
        PortaRosaContext bd = new PortaRosaContext();

        #region Empresa
        /// <summary>
        /// @Autor: Raúl Meneses
        /// @Fecha Creacion: 29/09/2016
        /// @Descripción: Metodo para obtener Empresa Porta Rossa
        /// </summary>
        /// <returns>Empresa Porta Rossa </returns>
        public cEmpresa ObtenerEmpresa()
        {
            return bd.Empresa.FirstOrDefault();
        }
        /// <summary>
        /// @Autor: Raúl Meneses
        /// @Fecha Creacion: 29/09/2016
        /// @Descripción: Metodo para Modificar Empresa Porta Rossa
        /// </summary>
        /// <returns>Booleano </returns>
        public bool ModificarEmpresa(cEmpresa pEmpresa)
        {
            try
            {
                var empresa = bd.Empresa.Find(pEmpresa.Cod_Empresa);
                empresa.Telefono = pEmpresa.Telefono;
                empresa.Email = pEmpresa.Email;
                empresa.ServidorSMTP = pEmpresa.ServidorSMTP;
                empresa.LoginSMTP = pEmpresa.LoginSMTP;
                empresa.Password = pEmpresa.Password;
                empresa.IdentidadMerchant = pEmpresa.IdentidadMerchant;
                empresa.CambiarTest = pEmpresa.CambiarTest;
                empresa.UrlRecibirParametrosSalida = pEmpresa.UrlRecibirParametrosSalida;
                empresa.UrlRedireccionarRespuesta = pEmpresa.UrlRedireccionarRespuesta;
                if (pEmpresa.Logo != null)
                    empresa.Logo = pEmpresa.Logo;
                bd.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ModificarEmpresa", ex);

            }
        }
        #endregion
        #region Estatus 
        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 28/09/2016
        /// @Descripción: Metodo para obtener estatus
        /// </summary>
        /// <returns>Lista de estatus </returns>
        public List<cEstatus> ListaEstatus()
        {
            try
            {
                return bd.Estatus.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion

        #region Envio
        /// <summary>
        /// @Autor: Yusmary Serrano
        /// @Fecha Creacion: 17/03/2017
        /// @Descripción: Metodo para obtener Envios
        /// </summary>
        /// <returns>Datos del Envio </returns>


        public cConfiguracion ObtenerEnvio()
        {
            return bd.Configuracion.FirstOrDefault();

        }
        public bool ModificarEnvio(cConfiguracion pConfiguracion)
        {

            var descripcion = pConfiguracion.Agrupacion.Descripcion;
            try
            {
                bd.Database.ExecuteSqlCommand("[Maestro].[spConfiguracionActualizar] {0}, {1}, {2},{3},{4}", pConfiguracion.Cod_Configuracion, pConfiguracion.Valor, pConfiguracion.Variable, pConfiguracion.Cod_Agrupacion, descripcion);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
        public decimal ObtenerCostoEnvio(int cantidad)
        {
            try
            {
                return bd.Database.SqlQuery<decimal>("SELECT[Maestro].[fnObtenerCostoxenvio] ({0}, {1})", cantidad, 1).Single();
            }
            catch
            {
                return 0;
            }
        }



        #endregion


        #region Patrones

        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Metodo para obtener Patrones
        /// </summary>
        /// <returns>Lista de Patrones </returns>
        public List<cPatrones> ObtenerPatrones()
        {
            try
            {
                return bd.Patron.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerPatrones", ex);

            }
        }
        /// <summary>
        /// /// @Autor: Engel López
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Metodo para obtener un patron específico
        /// </summary>
        /// <param name="Cod_Patron"></param>
        /// <returns> entero: Cod_Patron </returns>
        public cPatrones ObtenerPatronEspecifico(int Cod_Patron)
        {
            try
            {
                return bd.Patron.Find(Cod_Patron);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerPatronEspecifico", ex);

            }
        }

        public List<cIngredientesxPatrones> ObtenerIngredientesxPatron(int Cod_Ingrediente)
        {
            try
            {
                return bd.IngredientexPatron.Where(x => x.Cod_Ingrediente == Cod_Ingrediente).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerIngredientesxPatron", ex);

            }
        }



        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Metodo para Insertar un patron
        /// </summary>
        /// <param name="pPatron"></param>
        /// <returns> Entero: Cod_Patron </returns>
        public bool InsertarPatrones(cPatrones pPatron)
        {
            try
            {
                pPatron.FechaCreado = DateTime.Now;
                bd.Patron.Add(pPatron);
                bd.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo InsertarPatrones", ex);
            }
        }

        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Metodo para modificar un patron
        /// </summary>
        /// <param name="pPatron"></param>
        /// <returns> booleano </returns>
        public bool ModificarPatrones(cPatrones pPatron)
        {
            try
            {
                var patron = bd.Patron.Find(pPatron.Cod_Patron);
                patron.Descripcion = pPatron.Descripcion;
                patron.Medida = pPatron.Medida;
                patron.Cod_UnidadMedida = pPatron.Cod_UnidadMedida;
                patron.Cod_Estatus = pPatron.Cod_Estatus;
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ModificarPatrones");

            }

        }
        /// <summary>
        ///  /// @Autor: Engel López
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Metodo para obtener las Unidades de Medidas
        /// </summary>
        /// <returns></returns>
        public List<cUnidadesMedidas> ObtenerUnidadesMedidas()
        {
            try
            {
                return bd.UnidadMedida.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerUnidadesMedidas");

            }

        }
        #endregion

        #region Ingredientes
        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 28/09/2016
        /// @Descripción: Metodo para obtener Lista de Ingredientes
        /// </summary>
        /// <returns>Lista de Ingredientes </returns>
        public List<cIngredientes> ObtenerIngredientes()
        {
            try
            {
                return bd.Ingrediente.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerIngredientes", ex);

            }
        }
        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 28/09/2016
        /// @Descripción: Metodo para obtener Lista de Ingredientes
        /// </summary>
        /// <returns>Lista de Ingredientes </returns>
        public cIngredientes ObtenerIngredienteEspecifico(int Cod_Ingrediente)
        {
            try
            {
                return bd.Ingrediente.Find(Cod_Ingrediente);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerIngredienteEspecifico", ex);

            }
        }

        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 28/09/2016
        /// @Descripción: Metodo para Insertar Ingredientes
        /// </summary>
        /// <param name="pIngrediente"></param>
        /// <returns></returns>
        public cIngredientes InsertarIngredientes(cIngredientes pIngrediente)
        {
            try
            {
                pIngrediente.FechaCreado = DateTime.Now;
                bd.Ingrediente.Add(pIngrediente);
                bd.SaveChanges();
                return bd.Ingrediente.OrderByDescending(x => x.Cod_Ingrediente).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el Metodo InsertarIngredientes", ex);
            }

        }

        /// <summary>
        ///  @Autor: Engel López
        /// @Fecha Creacion: 28/09/2016
        /// @Descripción: Metodo para Modificar Ingredientes
        /// </summary>
        /// <param name="pIngredientes"></param>
        /// <returns></returns>
        public bool ModificarIngredientes(cIngredientes pIngredientes)
        {
            try
            {
                var Ingrediente = bd.Ingrediente.Find(pIngredientes.Cod_Ingrediente);
                Ingrediente.Descripcion = pIngredientes.Descripcion;
                Ingrediente.Cod_Interno = pIngredientes.Cod_Interno;
                Ingrediente.Cod_Estatus = pIngredientes.Cod_Estatus;
                Ingrediente.IndAdicional = pIngredientes.IndAdicional;
                bd.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ModificarIngredientes", ex);
            }
        }


        #endregion

        #region IngredientesxPatrones
        public bool InsertarPatronesxIngredientes(cIngredientesxPatrones pIngredientesxPatrones)
        {
            try
            {
                bd.Database.ExecuteSqlCommand("[Inventario].[spInsertarIngredientesxPatrones] {0}, {1}, {2}", pIngredientesxPatrones.Cod_Ingrediente, pIngredientesxPatrones.Cod_Patron, pIngredientesxPatrones.PrecioBase);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool ModificarPatronesxIngredientes(cIngredientesxPatrones pIngredientesxPatrones)
        {
            try
            {
                bd.Database.ExecuteSqlCommand("[Inventario].[spModificarIngredientesxPatrones] {0}, {1}, {2}, {3}", pIngredientesxPatrones.Cod_IngredientexPatron, pIngredientesxPatrones.Cod_Ingrediente, pIngredientesxPatrones.Cod_Patron, pIngredientesxPatrones.PrecioBase);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Metodo para obtener los ingredientes por un determinado patron
        /// </summary>
        /// <param name="pCod_Patron"></param>
        /// <returns>Lista de ingredientes por patron</returns>
        public List<cIngredientesxPatrones> ObtenerPatronxIngredientes(int pCod_Patron)
        {
            try
            {
                return bd.IngredientexPatron.Where(x => x.Cod_Patron == pCod_Patron).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerPatronxIngredientes", ex);

            }
        }

        #endregion

        #region Productos


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 04/10/2016
        /// @Descripción: Metodo para obtener la imagen del producto
        /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns></returns>
        public string ObtenerImagenProducto(int pCod_Producto)
        {
            try
            {
                cProductos Producto = bd.Productos.Find(pCod_Producto);
                return Producto.Imagen;
            }
            catch (Exception ex)
            {

                return null;
            }
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 03/10/2016
        /// @Descripción: Metodo para obtener un Producto en especifico
        /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns></returns>
        public cProductos ObtenerProducto(int pCod_Producto)
        {
            try
            {
                cProductos Producto = bd.Productos.Find(pCod_Producto);
                Producto.ProductosxPatrones = null;
                Producto.ProductosxIngredientes = null;
                return Producto;
            }
            catch (Exception ex)
            {

                return null;
            }
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 28/09/2016
        /// @Descripción: Metodo para obtener Lista de Productos
        /// </summary>
        /// <returns>Lista de Ingredientes </returns>
        public List<cProductos> ObtenerProductos()
        {
            try
            {
                return bd.Productos.ToList();
            }
            catch (Exception ex)
            {

                return null;
            }
        }

        /// <summary>
        /// @Autor: Raul Meneses
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Metodo para obtener Lista de los Codigos de Productos
        /// </summary>
        /// <returns>Lista de Enteros, Codigos de productos </returns>
        public List<int> ObtenerCodigosxProductosActivos()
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
                writer.WriteLine("Entrando en adMestro.cs ObtenerCodigosxProductosActivos()" + ". Date :" + DateTime.Now.ToString());
                writer.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                writer.WriteLine("Date :" + DateTime.Now.ToString());
                writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
            }

            try
            {
                return bd.Productos.Where(x => x.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).Select(y => (int)y.Cod_Producto).ToList();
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
                string dir = result+@"ErrorPortaRossa\";
                
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                string filePath = dir+@"Error.txt";

                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    writer.WriteLine("Exception adMestro.cs ObtenerCodigosxProductosActivos()" + ". Date :" + DateTime.Now.ToString());
                    writer.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                    writer.WriteLine("Message :" + error + "Date :" + DateTime.Now.ToString());
                    writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
                }

                return null;
            }
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 30/09/2016
        /// @Descripción: Inserta un producto
        /// </summary>
        /// <param name="pProductos"></param>
        /// <returns>Booleano</returns>
        public bool InsertarProducto(cProductos pProductos)
        {
            try
            {
                pProductos.FechaCreado = DateTime.Now;
                bd.Productos.Add(pProductos);
                bd.SaveChanges();
                int Cod_Producto = bd.Database.SqlQuery<int>("SELECT MAX([Cod_Producto]) FROM [Inventario].[Productos]").Single();
                InsertarIngredientesxProducto(pProductos.ProductosxIngredientes, Cod_Producto);
                InsertarPatronesxProducto(pProductos.ProductosxPatrones, Cod_Producto);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo InsertarProducto", ex);
            }
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 30/09/2016
        /// @Descripción: Modifica un producto
        /// </summary>
        /// <param name="pProductos"></param>
        /// <returns>Booleano</returns>
        public bool ModificarProducto(cProductos pProductos)
        {
            try
            {
                cProductos productos = bd.Productos.Find(pProductos.Cod_Producto);
                productos.Cod_Estatus = pProductos.Cod_Estatus;
                productos.Cod_Impuesto = pProductos.Cod_Impuesto;
                productos.Cod_Interno = pProductos.Cod_Interno;
                productos.Descripcion = pProductos.Descripcion;
                if (pProductos.Imagen != null)
                    productos.Imagen = pProductos.Imagen;
                ModificarIngredientesxProductos(pProductos.ProductosxIngredientes, (int)pProductos.Cod_Producto);
                ModificarPatronesxProducto(pProductos.ProductosxPatrones.Where(x => x.Cod_ProductoxPatron > 0).ToList(), (int)pProductos.Cod_Producto);
                InsertarPatronesxProducto(pProductos.ProductosxPatrones.Where(x => x.Cod_ProductoxPatron == 0).ToList(), (int)pProductos.Cod_Producto);
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ModificarProducto", ex);
            }

        }

        #region Validar Descripcion 
        public bool VerificarDescripcion(string Descripcion)
        {
            return bd.Productos.Where(x => x.Descripcion == Descripcion).Count() > 0;
        }

        #endregion

        #endregion

        #region IngredientesxProducto

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 29/09/2016
        /// @Descripción: Metodo para obtener Lista de ingredientes x productos
        /// </summary>
        /// <returns>Lista de ingredientes por productos </returns>
        public List<cProductosxIngredientes> ObtenerIngredientesxProductos(int pCod_Producto)
        {
            try
            {
                return bd.ProductosxIngredientes.Where(x => x.Cod_Producto == pCod_Producto).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 22/03/2017
        /// @Descripción: Metodo para obtener Lista de ingrendientes activos x producto [NOTA: ESTO DEBERIA HACERSE CON UN SP]
        /// </summary>
        /// <returns>Lista de ingredientes activos por productos </returns>
        public List<cProductosxIngredientes> ObtenerIngredientesActivosxProductos(int pCod_Producto)
        {
            try
            {
                List<cProductosxIngredientes> ListaIxP = bd.ProductosxIngredientes.Where(x => x.Cod_Producto == pCod_Producto).ToList();
                List<cProductosxIngredientes> Lista = new List<cProductosxIngredientes>();
                List<cIngredientes> Ingredientes = ObtenerIngredientes().Where(x => x.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).ToList();
                foreach (var item in ListaIxP)
                {

                    if (Ingredientes.Where(x => x.Cod_Ingrediente == item.Cod_Ingrediente).Count() > 0)
                    {
                        Lista.Add(item);
                    }
                }
                return Lista;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 30/09/2016
        /// @Descripción: Inserta ingredientes por producto
        /// </summary>
        /// <param name="pIngredientesxProductos"></param>
        /// <param name="pCod_Producto"></param>
        /// <returns>Booleano</returns>
        public bool InsertarIngredientesxProducto(List<cProductosxIngredientes> pIngredientesxProductos, int pCod_Producto)
        {
            try
            {
                foreach (var item in pIngredientesxProductos)
                {
                    item.Cod_Producto = pCod_Producto;
                    bd.ProductosxIngredientes.Add(item);
                    bd.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {

                throw new Exception("Error en el metodo InsertarIngredientesxProducto", ex);
            }
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 30/09/2016
        /// @Descripción: Modifica ingredientes por producto
        /// @Nota: (20/03/2017) Este metodo se cambio para que pueda actualizar el indicador modificable
        /// </summary>
        /// <param name="pIngredientesxProductos"></param>
        /// <param name="pCod_Producto"></param>
        /// <returns>Booleano</returns>
        public bool ModificarIngredientesxProductos(List<cProductosxIngredientes> pIngredientes, int pCod_Producto)
        {
            try
            {
                bool existe = false;
                List<cProductosxIngredientes> IngredientesActuales = ObtenerIngredientesxProductos(pCod_Producto);


                /// Primero se eliminan los ingredientes que  estan en la lista actual pero no en la nueva
                foreach (var itemActual in IngredientesActuales)
                {
                    foreach (var itemNuevo in pIngredientes)
                    {
                        if (itemActual.Cod_Ingrediente == itemNuevo.Cod_Ingrediente)
                            existe = true;
                    }
                    if (!existe)
                    {
                        bd.ProductosxIngredientes.Remove(itemActual);
                        bd.SaveChanges();
                    }
                    existe = false;
                }
                existe = false;
                //Segundo, se actualiza el indicador modficable de los ingredientes que existen en la bd y que fueron seleccionados por el usuario
                foreach (var itemNuevo in pIngredientes)
                {
                    cProductosxIngredientes ProductosxIngredientes = bd.ProductosxIngredientes.Find(itemNuevo.Cod_ProductosxIngredientes);
                    if (ProductosxIngredientes != null)
                    {
                        ProductosxIngredientes.IndModificable = itemNuevo.IndModificable;
                    }
                }

                /// Luego se agregan SOLO los ingredientes que estan en la lista actual
                foreach (var itemNuevo in pIngredientes)
                {
                    foreach (var itemActual in IngredientesActuales)
                    {
                        if (itemActual.Cod_Ingrediente == itemNuevo.Cod_Ingrediente)
                            existe = true;
                    }
                    if (!existe)
                    {
                        itemNuevo.Cod_Producto = pCod_Producto;
                        bd.ProductosxIngredientes.Add(itemNuevo);
                        bd.SaveChanges();
                    }
                    existe = false;
                }


                /*NOTA; no se hace nada con los elementos que estan en ambas lista, ya que obviamente no se puede modificar los id [ESTA NOTA YA NO VA]*/

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ModificarIngredientesxProductos", ex);
            }
        }
        #endregion

        #region PatronesxProductos 

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 29/09/2016
        /// @Descripción: Metodo para obtener Lista de Patrones por productos
        /// </summary>
        /// <returns>Lista de ingredientes por productos </returns>
        public List<cProductosxPatrones> ObtenerPatronesxProductos(int pCod_Producto)
        {
            try
            {
                return bd.ProductosxPatrones.Where(x => x.Cod_Producto == pCod_Producto).ToList();
            }
            catch (Exception ex)
            {

                return null;
            }
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 30/09/2016
        /// @Descripción:Inserta patrones por Productos
        /// </summary>
        /// <param name="pProductosxPatrones"></param>
        /// <param name="pCod_Producto"></param>
        /// <returns>Booleano</returns>
        public bool InsertarPatronesxProducto(List<cProductosxPatrones> pProductosxPatrones, int pCod_Producto)
        {
            try
            {
                foreach (var item in pProductosxPatrones)
                {
                    item.Cod_Producto = pCod_Producto;
                    bd.ProductosxPatrones.Add(item);
                    bd.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {

                throw new Exception("Error en el metodo InsertarPatronesxProducto", ex);
            }
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 27/09/2016
        /// @Descripción: Metodo actualizar un patron por productos
        /// </summary>
        /// <returns>Booleano </returns>
        public bool ModificarPatronesxProducto(List<cProductosxPatrones> pProductosxPatrones, int pCod_Producto)
        {
            try
            {
                cProductosxPatrones Patrones = new cProductosxPatrones();
                foreach (var item in pProductosxPatrones)
                {
                    Patrones = bd.ProductosxPatrones.Find(item.Cod_ProductoxPatron);
                    Patrones.PrecioBase = item.PrecioBase;
                    bd.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ModificarPatronesxProducto", ex);
            }
        }

        #endregion

        #region Impuesto 

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 30/09/2016
        /// @Descripción: Metodo que lista los impuesto
        /// </summary>
        /// <returns>Lista de impuesto </returns>
        public List<cImpuesto> ObtenerImpuesto()
        {
            try
            {
                return bd.Impuesto.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        #endregion

        #region Reporte Pedido
        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 04/10/2016
        /// @Descripción: Metodo para obtener Reporte de Pedidos por sus respectivos Filtros
        /// </summary>
        /// <param name="pPatron"></param>
        /// <param name="pFechaDesde"></param>
        /// <param name="pFechaHasta"></param>
        /// <returns></returns>
        public List<cReportePedidos> ObtenerReportePedidoxFiltro(cFiltroReporte pFiltroReporte)
        {
            try
            {
                pFiltroReporte.Cod_Patron = pFiltroReporte.Cod_Patron == null ? 0 : pFiltroReporte.Cod_Patron;
                string desde = string.Format("{0:yyyyMMdd}", pFiltroReporte.FechaDesde);
                string hasta = pFiltroReporte.FechaHasta != null ? string.Format("{0:yyyyMMdd}", pFiltroReporte.FechaHasta) : DateTime.Now.ToString("yyyyMMdd");
                string sql = string.Format("[Inventario].[spRPTConsultarPedidos] {0}, '{1}', '{2}'", pFiltroReporte.Cod_Patron, desde, hasta);
                List<cReportePedidos> reportePedidoxFiltro = bd.Database.SqlQuery<cReportePedidos>(sql).ToList();
                return reportePedidoxFiltro;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerReportePedidoxFiltro", ex);
            }
        }

        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 04/10/2016
        /// @Descripción: Metodo para obtener Reporte de Pedidos sin filtro.
        /// </summary>
        /// <returns></returns>
        public List<cReportePedidos> ObtenerReportePedido()
        {
            try
            {
                var fechaHasta = DateTime.Now;
                var fechaDesde = DateTime.Now.AddDays((int)cReportePedidos.REPORTE_PEDIDOS.FechaDesde);
                var patron = 0;
                List<cReportePedidos> reportePedido = bd.Database.SqlQuery<cReportePedidos>("[Inventario].[spRPTConsultarPedidos] {0}, {1}, {2}", patron, fechaDesde.ToString("yyyyMMdd"), fechaHasta.ToString("yyyyMMdd")).ToList();
                return reportePedido;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerReportePedido", ex);
            }
        }
        #endregion

        #region PedidoConsulta
        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 06/10/2016
        /// @Descripción: Metodo para obtener la lista de Pedidos Consulta
        /// </summary>
        /// <returns>cPedidoConsulta</returns>
        public List<cPedidoConsulta> ObtenerListaPedidoConsulta(cFiltroPedido pFiltroPedido)
        {
            try
            {
                string desde = pFiltroPedido.FechaDesde != null ? string.Format("{0:yyyyMMdd}", pFiltroPedido.FechaDesde) : "19000101";
                string hasta = pFiltroPedido.FechaHasta != null ? string.Format("{0:yyyyMMdd}", pFiltroPedido.FechaHasta) : DateTime.Now.ToString("yyyyMMdd");
                string sql = string.Format("[Inventario].[spConsultarPedidos] {0}, '{1}', '{2}', {3}", pFiltroPedido.Cod_EstatusPedidos, desde, hasta, pFiltroPedido.Cod_Cliente);
                List<cPedidoConsulta> PedidoConsulta = bd.Database.SqlQuery<cPedidoConsulta>(sql).ToList();
                return PedidoConsulta;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerListaPedidoConsulta", ex);
            }
        }

        #endregion

        #region EstatusPedidos
        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 06/10/2016
        /// @Descripción: Metodo para obtener estatus de los pedidos
        /// </summary>
        /// <returns>Lista de estatus de los pedidos </returns>
        public List<cEstatusPedidos> ListaEstatusPedidos()
        {
            try
            {
                return bd.EstatusPedidos.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion

        #region Cliente
        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo que lista los clientes
        /// </summary>
        /// <returns>Lista de clientes </returns>
        public List<cCliente> ListaClientes()
        {
            try
            {
                return bd.Cliente.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 10/10/2016
        /// @Descripción: registrar un cliente
        /// </summary>
        /// <param name="pCliente"></param>
        /// <returns>Booleano</returns>
        public bool RegistrarCliente(cCliente pCliente)
        {
            try
            {
                //pCliente.Clave = Seguridad.sha256Hash(pCliente.Correo + pCliente.Clave);
                //pCliente.ConfirmarClave = pCliente.Clave;
                pCliente.FechaCreado = DateTime.Now;
                pCliente.Cod_Estatus = (int)cEstatus.ESTATUS.ACTIVO;
                bd.Cliente.Add(pCliente);
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo RegistrarCliente", ex);
            }
        }


        /// <summary>
        /// @Autor:  Engel Lopez
        /// @Fecha Creacion: 25/10/2016
        /// @Descripción: Modifica un cliente
        /// </summary>
        /// <param name="Pcliente"></param>
        /// <returns></returns>
        public bool ModificarCliente(cCliente Pcliente)
        {
            try
            {

                var cliente = bd.Cliente.Find(Pcliente.Cod_Cliente);
                cliente.Nombre = Pcliente.Nombre;
                cliente.Apellido = Pcliente.Apellido;
                cliente.CorreoSecundario = Pcliente.CorreoSecundario;
                cliente.Telefono = Pcliente.Telefono;
                cliente.Clave = (Pcliente.Clave != null) ? Pcliente.Clave : cliente.Clave;
                cliente.ConfirmarClave = cliente.Clave;
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ModificarClientes");

            }

        }

        #region DireccionXCliente


        public List<cDireccion> ObtenerDireccionxCliente(int pCod_Cliente)
        {
            try
            {
                return bd.Direccion.Where(x => x.Cod_Cliente == pCod_Cliente).ToList();
            }
            catch (Exception e)
            {
                throw new Exception("Error en el metodo ObtenerDireccionXCliente ");
            }


        }
        public bool InsertarDireccionxCliente(cDireccion pDireccion)
        {
            try
            {
                bd.Direccion.Add(pDireccion);
                bd.SaveChanges();
                return true;

            }
            catch (Exception e)
            {
                return false;
            }

        }

        public bool ModificarDireccionxCliente(cDireccion pDireccion)
        {
            try
            {
                var direccion = bd.Direccion.Find(pDireccion.Cod_Direccion);
                direccion.Direccion = pDireccion.Direccion;
                direccion.Telefono = pDireccion.Telefono;
                direccion.Nombre = pDireccion.Nombre;
                bd.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                return false;

            }



        }




        #endregion

        #region Login Cliente
        /// <summary>
        /// @Autor:  Engel Lopez
        /// @Fecha Creacion: 21/10/2016
        /// @Descripción: Obtiene un Cliente Especifico segun su Codigo
        /// </summary>
        /// <param name="pcod_Cliente"></param>
        /// <returns>Entero</returns>
        public cCliente ObtenerxCliente(int pcod_Cliente)
        {
            try
            {
                return bd.Cliente.Find(pcod_Cliente);


            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerxCliente", ex);

            }

        }

        #endregion

        #endregion

        #region PedidosDetalles
        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo que lista los detalles pedidos
        /// </summary>
        /// <param name="pCod_Pedido"></param>
        /// <returns>Lista de detalles pedido </returns>
        public List<cPedidoDetalle> ObtenerPedidoDetalles(int pCod_Pedido)
        {
            try
            {
                var p = bd.PedidoDetalles.Where(x => x.Cod_Pedido == pCod_Pedido).ToList();
                return p;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo que obtiene un detalles pedidos
        /// </summary>
        /// <param name="pCod_PedidoDetalle"></param>
        /// <returns>Detalles pedido </returns>
        public cPedidoDetalle ObtenerPedidoDetallesEspecifico(int pCod_PedidoDetalle)
        {
            try
            {
                var p = bd.PedidoDetalles.Find(pCod_PedidoDetalle);
                return p;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion

        #region Pedido

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo que obtiene una lista de pedidos
        /// </summary>
        /// <returns>Detalles pedido </returns>
        public List<cPedido> ObtenerPedidos()
        {
            try
            {
                List<cPedido> p = bd.Pedido.ToList();

                return p;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 10/10/2016
        /// @Descripción: Metodo que actualiza un pedido 
        /// </summary>
        /// <param name="pPedido"></param>
        /// <returns>Booleano </returns>
        public bool ActualizarPedido(cPedido pPedido)
        {
            try
            {
                cPedido Pedido = bd.Pedido.Find(pPedido.Cod_Pedido);
                Pedido.Cod_EstatusPedidos = pPedido.Cod_EstatusPedidos;
                Pedido.NumeroFactura = pPedido.NumeroFactura;
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ModificarProducto", ex);
            }
        }

        public cPedido ObtenerxPedido(long Cod_Pedido)
        {
            try
            {
                return bd.Pedido.Find(Cod_Pedido);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion

        #region Reporte Ventas
        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 05/10/2016
        /// @Descripción: Metodo para obtener Reporte de Ventas por filtro. 
        /// </summary>
        /// <param name="pFiltroReporte"></param>
        /// <returns></returns>
        public List<cReporteVentas> ObtenerReporteVentasxFiltro(cFiltroReporte pFiltroReporte)
        {
            try
            {
                var pedido = 0;
                pFiltroReporte.Cod_Patron = pFiltroReporte.Cod_Patron == null ? 0 : pFiltroReporte.Cod_Patron;
                string desde = string.Format("{0:yyyyMMdd}", pFiltroReporte.FechaDesde);
                string hasta = pFiltroReporte.FechaHasta != null ? string.Format("{0:yyyyMMdd}", pFiltroReporte.FechaHasta) : DateTime.Now.ToString("yyyyMMdd");
                string sql = string.Format("[Inventario].[spRPTConsultarVentas] {0}, {1}, '{2}', '{3}'", pFiltroReporte.Cod_Patron, pedido, desde, hasta);
                List<cReporteVentas> reporteVentaxFiltro = bd.Database.SqlQuery<cReporteVentas>(sql).ToList();
                return reporteVentaxFiltro;

            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerReporteVentasxFiltro", ex);
            }

        }

        /// <summary>
        /// @Autor: Engel López
        /// @Fecha Creacion: 05/10/2016
        /// @Descripción: Metodo para obtener Reporte de Ventas sin filtro.
        /// </summary>
        /// <returns></returns>
        public List<cReporteVentas> ObtenerReporteVentas()
        {
            try
            {
                var fechaHasta = DateTime.Now;
                var fechaDesde = DateTime.Now.AddDays((int)cReporteVentas.REPORTE_VENTAS.FechaDesde);
                var patron = 0;
                var pedido = 0;
                List<cReporteVentas> reporteVenta = bd.Database.SqlQuery<cReporteVentas>("[Inventario].[spRPTConsultarVentas] {0}, {1}, {2}, {3}", patron, pedido, fechaDesde, fechaHasta).ToList();
                return reporteVenta;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerReporteVentas", ex);
            }


        }

        #endregion

        #region ActualizacionesPedido

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo que obtiene las actualizaciones de un pedido
        /// </summary>
        /// <param name="pPedido"></param>
        /// <returns>Lista de actualizaciones de pedido </returns>
        public List<cActualizacionesPedidos> ObtenerActualizacionesxPedido(int pCod_Pedido)
        {
            try
            {
                return bd.ActualizacionesPedidos.Where(x => x.Cod_Pedido == pCod_Pedido).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo que agrega las actualizaciones de un pedido
        /// </summary>
        /// <param name="pActualizacionesPedidos"></param>
        /// <returns>booleano </returns>
        public bool AgregarActualizacionesPedido(cActualizacionesPedidos pActualizacionesPedidos)
        {
            try
            {
                var pedido = bd.Pedido.Find(pActualizacionesPedidos.Cod_Pedido);
                bd.ActualizacionesPedidos.Add(pActualizacionesPedidos);
                if (pActualizacionesPedidos.Cod_EstatusPedidos == (int)cEstatusPedidos.Tipo_Estatus.xEnviar)
                {
                    pedido.FechaPreparacion = DateTime.Now;
                }
                if (pActualizacionesPedidos.Cod_EstatusPedidos == (int)cEstatusPedidos.Tipo_Estatus.Enviado)
                {
                    pedido.FechaEnvio = DateTime.Now;
                }
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ModificarActualizacionesPedido", ex); ;
            }
        }

        #endregion

        #region PedidoDetallesConsulta

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo que obtiene la lista de detalles pedidos por medio de un sp spConsultarPedidosDetalles
        /// </summary>
        /// <param name="pCod_Pedido"></param>
        /// <returns>Liata de detalles pedido consulta(sp) </returns>
        public List<cPedidoDetallesConsulta> ObtenerListaPedidoDetallesConsulta(int pCod_Pedido)
        {
            try
            {
                List<cPedidoDetallesConsulta> PedidoDetallesConsulta = bd.Database.SqlQuery<cPedidoDetallesConsulta>("[Inventario].[spConsultarPedidosDetalles] {0}", pCod_Pedido).ToList();
                return PedidoDetallesConsulta;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerListaPedidoDetallesConsulta", ex);
            }
        }
        #endregion

        #region PedidosDetallesAdicionales 
        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 07/10/2016
        /// @Descripción: Metodo que obtiene la lista de detalles adicionales de pedidos 
        /// </summary>
        /// <param name="pCod_PedidoDetalle"></param>
        /// <returns>Liata de detalles adicionales de pedido </returns>
        public List<cPedidosDetallesAdicionales> ObtenerPedidosDetallesAdicionales(int pCod_PedidoDetalle)
        {
            try
            {
                return bd.PedidosDetallesAdicionales.Where(x => x.Cod_PedidoDetalle == pCod_PedidoDetalle).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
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
        public cDireccion ObtenerDireccionCliente(int pCod_Cliente)
        {
            try
            {
                return bd.Direccion.Where(x => x.Cod_Cliente == pCod_Cliente).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerDireccionCliente", ex);
            }
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 02/12/2016
        /// @Descripción: Metodo que obtiene lista de direccion de un cliente 
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Lista de direcciones de un cliente</returns>
        public List<cDireccion> ObtenerListaDireccionCliente(int pCod_Cliente)
        {
            try
            {
                return bd.Direccion.Where(x => x.Cod_Cliente == pCod_Cliente).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerListaDireccionCliente", ex);
            }
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 02/12/2016
        /// @Descripción: Metodo que inserta una direccion de un cliente 
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Booleano</returns>
        /// 
        /// @Autor: yusmary serrano 
        /// @Fecha Modificacion: 16/02/2018
        /// @Descripción: 
        public int InsertarDireccionCliente(cDireccion pDireccion)
        {
            try
            {

                if (pDireccion.Localidades.Cod_Localidad == 0 || pDireccion.Localidades.Cod_SubDivisionTerritorial == 0 || pDireccion.Localidades.Cod_Localidad == -1)
                {
                    return 0;

                }


                pDireccion.Cod_Estatus = (int)cEstatus.ESTATUS.ACTIVO;
                bd.Database.ExecuteSqlCommand("[Cliente].[spDireccionesInsertar] {0}, {1}, {2}, {3}, {4}, {5}, {6}", pDireccion.Cod_Cliente, pDireccion.Cod_Estatus, pDireccion.Localidades.Cod_Localidad, pDireccion.Nombre, pDireccion.Direccion, pDireccion.Telefono, pDireccion.Observaciones);
                return 1;




            }
            catch (Exception e)
            {
                return 2;
            }
            //try
            //{
            //    pDireccion.Cod_Estatus = (int)cEstatus.ESTATUS.ACTIVO;
            //    bd.Direccion.Add(pDireccion);
            //    bd.SaveChanges();
            //    return true;
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception("Error en el metodo InsertarDireccionCliente", ex);
            //}
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 02/12/2016
        /// @Descripción: Metodo que actualiza una direccion de un cliente 
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Booleano</returns>
        public int ModificarDireccionCliente(cDireccion pDireccion)
        {
            try
            {
                pDireccion.Cod_Estatus = (int)cEstatus.ESTATUS.ACTIVO;
                bd.Database.ExecuteSqlCommand("[Maestro].[spDireccionesActualizar] {0}, {1},{2},{3},{4},{5},{6},{7}", pDireccion.Cod_Direccion, pDireccion.Cod_Cliente, pDireccion.Cod_Estatus, pDireccion.Localidades.Cod_Localidad, pDireccion.Nombre, pDireccion.Direccion, pDireccion.Telefono, pDireccion.Observaciones);
                return 1;


                //cDireccion direccion = bd.Direccion.Find(pDireccion.Cod_Direccion);
                //direccion.Direccion = pDireccion.Direccion;
                //direccion.Nombre = pDireccion.Nombre;
                //direccion.Observaciones = pDireccion.Observaciones;
                //direccion.Telefono = pDireccion.Telefono;
                //bd.SaveChanges();
                //return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ModificarDireccionCliente", ex);
            }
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
            try
            {
                cDireccion direccion = bd.Direccion.Find(pCod_Direccion);
                direccion.Cod_Estatus = (int)cEstatus.ESTATUS.INACTIVO;
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo DesactivarDireccionCliente", ex);
            }
        }
        #endregion

        #region ProductoxIngredientesxPatron
        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 26/10/2016
        /// @Descripción: Obtiene de un detalle NUEVO de producto, ademas de sus ingredientes y ingredientes adicionales(xPatron)
        /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns>Detalle NUEVO producto con sus ingredientes mas los ingredientes adicionales (xPatron)</returns>
        public cProductosxIngredientesxPatron ObtenerDetallesProductos(int pCod_Producto)
        {
            try
            {
                cProductosxIngredientesxPatron Producto = bd.Database.SqlQuery<cProductosxIngredientesxPatron>("[Inventario].[spConsultarProductosxIngredientesxPatron] {0}", pCod_Producto).FirstOrDefault();

                return Producto;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerDetallesProductos", ex);
            }
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 01/11/2016
        /// @Descripción: Obtiene los detalles de producto existente, ademas de sus ingredientes y ingredientes adicionales(xPatron)
        /// </summary>
        /// <param name="pCod_Producto"></param>
        /// <returns>Detalles existente de producto con sus ingredientes mas los ingredientes adicionales (xPatron)</returns>
        public cProductosxIngredientesxPatron ObtenerDetallesProductosExistente(int pCod_DetallePedido)
        {
            try
            {
                cProductosxIngredientesxPatron Producto = bd.Database.SqlQuery<cProductosxIngredientesxPatron>("[Inventario].[spConsultarProductosxIngredientesxPatronTemporal] {0}, {1}, {2}, {3}", 0, 0, 0, pCod_DetallePedido).FirstOrDefault();
                return Producto;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerDetallesProductosExistente", ex);
            }
        }

        #endregion

        #region PedidoTemporal 


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 28/10/2016
        /// @Descripción: Inserta en pedido temporales con tdoas sus relaciones
        /// </summary>
        /// <param name="pPedido"></param>
        /// <returns>boleano</returns>
        public bool InsertarPedidoTemporal(cPedidoTemporal pPedido)
        {
            try
            {

                cPedidoTemporal PedidoCliente = bd.PedidoTemporal.Where(x => x.Cod_Cliente == pPedido.Cod_Cliente).FirstOrDefault();



                /*primero se calcula el costo del envio con las cantidad que tiene*/
                List<cPedidoDetallesTemporal> detallepedidotemporal = null;
                if (PedidoCliente != null)
                    detallepedidotemporal = ObtenerListaPedidoDetalleTemporal(PedidoCliente.Cod_Pedido);
                int cantidad = 0;
                if (detallepedidotemporal != null)
                    cantidad = detallepedidotemporal.Sum(x => x.Cantidad) + pPedido.DetallesPedido.Cantidad;
                else
                    cantidad = pPedido.DetallesPedido.Cantidad;


                if (PedidoCliente == null)
                {
                    pPedido.Cod_EstatusPedidos = (int)cEstatusPedidos.Tipo_Estatus.xPreparar;
                    pPedido.MontoVoucher = 0;
                    pPedido.FechaVoucher = DateTime.Now;
                    pPedido.NumeroVoucher = 0;
                    pPedido.DetallesPedido.Producto = null;
                    pPedido.CostoEnvio = ObtenerCostoEnvio(cantidad);
                    bd.PedidoTemporal.Add(pPedido);
                }
                else
                {
                    pPedido.Cod_Pedido = PedidoCliente.Cod_Pedido;
                    PedidoCliente.CostoEnvio = ObtenerCostoEnvio(cantidad);
                    pPedido.DetallesPedido.Cod_Pedido = PedidoCliente.Cod_Pedido;
                }
                /*Detalles pedido*/
                bd.PedidoDetallesTemporal.Add(pPedido.DetallesPedido);

                /*Ingredientes pedido detalles*/
                if (pPedido.DetallesPedido.IngredientesPedidoDetalle != null)
                {
                    foreach (var item in pPedido.DetallesPedido.IngredientesPedidoDetalle)
                    {
                        item.Ingrediente = null;
                        bd.PedidosDetalleIngredienteTemporal.Add(item);
                    }
                }
                /*Ingredientes adicionales*/
                if (pPedido.DetallesPedido.PedidosDetallesAdicionales != null)
                {
                    foreach (var item in pPedido.DetallesPedido.PedidosDetallesAdicionales)
                    {
                        item.Monto = (item.Precio * pPedido.DetallesPedido.Cantidad);
                        item.Cantidad = pPedido.DetallesPedido.Cantidad;
                        item.Ingrediente = null;
                        bd.PedidoDetallesAdicionalTemporal.Add(item);
                    }
                }
                bd.SaveChanges();
                // CalcularCantidad(Detalle.Cod_Pedido);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo InsertarPedidoTemporal", ex);
            }
        }

        public bool InsertarDireccionPedidoTemporal(cPedidoTemporal pPedido)
        {
            try
            {
                var pedidoTemporal = bd.PedidoTemporal.Find(pPedido.Cod_Pedido);
                pedidoTemporal.NumeroFactura = pPedido.NumeroFactura;
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo InsertarDireccionPedidoTemporal", ex);
            }
        }

        public cPedidoTemporal ObtenerPedidoTemporal(long pCodPedidoTemporal)
        {
            try
            {
                var pedidoTemporal = bd.PedidoTemporal.Find(pCodPedidoTemporal);
                return pedidoTemporal;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        #endregion

        #region DetallePedidoTemporal 

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 01/11/2016
        /// @Descripción: Elimina un detalle temporal del pedido temporal
        /// </summary>
        /// <param name="pDetallePedido"></param>
        /// <returns>boleano</returns>
        public bool EliminarDetallesPedidosTemporal(int pCod_DetallePedido)
        {
            try
            {
                cPedidoDetallesTemporal DetallePedido = bd.PedidoDetallesTemporal.Find((long)pCod_DetallePedido);
                List<cPedidosDetalleIngredienteTemporal> Ingredientes = bd.PedidosDetalleIngredienteTemporal.Where(x => x.Cod_PedidoDetalle == (long)pCod_DetallePedido).ToList();
                List<cPedidoDetallesAdicionalesTemporal> IngredientesAd = bd.PedidoDetallesAdicionalTemporal.Where(x => x.Cod_PedidoDetalle == (long)pCod_DetallePedido).ToList();
                bd.PedidosDetalleIngredienteTemporal.RemoveRange(Ingredientes);
                bd.PedidoDetallesAdicionalTemporal.RemoveRange(IngredientesAd);
                bd.PedidoDetallesTemporal.Remove(DetallePedido);
                bd.SaveChanges();
                CalcularCantidad(DetallePedido.Cod_Pedido);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo EliminarDetallesPedidosTemporal", ex);
            }
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 02/11/2016
        /// @Descripción: Modifica en pedido temporales con tdoas sus relaciones
        /// </summary>
        /// <param name="pPedido"></param>
        /// <returns>boleano</returns>
        public bool ModificaDetallePedidoTemporal(cPedidoTemporal pPedido)
        {
            try
            {
                /***------------------------Detalle pedido temporal -------------------------***/
                cPedidoDetallesTemporal DetallePedido = bd.PedidoDetallesTemporal.Find(pPedido.DetallesPedido.Cod_PedidoDetalle);
                DetallePedido.Cod_Patron = pPedido.DetallesPedido.Cod_Patron;
                DetallePedido.Cantidad = pPedido.DetallesPedido.Cantidad;
                DetallePedido.Monto = pPedido.DetallesPedido.Monto;
                DetallePedido.Impuesto = pPedido.DetallesPedido.Impuesto;
                DetallePedido.Observacion = pPedido.DetallesPedido.Observacion;

                /***------------------------Ingredientes por defectos-------------------------***/
                //primero se obtiene los ingredientes que estan actualmentes en la base de datos
                List<cPedidosDetalleIngredienteTemporal> IngredientesActuales = bd.PedidosDetalleIngredienteTemporal.Where(x => x.Cod_PedidoDetalle == pPedido.DetallesPedido.Cod_PedidoDetalle).ToList();
                //variable que indica si un ingrediente existe o no
                bool ExisteIngNuevo = false;
                //se recorre la lista actual (bd) comparando cada uno de los ingrendientes, 
                //si un ingrediente (en la lista actual) no existe en la lista nueva, se elimina
                foreach (var itemActual in IngredientesActuales)
                {
                    foreach (var itemNuevo in pPedido.DetallesPedido.IngredientesPedidoDetalle)
                    {
                        if (itemActual.Cod_Ingrediente == itemNuevo.Cod_Ingrediente)
                            ExisteIngNuevo = true;
                    }
                    if (!ExisteIngNuevo)
                        bd.PedidosDetalleIngredienteTemporal.Remove(itemActual);

                    ExisteIngNuevo = false;
                }
                ExisteIngNuevo = true;
                //luego se recorre la lista nueva comparando cada uno de los ingrendientes, 
                //si un ingrediente (en la lista nueva) no existe en la lista vieja, se se agrega
                foreach (var itemNuevo in pPedido.DetallesPedido.IngredientesPedidoDetalle)
                {
                    foreach (var itemActual in IngredientesActuales)
                    {
                        if (itemActual.Cod_Ingrediente != itemNuevo.Cod_Ingrediente)
                            ExisteIngNuevo = false;
                    }
                    if (!ExisteIngNuevo)
                    {
                        itemNuevo.Cod_PedidoDetalle = pPedido.DetallesPedido.Cod_PedidoDetalle;
                        itemNuevo.Ingrediente = null;
                        bd.PedidosDetalleIngredienteTemporal.Add(itemNuevo);
                    }
                    ExisteIngNuevo = false;
                }

                /***------------------------Ingredientes adicionales -------------------------***/
                //primero se obtiene los ingredientes adicionales que estan actualmentes en la base de datos
                List<cPedidoDetallesAdicionalesTemporal> IngredientesAdicionalesActuales = bd.PedidoDetallesAdicionalTemporal.Where(x => x.Cod_PedidoDetalle == pPedido.DetallesPedido.Cod_PedidoDetalle).ToList();
                //variable que indica si un ingrediente existe o no
                ExisteIngNuevo = false;
                //se recorre la lista actual (bd) comparando cada uno de los ingrendientes adicionales, 
                //si un ingrediente adicionales(en la lista actual) no existe en la lista nueva, se elimina
                foreach (var itemActual in IngredientesAdicionalesActuales)
                {
                    foreach (var itemNuevo in pPedido.DetallesPedido.PedidosDetallesAdicionales)
                    {
                        if (itemActual.Cod_Ingrediente == itemNuevo.Cod_Ingrediente)
                            ExisteIngNuevo = true;
                    }
                    if (!ExisteIngNuevo)
                        bd.PedidoDetallesAdicionalTemporal.Remove(itemActual);

                    ExisteIngNuevo = false;
                }
                ExisteIngNuevo = false;
                //luego se recorre la lista nueva comparando cada uno de los ingrendientes adicionales, 
                //si un ingrediente adicionales(en la lista nueva) no existe en la lista vieja, se se agrega
                foreach (var itemNuevo in pPedido.DetallesPedido.PedidosDetallesAdicionales)
                {
                    foreach (var itemActual in IngredientesAdicionalesActuales)
                    {
                        if (itemActual.Cod_Ingrediente == itemNuevo.Cod_Ingrediente)
                            ExisteIngNuevo = true;
                    }
                    if (!ExisteIngNuevo)
                    {
                        itemNuevo.Cod_PedidoDetalle = pPedido.DetallesPedido.Cod_PedidoDetalle;
                        itemNuevo.Monto = (itemNuevo.Precio * pPedido.DetallesPedido.Cantidad);
                        itemNuevo.Cantidad = pPedido.DetallesPedido.Cantidad;
                        itemNuevo.Ingrediente = null;
                        bd.PedidoDetallesAdicionalTemporal.Add(itemNuevo);
                    }
                    else
                    {
                        ActualizarIngredientesAdicionales(itemNuevo, pPedido.DetallesPedido.Cantidad);
                    }
                    ExisteIngNuevo = false;
                }
                //se guardan todos los cambios
                bd.SaveChanges();
                CalcularCantidad(DetallePedido.Cod_Pedido);
                return true;

            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ModificaDetallePedidoTemporal", ex);
            }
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
            try
            {
                cPedidoDetallesTemporal Detalle = bd.PedidoDetallesTemporal.Find(pPedidoDetalleTemporal.Cod_PedidoDetalle);
                Detalle.Impuesto = pPedidoDetalleTemporal.Impuesto;
                Detalle.Cantidad = pPedidoDetalleTemporal.Cantidad;

                var empaque = bd.Empaque.Where(x => x.Cod_Patron == Detalle.Cod_Patron).FirstOrDefault();
                var costo = empaque != null ? (empaque.Costo * Detalle.Cantidad) : 0;
                Detalle.Monto = (Detalle.Precio * Detalle.Cantidad) + costo;
                List<cPedidoDetallesAdicionalesTemporal> Adicionales = bd.PedidoDetallesAdicionalTemporal.Where(x => x.Cod_PedidoDetalle == pPedidoDetalleTemporal.Cod_PedidoDetalle).ToList();
                empaque = null;
                foreach (var item in Adicionales)
                {
                    item.Monto = (item.Precio * pPedidoDetalleTemporal.Cantidad);
                    item.Cantidad = pPedidoDetalleTemporal.Cantidad;
                }

                bd.SaveChanges();
                CalcularCantidad(Detalle.Cod_Pedido);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ActualizarCantidadDetallePedidoTemporal", ex);
            }
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 03/04/2017
        /// @Descripción: Metodo que actualiza la cantidad de un pedido 
        /// </summary>
        /// <param name="pCod_Pedido"></param>
        public void CalcularCantidad(long pCod_Pedido)
        {
            try
            {
                cPedidoTemporal PedidoTemporal = bd.PedidoTemporal.Find(pCod_Pedido);
                List<cPedidoDetallesTemporal> detalles = bd.PedidoDetallesTemporal.Where(x => x.Cod_Pedido == pCod_Pedido).ToList();
                int cant = 0;
                foreach (var item in detalles)
                {
                    cant += item.Cantidad;
                }
                PedidoTemporal.CostoEnvio = ObtenerCostoEnvio(cant);
                bd.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo CalcularCantidad", ex);
            }
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 04/11/2016
        /// @Descripción: Actualiza la cantidad en los ingredientes adicionales del detalle pedido temporal
        /// </summary>
        /// <param name="pIngredienteAdicional"></param>
        /// <param name="pCantidad"></param>
        /// <returns>booleano</returns>
        public bool ActualizarIngredientesAdicionales(cPedidoDetallesAdicionalesTemporal pIngredienteAdicional, int pCantidad)
        {
            try
            {
                cPedidoDetallesAdicionalesTemporal IngredienteTemporal = bd.PedidoDetallesAdicionalTemporal.Where(x => x.Cod_Ingrediente == pIngredienteAdicional.Cod_Ingrediente).FirstOrDefault();
                IngredienteTemporal.Monto = (pIngredienteAdicional.Precio * pCantidad);
                IngredienteTemporal.Cantidad = pCantidad;
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ActualizarIngredientesAdicionales", ex);
            }
        }
        public cPedidoDetallesTemporal ObtenerPedidoDetalleTemporal(int pCod_DetallePedido)
        {
            try
            {
                cPedidoDetallesTemporal Detalle = bd.PedidoDetallesTemporal.Find(pCod_DetallePedido);
                Detalle.IngredientesPedidoDetalle = null;
                Detalle.PedidosDetallesAdicionales = null;
                return Detalle;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerPedidoDetalleTemporal", ex);
            }
        }
        public List<cPedidoDetallesTemporal> ObtenerListaPedidoDetalleTemporal(long pCod_Pedido)
        {
            try
            {
                List<cPedidoDetallesTemporal> Detalle = bd.PedidoDetallesTemporal.Where(x => x.Cod_Pedido == pCod_Pedido).ToList();

                return Detalle;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerListaPedidoDetalleTemporal", ex);
            }
        }

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 28/03/2017
        /// @Descripción: Obtiene la cantidad de detalles pedido (productos) que el cliente tiene en el carrito
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>int</returns>
        public int ContadorDetallesPedidoTemporal(int pCod_Cliente)
        {
            try
            {
                cPedidoTemporal Pedido = bd.PedidoTemporal.Where(x => x.Cod_Cliente == pCod_Cliente).FirstOrDefault();
                if (Pedido != null)
                {
                    List<cPedidoDetallesTemporal> DetallePedido = bd.PedidoDetallesTemporal.Where(x => x.Cod_Pedido == Pedido.Cod_Pedido).ToList();
                    if (DetallePedido != null)
                        return DetallePedido.Count();
                }
                return 0;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        #endregion

        #region PedidoDetallesConsultaTemporal

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 31/10/2016
        /// @Descripción: Metodo que obtiene la lista de detalles pedidos temporal por medio de un sp spConsultarPedidosDetalles
        /// </summary>
        /// <param name="pCod_Cliente"></param>
        /// <returns>Liata de detalles pedido  temporal consulta(sp) </returns>
        public List<cPedidoDetallesConsultaTemporal> ObtenerListaPedidoDetallesTemporal(int pCod_Cliente)
        {
            try
            {
                List<cPedidoDetallesConsultaTemporal> PedidoDetallesTemporal = bd.Database.SqlQuery<cPedidoDetallesConsultaTemporal>("[Inventario].[spConsultarPedidosDetallesTemporal] {0}, {1}", 0, pCod_Cliente).ToList();
                int i = 0;
                foreach (var item in PedidoDetallesTemporal)
                {
                    cPedidoDetallesTemporal pedidoDetalle = bd.PedidoDetallesTemporal.Find(item.Cod_PedidoDetalle);

                    if (pedidoDetalle.Cod_Patron != 0)
                    {
                        cEmpaque empaque = bd.Empaque.Where(x => x.Cod_Patron == pedidoDetalle.Cod_Patron).FirstOrDefault();

                        PedidoDetallesTemporal[i].CostoEmpaque = empaque != null ? (empaque.Costo * item.Cantidad) : 0;
                        PedidoDetallesTemporal[i].PrecioEmpaque = empaque.Costo;
                        //PedidoDetallesTemporal[i].MontoTotal = PedidoDetallesTemporal[i].CostoEmpaque;
                    }
                    i++;
                }



                return PedidoDetallesTemporal;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerListaPedidoDetallesTemporal", ex);
            }
        }
        #endregion

        #region PedidoDetalleIngredienteTemporal

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 02/11/2016
        /// @Descripción: Obtiene los ingredientes adicionales de un detalle pedido temporal
        /// /// </summary>
        /// <returns>Lista de ingredientes adicionales de un detalle pedido temporal</returns>
        public List<cPedidoDetallesAdicionalesTemporal> ObtenerIngredientesAdicionalesxDetalleTemporal(long pCod_DetallePedido)
        {
            try
            {
                return bd.PedidoDetallesAdicionalTemporal.Where(x => x.Cod_PedidoDetalle == pCod_DetallePedido).ToList();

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
            try
            {
                bd.Database.ExecuteSqlCommand("[Inventario].[spInsertarPedidos] {0}, {1}", CodPedidoTemporal, pCod_Direccion);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool InsertarPedidoxTemporalPP(long CodPedidoTemporal, decimal pAmount, bool pIdReturnCode, string pValue, string pDescription, Int16 pIdCardType)
        {
            try
            {
                cPedidoTemporal pedidoTemp = ObtenerPedidoTemporal(CodPedidoTemporal);
                var pCod_Direccion = pedidoTemp.NumeroFactura;
                var IdReturnCode = pIdReturnCode ? 1 : 0;
                bd.Database.ExecuteSqlCommand("[Inventario].[spInsertarPedidos] {0}, {1}, {2}, {3}, {4}, {5}, {6}", CodPedidoTemporal, pCod_Direccion, pAmount, IdReturnCode, pValue, pDescription, pIdCardType);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }


        public bool InsertarTrama(string trama)
        {
            try
            {
                var sql = @"INSERT INTO [dbo].[Trama] (Trama) VALUES ({0})";
                bd.Database.ExecuteSqlCommand(sql, trama);
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
        #endregion

        #region Voucher
        public cVoucher ObtenerVoucher(int pCod_Cliente)
        {
            try
            {
                //var voucher = bd.Voucher.Where(x => x.Cod_Cliente == pCod_Cliente).OrderByDescending(y => y.Cod_Voucher).FirstOrDefault();
                var voucher = bd.Voucher.Where(x => x.Cod_Cliente == pCod_Cliente && x.IndLeido == false).OrderByDescending(y => y.Cod_Voucher).FirstOrDefault();
                return voucher;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerVoucher", ex);
            }
        }

        public bool ActualizarLeidoVoucher(long pCod_Voucher)
        {
            try
            {
                var voucher = bd.Voucher.Find(pCod_Voucher);
                voucher.IndLeido = true;
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ActualizarLeidoVoucher", ex);
            }
        }
        #endregion

        #region Empaque

        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 20/03/2017
        /// @Descripción: Metodo que inserta/actualiza el empaque del patron
        /// </summary>
        /// <param name="pListaEmpaque"></param>
        /// <returns>Booleano</returns>
        public bool InsertarEmpaque(List<cEmpaque> pListaEmpaque)
        {
            try
            {
                foreach (var item in pListaEmpaque)
                {
                    cEmpaque Empaque = bd.Empaque.Find(item.Cod_Empaque);

                    if (Empaque != null)
                    {
                        Empaque.Costo = item.Costo;
                        Empaque.Descripcion = item.Descripcion;
                        Empaque.Cod_Patron = item.Cod_Patron;
                        Empaque.Patron = null;
                        Empaque.Medidas = item.Medidas;
                        bd.SaveChanges();
                    }
                    else
                    {
                        item.Patron = null;
                        bd.Empaque.Add(item);
                        bd.SaveChanges();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo InsertarEmpaque", ex);
            }
        }


        /// <summary>
        /// @Autor: Delvalle Marcano
        /// @Fecha Creacion: 20/03/2017
        /// @Descripción: Metodo que obtiene todos los empaques 
        /// </summary>
        /// <returns>Lista de empaques</returns>
        public List<cEmpaque> ObtenerListaEmpaques()
        {
            try
            {
                return bd.Empaque.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo Obtener Lista Empaques", ex);
            }
        }
        #endregion

        #region Horario


        public bool DesactivarHorario()
        {
            try
            {
                var atencionCliente = bd.AtencionCliente.ToList();
                if (atencionCliente != null)
                {
                    foreach (var item in atencionCliente)
                    {
                        item.Estatus = false;

                    }
                    bd.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo DesactivarHorario", ex);
            }
        }
        public List<cDia> ObtenerDias()
        {
            try
            {
                return bd.Dia.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerDias", ex);
            }
        }

        public List<cDetalleAtencionCliente> ObtenerDetalleAtencionClientexHorario(long pCod_HorarioAtencionCliente)
        {
            try
            {
                return bd.DetalleAtencionCliente.Where(x => x.Cod_HorarioAtencionCliente == pCod_HorarioAtencionCliente).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerDetalleAtencionClientexHorario", ex);
            }
        }


        public List<cAtencionCliente> ObtenerListaAtencionCliente()
        {
            try
            {
                return bd.AtencionCliente.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerAtencionCliente", ex);
            }
        }

        public cAtencionCliente ObtenerAtencionCliente(long pCod_HorarioAtencion)
        {
            try
            {
                cAtencionCliente AtencionCliente = new cAtencionCliente();
                var Dias = ObtenerDias();
                if (pCod_HorarioAtencion == 0)
                {

                    if (Dias != null && Dias.Count() > 0)
                    {
                        List<cDetalleAtencionCliente> DetalleAtencionCliente = new List<cDetalleAtencionCliente>();
                        foreach (var dia in Dias)
                        {
                            DetalleAtencionCliente.Add(new cDetalleAtencionCliente
                            {
                                Cod_Dia = (int)dia.Cod_Dia,
                                Dia = dia
                            });
                            AtencionCliente.DetalleAtencionCliente = DetalleAtencionCliente;
                            AtencionCliente.Estatus = true;
                        }
                    }
                }
                else
                {
                    AtencionCliente = bd.AtencionCliente.Where(x => x.Cod_HorarioAtencionCliente == pCod_HorarioAtencion).FirstOrDefault();
                    if (AtencionCliente != null)
                    {
                        AtencionCliente.DetalleAtencionCliente = ObtenerDetalleAtencionClientexHorario((long)AtencionCliente.Cod_HorarioAtencionCliente);
                        if (AtencionCliente.DetalleAtencionCliente != null)
                        {
                            if (AtencionCliente.DetalleAtencionCliente.Count() > 0)
                            {
                                foreach (var detalle in AtencionCliente.DetalleAtencionCliente)
                                {
                                    var HoraInicio = detalle.HoraInicio != null ? ((DateTime)detalle.HoraInicio).ToString("HH:mm") : null;
                                    var HoraFin = detalle.HoraFin != null ? ((DateTime)detalle.HoraFin).ToString("HH:mm") : null;
                                    if (HoraInicio != null)
                                    {
                                        var ListaHI = HoraInicio.Split(':');
                                        if (int.Parse(ListaHI[0]) == 0)
                                        {
                                            HoraInicio = "12:" + int.Parse(ListaHI[1]) + " AM";
                                        }
                                        else if (int.Parse(ListaHI[0]) == 12)
                                        {
                                            HoraInicio = "12:" + int.Parse(ListaHI[1]) + " PM";
                                        }
                                        else
                                        {
                                            HoraInicio = int.Parse(ListaHI[0]) > 12 ? +(int.Parse(ListaHI[0]) - 12) + ":" + int.Parse(ListaHI[1]) + " PM" : int.Parse(ListaHI[0]) + ":" + int.Parse(ListaHI[1]) + " AM";
                                        }

                                    }
                                    if (HoraFin != null)
                                    {
                                        var ListaHF = HoraFin.Split(':');
                                        if (int.Parse(ListaHF[0]) == 0)
                                        {
                                            HoraFin = "12:" + int.Parse(ListaHF[1]) + " AM";
                                        }
                                        else if (int.Parse(ListaHF[0]) == 12)
                                        {
                                            HoraFin = "12:" + int.Parse(ListaHF[1]) + " PM";
                                        }
                                        else
                                        {
                                            HoraFin = int.Parse(ListaHF[0]) > 12 ? +(int.Parse(ListaHF[0]) - 12) + ":" + int.Parse(ListaHF[1]) + " PM" : int.Parse(ListaHF[0]) + ":" + int.Parse(ListaHF[1]) + " AM";
                                        }
                                    }

                                    detalle.Dia = Dias.Where(x => x.Cod_Dia == detalle.Cod_Dia).FirstOrDefault();
                                    detalle.HoraInicioString = HoraInicio;
                                    detalle.HoraFinString = HoraFin;
                                }
                            }
                        }
                        if (AtencionCliente.DetalleAtencionCliente == null || AtencionCliente.DetalleAtencionCliente.Count() == 0)
                        {
                            List<cDetalleAtencionCliente> DetalleAtencionCliente = new List<cDetalleAtencionCliente>();
                            foreach (var dia in Dias)
                            {
                                DetalleAtencionCliente.Add(new cDetalleAtencionCliente
                                {
                                    Cod_Dia = (int)dia.Cod_Dia,
                                    Dia = dia
                                });
                                AtencionCliente.DetalleAtencionCliente = DetalleAtencionCliente;
                                AtencionCliente.Estatus = true;
                            }
                        }

                    }
                }
                return AtencionCliente;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerAtencionCliente", ex);
            }
        }

        public bool InsertarAtencionCliente(cAtencionCliente pAtencionCliente)
        {
            try
            {

                var AtencionCliente = bd.AtencionCliente.Add(pAtencionCliente);
                if (pAtencionCliente.Estatus)
                {
                    //MANDAR A CAMBIAR TODOSLOS ESTATUS
                    DesactivarHorario();

                }
                bd.SaveChanges();
                foreach (var detalle in pAtencionCliente.DetalleAtencionCliente)
                {
                    detalle.Cod_HorarioAtencionCliente = (long)AtencionCliente.Cod_HorarioAtencionCliente;
                    bd.DetalleAtencionCliente.Add(detalle);
                }
                bd.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo InsertarAtencionCliente", ex);
            }
        }

        public bool ModificarAtencionCliente(cAtencionCliente pAtencionCliente)
        {
            try
            {
                bool bandera = false;
                var AtencionCliente = ObtenerAtencionCliente((long)pAtencionCliente.Cod_HorarioAtencionCliente);
                if (AtencionCliente != null)
                {
                    bandera = true;
                    AtencionCliente.Descripcion = pAtencionCliente.Descripcion;
                    AtencionCliente.MensajeAMostrar = pAtencionCliente.MensajeAMostrar;

                    if (pAtencionCliente.Estatus)
                    {
                        //MANDAR A CAMBIAR TODOSLOS ESTATUS
                        DesactivarHorario();
                    }
                    AtencionCliente.Estatus = pAtencionCliente.Estatus;
                    if (AtencionCliente.DetalleAtencionCliente != null)
                    {
                        //Mandamos a modificar el detalle si existen
                        if (AtencionCliente.DetalleAtencionCliente.Count() > 0)
                        {
                            for (int i = 0; i < AtencionCliente.DetalleAtencionCliente.Count(); i++)
                            {
                                if (AtencionCliente.DetalleAtencionCliente[i].Cod_HorarioDetalleAtencionCliente == null || AtencionCliente.DetalleAtencionCliente[i].Cod_HorarioDetalleAtencionCliente == 0)
                                {
                                    AtencionCliente.DetalleAtencionCliente[i].Cod_HorarioAtencionCliente = (long)pAtencionCliente.Cod_HorarioAtencionCliente;
                                    AtencionCliente.DetalleAtencionCliente[i].HoraInicio = pAtencionCliente.DetalleAtencionCliente[i].HoraInicio;
                                    AtencionCliente.DetalleAtencionCliente[i].HoraFin = pAtencionCliente.DetalleAtencionCliente[i].HoraFin;
                                    AtencionCliente.DetalleAtencionCliente[i].Estatus = pAtencionCliente.DetalleAtencionCliente[i].Estatus;
                                    bd.DetalleAtencionCliente.Add(AtencionCliente.DetalleAtencionCliente[i]);
                                    bd.SaveChanges();
                                }
                                else
                                {
                                    var Detalle = bd.DetalleAtencionCliente.Find(AtencionCliente.DetalleAtencionCliente[i].Cod_HorarioDetalleAtencionCliente);
                                    if (Detalle != null)
                                    {
                                        Detalle.HoraInicio = pAtencionCliente.DetalleAtencionCliente[i].HoraInicio;
                                        Detalle.HoraFin = pAtencionCliente.DetalleAtencionCliente[i].HoraFin;
                                        Detalle.Estatus = pAtencionCliente.DetalleAtencionCliente[i].Estatus;
                                        bd.SaveChanges();
                                    }
                                }

                            }
                        }
                    }
                }
                if (bandera)
                {
                    bd.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo InsertarAtencionCliente", ex);
            }

        }



        public cHorarioAtencion horarioDeAtencion()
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
                writer.WriteLine("Entrando en adMestro.cs horarioDeAtencion()" + ". Date :" + DateTime.Now.ToString());
                writer.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                writer.WriteLine("Date :" + DateTime.Now.ToString());
                writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
            }

            try
            {
                string sql = string.Format("[Horario].[HorarioAtencionBuscar]");
                cHorarioAtencion HorarioATencion = bd.Database.SqlQuery<cHorarioAtencion>(sql).FirstOrDefault();
                if (HorarioATencion != null)
                {
                    HorarioATencion.AtencionCliente = bd.AtencionCliente.Find(HorarioATencion.Cod_HorarioAtencioncliente);
                }
                return HorarioATencion;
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
                    writer.WriteLine("Exception adMestro.cs horarioDeAtencion()" + ". Date :" + DateTime.Now.ToString());
                    writer.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                    writer.WriteLine("Message :" + error);
                    writer.WriteLine(Environment.NewLine + "-----------------------------------------------------------------------------" + Environment.NewLine);
                }

                throw new Exception("Error en el metodo horarioDeAtencion", exe);
            }
        }
        #endregion

        #region zonas


        /// <summary>
        /// @Autor:Yusmary Serrano
        /// @Version:1.0 
        /// @Fecha Creación: 09/02/2018
        /// @Descripción: inserta una zona(municipio)
        /// </summary>
        /// <returns>bool</returns>
        public int InsertarModificarZonas(cSubDivisionTerritorial Pzonas)
        {
            try
            {
                if (Pzonas.Cod_SubDivisionTerritorial == 0)
                {
                    cSubDivisionTerritorial zona = bd.Zonas.Where(x => x.Descripcion == Pzonas.Descripcion).FirstOrDefault();
                    if (zona != null) {

                        return 0;
                    } else
                    {
                        bd.Database.ExecuteSqlCommand("[Maestro].[spSubDivisionTerritorialInsertar] {0}, {1},{2}", Pzonas.Descripcion, 0, Pzonas.Cod_Estatus);
                        return 1;

                    }


                }
                else
                {
                    cSubDivisionTerritorial SubDivisionTerritoria = bd.Zonas.Find(Pzonas.Cod_SubDivisionTerritorial);
                    SubDivisionTerritoria.Descripcion = Pzonas.Descripcion;
                    SubDivisionTerritoria.Cod_Estatus = Pzonas.Cod_Estatus;
                    bd.SaveChanges();
                    return 2;
                }

            }
            catch (Exception e)
            {
                return 3;
            }
        }
        public List<cSubDivisionTerritorial> ObtenerZonas()
        {
            List<cSubDivisionTerritorial> ListaZonas;


            ListaZonas = bd.Zonas.ToList();
            return ListaZonas;

        }
        /// <summary>
        /// @Autor:Yusmary Serrano
        /// @Version:1.0 
        /// @Fecha Creación: 09/02/2018
        /// @Descripción: busca las zonas activas y con localidades asociadas
        /// </summary>
        /// <returns>lista de zonas activas/returns>
        public List<cSubDivisionTerritorial> ListaZonasConLocalidades()
        {

            string sql = string.Format("[Maestro].[spSubDivisionTerritorialBuscarRelacionadas] ");
            List<cSubDivisionTerritorial> consultazonaslocalidades = bd.Database.SqlQuery<cSubDivisionTerritorial>(sql).ToList();



            return consultazonaslocalidades;

        }
        /// <summary>
        /// @Autor:Yusmary Serrano
        /// @Version:1.0 
        /// @Fecha Creación: 09/02/2018
        /// @Descripción: busca las zonas segun filtros de busquedas
        /// </summary>
        /// <returns>lista de zonas activas/returns>
        public List<cSubDivisionTerritorial> ListaZonasactivas()
        {
            List<cSubDivisionTerritorial> activas;


            activas = bd.Zonas.Where(x => x.Cod_Estatus == 1).ToList();
            return activas;

        }
        public cSubDivisionTerritorial ObtenerZonaEspecifica(int Pzonas) {

            string sql = string.Format("[Maestro].[spSubDivisionTerritorialBuscar] {0}", Pzonas);
            cSubDivisionTerritorial PedidoConsulta = bd.Database.SqlQuery<cSubDivisionTerritorial>(sql).FirstOrDefault();
            return PedidoConsulta;
        }




        #endregion

        #region Localidades

        public int InsertarModificarLocalidades(cLocalidades Plocalidades)
        {
            try
            {
                if (Plocalidades.Cod_Localidad == 0)
                {
                    cLocalidades localidad = bd.Localidades.Where(x => x.descripcion == Plocalidades.descripcion && x.Cod_SubDivisionTerritorial== Plocalidades.Cod_SubDivisionTerritorial).FirstOrDefault();
                    if (localidad != null) {

                        return 0;
                    } else
                    {
                        bd.Database.ExecuteSqlCommand("[Maestro].[spLocalidadesInsertar] {0}, {1},{2}", Plocalidades.Cod_SubDivisionTerritorial, Plocalidades.Cod_Estatus, Plocalidades.descripcion);

                        return 1;

                    }


                }
                else
                {
                    cLocalidades localidades = bd.Localidades.Find(Plocalidades.Cod_Localidad);
                    localidades.descripcion = Plocalidades.descripcion;
                    localidades.Cod_Estatus = Plocalidades.Cod_Estatus;
                    bd.SaveChanges();
                    return 2;
                }

            }
            catch (Exception e)
            {
                return 3;
            }
        }



    



        
        /// <summary>
        /// @Autor:Yusmary Serrano
        /// @Version:1.0 
        /// @Fecha Creación: 09/02/2018
        /// @Descripción: 
        /// <returns>lista de zonas activas/returns>
        public List<cLocalidades> ListaLocalidadesactivas()
        {
            List<cLocalidades> activas;


            activas = bd.Localidades.ToList();
            return activas;

        }

        /// <summary>
        /// @Autor:Yusmary Serrano
        /// @Version:1.0 
        /// @Fecha Creación: 09/02/2018
        /// @Descripción: busca las zonas segun filtros de busquedas
        /// </summary>
        /// <returns>lista de zonas activas/returns>
        public List<cLocalidades> ListaActivaLocalidades()
        {
            List<cLocalidades> Listactivas = bd.Localidades.Where(x => x.Cod_Estatus == 1).ToList();
            return Listactivas;

        }
        /// <summary>
        /// @Autor:Yusmary Serrano
        /// @Version:1.0 
        /// @Fecha Creación: 09/02/2018
        /// @Descripción: busca 
        /// </summary>
        /// <returns>/returns>
        public cLocalidades ObtenerLocalidadEspecifica(int pCod_Localidad)
        {

            string sql = string.Format("[Maestro].[spLocalidadesBuscar] {0}", pCod_Localidad);
            cLocalidades localidadConsulta = bd.Database.SqlQuery<cLocalidades>(sql).FirstOrDefault();
            return localidadConsulta;
        }

       
        /// <summary>
        /// @Autor:Yusmary Serrano
        /// @Version:1.0 
        /// @Fecha Creación: 09/02/2018
        /// @Descripción: busca las localidades  segun filtros de busquedas
        /// </summary>
        /// <returns>lista de de localidades/returns>
        public List<cLocalidades> ObtenerListaLocalidades(int pIdZona)
        {
            List<cLocalidades> listaLocalidades = bd.Localidades.Where(x=> x.Cod_SubDivisionTerritorial == pIdZona).ToList();
            return listaLocalidades;

        }
        #endregion




        public cLlaves ObtenerLlaves(int pAmbiente, int pEstatus)
        {
            try
            {
                cLlaves llaves = bd.Database.SqlQuery<cLlaves>("[Inventario].[spConsultarLlaves]   {0}, {1}", pAmbiente, pEstatus).FirstOrDefault();


                return llaves;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en el metodo ObtenerLlaves", ex);
            }
        }

        public bool InsertarEnvioInstaPago(cInstaPago pInstaPago)
        {
            try
            {
                string sql = string.Format("[Inventario].[spInsertarEnvioPagoInstaPago] {0},'{1}','{2}',{3},'{4}','{5}','{6}',{7},'{8}','{9}','{10}','{11}','{12}'"
                   , pInstaPago.Cod_Pedido, pInstaPago.Cod_LlaveGenerada, pInstaPago.Cod_LlaveCompartida, pInstaPago.Monto, pInstaPago.NumeroTarjeta, pInstaPago.Cedula, pInstaPago.Titular, pInstaPago.EstatusTransaccion, pInstaPago.DireccionIpCliente, null, null, null, null);
                bd.Database.ExecuteSqlCommand(sql);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool InsertarInstaPagoRS(cInstaPagoRS pInstaPagoRS)
        {
            try
            {
                var procesado = pInstaPagoRS.Procesado ? 1 : 0;
                var diferida = pInstaPagoRS.TransaccionDiferida ? 1 : 0;
                string sql = string.Format("[Inventario].[spInsertarInstaPagoRS] {0},{1},'{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}',{11},'{12}',{13}"
                   , pInstaPagoRS.Cod_Pedido, procesado, pInstaPagoRS.Respuesta, pInstaPagoRS.CodigoPago, pInstaPagoRS.CodigoRespuestaPago, pInstaPagoRS.Referencia, pInstaPagoRS.Voucher, pInstaPagoRS.NumeroIdentificadorBancario, pInstaPagoRS.AprobacionBancaria, pInstaPagoRS.Lote, pInstaPagoRS.CodigoRespuestaTransaccion, diferida, string.Format("{0:yyyy-MM-dd HH:mm:ss}", pInstaPagoRS.Fecha), pInstaPagoRS.Monto);
                bd.Database.ExecuteSqlCommand(sql);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public cPedido BuscarPedidoVoucher(int pVoucher)
        {
            try
            {
                cPedido pedido = bd.Database.SqlQuery<cPedido>("[Inventario].[spBuscarPedidoVoucher] {0}", pVoucher).FirstOrDefault();
                return pedido;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }

}
