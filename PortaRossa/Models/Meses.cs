using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PortaRossa.Models
{
    public class Meses
    {
        public int IdMes { get; set; }
        public string Nombre { get; set; }


        public Meses(int IdMes, string Nombre)
        {
            this.IdMes = IdMes;
            this.Nombre = Nombre;
        }
    }
}