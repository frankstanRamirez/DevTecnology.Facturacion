using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN.InventarioENs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DevTecnology.Facturacion.BL.DTOs.InventarioDTOs.AjusteDetalleDTO;
using static DevTecnology.Facturacion.BL.DTOs.InventarioDTOs.InventarioAjusteDTO;
using static DevTecnology.Facturacion.BL.DTOs.InventarioDTOs.InventarioMovimientoMantDTO;

namespace DevTecnology.Facturacion.DAL
{
    public class InventarioDAL : IInventarioBL
    {
        private readonly ASCOBRADbContext dbContext;
        public InventarioDAL(ASCOBRADbContext context) => dbContext = context;

        public async Task<int> GuardarInventarioYMovimientoAsync(InventarioMantDTO pInventario)
        {
            var inventarioEntidad = new Inventario
            {
                IdProducto = pInventario.IdProducto,
                IdBodega = pInventario.IdBodega,
                Cantidad = pInventario.Cantidad
            };
            dbContext.Inventarios.Add(inventarioEntidad);

            var movimiento = new MovimientosInventario
            {
                IdProducto = pInventario.IdProducto,
                IdBodega = pInventario.IdBodega,
                Fecha = DateTime.Now,
                TipoMovimiento = (byte)EnumTipoMovimiento.AJUSTE,
                Cantidad = pInventario.Cantidad,
                Referencia = pInventario.InventarioMovimientoMantDTO?.Referencia ?? "Ajuste Inicial",
                Observaciones = "Registro inicial de inventario"
            };
            dbContext.MovimientoInventarios.Add(movimiento);

            return await dbContext.SaveChangesAsync();
        }
        public async Task ActualizarInventarioPorVentaAsync(InventarioMantDTO pInventario)
        {
            // Obtener el producto para conocer su unidad principal
            var producto = await dbContext.Productos
                .FirstOrDefaultAsync(p => p.Id == pInventario.IdProducto);

            if (producto == null)
            {
                throw new Exception("Producto no encontrado.");
            }

            // Convertir la cantidad vendida a la unidad principal
            decimal cantidadEnUnidadPrincipal = await ConvertirUnidad(pInventario.IdProducto, pInventario.Cantidad, pInventario.IdUniMedida);

            // Actualizar inventario del producto principal
            var inventario = await dbContext.Inventarios
                .FirstOrDefaultAsync(i => i.IdProducto == pInventario.IdProducto && i.IdBodega == pInventario.IdBodega);

            if (inventario != null)
            {
                inventario.Cantidad -= cantidadEnUnidadPrincipal;
                dbContext.Inventarios.Update(inventario);
            }

            // Registrar movimiento de inventario
            var movimiento = new MovimientosInventario
            {
                IdProducto = pInventario.IdProducto,
                IdBodega = pInventario.IdBodega,
                Fecha = DateTime.Now,
                TipoMovimiento = 1,
                Cantidad = -cantidadEnUnidadPrincipal,
                Referencia = $"Venta {pInventario.IdVenta}",
                Observaciones = "Descontar inventario por venta",
                IdVenta = pInventario.IdVenta
            };

            dbContext.MovimientoInventarios.Add(movimiento);

            // Si el producto es compuesto, actualizar inventario de subproductos
            var subProductos = await dbContext.SubProductos
                .Include(sp => sp.ProductoHijo)
                .Where(sp => sp.IdProductoPadre == pInventario.IdProducto)
                .ToListAsync();
         

            foreach (var subProducto in subProductos)
            {
                var cantidadSubProducto = pInventario.Cantidad * subProducto.Cantidad;
                var subProductoInventario = new InventarioMantDTO
                {
                    IdProducto = subProducto.IdProductoHijo,
                    IdBodega = subProducto.IdBodega,
                    Cantidad = cantidadSubProducto,
                    IdVenta = pInventario.IdVenta,
                    IdUniMedida = subProducto.IdUniMedida,
                    InventarioMovimientoMantDTO = new InventarioMovimientoMantDTO
                    {
                        Referencia = $"Venta {pInventario.IdVenta}",
                        Observaciones = "Descontar inventario por venta de subproducto"
                    }
                };

                await ActualizarInventarioPorVentaAsync(subProductoInventario);
            }

            await dbContext.SaveChangesAsync();
        }

        public async Task ActualizarInventarioPorCompraAsync(InventarioMantDTO pInventario)
        {
            // Obtener el producto para conocer su unidad principal
            var producto = await dbContext.Productos
                .FirstOrDefaultAsync(p => p.Id == pInventario.IdProducto);

            if (producto == null)
            {
                throw new Exception("Producto no encontrado.");
            }

            // Convertir la cantidad comprada a la unidad principal
            decimal cantidadEnUnidadPrincipal = await ConvertirUnidad(pInventario.IdProducto, pInventario.Cantidad, pInventario.IdUniMedida);

            // Actualizar inventario del producto principal
            var inventario = await dbContext.Inventarios
                .FirstOrDefaultAsync(i => i.IdProducto == pInventario.IdProducto && i.IdBodega == pInventario.IdBodega);

            if (inventario != null)
            {
                inventario.Cantidad += cantidadEnUnidadPrincipal;
                dbContext.Inventarios.Update(inventario);
            }
            else
            {
                inventario = new Inventario
                {
                    IdProducto = pInventario.IdProducto,
                    IdBodega = pInventario.IdBodega,
                    Cantidad = cantidadEnUnidadPrincipal
                };
                dbContext.Inventarios.Add(inventario);
            }

            // Registrar movimiento de inventario
            var movimiento = new MovimientosInventario
            {
                IdProducto = pInventario.IdProducto,
                IdBodega = pInventario.IdBodega,
                Fecha = DateTime.Now,
                TipoMovimiento = 2, // Entrada
                Cantidad = cantidadEnUnidadPrincipal,
                Referencia = $"Compra {pInventario.IdCompra}",
                Observaciones = "Ingreso por compra",
                IdCompra = pInventario.IdCompra
            };

            dbContext.MovimientoInventarios.Add(movimiento);

            // Si el producto es compuesto, también puedes aumentar los subproductos si aplica tu lógica
            var subProductos = await dbContext.SubProductos
                .Include(sp => sp.ProductoHijo)
                .Where(sp => sp.IdProductoPadre == pInventario.IdProducto)
                .ToListAsync();

            foreach (var subProducto in subProductos)
            {
                var cantidadSubProducto = pInventario.Cantidad * subProducto.Cantidad;
                var subProductoInventario = new InventarioMantDTO
                {
                    IdProducto = subProducto.IdProductoHijo,
                    IdBodega = pInventario.IdBodega,
                    Cantidad = cantidadSubProducto,
                    IdCompra = pInventario.IdCompra,
                    InventarioMovimientoMantDTO = new InventarioMovimientoMantDTO
                    {
                        Referencia = $"Compra {pInventario.IdCompra}",
                        Observaciones = "Ingreso por compra de subproducto"
                    }
                };
                await ActualizarInventarioPorCompraAsync(subProductoInventario);
            }

            await dbContext.SaveChangesAsync();
        }

        public async Task RestarInventarioPorCompraAnuladaAsync(InventarioMantDTO pInventario)
        {
            var producto = await dbContext.Productos
                .FirstOrDefaultAsync(p => p.Id == pInventario.IdProducto);

            if (producto == null)
                throw new Exception("Producto no encontrado.");

            decimal cantidadEnUnidadPrincipal = await ConvertirUnidad(pInventario.IdProducto, pInventario.Cantidad, pInventario.IdUniMedida);

            var inventario = await dbContext.Inventarios
                .FirstOrDefaultAsync(i => i.IdProducto == pInventario.IdProducto && i.IdBodega == pInventario.IdBodega);

            if (inventario == null || inventario.Cantidad < cantidadEnUnidadPrincipal)
                throw new Exception("Inventario insuficiente para anulacion.");

            inventario.Cantidad -= cantidadEnUnidadPrincipal;
            dbContext.Inventarios.Update(inventario);

            // Movimiento de salida
            var movimiento = new MovimientosInventario
            {
                IdProducto = pInventario.IdProducto,
                IdBodega = pInventario.IdBodega,
                Fecha = DateTime.Now,
                TipoMovimiento = (byte)InventarioMovimientoMantDTO.EnumTipoMovimiento.ANULACION_COMPRA, // Salida por anulación
                Cantidad = cantidadEnUnidadPrincipal,
                Referencia = pInventario.InventarioMovimientoMantDTO?.Referencia,
                Observaciones = pInventario.InventarioMovimientoMantDTO?.Observaciones,
                IdCompra = pInventario.IdCompra
            };

            dbContext.MovimientoInventarios.Add(movimiento);

            var subProductos = await dbContext.SubProductos
                .Include(sp => sp.ProductoHijo)
                .Where(sp => sp.IdProductoPadre == pInventario.IdProducto)
                .ToListAsync();

            foreach (var subProducto in subProductos)
            {
                var cantidadSubProducto = pInventario.Cantidad * subProducto.Cantidad;
                var subProductoInventario = new InventarioMantDTO
                {
                    IdProducto = subProducto.IdProductoHijo,
                    IdBodega = pInventario.IdBodega,
                    Cantidad = cantidadSubProducto,
                    IdCompra = pInventario.IdCompra,
                    InventarioMovimientoMantDTO = new InventarioMovimientoMantDTO
                    {
                        Referencia = $"Anulación compra {pInventario.IdCompra}",
                        Observaciones = "Salida por anulación de subproducto"
                    }
                };
                await RestarInventarioPorCompraAnuladaAsync(subProductoInventario);
            }

            await dbContext.SaveChangesAsync();
        }

        public async Task<decimal> ConvertirUnidad(int idProducto, decimal cantidad, int idUniMedidaOrigen)
        {
            var producto = await dbContext.Productos
                .FirstOrDefaultAsync(p => p.Id == idProducto);

            if (producto == null)
            {
                throw new Exception("Producto no encontrado.");
            }

            // Si la unidad de origen ES la unidad principal, no hay conversión
            
            if (producto.IdUniMedida == idUniMedidaOrigen)
            {
                return cantidad;
            }

            // Si la unidad es secundaria, busca la relación de conversión
            var unidadOrigen = await dbContext.ProductoUnidades
                .FirstOrDefaultAsync(u => u.IdProducto == idProducto && u.IdUniMedida == idUniMedidaOrigen);

            if (unidadOrigen != null)
            {
                decimal div = (decimal)unidadOrigen.Numerador / unidadOrigen.Denominador;
                decimal mult = cantidad * div;
                return mult;
            }

            // Si no existe conversión, lanza excepción o devuelve la cantidad original (tú decides)
            throw new Exception($"No se encontró conversión para la unidad {idUniMedidaOrigen} del producto {idProducto}");
        }

        public async Task<List<InventarioReporteDTO>> ObtenerReporteInventarioAsync(InventarioFiltroDTO inventarioReporteDTO)
        {
            var query = dbContext.Inventarios
                .Include(i => i.Producto)
                    .ThenInclude(p => p.UniMedida)
                .Include(i => i.Bodega)
                    .ThenInclude(b => b.Sucursal)
                .Where(i => i.Producto.Estado == 1)
                .AsQueryable();

            if (inventarioReporteDTO.IdSucursal.HasValue)
            {
                query = query.Where(i => i.Bodega.IdSucursal == inventarioReporteDTO.IdSucursal.Value);
            }

            if (inventarioReporteDTO.IdBodega.HasValue)
            {
                query = query.Where(i => i.Bodega.Id == inventarioReporteDTO.IdBodega.Value);
            }

            var reporte = await query
                .Select(i => new InventarioReporteDTO
                {
                    CodigoProducto = i.Producto.Codigo,
                    Descripcion = i.Producto.Descripcion,
                    UnidadMedida = i.Producto.UniMedida.Value,
                    Bodega = i.Bodega.Nombre,
                    Sucursal = i.Bodega.Sucursal.Nombre,
                    Cantidad = i.Cantidad
                })
                .ToListAsync();

            return reporte;
        }

        public async Task DevolverInventarioPorAnulacionVentaAsync(InventarioMantDTO pInventario)
        {
            var producto = await dbContext.Productos
                .FirstOrDefaultAsync(p => p.Id == pInventario.IdProducto);

            if (producto == null)
                throw new Exception("Producto no encontrado.");

            // Convertir cantidad a unidad principal
            decimal cantidadEnUnidadPrincipal = await ConvertirUnidad(pInventario.IdProducto, pInventario.Cantidad, pInventario.IdUniMedida);

            // Buscar inventario actual
            var inventario = await dbContext.Inventarios
                .FirstOrDefaultAsync(i => i.IdProducto == pInventario.IdProducto && i.IdBodega == pInventario.IdBodega);

            if (inventario != null)
            {
                // Sumamos cantidad devuelta (aumentar inventario)
                inventario.Cantidad += cantidadEnUnidadPrincipal;
                dbContext.Inventarios.Update(inventario);
            }
            else
            {
                // Si no existe inventario, crear registro
                inventario = new Inventario
                {
                    IdProducto = pInventario.IdProducto,
                    IdBodega = pInventario.IdBodega,
                    Cantidad = cantidadEnUnidadPrincipal
                };
                dbContext.Inventarios.Add(inventario);
            }

            // Registrar movimiento de entrada por anulación (nuevo tipo ANULACION_VENTA)
            var movimiento = new MovimientosInventario
            {
                IdProducto = pInventario.IdProducto,
                IdBodega = pInventario.IdBodega,
                Fecha = DateTime.Now,
                TipoMovimiento = (byte)InventarioMovimientoMantDTO.EnumTipoMovimiento.ANULACION_VENTA, // Tipo específico para anulación
                Cantidad = cantidadEnUnidadPrincipal,
                Referencia = pInventario.InventarioMovimientoMantDTO?.Referencia ?? $"Anulación venta {pInventario.IdVenta}",
                Observaciones = pInventario.InventarioMovimientoMantDTO?.Observaciones ?? "Devolución de inventario por anulación de venta",
                IdVenta = pInventario.IdVenta
            };
            dbContext.MovimientoInventarios.Add(movimiento);

            // Si es producto compuesto, devolver inventario de subproductos también
            var subProductos = await dbContext.SubProductos
                .Include(sp => sp.ProductoHijo)
                .Where(sp => sp.IdProductoPadre == pInventario.IdProducto)
                .ToListAsync();

            foreach (var subProducto in subProductos)
            {
                var cantidadSubProducto = pInventario.Cantidad * subProducto.Cantidad;

                var subProductoInventario = new InventarioMantDTO
                {
                    IdProducto = subProducto.IdProductoHijo,
                    IdBodega = pInventario.IdBodega,
                    Cantidad = cantidadSubProducto,
                    IdVenta = pInventario.IdVenta,
                    IdUniMedida = subProducto.IdUniMedida,
                    InventarioMovimientoMantDTO = new InventarioMovimientoMantDTO
                    {
                        Referencia = $"Anulación venta {pInventario.IdVenta}",
                        Observaciones = "Devolución de inventario por anulación de venta de subproducto"
                    }
                };

                await DevolverInventarioPorAnulacionVentaAsync(subProductoInventario);
            }

            await dbContext.SaveChangesAsync();
        }


        public async Task<List<InventarioVendidoDTO>> ObtenerReporteInventarioConComponentesAsync(DateTime desde, DateTime hasta)
        {
            var fechaHoy = DateTime.Today; // 2025-10-16 00:00:00
            var finDelDia = fechaHoy.AddDays(1).AddTicks(-1); // 2025-10-16 23:59:59.9999999

            // Filtrar por el campo "Fecha" y TipoMovimiento = 1 (ventas)
            var movimientos = await dbContext.MovimientoInventarios
                .Include(m => m.Producto)
                .Include(m => m.Bodega)
                .Where(m =>
                    m.Fecha >= fechaHoy &&
                    m.Fecha <= finDelDia &&
                    m.TipoMovimiento == 1 // Asegúrate de que este sea el valor correcto para ventas
                )
                .ToListAsync();

            // Log para depuración
            Console.WriteLine($"Movimientos encontrados para hoy: {movimientos.Count}");
            foreach (var movimiento in movimientos)
            {
                Console.WriteLine($"ID: {movimiento.Id}, Fecha: {movimiento.Fecha}, Producto: {movimiento.Producto?.Descripcion}, TipoMovimiento: {movimiento.TipoMovimiento}");
            }

            var reporte = movimientos.Select(m => new InventarioVendidoDTO
            {
                Fecha = m.Fecha,
                Producto = m.Producto.Descripcion,
                Cantidad = Math.Abs(m.Cantidad),
                Bodega = m.Bodega.Nombre,
                Observaciones = m.Observaciones,
                TipoMovimiento = m.Observaciones != null && m.Observaciones.Contains("subproducto")
                    ? "Componente de producto"
                    : "Venta directa"
            })
            .OrderBy(r => r.Fecha)
            .ToList();

            return reporte;
        }

        public async Task<bool> TrasladarInventarioAsync(TrasladoBodegaDTO traslado)
        {
            using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                foreach (var prod in traslado.Productos)
                {
                    var producto = await dbContext.Productos
                        .FirstOrDefaultAsync(p => p.Id == prod.IdProducto);

                    if (producto == null)
                        throw new Exception($"Producto con ID {prod.IdProducto} no encontrado.");

                    var inventarioOrigen = await dbContext.Inventarios
                        .FirstOrDefaultAsync(i => i.IdProducto == prod.IdProducto && i.IdBodega == traslado.IdBodegaOrigen);

                    if (inventarioOrigen == null || inventarioOrigen.Cantidad < prod.Cantidad)
                        throw new Exception($"Inventario insuficiente para producto ID {prod.IdProducto} en bodega origen.");

                    inventarioOrigen.Cantidad -= prod.Cantidad;
                    dbContext.Inventarios.Update(inventarioOrigen);

                    dbContext.MovimientoInventarios.Add(new MovimientosInventario
                    {
                        IdProducto = prod.IdProducto,
                        IdBodega = traslado.IdBodegaOrigen,
                        Fecha = DateTime.Now,
                        TipoMovimiento = 6,
                        Cantidad = -prod.Cantidad,
                        Referencia = traslado.Referencia,
                        Observaciones = $"Traslado a Bodega {traslado.IdBodegaDestino}"
                    });

                    var inventarioDestino = await dbContext.Inventarios
                        .FirstOrDefaultAsync(i => i.IdProducto == prod.IdProducto && i.IdBodega == traslado.IdBodegaDestino);

                    if (inventarioDestino == null)
                    {
                        inventarioDestino = new Inventario
                        {
                            IdProducto = prod.IdProducto,
                            IdBodega = traslado.IdBodegaDestino,
                            Cantidad = prod.Cantidad
                        };
                        dbContext.Inventarios.Add(inventarioDestino);
                    }
                    else
                    {
                        inventarioDestino.Cantidad += prod.Cantidad;
                        dbContext.Inventarios.Update(inventarioDestino);
                    }

                    dbContext.MovimientoInventarios.Add(new MovimientosInventario
                    {
                        IdProducto = prod.IdProducto,
                        IdBodega = traslado.IdBodegaDestino,
                        Fecha = DateTime.Now,
                        TipoMovimiento = 6,
                        Cantidad = prod.Cantidad,
                        Referencia = traslado.Referencia,
                        Observaciones = $"Traslado desde Bodega {traslado.IdBodegaOrigen}"
                    });
                }

                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> AjusteInventarioAsync(InventarioAjusteDTO dto, int idUsuario)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "El DTO de ajuste de inventario no puede ser nulo.");

            if (dto.AjusteDetalles == null || !dto.AjusteDetalles.Any())
                throw new ArgumentException("Debe incluir al menos un producto para el ajuste.");

            await using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                var fechaAjuste = dto.Fecha != default(DateTime) ? dto.Fecha : DateTime.Now;

                // Crear cabecera de ajuste
                var ajuste = new AjusteInventario
                {
                    IdSucursal = dto.IdSucursal,
                    IdUsuario = idUsuario,
                    Fecha = fechaAjuste
                };
                dbContext.InventarioAjustes.Add(ajuste);
                await dbContext.SaveChangesAsync(); // Necesario para obtener el Id de ajuste

                var productoIds = dto.AjusteDetalles.Select(p => p.IdProducto)
                    .ToList();
                var productos = await dbContext.Productos
                    .Where(p => productoIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id, p => p.Descripcion);

                foreach (var item in dto.AjusteDetalles)
                {
                    decimal cantidadReal = item.TipoAjuste == EnumTipoAjuste.Entrada
                        ? item.Cantidad
                        : -item.Cantidad;

                    // Obtener o crear inventario
                    var inventario = await dbContext.Inventarios
                        .FirstOrDefaultAsync(i => i.IdProducto == item.IdProducto && i.IdBodega == item.IdBodega);

                    if (inventario == null)
                    {
                        inventario = new Inventario
                        {
                            IdProducto = item.IdProducto,
                            IdBodega = item.IdBodega,
                            Cantidad = cantidadReal
                        };
                        dbContext.Inventarios.Add(inventario);
                    }
                    else
                    {
                        if (item.TipoAjuste == EnumTipoAjuste.Salida && inventario.Cantidad + cantidadReal < 0)
                            throw new InvalidOperationException($"Stock insuficiente para el producto ID {item.IdProducto}.");

                        inventario.Cantidad += cantidadReal;
                        dbContext.Inventarios.Update(inventario);
                    }

                    var nombreProducto = productos.ContainsKey(item.IdProducto)
                         ? productos[item.IdProducto]
                         : $"ID {item.IdProducto}";

                    // Registrar movimiento
                    var movimiento = new MovimientosInventario
                    {
                        IdProducto = item.IdProducto,
                        IdBodega = item.IdBodega,
                        Fecha = fechaAjuste,
                        Cantidad = cantidadReal,
                        TipoMovimiento = (byte)EnumTipoMovimiento.AJUSTE,
                        Observaciones = item.Motivo,
                        Referencia = $"Ajuste manual - Producto {nombreProducto}"
                    };
                    dbContext.MovimientoInventarios.Add(movimiento);

                    // Registrar detalle del ajuste
                    var detalle = new AjusteDetalle
                    {
                        IdAjuste = ajuste.Id,
                        IdProducto = item.IdProducto,
                        IdBodega = item.IdBodega,
                        Cantidad = item.Cantidad,
                        TipoAjuste = item.TipoAjuste,
                        Motivo = item.Motivo
                    };
                    dbContext.AjusteDetalles.Add(detalle);
                }

                // Guardar todos los cambios y confirmar transacción
                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (InvalidOperationException ex)
            {
                await transaction.RollbackAsync();
                throw new InvalidOperationException($"Error al ajustar el inventario: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception($"Error inesperado al ajustar el inventario: {ex.Message}", ex);
            }
        }

        // Este es el método que implementa la lógica real, siempre con idProducto obligatorio
        public async Task<List<KardexProductoDTO>> ObtenerKardexAsync(int idProducto, int? idBodega = null, DateTime? desde = null, DateTime? hasta = null)
        {
            desde ??= DateTime.MinValue;
            hasta ??= DateTime.Now;

            // Query base
            var movimientosQuery = dbContext.MovimientoInventarios
                .Include(m => m.Bodega)
                .Include(m => m.Producto)
                .Where(m => m.IdProducto == idProducto &&
                            (!idBodega.HasValue || m.IdBodega == idBodega.Value) &&
                            m.Fecha >= desde && m.Fecha <= hasta);

            // Ordenar por fecha y por Id
            var movimientos = await movimientosQuery
                .OrderBy(m => m.Fecha)
                .ThenBy(m => m.Id)
                .ToListAsync();

            var kardex = new List<KardexProductoDTO>();
            decimal saldoCantidad = 0;
            decimal saldoValor = 0;

            foreach (var mov in movimientos)
            {
                bool esEntrada = mov.Cantidad > 0;
                decimal cantidad = Math.Abs(mov.Cantidad);

                decimal precioUnitario = mov.Producto.PrecioUni;
                decimal total = cantidad * precioUnitario;

                saldoCantidad += esEntrada ? cantidad : -cantidad;
                saldoValor += esEntrada ? total : -total;

                kardex.Add(new KardexProductoDTO
                {
                    Fecha = mov.Fecha,
                    Referencia = mov.Referencia,
                    TipoMovimiento = esEntrada ? "Entrada" : "Salida",
                    Cantidad = cantidad,
                    PrecioUnitario = precioUnitario,
                    Total = total,
                    SaldoCantidad = saldoCantidad,
                    SaldoValor = saldoValor,
                    Bodega = mov.Bodega.Nombre
                });
            }

            return kardex;
        }

    }
}
