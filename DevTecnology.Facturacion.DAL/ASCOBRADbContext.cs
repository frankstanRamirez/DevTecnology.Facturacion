using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.EN.CajaENs;
using DevTecnology.Facturacion.EN.CompraENs;
using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using DevTecnology.Facturacion.EN.InventarioENs;
using DevTecnology.Facturacion.EN.PedidoENs;
using DevTecnology.Facturacion.EN.PermisosENs;
using DevTecnology.Facturacion.EN.PreventaENs;
using DevTecnology.Facturacion.EN.ProveedorENs;
using DevTecnology.Facturacion.EN.Seguridad;
using DevTecnology.Facturacion.EN.VentaENs;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Reflection.Emit;
using Permiso = DevTecnology.Facturacion.EN.Seguridad.Permiso;

namespace DevTecnology.Facturacion.DAL
{
    public partial class ASCOBRADbContext : DbContext
    {

        public ASCOBRADbContext(DbContextOptions<ASCOBRADbContext> options)
            : base(options)
        {

        }


        public DbSet<Bodega> Bodegas { get; set; }
        public DbSet<Inventario> Inventarios { get; set; }
        public DbSet<MovimientosInventario> MovimientoInventarios { get; set; }
        public DbSet<AjusteInventario> InventarioAjustes { get; set; }
        public DbSet<AjusteDetalle> AjusteDetalles { get; set; }
        public DbSet<ProductoUnidades> ProductoUnidades { get; set; }
        public DbSet<SubProducto> SubProductos { get; set; }
        public DbSet<UsuarioSucursal> UsuarioSucursales { get; set; }
        public DbSet<Sucursal> Sucursales { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Compra> Compras { get; set; }
        public DbSet<DetalleCompra> DetalleCompras { get; set; }
        public DbSet<Caja> Cajas { get; set; }
        public DbSet<TurnoCaja> CajaTurnos { get; set; }
        public DbSet<MovimientoCaja> MovimientoCajas { get; set; }
        public DbSet<ArqueoCaja> ArqueoCajas { get; set; }

        public DbSet<AjusteCaja> AjusteCajas { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<ClienteDireccion> ClienteDirecciones { get; set; }
        public DbSet<ClienteNegocioTelefono> ClienteNegocioTelefonos { get; set; }
        public DbSet<ClienteTelefono> ClienteTelefonos { get; set; }


        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Correlativo> Correlativos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetalleVentas { get; set; }

        public DbSet<Mesa> Mesas { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallePedidos { get; set; }
        public DbSet<PedidoVenta> PedidoVentas { get; set; }
        public DbSet<TrasladoBodega> TrasladoBodegas { get; set; }
        public DbSet<TrasladoBodegaDetalle> TrasladoBodegaDetalles { get; set; }
        public DbSet<MesaToken> MesaTokens { get; set; }
        public DbSet<Permiso> Permisos { get; set; }
        public DbSet<UsuarioPermiso> UsuarioPermisos { get; set; }

        public DbSet<Preventa> Preventas{ get; set; }
        public DbSet<PreventaDetalle> PreventaDetalles { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Write Fluent API configurations here           
            //Property Configurations

            modelBuilder.Entity<UsuarioPermiso>()
       .HasKey(up => new { up.IdUsuario, up.IdPermiso });


            modelBuilder.Entity<UsuarioPermiso>()
        .HasOne(up => up.Usuario)
        .WithMany(u => u.UsuarioPermisos)
        .HasForeignKey(up => up.IdUsuario);

            modelBuilder.Entity<UsuarioPermiso>()
                .HasOne(up => up.Permiso)
                .WithMany(p => p.UsuarioPermisos)
                .HasForeignKey(up => up.IdPermiso);

            // Rol como rol no tiene el id usuario significa que el usuario puede usar el mismo id del mismo 
            // registro varias entonces rol con usuario es de uno a muchos
            // Usuario en usuario esta el RolId eso significa que cada registro de un usuario
            // puede referencia a un rol entonce la relacion de usuario y rol de uno a uno
            modelBuilder.Entity<Usuario>().ToTable("usuarios");
            modelBuilder.Entity<Usuario>().HasKey(s => s.Id);
           

            modelBuilder.Entity<Usuario>()
                .Property(u => u.IdSucursal)
                .IsRequired(false);


            modelBuilder.Entity<Correlativo>().ToTable("correlativos");
            modelBuilder.Entity<Correlativo>().HasKey(s => s.Id);
            modelBuilder.Entity<Correlativo>()
                .Property(c => c.Id)
                .ValueGeneratedOnAdd();
            //Cliente
            modelBuilder.Entity<Cliente>().ToTable("clientes");
            modelBuilder.Entity<Cliente>().HasKey(s => s.Id);
            modelBuilder.Entity<Cliente>();


            modelBuilder.Entity<ClienteDireccion>().ToTable("clienteDirecciones");
            modelBuilder.Entity<ClienteDireccion>().HasKey(s => s.Id);
            modelBuilder.Entity<ClienteDireccion>()
            .HasOne(s => s.Cliente)
            .WithMany(g => g.ClienteDireccion)
            .HasForeignKey(s => s.IdCliente);


            modelBuilder.Entity<ClienteTelefono>().ToTable("clienteTelefonos");
            modelBuilder.Entity<ClienteTelefono>().HasKey(s => s.Id);
            modelBuilder.Entity<ClienteTelefono>()
            .HasOne(s => s.Cliente)
            .WithMany(g => g.ClienteTelefono)
            .HasForeignKey(s => s.IdCliente);


            //Bodega
            modelBuilder.Entity<TrasladoBodega>()
            .ToTable("traslado_bodega") // nombre exacto de la tabla en la DB
            .HasKey(t => t.Id);

            modelBuilder.Entity<TrasladoBodega>()
                .HasOne<Bodega>(t => t.BodegaOrigen)
                .WithMany()
                .HasForeignKey(t => t.IdBodegaOrigen)
                .OnDelete(DeleteBehavior.Restrict); // evita que borrar la bodega borre los traslados

            modelBuilder.Entity<TrasladoBodega>()
                .HasOne<Bodega>(t => t.BodegaDestino)
                .WithMany()
                .HasForeignKey(t => t.IdBodegaDestino)
                .OnDelete(DeleteBehavior.Restrict);

            // TrasladoBodega
            modelBuilder.Entity<TrasladoBodega>(entity =>
            {
                entity.ToTable("traslado_bodega");
                entity.HasKey(t => t.Id);

                entity.Property(t => t.Referencia).HasMaxLength(255);
                entity.Property(t => t.Motivo).HasMaxLength(255);
                entity.Property(t => t.Observaciones).HasColumnType("TEXT");
                entity.Property(t => t.FechaTraslado)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Relación con BodegaOrigen
                entity.HasOne(t => t.BodegaOrigen)
                      .WithMany()
                      .HasForeignKey(t => t.IdBodegaOrigen)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("fk_tb_bodega_origen");

                // Relación con BodegaDestino
                entity.HasOne(t => t.BodegaDestino)
                      .WithMany()
                      .HasForeignKey(t => t.IdBodegaDestino)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("fk_tb_bodega_destino");

                // Relación con Usuario
                entity.HasOne(t => t.Usuario)
                      .WithMany()
                      .HasForeignKey(t => t.IdUsuario)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("fk_tb_usuario");

                // Relación con detalles
                entity.HasMany(t => t.Detalles)
                      .WithOne(d => d.Traslado)
                      .HasForeignKey(d => d.IdTraslado)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("fk_tbd_traslado");
            });

            // TrasladoBodegaDetalle
            modelBuilder.Entity<TrasladoBodegaDetalle>(entity =>
            {
                entity.ToTable("traslado_bodega_detalle");
                entity.HasKey(d => d.Id);

                entity.Property(d => d.Cantidad).HasColumnType("decimal(10,2)");

                // Relación con Traslado
                entity.HasOne(d => d.Traslado)
                      .WithMany(t => t.Detalles)
                      .HasForeignKey(d => d.IdTraslado)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("fk_tbd_traslado");

                // Relación con Producto
                entity.HasOne(d => d.Producto)
                      .WithMany()
                      .HasForeignKey(d => d.IdProducto)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("fk_tbd_producto");
            });



            //Venta
            modelBuilder.Entity<Venta>()
            .HasOne(v => v.Cliente)
            .WithMany(c => c.Ventas)
            .HasForeignKey(v => v.IdCliente);

            modelBuilder.Entity<DetalleVenta>()
            .HasOne(d => d.Venta)
            .WithMany(v => v.DetalleVenta)
            .HasForeignKey(d => d.IdVenta)
            .HasPrincipalKey(v => v.Id);

            modelBuilder.Entity<DetalleVenta>()
            .HasOne(d => d.Producto)
            .WithMany(p => p.DetalleVentas)
            .HasForeignKey(d => d.IdProducto);

            modelBuilder.Entity<Bodega>()
           .HasOne(d => d.Sucursal)
           .WithMany(p => p.Bodegas)
           .HasForeignKey(d => d.IdSucursal);

            modelBuilder.Entity<SubProducto>()
            .HasOne(sp => sp.ProductoHijo)
            .WithMany()
            .HasForeignKey(sp => sp.IdProductoHijo);


            modelBuilder.Entity<ProductoUnidades>()
           .HasOne(pu => pu.Producto)
           .WithMany(p => p.ProductoUnidades)
           .HasForeignKey(pu => pu.IdProducto);

            modelBuilder.Entity<Inventario>()
            .HasOne(i => i.Producto)
            .WithMany()
            .HasForeignKey(i => i.IdProducto);

            modelBuilder.Entity<Inventario>()
                .HasOne(i => i.Bodega)
                .WithMany()
                .HasForeignKey(i => i.IdBodega);
            modelBuilder.Entity<Compra>()
            .HasOne(v => v.Proveedor)
            .WithMany(c => c.Compras)
            .HasForeignKey(v => v.IdProveedor);

            modelBuilder.Entity<DetalleCompra>()
            .HasOne(d => d.Compra)
            .WithMany(v => v.DetalleCompras)
            .HasForeignKey(d => d.IdCompra)
            .HasPrincipalKey(v => v.Id);

            modelBuilder.Entity<DetalleCompra>()
            .HasOne(d => d.Producto)
            .WithMany(p => p.DetalleCompras)
            .HasForeignKey(d => d.IdProducto);

            modelBuilder.Entity<Compra>()
            .HasOne(d => d.Sucursal)
            .WithMany(p => p.Compras)
            .HasForeignKey(d => d.IdSucursal);


            modelBuilder.Entity<ProductoUnidades>()
            .HasOne(p => p.UnidadMedida)
            .WithMany()
            .HasForeignKey(p => p.IdUniMedida);
            modelBuilder.Entity<MovimientosInventario>()
        .HasOne(m => m.Bodega)
        .WithMany()
        .HasForeignKey(m => m.IdBodega)
        .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MovimientosInventario>()
                .HasOne(m => m.Producto)
                .WithMany()
                .HasForeignKey(m => m.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pedido>()
       .HasOne(p => p.PedidoVenta)
       .WithOne(pv => pv.Pedido)
       .HasForeignKey<PedidoVenta>(pv => pv.IdPedido);

            modelBuilder.Entity<DetallePedido>()
             .HasOne(d => d.Pedido)
             .WithMany(v => v.Detalles)
             .HasForeignKey(d => d.IdPedido)
             .HasPrincipalKey(v => v.Id);


            modelBuilder.Entity<DetallePedido>()
           .HasOne(d => d.Producto)
           .WithMany(p => p.DetallePedidos)
           .HasForeignKey(d => d.IdProducto);

            modelBuilder.Entity<Pedido>()
             .HasOne(d => d.Mesa)
             .WithMany(p => p.Pedidos)
             .HasForeignKey(d => d.IdMesa);

            modelBuilder.Entity<MesaToken>()
            .HasOne(mt => mt.Mesa)
            .WithMany()
            .HasForeignKey(mt => mt.IdMesa);


            modelBuilder.Entity<Producto>()
        .HasOne(p => p.Categoria)
        .WithMany()
        .HasForeignKey(p => p.IdCategoria);

            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.HasKey(e => e.Id);


                entity.HasOne(d => d.Cliente)
                    .WithMany()
                    .HasForeignKey(d => d.IdCliente);

                entity.HasOne(d => d.Sucursal)
                    .WithMany()
                    .HasForeignKey(d => d.IdSucursal);

                entity.HasOne(d => d.Usuario)
                    .WithMany()
                    .HasForeignKey(d => d.IdUsuario);
            });
            OnModelCreatingFacturacionElectronica(modelBuilder);

            // AjusteInventario
            modelBuilder.Entity<AjusteInventario>()
                .ToTable("inventarioajustes")
                .HasKey(i => i.Id);
            modelBuilder.Entity<AjusteInventario>()
                .Property(i => i.Fecha)
                .IsRequired();
            modelBuilder.Entity<AjusteInventario>()
                .Property(i => i.IdSucursal)
                .IsRequired();
            modelBuilder.Entity<AjusteInventario>()
                .Property(i => i.IdUsuario)
                .IsRequired();

            //Relacion con usuario
            modelBuilder.Entity<AjusteInventario>()
                 .HasOne(a => a.Usuario)
                 .WithMany()
                 .HasForeignKey(a => a.IdUsuario)
                 .OnDelete(DeleteBehavior.Restrict)
                 .HasConstraintName("fk_ajuste_usuario");

            //Relacion con sucursal
            modelBuilder.Entity<AjusteInventario>()
                .HasOne(a => a.Sucursal)
                .WithMany()
                .HasForeignKey(a => a.IdSucursal)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ajuste_sucursal");
            // Relación con detalles
            modelBuilder.Entity<AjusteInventario>()
                .HasMany(i => i.AjusteDetalles)
                .WithOne(d => d.Ajuste)
                .HasForeignKey("IdAjuste")
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_ajusteinventario_ajustedetalle");

            // AjusteDetalleDTO
            modelBuilder.Entity<AjusteDetalle>()
                .ToTable("ajustedetalles")
                .HasKey(d => d.Id);
            modelBuilder.Entity<AjusteDetalle>()
                .Property(d => d.IdProducto)
                .IsRequired();
            modelBuilder.Entity<AjusteDetalle>()
                .Property(d => d.IdBodega)
                .IsRequired();
            modelBuilder.Entity<AjusteDetalle>()
                .Property(d => d.Cantidad)
                .HasColumnType("decimal(18,3)")
                .IsRequired();
            modelBuilder.Entity<AjusteDetalle>()
                .Property(d => d.Motivo)
                .HasMaxLength(100);
            modelBuilder.Entity<AjusteDetalle>()
                .Property(d => d.TipoAjuste)
                .IsRequired();

            // Relación con Producto
            modelBuilder.Entity<AjusteDetalle>()
                .HasOne(d => d.Producto)
                .WithMany()
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ajustedetalle_producto");

            // Relación con Bodega
            modelBuilder.Entity<AjusteDetalle>()
                .HasOne(d => d.Bodega)
                .WithMany()
                .HasForeignKey(d => d.IdBodega)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ajustedetalle_bodega");


            // ====================== MovimientosInventario ======================
            modelBuilder.Entity<MovimientosInventario>(entity =>
            {
                entity.ToTable("movimientoinventarios");
                entity.HasKey(m => m.Id);

                entity.Property(m => m.Cantidad)
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(m => m.Fecha)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP")
                      .IsRequired();

                entity.Property(m => m.Observaciones)
                      .HasMaxLength(255)
                      .IsRequired(false);

                entity.Property(m => m.Referencia)
                      .HasMaxLength(255)
                      .IsRequired(false);

                entity.Property(m => m.TipoMovimiento)
                      .HasColumnType("tinyint") // ya que es byte en C#
                      .IsRequired();

                entity.HasOne(m => m.Producto)
                      .WithMany()
                      .HasForeignKey(m => m.IdProducto)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("fk_movinv_producto");

                entity.HasOne(m => m.Bodega)
                      .WithMany()
                      .HasForeignKey(m => m.IdBodega)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("fk_movinv_bodega");

                modelBuilder.Entity<Permiso>().ToTable("permisos");
                modelBuilder.Entity<Permiso>().HasKey(p => p.Id);




            });


            // Configuración de Caja
            modelBuilder.Entity<Caja>(entity =>
            {
                entity.ToTable("Cajas");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Id)
                      .HasColumnName("Id")
                      .ValueGeneratedOnAdd();
                entity.Property(c => c.IdSucursal)
                      .HasColumnName("IdSucursal")
                      .IsRequired();
                entity.Property(c => c.Descripcion)
                      .HasMaxLength(100)
                      .IsRequired();
                entity.Property(c => c.Activa)
                      .HasDefaultValue(true)
                      .IsRequired();
                // Relación con Sucursal
                entity.HasOne(c => c.Sucursal)
                    .WithMany()
                    .HasForeignKey("IdSucursal")
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Venta>()
            .HasOne(v => v.TurnoCaja)
            .WithMany(t => t.Ventas)
            .HasForeignKey(v => v.IdTurnoCaja)
            .OnDelete(DeleteBehavior.Restrict);

            // Configuración de TurnoCaja
            modelBuilder.Entity<TurnoCaja>(entity =>
            {
                entity.ToTable("TurnosCajas");

                entity.HasKey(t => t.Id);

                entity.Property(t => t.Id)
                      .ValueGeneratedOnAdd();

                entity.Property(t => t.IdCaja)
                      .IsRequired();

                entity.Property(t => t.IdUsuario)
                      .IsRequired();

                entity.Property(t => t.FechaApertura)
                      .IsRequired();

                entity.Property(t => t.MontoApertura)
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(t => t.FechaCierre);

                entity.Property(t => t.MontoContado)
                      .HasColumnType("decimal(18,2)");

                entity.Property(t => t.MontoEsperado)
                      .HasColumnType("decimal(18,2)");

                entity.Property(t => t.Diferencia)
                      .HasColumnType("decimal(18,2)");

                entity.Property(t => t.Estado)
                      .IsRequired();

                // Relación con Usuario
                entity.HasOne(t => t.Usuario)
                      .WithMany()
                      .HasForeignKey(t => t.IdUsuario)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(t => t.SupervisorCierre)
                    .WithMany()
                    .HasForeignKey(t => t.IdResponsableCierre)
                    .OnDelete(DeleteBehavior.Restrict);


                // Relación con Caja
                entity.HasOne(t => t.Caja)
                      .WithMany()
                      .HasForeignKey(t => t.IdCaja)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de MovimientoCaja
            modelBuilder.Entity<MovimientoCaja>(entity =>
            {
                entity.ToTable("MovimientoCajas");

                entity.HasKey(m => m.Id);

                entity.Property(m => m.Id)
                      .HasColumnName("Id")
                      .ValueGeneratedOnAdd();

                entity.Property(m => m.IdTurno)
                      .HasColumnName("IdTurno")
                      .IsRequired();

                entity.Property(m => m.Tipo)
                      .HasColumnName("Tipo")
                      .IsRequired();

                entity.Property(m => m.Concepto)
                      .HasColumnName("Concepto")
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(m => m.Referencia)
                      .HasColumnName("Referencia")
                      .HasMaxLength(100);

                entity.Property(m => m.Monto)
                      .HasColumnName("Monto")
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(m => m.Fecha)
                      .HasColumnName("Fecha")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(m => m.IdUsuario)
                      .HasColumnName("IdUsuario")
                      .IsRequired();

                // Relación con TurnoCaja
                entity.HasOne(m => m.TurnoCaja)
                      .WithMany(m => m.MovimientoCajas)
                      .HasForeignKey(m => m.IdTurno)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("fk_movimientocajas_turno");

                entity.HasOne(m => m.Usuario)
                        .WithMany()
                        .HasForeignKey(m => m.IdUsuario)
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("fk_movimientocajas_usuario");

            });

            modelBuilder.Entity<AjusteCaja>(entity =>
            {
                entity.ToTable("AjusteCajas");

                entity.HasKey(a => a.Id);

                entity.Property(a => a.IdTurno)
                      .IsRequired();

                entity.Property(a => a.Tipo)
                      .IsRequired();

                entity.Property(a => a.Monto)
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(a => a.Fecha)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(a => a.CreadoPor)
                      .IsRequired();

                entity.Property(a => a.Justificacion)
                      .HasMaxLength(200);

                entity.HasOne(a => a.TurnoCaja)
                      .WithMany() // si quieres, podrías agregar ICollection<AjusteCaja> en TurnoCaja
                      .HasForeignKey(a => a.IdTurno)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("fk_ajustecaja_turno");
            });

            modelBuilder.Entity<ArqueoCaja>(entity =>
            {
                entity.ToTable("ArqueoCajas");

                // Relación con Usuario
                entity.HasOne(a => a.Usuario)
                      .WithMany()
                      .HasForeignKey(a => a.IdUsuario)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relación con TurnoCaja
                entity.HasOne(a => a.TurnoCaja)
                      .WithMany(t => t.Arqueos)
                      .HasForeignKey(a => a.IdTurno)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.TurnoCaja)
                      .WithMany(t => t.Arqueos)
                      .HasForeignKey(a => a.IdTurno)
                      .HasConstraintName("FK_ArqueoCajas_TurnoCaja")
                      .OnDelete(DeleteBehavior.Restrict);

            });
        }
    }
}