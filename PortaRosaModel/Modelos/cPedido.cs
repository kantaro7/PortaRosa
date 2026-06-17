using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// @Autor:  Engel Lopez
/// @Fecha Creacion: 23/09/2016
/// @Descripción: Modelo de Clases cPedido (Pedido)
/// </summary>

namespace PortaRosaModel
{
    [Table("Pedidos", Schema = "Inventario")]
    public class cPedido
    {
        [Key]
        [Column("Cod_Pedido")]
        public long Cod_Pedido { get; set; }

        public int? Cod_Cliente { get; set; } 
        [ForeignKey("Cod_Cliente")]
        public virtual cCliente Cliente { get; set; }

        [Display(Name = "Estatus pedido")]
        public int? Cod_EstatusPedidos { get; set; }
        [ForeignKey("Cod_EstatusPedidos")]
        public virtual cEstatusPedidos  EstatusPedidos { get; set; }

        [Display(Name = "Número voucher")]
        public int? NumeroVoucher { get; set; }

        [Display(Name = "Monto voucher")]
        public decimal? MontoVoucher { get; set; }

        [Display(Name = "Fecha voucher")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? FechaVoucher { get; set; }

        [Display(Name = "Número de factura")]
        public int? NumeroFactura { get; set; }
        
        [Display(Name = "Fecha compra")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? FechaCompra { get; set; }

        [Display(Name = "Fecha preparación")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? FechaPreparacion { get; set; }

        [Display(Name = "Fecha envio")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? FechaEnvio { get; set; }


        public int Cod_Direccion { get; set; }
        [Display(Name = "Costo envio")]
        public decimal CostoEnvio { get; set; }
        [Display(Name = "Costo Empaque")]
        public decimal CostoEmpaque { get; set; }       


        [NotMapped]
        public virtual List<cPedidoDetalle> DetallesPedido { get; set; }

        [NotMapped]
        public virtual List<cActualizacionesPedidos> ActualizacionesPedidos { get; set; }

        /*Este atributo (DetallesPedidoConsulta) sirve para obtener los valores desde el sp 
         [spConsultarPedidosDetalles] Para la vista detalles pedido en la pagina administrativa
         @Autor: Delvalle Marcano
         @Fecha: 07/10/2016 */
        [NotMapped]
        public virtual List<cPedidoDetallesConsulta> DetallesPedidoConsulta{ get; set; }
    }
}
