using Newtonsoft.Json;
using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortaRosaApp.Models
{
    public class ConfiguracionViewModel
    {
        _SVPortaRosaWeb.PortaRosaWebClient _SvPortaRosa = new _SVPortaRosaWeb.PortaRosaWebClient();

        public cConfiguracion ObtenerEnvio()
        {
            return JsonConvert.DeserializeObject<cConfiguracion>(_SvPortaRosa.ObtenerEnvio());
        }

        public cMensajes ModificarEnvio(cConfiguracion pConfiguracion)
        {
            cMensajes mensaje = new cMensajes();

            mensaje.OperacionSatisfactoria = _SvPortaRosa.ModificarEnvio(pConfiguracion);
            if (mensaje.OperacionSatisfactoria)
                mensaje.Mensaje = "Datos Modificados";
            else
                mensaje.Mensaje = "Hubo un error al intentar Modificar los datos";

            return mensaje;
        }

        #region Patrones

        public List<cPatrones> ListaPatrones()
        {
            List<cPatrones> ListaPatron = JsonConvert.DeserializeObject<List<cPatrones>>(_SvPortaRosa.ObtenerPatrones());
            return ListaPatron;
        }

        #endregion


        #region Empaque


        public cMensajes ValidarEmpaques(List<cEmpaque> pListaEmpaque)
        {
            cMensajes Mensaje = new cMensajes();
            Mensaje.OperacionSatisfactoria = true;
            foreach (var item in pListaEmpaque)
            {
                if ((item.Descripcion == null) || (item.Descripcion.Trim() == ""))
                {
                    Mensaje.OperacionSatisfactoria = false;
                    Mensaje.Mensaje = "Debe ingresar todas las descripciones";
                    return Mensaje;
                }

                if ((item.Costo == null) || (item.Costo <= 0))
                {
                    Mensaje.OperacionSatisfactoria = false;
                    Mensaje.Mensaje = "Debe ingresar precios mayores a 0";
                    return Mensaje;

                }

                if ((item.Medidas != null) || (item.Medidas.Trim() != ""))
                {
                    int numDefault = 1;
                    bool res = int.TryParse(item.Medidas, out numDefault);
                    if (!res)
                    {
                        Mensaje.OperacionSatisfactoria = false;
                        Mensaje.Mensaje = "Las medidas deben ser numéricas";
                        return Mensaje;
                    }
                    else
                    {
                        if (Convert.ToDecimal(item.Medidas) <= 0)
                        {
                            Mensaje.OperacionSatisfactoria = false;
                            Mensaje.Mensaje = "Las medidas deben ser mayores a 0";
                            return Mensaje;
                        }
                    }
                }
                else
                {
                    Mensaje.OperacionSatisfactoria = false;
                    Mensaje.Mensaje = "Debe ingresar todas las medidas";
                    return Mensaje;
                }
            }
            return Mensaje;

        }


        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 20/03/2017
        /// @Descripción: Método que inserta o modifica una lista de empaque según los patrones activos.
        /// /// </summary>
        /// <param name="pCod_Empaque"></param>
        /// <returns>Lista de empaques</returns>
        public cMensajes AddEmpaques(List<cEmpaque> pListaEmpaque)
        {
            cMensajes mensaje = ValidarEmpaques(pListaEmpaque);
            if (mensaje.OperacionSatisfactoria)
            {
                mensaje.OperacionSatisfactoria = _SvPortaRosa.InsertarEmpaque(pListaEmpaque.ToArray());
                if (mensaje.OperacionSatisfactoria)
                    mensaje.Mensaje = "Empaque(s) actualizados exitosamente";
            }
            return mensaje;
        }

        /// <summary>
        /// @Autor:  Delvalle Marcano
        /// @Fecha Creacion: 20/03/2017
        /// @Descripción: Método que devuelve una lista de empaque según los patrones activos.
        /// /// </summary>
        /// <returns>Lista de empaques</returns>
        public List<cEmpaque> ObtenerEmpaque()
        {
            List<cEmpaque> ListaEmpaque = JsonConvert.DeserializeObject<List<cEmpaque>>(_SvPortaRosa.ObtenerListaEmpaques());
            List<cPatrones> ListaPatron = ListaPatrones().Where(x => x.Cod_Estatus == (int)cEstatus.ESTATUS.ACTIVO).OrderBy(x => x.Descripcion).ToList();
            List<cEmpaque> ListaEmpaqueAux = new List<cEmpaque>();
            if (ListaPatron != null)
            {
                foreach (var itemPatron in ListaPatron)
                {
                    cEmpaque Empaque = new cEmpaque();
                    Empaque.Cod_Patron = (int)itemPatron.Cod_Patron;
                    Empaque.Patron = itemPatron;
                    if (ListaEmpaque != null)
                    {
                        foreach (var itemEmpaque in ListaEmpaque)
                        {
                            if (itemEmpaque.Cod_Patron == itemPatron.Cod_Patron)
                            {
                                Empaque.Cod_Empaque = itemEmpaque.Cod_Empaque;
                                Empaque.Descripcion = itemEmpaque.Descripcion;
                                Empaque.Costo = itemEmpaque.Costo;
                                Empaque.Medidas = itemEmpaque.Medidas;
                            }
                        }
                    }
                    ListaEmpaqueAux.Add(Empaque);
                }
            }
            // }
            return ListaEmpaqueAux;
        }

        #endregion

        #region Horario
        public List<cAtencionCliente> ObtenerListaAtencionCliente()
        {
            return JsonConvert.DeserializeObject<List<cAtencionCliente>>(_SvPortaRosa.ObtenerListaAtencionCliente());           
        }

        public cAtencionCliente ObtenerHorario(long pCod_HorarioAtencionCliente)
        {
            var Horario = JsonConvert.DeserializeObject<cAtencionCliente>(_SvPortaRosa.ObtenerHorario(pCod_HorarioAtencionCliente));
            return Horario;
        }



        public cMensajes ValidarRegistroFechasATencionCliente(cAtencionCliente pAtencionCliente)
        {
            cMensajes mensaje = new cMensajes();
            mensaje.OperacionSatisfactoria = false;
            mensaje.Mensaje = " No se encuentra configurado el horario";
            List<int> diasLaborables = new List<int>();
            var cantidadRegistro = 0;

            if (pAtencionCliente.DetalleAtencionCliente != null && pAtencionCliente.DetalleAtencionCliente.Count() > 0)
            {
                mensaje.OperacionSatisfactoria = true;
                /*Validar que al menos haya un registro*/
                foreach (var detalle in pAtencionCliente.DetalleAtencionCliente)
                {
                    if (detalle.HoraInicioString != null && detalle.HoraFinString != null)
                    {
                        cantidadRegistro++;
                    }
                }
                if (cantidadRegistro == 0)
                {
                    mensaje.OperacionSatisfactoria = false;
                    mensaje.Mensaje = " Debe configurar al menos un día de la semana";
                    return mensaje;
                }
                else
                {
                    var contador = 1;
                    foreach (var detalle in pAtencionCliente.DetalleAtencionCliente)
                    {
                        /*Que al tanto hora inicio como fin esten llenos*/
                        if ((detalle.HoraInicioString != null && detalle.HoraFinString == null) || (detalle.HoraInicioString == null && detalle.HoraFinString != null))
                        {
                            mensaje.OperacionSatisfactoria = false;
                            mensaje.Mensaje = " Debe configurar tanto hora entrada como hora de salida en los días laborables";
                            return mensaje;
                        }
                        else
                        {
                            /*Que al tanto hora fin sera mayor a la hora de inicio*/
                            if (detalle.HoraInicioString != null && detalle.HoraFinString != null)
                            {
                                string[] ListaHI;
                                string[] ListaMI;
                                int Hi = 0;
                                int Mi = 0;
                                if (detalle.HoraInicioString == "12:00 PM" || detalle.HoraInicioString == "12:30 PM")
                                {
                                    ListaHI = detalle.HoraInicioString.Split(':');
                                    ListaMI = ListaHI[1].Split(' ');
                                    Hi = int.Parse(ListaHI[0]);
                                    Mi = int.Parse(ListaMI[0]);
                                }
                                else
                                {
                                    ListaHI = detalle.HoraInicioString.Split(':');
                                    ListaMI = ListaHI[1].Split(' ');
                                    Hi = int.Parse(ListaHI[0]) + ((ListaMI[1] == "PM" ? 12 : 0));
                                    Mi = int.Parse(ListaMI[0]);
                                }
                                string[] ListaHF;
                                string[] ListaMF;
                                int Hf = 0;
                                int Mf = 0;
                                if (detalle.HoraFinString == "12:00 AM" || detalle.HoraFinString == "12:30 AM")
                                {
                                    ListaHF = detalle.HoraFinString.Split(':');
                                    ListaMF = ListaHF[1].Split(' ');
                                    Hf = int.Parse(ListaHF[0]) - 12;
                                    Mf = int.Parse(ListaMF[0]);
                                }


                                else
                                {
                                    if (detalle.HoraFinString == "12:00 PM" || detalle.HoraFinString == "12:30 PM")
                                    {
                                        ListaHF = detalle.HoraFinString.Split(':');
                                        ListaMF = ListaHF[1].Split(' ');
                                        Hf = int.Parse(ListaHF[0]);
                                        Mf = int.Parse(ListaMF[0]);
                                    }
                                    else
                                    {


                                        ListaHF = detalle.HoraFinString.Split(':');
                                        ListaMF = ListaHF[1].Split(' ');
                                        Hf = int.Parse(ListaHF[0]) + ((ListaMF[1] == "PM" ? 12 : 0));
                                        Mf = int.Parse(ListaMF[0]);
                                    }
                                }


                                DateTime fecha = DateTime.Now;
                                DateTime fechaInicio = new DateTime(fecha.Year, fecha.Month, fecha.Day, Hi, Mi, 0);
                                detalle.HoraInicio = fechaInicio;
                                DateTime fechaFin = new DateTime(fecha.Year, fecha.Month, fecha.Day, Hf, Mf, 0);
                                detalle.HoraFin = fechaFin;

                                if ((fechaInicio > fechaFin || fechaInicio == fechaFin) && detalle.HoraFinString == "12:00 AM" || detalle.HoraFinString == "12:30 AM")

                                {
                                        mensaje.OperacionSatisfactoria = false;
                                        mensaje.Mensaje = " La hora de inicio debe ser menor a la hora fin";
                                        return mensaje;
                                                                
                                }

                                /*Validar dias consecutivos libres */
                                diasLaborables.Add(1);

                            }
                            else
                            {
                                diasLaborables.Add(0);
                            }

                        }

                      
                    }

                }

                //ESTO ES TRUE, HASTA QUE ESTE TOTALMENTE VALIDADO
                mensaje.OperacionSatisfactoria = true;
            }

            return mensaje;
        }


        public cAtencionCliente AgregarFecha(cAtencionCliente pAtencionCliente)
        {
            if (pAtencionCliente.DetalleAtencionCliente != null && pAtencionCliente.DetalleAtencionCliente.Count() > 0)
            {
                foreach (var detalle in pAtencionCliente.DetalleAtencionCliente)
                {
                    if (detalle.HoraInicioString != null && detalle.HoraFinString != null)
                    {
                        //var ListaHI = detalle.HoraInicioString.Split(':');
                        //var ListaMI = ListaHI[1].Split(' ');
                        //int Hi = int.Parse(ListaHI[0]) + ((ListaMI[1] == "PM" ? 12 : 0));
                        //int Mi = int.Parse(ListaMI[0]);

                        //var ListaHF = detalle.HoraFinString.Split(':');
                        //var ListaMF = ListaHF[1].Split(' ');
                        //int Hf = int.Parse(ListaHF[0]) + ((ListaMF[1] == "PM" ? 12 : 0));
                        //int Mf = int.Parse(ListaMF[0]);
                        string[] ListaHI;
                        string[] ListaMI;
                        int Hi = 0;
                        int Mi = 0;
                        if (detalle.HoraInicioString == "12:00 PM" || detalle.HoraInicioString == "12:30 PM")
                        {
                            ListaHI = detalle.HoraInicioString.Split(':');
                            ListaMI = ListaHI[1].Split(' ');
                            Hi = int.Parse(ListaHI[0]);
                            Mi = int.Parse(ListaMI[0]);
                        }
                        else
                        {
                            ListaHI = detalle.HoraInicioString.Split(':');
                            ListaMI = ListaHI[1].Split(' ');
                            Hi = int.Parse(ListaHI[0]) + ((ListaMI[1] == "PM" ? 12 : 0));
                            Mi = int.Parse(ListaMI[0]);
                        }
                        string[] ListaHF;
                        string[] ListaMF;
                        int Hf = 0;
                        int Mf = 0;
                        //if (detalle.HoraFinString == "12:00 AM" || detalle.HoraFinString == "12:30 AM")
                        //{
                        //    ListaHF = detalle.HoraFinString.Split(':');
                        //    ListaMF = ListaHF[1].Split(' ');
                        //    Hf = int.Parse(ListaHF[0]) - 12;
                        //    Mf = int.Parse(ListaMF[0]);
                        //}
                        //else
                        //{
                        //    ListaHF = detalle.HoraFinString.Split(':');
                        //    ListaMF = ListaHF[1].Split(' ');
                        //    Hf = int.Parse(ListaHF[0]) + ((ListaMF[1] == "PM" ? 12 : 0));
                        //    Mf = int.Parse(ListaMF[0]);
                        //}




                        if (detalle.HoraFinString == "12:00 AM" || detalle.HoraFinString == "12:30 AM")
                        {
                            ListaHF = detalle.HoraFinString.Split(':');
                            ListaMF = ListaHF[1].Split(' ');
                            Hf = int.Parse(ListaHF[0]) - 12;
                            Mf = int.Parse(ListaMF[0]);
                        }


                        else
                        {
                            if (detalle.HoraFinString == "12:00 PM" || detalle.HoraFinString == "12:30 PM")
                            {
                                ListaHF = detalle.HoraFinString.Split(':');
                                ListaMF = ListaHF[1].Split(' ');
                                Hf = int.Parse(ListaHF[0]);
                                Mf = int.Parse(ListaMF[0]);
                            }
                            else
                            {


                                ListaHF = detalle.HoraFinString.Split(':');
                                ListaMF = ListaHF[1].Split(' ');
                                Hf = int.Parse(ListaHF[0]) + ((ListaMF[1] == "PM" ? 12 : 0));
                                Mf = int.Parse(ListaMF[0]);
                            }
                        }

                        DateTime fecha = DateTime.Now;
                        DateTime fechaInicio = new DateTime(fecha.Year, fecha.Month, fecha.Day, Hi, Mi, 0);
                        detalle.HoraInicio = fechaInicio;
                        DateTime fechaFin = new DateTime(fecha.Year, fecha.Month, fecha.Day, Hf, Mf, 0);
                        detalle.HoraFin = fechaFin;
                    }
                }
            }
            return pAtencionCliente;
        }

        public cMensajes MensajeHorario(cAtencionCliente pAtencionCliente)
        {
            cMensajes mensaje = new cMensajes();
            mensaje.OperacionSatisfactoria = true;
            var horario = "";  //variable que arma el mensaje
            var horaInicio = ""; //varia que almacenara el  hora de inicio
            var horaFin = ""; // variable que almacenara la hora fin
            var Actual = 0; // Registro actual 
            var bandera = true; //Permitira escribir en el horario, 
            var primera = true; //Saber si es la primera vez que escribo en el horario.


            if (pAtencionCliente.DetalleAtencionCliente != null && pAtencionCliente.DetalleAtencionCliente.Count() > 0)
            {
                //Recorreremos el registro con los 7 dias
                for (int i = 0; i < pAtencionCliente.DetalleAtencionCliente.Count(); i++)
                {
                    if (pAtencionCliente.DetalleAtencionCliente[i].HoraInicioString != null && pAtencionCliente.DetalleAtencionCliente[i].HoraFinString != null)
                    {
                        /*
                         Ingresa por primera vez para colocar el dia que INICIA
                         Cambia la hora de inicio y fin
                         seleciona el registro actual
                         coloca la bandera en falso.
                         */
                        if (bandera)
                        {
                            horaInicio = pAtencionCliente.DetalleAtencionCliente[i].HoraInicioString;
                            horaFin = pAtencionCliente.DetalleAtencionCliente[i].HoraFinString;
                            horario += pAtencionCliente.DetalleAtencionCliente[i].Dia.Descripcion;
                            Actual = i;
                            bandera = false;
                        }

                        //Corremos el registro a partir de i + 1 para saber el dia FINAL de ese nuevo registro
                        for (int j = i + 1; j < pAtencionCliente.DetalleAtencionCliente.Count(); j++)
                        {

                            if (horaInicio != pAtencionCliente.DetalleAtencionCliente[j].HoraInicioString || horaFin != pAtencionCliente.DetalleAtencionCliente[j].HoraFinString)
                            {
                                //Si es la primera vez nos quedamos en la posicion i+1  = j
                                if (primera)
                                {
                                    i = j;
                                }
                                else  //sino restamos 1 para irnos el dia enterior, como si fuese LUNES A  VIERNES - 1 = JUEVES
                                {
                                    i = j - 1;
                                }
                                bandera = false;
                                break;
                            }
                            else
                            {
                                //Si llegamos al ultimo registro, nos posicionamos en el
                                if (j == pAtencionCliente.DetalleAtencionCliente.Count() - 1)
                                    i = j;
                            }
                        }
                        if (!bandera)
                        {
                            //se arma el horario al final   " - DIA: HORA - HORA"
                            var concatenacion = string.Empty;
                            if (i > 1 && !primera)
                                if (i == pAtencionCliente.DetalleAtencionCliente.Count() - 1)
                                    concatenacion = Actual != i ? " - " + pAtencionCliente.DetalleAtencionCliente[i].Dia.Descripcion : "";
                                else
                                    concatenacion = Actual != i ? " - " + pAtencionCliente.DetalleAtencionCliente[i].Dia.Descripcion : "";
                            else
                                if (i > 1 && primera)
                                if (i == pAtencionCliente.DetalleAtencionCliente.Count() - 1)
                                    concatenacion = Actual != i ? " - " + pAtencionCliente.DetalleAtencionCliente[i].Dia.Descripcion : "";
                                else
                                    if (Actual == (i - 1))
                                    concatenacion = "";
                                else
                                    concatenacion = Actual != i ? " - " + pAtencionCliente.DetalleAtencionCliente[i - 1].Dia.Descripcion : "";
                            else
                                concatenacion = "";
                            // var concatenacion = pAtencionCliente.DetalleAtencionCliente[Actual].Cod_Dia != pAtencionCliente.DetalleAtencionCliente[i - 1].Cod_Dia ? " - " + pAtencionCliente.DetalleAtencionCliente[i - 1].Dia.Descripcion : "";
                            horario += concatenacion + ": " + horaInicio + " a " + horaFin + Environment.NewLine;
                            horaInicio = pAtencionCliente.DetalleAtencionCliente[i].HoraInicioString;
                            horaFin = pAtencionCliente.DetalleAtencionCliente[i].HoraFinString;
                            bandera = true;
                            if (primera)
                            {
                                primera = false;
                                if (i < pAtencionCliente.DetalleAtencionCliente.Count() - 1)
                                    i--;
                            }
                        }
                    }
                }

            }
            mensaje.Mensaje = horario;
            return mensaje;
        }



        public cMensajes InsertarHorario(cAtencionCliente pAtencionCliente)
        {
            cMensajes mensaje = ValidarRegistroFechasATencionCliente(pAtencionCliente);
            cMensajes HORARIO = MensajeHorario(pAtencionCliente);

            if (mensaje.OperacionSatisfactoria)
            {
                pAtencionCliente = AgregarFecha(pAtencionCliente);
                pAtencionCliente.MensajeAMostrar = HORARIO.Mensaje; //Aqui capturo el mensaje del horario
                if (mensaje.OperacionSatisfactoria)
                {
                    if (pAtencionCliente.Cod_HorarioAtencionCliente == null || pAtencionCliente.Cod_HorarioAtencionCliente == 0)
                    {
                        mensaje.OperacionSatisfactoria = _SvPortaRosa.InsertarAtencionCliente(pAtencionCliente);
                        if (mensaje.OperacionSatisfactoria)
                            mensaje.Mensaje = " Horario registrado exitosamente";
                        else
                            mensaje.Mensaje = " Error al intentar registrar el horario";
                    }
                    else
                    {
                        mensaje.OperacionSatisfactoria = _SvPortaRosa.ModificarAtencionCliente(pAtencionCliente);
                        if (mensaje.OperacionSatisfactoria)
                            mensaje.Mensaje = " Horario modificado exitosamente";
                        else
                            mensaje.Mensaje = " Error al intentar modificar el horario";
                    }
                }
            }
            return mensaje;
        }
        #endregion

        #region zonas
        /// <summary>
        /// @Autor:  Yusmary serrano
        /// @Fecha Creacion 02/02/2018
        /// @Descripción: Método que inserta o modifica una zona.
        /// /// </summary>
        /// <param name="Pzonas></param>
        /// <returns>zona modificada o true</returns>
        public int InsertarModificarZonas( cSubDivisionTerritorial Pzonas)
        {
            int resp = _SvPortaRosa.InsertarModificarZonas(Pzonas);

            return resp;
        }
        /// <summary>
        /// @Autor:  Yusmary serrano
        /// @Fecha Creacion 02/02/2018
        /// @Descripción: Método que devuelve un listado de las zonas.
        /// /// </summary>
        /// <param name="Pzonas></param>
        /// <returns>Lista de zonas</returns>

        public List<cSubDivisionTerritorial> ObtenerZonas()
        {

            return JsonConvert.DeserializeObject<List<cSubDivisionTerritorial>>(_SvPortaRosa.ObtenerZonas());
            
        }
        /// <summary>
        /// @Autor:  Yusmary serrano
        /// @Fecha Creacion 02/02/2018
        /// @Descripción: Método que devuelve una zona en especifico.
        /// /// </summary>
        /// <param name="Pzonas></param>
        /// <returns>una zona</returns>
        public cSubDivisionTerritorial ObtenerZonaEspecifica(int Pzonas)
        {
            return JsonConvert.DeserializeObject<cSubDivisionTerritorial>(_SvPortaRosa.ObtenerZonaEspecifica(Pzonas));
          
        }
        #endregion

        #region Localidades
      
        /// <summary>
        /// @Autor:  Yusmary serrano
        /// @Fecha Creacion 02/02/2018
        /// @Descripción: Método que inserta o modifica una localidad.
        /// /// </summary>
        /// <param name="Pzonas></param>
        /// <returns>zona modificada o true</returns>
        public int InsertarModificarLocalidades(cLocalidades Plocalidades)
        {
            int resp = _SvPortaRosa.InsertarModificarLocalidades(Plocalidades);          
            return resp;
        }




        /// <summary>
        /// @Autor:  Yusmary serrano
        /// @Fecha Creacion 02/02/2018
        /// @Descripción: Método que devuelve un listado de las zonas.
        /// /// </summary>
        /// <param name="Pzonas></param>
        /// <returns>Lista de zonas</returns>

        public List<cLocalidades> ObtenerLocalidades()
        {

            return JsonConvert.DeserializeObject<List<cLocalidades>>(_SvPortaRosa.ObtenerLocalidades());
           
        }

        /// <summary>
        /// @Autor:  Yusmary serrano
        /// @Fecha Creacion 02/02/2018
        /// @Descripción: Método que devuelve una localidad en especifico.
        /// /// </summary>
        /// <param name="Pzonas></param>
        /// <returns>una zona</returns>
        public cLocalidades ObtenerLocalidadEspecifica(int pCod_Localidad)
        {
            return JsonConvert.DeserializeObject<cLocalidades>(_SvPortaRosa.ObtenerLocalidadEspecifica(pCod_Localidad));

        }
        #endregion
    }
}