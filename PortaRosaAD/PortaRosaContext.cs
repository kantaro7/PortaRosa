using PortaRosaModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortaRosaModel
{
    public class PortaRosaContext : DbContext
    {
        public PortaRosaContext() : base("PortaRosaContext") { }


        #region Maestros
        public DbSet<cEmpresa> Empresa { get; set; }

        public DbSet<cEstatus> Estatus { get; set; }

        public DbSet<cImpuesto> Impuesto { get; set; }

        public DbSet<cConfiguracion> Configuracion { get; set; }
        #endregion

        #region Seguridad
        public DbSet<cAccion> Accion { get; set; }

        public DbSet<cModulo> Modulo { get; set; }

        public DbSet<cRoles> Roles { get; set; }

        public DbSet<cPermiso> Permiso { get; set; }
        public DbSet<cUsuario> Usuario { get; set; }
      

        #endregion

        #region Productos 
        public DbSet<cProductos> Productos { get; set; }
        public DbSet<cProductosxIngredientes> ProductosxIngredientes { get; set; }
        public DbSet<cProductosxPatrones> ProductosxPatrones { get; set; }

        #endregion

        #region Ingredientes
        public DbSet<cIngredientes> Ingrediente { get; set; }
        public DbSet<cIngredientesxPatrones> IngredientexPatron { get; set; }
        #endregion

        #region Patrones
        public DbSet<cPatrones> Patron { get; set; }
        public DbSet<cUnidadesMedidas> UnidadMedida { get; set; }

        #endregion

        #region EstatusPedidos
        public DbSet<cEstatusPedidos> EstatusPedidos { get; set; }
        #endregion

        #region Cliente
        public DbSet<cCliente> Cliente { get; set; }
        #endregion

        #region PedidoDetalle
        public DbSet<cPedidoDetalle> PedidoDetalles { get; set; }
        #endregion

        #region Pedido
        public DbSet<cPedido> Pedido{ get; set; }
        #endregion

        #region PedidosDetallesAdicionales
        public DbSet<cPedidosDetallesAdicionales> PedidosDetallesAdicionales { get; set; }
        #endregion
        
        #region ActualizacionesPedidos
        public DbSet<cActualizacionesPedidos> ActualizacionesPedidos { get; set; }
        #endregion

        #region Direccion
        public DbSet<cDireccion> Direccion { get; set; }
        #endregion

        #region PedidoTemporal
        public DbSet<cPedidoTemporal> PedidoTemporal { get; set; }
        #endregion

        #region PedidoDetallesTemporal
        public DbSet<cPedidoDetallesTemporal> PedidoDetallesTemporal { get; set; }
        #endregion

        #region RecuperacionClave
        public DbSet<cRecuperacionClave> RecuperacionClave{ get; set; }
        #endregion

        #region PedidoDetallesAdicionalesTemporal
        public DbSet<cPedidoDetallesAdicionalesTemporal> PedidoDetallesAdicionalTemporal { get; set; }
        #endregion

        #region PedidosDetalleIngredienteTemporal
        public DbSet<cPedidosDetalleIngredienteTemporal> PedidosDetalleIngredienteTemporal { get; set; }
        #endregion

        #region Voucher
        public DbSet<cVoucher> Voucher { get; set; }
        #endregion

        #region Horario
        public DbSet<cDia> Dia { get; set; }
        public DbSet<cAtencionCliente> AtencionCliente { get; set; }
        public DbSet<cDetalleAtencionCliente> DetalleAtencionCliente { get; set; }
        #endregion

        #region Empaque
        public DbSet<cEmpaque> Empaque { get; set; }
        #endregion

        #region zonas
        public DbSet<cSubDivisionTerritorial> Zonas { get; set; }
        #endregion
        #region Localidades
        public DbSet<cLocalidades> Localidades { get; set; }
        #endregion

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }
    }
}
