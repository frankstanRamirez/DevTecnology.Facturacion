using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using DevTecnology.Facturacion.BL.DTOs.PreventaDTOs;
using DevTecnology.Facturacion.BL.DTOs.VentaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN.PreventaENs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.DAL
{
    public class PreventaDAL : IPreventaBL
    {
        readonly ASCOBRADbContext dbContext;
        readonly IVentaBL ventaBL; // Para convertir a venta
        readonly IInventarioBL inventarioBL; // Para validar stock

        public PreventaDAL(ASCOBRADbContext pDbContext, IVentaBL pVentaBL, IInventarioBL pInventarioBL)
        {
            dbContext = pDbContext;
            ventaBL = pVentaBL;
            inventarioBL = pInventarioBL;
        }

        public async Task<long> GuardarPreventaAsync(PreventaMantDTO preventaDto)
        {
            using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                Preventa preventa;
                bool isNew = preventaDto.Id == 0;

                if (isNew)
                {
                    // Generar Correlativo PV-XXXXXX
                    var correlativo = await GenerarCorrelativoAsync(preventaDto.IdSucursal);
                    
                    preventa = new Preventa
                    {
                        Codigo = correlativo,
                        FechaCreacion = DateTime.Now,
                        IdCliente = preventaDto.IdCliente,
                        Estado = 0, // Borrador
                        IdUsuario = preventaDto.IdUsuario,
                        IdSucursal = preventaDto.IdSucursal,
                        Observaciones = preventaDto.Observaciones,
                        Total = preventaDto.Total
                    };
                    await dbContext.Preventas.AddAsync(preventa);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    preventa = await dbContext.Preventas.Include(p => p.Detalles).FirstOrDefaultAsync(p => p.Id == preventaDto.Id);
                    if (preventa == null) throw new Exception("Preventa no encontrada");
                    if (preventa.Estado != 0) throw new Exception("Solo se pueden editar preventas en estado Borrador");

                    preventa.IdCliente = preventaDto.IdCliente;
                    preventa.Observaciones = preventaDto.Observaciones;
                    preventa.Total = preventaDto.Total;
                    
                    // Eliminar detalles anteriores
                    dbContext.PreventaDetalles.RemoveRange(preventa.Detalles);
                }

                // Guardar Detalles
                foreach (var det in preventaDto.Detalles)
                {
                    var detalle = new PreventaDetalle
                    {
                        IdPreventa = preventa.Id,
                        IdProducto = det.IdProducto,
                        Cantidad = det.Cantidad,
                        Precio = det.Precio,
                        Total = det.Total,
                        IdBodega = det.IdBodega,
                        IdUnidadMedida = det.IdUnidadMedida,
                        DescuentoPorcentaje = det.DescuentoPorcentaje,
                        MontoDescuento = det.MontoDescuento
                    };
                    await dbContext.PreventaDetalles.AddAsync(detalle);
                }

                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return preventa.Id;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task<string> GenerarCorrelativoAsync(int idSucursal)
        {
            // Simple correlativo generation logic, can be improved to use the Correlativos table if needed
            // For now, let's count existing preventas for this sucursal
            var count = await dbContext.Preventas.CountAsync(p => p.IdSucursal == idSucursal) + 1;
            return $"PV-{count.ToString().PadLeft(6, '0')}";
        }

        public async Task<PaginacionOutputDTO<List<PreventaMantDTO>>> BuscarAsync(PreventaBuscarDTO buscarDto)
        {
            var query = dbContext.Preventas
                .Include(p => p.Cliente)
                .Include(p => p.Usuario)
                .Where(p => p.IdSucursal == buscarDto.IdSucursal);

            if (!string.IsNullOrEmpty(buscarDto.CodigoLike))
                query = query.Where(p => p.Codigo.Contains(buscarDto.CodigoLike));
            
            if (buscarDto.FechaInicio.HasValue)
                query = query.Where(p => p.FechaCreacion >= buscarDto.FechaInicio.Value);
            
            if (buscarDto.FechaFin.HasValue)
                query = query.Where(p => p.FechaCreacion <= buscarDto.FechaFin.Value.AddDays(1));

            if (buscarDto.Estado.HasValue)
                query = query.Where(p => p.Estado == buscarDto.Estado.Value);

            if (buscarDto.IdCliente.HasValue)
                query = query.Where(p => p.IdCliente == buscarDto.IdCliente.Value);

            var total = await query.CountAsync();
            
            var items = await query
                .OrderByDescending(p => p.FechaCreacion)
                .Skip(buscarDto.Skip)
                .Take(buscarDto.Take)
                .Select(p => new PreventaMantDTO
                {
                    Id = p.Id,
                    Codigo = p.Codigo,
                    FechaCreacion = p.FechaCreacion,
                    IdCliente = p.IdCliente,
                    NombreCliente = p.Cliente != null ? p.Cliente.Nombre + " " + p.Cliente.Apellido : "Cliente General",
                    Estado = p.Estado,
                    Total = p.Total,
                    IdUsuario = p.IdUsuario,
                    NombreUsuario = p.Usuario != null ? p.Usuario.Nombre : "",
                    Observaciones = p.Observaciones
                })
                .ToListAsync();

            return new PaginacionOutputDTO<List<PreventaMantDTO>>
            {
                Data = items,
                Count = total
            };
        }

        public async Task<PreventaMantDTO> ObtenerPreventaPorIdAsync(long id)
        {
            var p = await dbContext.Preventas
                .Include(p => p.Cliente)
                    .ThenInclude(c => c.ClienteTelefono)
                .Include(p => p.Cliente)
                    .ThenInclude(c => c.ClienteDireccion)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Bodega)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (p == null) return null;

            return new PreventaMantDTO
            {
                Id = p.Id,
                Codigo = p.Codigo,
                FechaCreacion = p.FechaCreacion,
                IdCliente = p.IdCliente,
                Estado = p.Estado,
                Total = p.Total,
                IdUsuario = p.IdUsuario,
                Observaciones = p.Observaciones,
                IdSucursal = p.IdSucursal,
                Cliente = p.Cliente != null ? new BL.DTOs.ClienteDTOs.ClienteMantDTO 
                { 
                    Id = p.Cliente.Id, 
                    Nombre = p.Cliente.Nombre,
                    Apellido = p.Cliente.Apellido,
                    DUI = p.Cliente.DUI,
                    NIT = p.Cliente.NIT,
                    NRC = p.Cliente.NRC,
                    Telefono = p.Cliente.ClienteTelefono.Select(t => new BL.DTOs.ClienteDTOs.ClienteTelefonoMantDTO { Telefono = t.Telefono }).ToList(),
                    ClienteDireccion = p.Cliente.ClienteDireccion.Select(d => new BL.DTOs.ClienteDTOs.ClienteDireccionMantDTO { Direccion = d.Direccion }).ToList()
                } : null,
                Detalles = p.Detalles.Select(d => new PreventaDetalleMantDTO
                {
                    Id = d.Id,
                    IdProducto = d.IdProducto,
                    NombreProducto = d.Producto.Descripcion,
                    Cantidad = d.Cantidad,
                    Precio = d.Precio,
                    Total = d.Total,
                    IdBodega = d.IdBodega,
                    NombreBodega = d.Bodega.Nombre,
                    IdUnidadMedida = d.IdUnidadMedida,
                    DescuentoPorcentaje = d.DescuentoPorcentaje,
                    MontoDescuento = d.MontoDescuento
                }).ToList()
            };
        }

        public async Task CambiarEstadoAsync(long idPreventa, byte nuevoEstado)
        {
            var preventa = await dbContext.Preventas.FindAsync(idPreventa);
            if (preventa == null) throw new Exception("Preventa no encontrada");
            
            // Validaciones de transición de estado
            if (preventa.Estado == 3) throw new Exception("No se puede cambiar el estado de una preventa convertida");
            if (preventa.Estado == 2 && nuevoEstado != 0) throw new Exception("Una preventa cancelada solo puede volver a borrador");

            preventa.Estado = nuevoEstado;
            await dbContext.SaveChangesAsync();
        }

        public async Task<long> ConvertirAVentaAsync(long idPreventa, int idUsuario, int idSucursal)
        {
            try
            {
                var preventa = await dbContext.Preventas
                    .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                    .FirstOrDefaultAsync(p => p.Id == idPreventa);

                if (preventa == null) throw new Exception("Preventa no encontrada");
                if (preventa.Estado == 3) throw new Exception("La preventa ya fue convertida");
                if (preventa.Estado == 2) throw new Exception("La preventa está cancelada");

                var ventaDto = new VentaMantDTO
                {
                    IdCliente = preventa.IdCliente,
                    FechaVenta = DateTime.Now,
                    TipoDocumentoDTE = 1,
                    CondicionOperacion = 1,
                    IdSucursal = idSucursal,
                    Comentarios = $"Convertido desde Preventa {preventa.Codigo}. {preventa.Observaciones}",
                    MontoTotalOperacion = preventa.Total,
                    Estado = 1,
                    DetalleVentas = preventa.Detalles.Select(d => new DetalleVentaMantDTO
                    {
                        IdProducto = d.IdProducto,
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.Precio,
                        SubTotal = d.Total,
                        IdBodega = d.IdBodega,
                        IdUniMedida = (byte)d.IdUnidadMedida,
                        DescuentoPorcentaje = d.DescuentoPorcentaje,
                        MontoDescuento = d.MontoDescuento,
                        TipoImpuesto = d.Producto.TipoImpuesto,
                        Descripcion = d.Producto.Descripcion
                    }).ToList()
                };

                decimal totalGravada = 0;
                decimal totalIva = 0;

                foreach (var item in ventaDto.DetalleVentas)
                {
                    if (item.TipoImpuesto == 1)
                    {
                        decimal baseImp = item.SubTotal / 1.13m;
                        item.IvaItem = item.SubTotal - baseImp;
                        item.VentaGravada = baseImp;

                        totalGravada += baseImp;
                        totalIva += item.IvaItem;
                    }
                }

                ventaDto.TotalGravada = totalGravada;
                ventaDto.TotalIVA = totalIva;
                ventaDto.TipoCorrelativo = 2;

                long idVenta = await ventaBL.GuardarVentaAsync(ventaDto);

                preventa.Estado = 3;
                await dbContext.SaveChangesAsync();

                return idVenta;
            }
            catch
            {
                throw;
            }
        }

    }
}
