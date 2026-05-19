using DevTecnology.Facturacion.BL.DTOs.PedidoDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.EN.PedidoENs;
using DevTecnology.Facturacion.EN.VentaENs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.DetallePedidoMantDTO;
using static DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.MesaDTOs.MesaMantDTO;
using static DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.PedidoMantDTO;

namespace DevTecnology.Facturacion.DAL
{
    internal class PedidoDAL : IPedidoBL
    {
        readonly ASCOBRADbContext dbContext;

        public PedidoDAL(ASCOBRADbContext context)
        {
            dbContext = context;
        }

        internal IQueryable<Pedido> QuerySelect(IQueryable<Pedido> query, PedidoBuscarDTO filtro)
        {
            if (filtro.IdSucursal > 0)
                query = query.Where(p => p.IdSucursal == filtro.IdSucursal);

            if (filtro.Estado != null)
                query = query.Where(p => p.Estado == filtro.Estado);

            if (filtro.IdMesa > 0)
                query = query.Where(p => p.IdMesa == filtro.IdMesa);

            query = query.OrderByDescending(p => p.Id);

            if (filtro.Take > 0)
                query = query.Skip(filtro.Skip).Take(filtro.Take);

            return query;
        }


        public async Task<long> GuardarPedidoAsync(PedidoMantDTO dto)
        {
            using var transaction = await dbContext.Database.BeginTransactionAsync();

            try
            {
                var pedido = new Pedido
                {
                    IdMesa = dto.IdMesa,
                    IdSucursal = dto.IdSucursal,
                    Fecha = DateTime.Now,
                    Estado = (byte)dto.Estado,
                    Observaciones = "N/A",
                    IdCliente = dto.IdCliente,
                    IdUsuario = dto.IdUsuario,
                };

                await dbContext.Pedidos.AddAsync(pedido);
                await dbContext.SaveChangesAsync();

                foreach (var detalle in dto.Detalles)
                {
                    var det = new DetallePedido
                    {
                        IdPedido = pedido.Id,
                        IdProducto = detalle.IdProducto,
                        Cantidad = detalle.Cantidad,
                        PrecioUnitario = detalle.PrecioUnitario,
                        Comentario = "N/A",
                        Estado = 1 ,
                        UnidadMedida = detalle.IdUnidadMedida,
                        PorcentajeDescuento = detalle.PorcentajeDescuento,
                        PrecioConDescuento = detalle.PrecioConDescuento
                        
                    };

                    await dbContext.DetallePedidos.AddAsync(det);
                }

                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return pedido.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<PedidoMantDTO> ObtenerPedidoPorIdAsync(long id)
        {
            var pedido = await dbContext.Pedidos
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)  
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null) return null;

            return new PedidoMantDTO
            {
                Id = pedido.Id,
                IdMesa = pedido.IdMesa,
                IdSucursal = pedido.IdSucursal,
                Fecha = pedido.Fecha,
                Observaciones = pedido.Observaciones,
                Estado = (EstadoPedido)pedido.Estado,
                Detalles = pedido.Detalles.Select(d => new DetallePedidoMantDTO
                {
                    Id = d.Id,
                    IdProducto = d.IdProducto,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Comentario = d.Comentario,
                    Estado = (EstadoDetallePedido)d.Estado,
                    UnidaMedida = d.UnidadMedida,
                    PorcentajeDescuento = d.PorcentajeDescuento,
                    PrecioConDescuento = d.PrecioConDescuento,
                    Producto = new BL.DTOs.FacturacionElectronica.FEFSEDTOs.ProductoMantDTO
                    {
                        Descripcion = d.Producto.Descripcion,
                    }
                }).ToList()
            };
        }


        public async Task<List<PedidoMantDTO>> BuscarAsync(PedidoBuscarDTO filtro)
        {
            var query = dbContext.Pedidos.Include(p => p.Detalles).AsQueryable();
            query = QuerySelect(query, filtro);

            var lista = await query.ToListAsync();

            return lista.Select(p => new PedidoMantDTO
            {
                Id = p.Id,
                IdMesa = p.IdMesa,
                IdSucursal = p.IdSucursal,
                Fecha = p.Fecha,
                Observaciones = p.Observaciones,
                Estado = (EstadoPedido)p.Estado,
                Detalles = p.Detalles.Select(d => new DetallePedidoMantDTO
                {
                    Id = d.Id,
                    IdProducto = d.IdProducto,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Comentario = d.Comentario,
                    Estado = (EstadoDetallePedido)d.Estado
                }).ToList()
            }).ToList();
        }

        public async Task CambiarEstadoPedidoAsync(long id, int nuevoEstado)
        {
            var pedido = await dbContext.Pedidos.FirstOrDefaultAsync(s => s.Id == id);

            if (pedido != null)
            {
                pedido.Estado = (byte)nuevoEstado;
                dbContext.Pedidos.Update(pedido);
                await dbContext.SaveChangesAsync();
            }
        }

        public async Task<bool> EliminarPedidoAsync(long id)
        {
            var pedido = await dbContext.Pedidos
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null) return false;

            dbContext.DetallePedidos.RemoveRange(pedido.Detalles);
            dbContext.Pedidos.Remove(pedido);
            await dbContext.SaveChangesAsync();

            return true;
        }
        public async Task<(bool exito, long idVenta, string mensaje)> TransferirPedidoAVentaAsync(int idPedido)
        {
            using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                var pedido = await dbContext.Pedidos
                    .Include(p => p.Detalles)
                    .FirstOrDefaultAsync(p => p.Id == idPedido);

                if (pedido == null)
                    return (false, 0, "Pedido no encontrado.");

                if (pedido.Estado != (byte)EstadoPedido.Servido) 
                    return (false, 0, "El pedido aún no está servido.");

                // Crear nueva venta
                var venta = new Venta
                {
                    FechaVenta = DateTime.Now,
                    IdCliente = pedido.IdCliente,
                    //IdUsuario = pedido.IdUsuario, 
                    MontoTotalOperacion = pedido.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario),
                    Estado = 1,
                    Comentarios = pedido.Observaciones
                };

                dbContext.Ventas.Add(venta);
                await dbContext.SaveChangesAsync();

                foreach (var detallePedido in pedido.Detalles)
                {
                    var detalleVenta = new DetalleVenta
                    {
                        IdVenta = venta.Id,
                        IdProducto = detallePedido.IdProducto,
                        Cantidad = detallePedido.Cantidad,
                        PrecioUnitario = detallePedido.PrecioUnitario,
                        SubTotal = detallePedido.Cantidad * detallePedido.PrecioUnitario
                    };
                    dbContext.DetalleVentas.Add(detalleVenta);
                }

                var relacion = new PedidoVenta
                {
                    IdPedido = pedido.Id,
                    IdVenta = venta.Id
                };
                dbContext.PedidoVentas.Add(relacion);

                pedido.Estado = (byte)EstadoPedido.Facturado;
                if (pedido.IdMesa.HasValue)
                {
                    var mesa = await dbContext.Mesas.FindAsync(pedido.IdMesa.Value);
                    if (mesa != null)
                    {
                        mesa.Estado = (byte)EstadoMesa.Disponible;
                        dbContext.Mesas.Update(mesa);
                    }
                }
                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, venta.Id, "Venta generada correctamente.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, 0, $"Error: {ex.Message}");
            }
        }
        public async Task<List<PedidoMantDTO>> ObtenerPedidosPorEstadoAsync(int? idSucursal, EstadoPedido estado)
        {
            var filtro = new PedidoBuscarDTO
            {
                IdSucursal = idSucursal,
                Estado = (byte)estado,
                Skip = 0,
                Take = 100 
            };

            return await BuscarAsync(filtro);
        }


    }
}
