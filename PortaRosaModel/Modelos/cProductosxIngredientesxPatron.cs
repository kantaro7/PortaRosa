using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    /// <summary>
    /// @Autor: Delvalle Marcano
    /// @Fecha Creacion: 26/10/2016
    /// @Descripción: Clase que devuelve el sp [Inventario].[spConsultarProductosxIngredientesxPatron]
    /// </summary>
    public class cProductosxIngredientesxPatron
    {
        public int Cod_Producto { get; set; }

        public string Imagen { get; set; }

        public string Producto { get; set; }

        public string Ingredientes { get; set; }

        public string Patrones { get; set; }
    }
}
