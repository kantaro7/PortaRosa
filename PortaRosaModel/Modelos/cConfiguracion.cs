using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortaRosaModel
{
    /// <summary>
    /// @Autor: Yusmary Serrano
    /// @Fecha Creacion: 17/03/2017
    /// @Descripción: Modelo de Clases cConfiguracion (Configuracion de Envio)
    /// </summary>
    /// <param name=""></param>
    /// <returns></returns>
    [Table("Configuracion", Schema = "Maestro")]
   public class cConfiguracion
    {
        [Key]
        public long Cod_Configuracion { get; set; }
        //[Range(typeof(decimal), "1", "9999999999999999.99")]
        [Required(ErrorMessage = "El campo costo del envío es obligatorio")]
        [Display(Name = "Costo del envío en Bolívares S.")]
        public decimal Valor { get; set; }
        //[Range(1, 99)]
        [Required(ErrorMessage = "Cantidad de productos por envío es obligatorio")]
        [Display(Name = "Cantidad de productos por envío")]
        public int Variable { get; set; }

        public long Cod_Agrupacion { get; set; }
        [ForeignKey("Cod_Agrupacion")]
        public virtual cAgrupacion Agrupacion { get; set; }    

    }
}
