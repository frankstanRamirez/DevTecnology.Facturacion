using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.BodegaDTOs;
using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.DAL.Helpers;
using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.EN.InventarioENs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DevTecnology.Facturacion.DAL
{
    public class BodegaDAL : IBodegaBL, ITrasladoBodegaBL
    {
        readonly ASCOBRADbContext dbContext;
        public BodegaDAL(ASCOBRADbContext context) => dbContext = context;

        internal IQueryable<Bodega> QuerySelect(IQueryable<Bodega> pQuery, BodegaBuscarDTO pBodega)
        {
            if (pBodega == null)
                return pQuery.OrderByDescending(s => s.Id); // Retorna todo si no hay filtros

            if (!string.IsNullOrWhiteSpace(pBodega.Nombre_Bodega_Like))
                pQuery = pQuery.Where(s => s.Nombre.Contains(pBodega.Nombre_Bodega_Like));

            if (!string.IsNullOrWhiteSpace(pBodega.Ubicacion_Bodega_Like))
                pQuery = pQuery.Where(s => s.Ubicacion.Contains(pBodega.Ubicacion_Bodega_Like));

            if (pBodega.IdSucursal > 0)
                pQuery = pQuery.Where(s => s.IdSucursal == pBodega.IdSucursal);

            pQuery = pQuery.OrderByDescending(s => s.Id).AsQueryable();

            if (pBodega.Take > 0)
                pQuery = pQuery.Skip(pBodega.Skip).Take(pBodega.Take).AsQueryable();

            return pQuery;
        }

        public async Task<List<BodegaMantDTO>> ObtenerTodosAsync(BodegaBuscarDTO? bodegaBuscarDTO)
        {
            IQueryable<Bodega> query = dbContext.Bodegas;

            if (bodegaBuscarDTO != null && bodegaBuscarDTO.IdSucursal > 0)
                query = query.Where(b => b.IdSucursal == bodegaBuscarDTO.IdSucursal);

            var carteras = await query.ToListAsync();

            if (carteras != null && carteras.Count > 0)
            {
                return carteras.Select(s => new BodegaMantDTO
                {
                    Id = s.Id,
                    Nombre = s.Nombre,
                    Ubicacion = s.Ubicacion
                }).ToList();
            }

            return new List<BodegaMantDTO>();
        }

        public async Task<PaginacionOutputDTO<List<BodegaMantDTO>>> BuscarAsync(BodegaBuscarDTO pBodegaBuscarDTO)
        {
            var result = new PaginacionOutputDTO<List<BodegaMantDTO>>();
            result.Data = new List<BodegaMantDTO>();

            var select = dbContext.Bodegas
                .Include(b => b.Sucursal)
                .AsQueryable();

            select = QuerySelect(select, pBodegaBuscarDTO);
            var bodegas = await select.ToListAsync();

            if (bodegas.Count > 0)
            {
                if (pBodegaBuscarDTO.IsCount)
                {
                    pBodegaBuscarDTO.Take = 0;
                    var selectCount = dbContext.Bodegas.AsQueryable();
                    result.Count = await QuerySelect(selectCount, pBodegaBuscarDTO).CountAsync();
                }

                bodegas.ForEach(b => result.Data.Add(new BodegaMantDTO
                {
                    Id = b.Id,
                    Nombre = b.Nombre,
                    Ubicacion = b.Ubicacion,
                    IdSucursal = b.IdSucursal,
                    Sucursal = b.Sucursal != null ? new SucursalMantDTO
                    {
                        Id = b.Sucursal.Id,
                        Nombre = b.Sucursal.Nombre
                    } : null
                }));
            }

            return result;
        }


        public async Task<List<BodegaMantDTO>> ObtenerBodegasPorProductoAsync(long idProducto, int? IdSucursal)
        {
            var inventarios = await dbContext.Inventarios
                .Where(il => il.IdProducto == idProducto)
                .ToListAsync();

            var bodegasId = inventarios
                .Select(il => il.IdBodega)
                .Distinct()
                .ToList();

            if (bodegasId.Count == 0)
                return new List<BodegaMantDTO>();

            var bodegas = await dbContext.Bodegas
                .Where(b => bodegasId.Contains(b.Id)
                    && (!IdSucursal.HasValue || b.IdSucursal == IdSucursal))
                .ToListAsync();

            var list = bodegas.Select(b => new BodegaMantDTO
            {
                Id = b.Id,
                Nombre = b.Nombre,
                Ubicacion = b.Ubicacion
            }).ToList();

            return list;
        }


        public async Task<BodegaMantDTO> ObtenerPorIdAsync(BodegaMantDTO pBodegaMantDTO)
        {
            var bodega = await dbContext.Bodegas
                .Include(b => b.Sucursal)
                .FirstOrDefaultAsync(b => b.Id == pBodegaMantDTO.Id);
            if (bodega != null)
            {
                return new BodegaMantDTO
                {
                    Id = bodega.Id,
                    Nombre = bodega.Nombre,
                    Ubicacion = bodega.Ubicacion,
                    IdSucursal = bodega.IdSucursal,
                    Sucursal = bodega.Sucursal != null ? new SucursalMantDTO
                    {
                        Id = bodega.Sucursal.Id,
                        Nombre = bodega.Sucursal.Nombre
                    } : null
                };
            }
            else
                return new BodegaMantDTO();
        }

        public async Task<int> CrearAsync(BodegaMantDTO pBodegaMantDTO)
        {
            bool bodegaExistente = await dbContext.Bodegas.AnyAsync(n => n.Nombre == pBodegaMantDTO.Nombre);
            if (bodegaExistente)
            {
                return 0;
            }

            Bodega bodega = new Bodega()
            {
                Nombre = pBodegaMantDTO.Nombre,
                Ubicacion = pBodegaMantDTO.Ubicacion,
                IdSucursal = pBodegaMantDTO.IdSucursal
            };

            dbContext.Add(bodega);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> ModificarAsync(BodegaMantDTO pBodegaMantDTO)
        {
            var bodega = await dbContext.Bodegas
                .FirstOrDefaultAsync(b => b.Id == pBodegaMantDTO.Id);
            if (bodega != null)
            {
                bodega.Nombre = pBodegaMantDTO.Nombre;
                bodega.Ubicacion = pBodegaMantDTO.Ubicacion;

                dbContext.Bodegas.Update(bodega);
                return await dbContext.SaveChangesAsync();
            }
            else
                return 0;
        }

        public async Task<(bool Success, string ErrorMessage)> EliminarAsync(BodegaMantDTO pBodegaMantDTO)
        {
            var bodega = await dbContext.Bodegas
                .FirstOrDefaultAsync(b => b.Id == pBodegaMantDTO.Id);

            if (bodega == null)
                return (false, "La bodega no fue encontrada.");

            return await SafeDeleteHelper.TryDeleteAsync(async () =>
            {
                dbContext.Bodegas.Remove(bodega);
                await dbContext.SaveChangesAsync();
            });
        }


        public async Task<List<SucursalMantDTO>> ObtenerTodasSucursalesAsync()
        {
            var sucursales = await dbContext.Sucursales.ToListAsync();

            if (sucursales != null && sucursales.Count > 0)
            {
                return sucursales.Select(s => new SucursalMantDTO
                {
                    Id = s.Id,
                    Nombre = s.Nombre,
                    IdSucursal = s.Id,
                }).ToList();
            }
            else
            {
                return new List<SucursalMantDTO>();
            }
        }

        public async Task<List<TrasladoBodegaMantDTO>> ObtenerTodosAsync(int? idBodegaOrigen = null, int? idBodegaDestino = null)
        {
            var query = dbContext.TrasladoBodegas
                .Include(t => t.Detalles)
                .Include(t => t.Usuario)
                .AsQueryable();

            if (idBodegaOrigen.HasValue)
                query = query.Where(t => t.IdBodegaOrigen == idBodegaOrigen.Value);

            if (idBodegaDestino.HasValue)
                query = query.Where(t => t.IdBodegaDestino == idBodegaDestino.Value);

            var traslados = await query.ToListAsync();

            return traslados.Select(t => new TrasladoBodegaMantDTO
            {
                Id = t.Id,
                IdBodegaOrigen = t.IdBodegaOrigen,
                IdBodegaDestino = t.IdBodegaDestino,
                Referencia = t.Referencia,
                Observaciones = t.Observaciones,
                Motivo = t.Motivo,
                IdUsuario = t.IdUsuario,
                FechaTraslado = t.FechaTraslado,
                Usuario = t.Usuario != null ? new UsuarioMantDTO
                {
                    Id = t.Usuario.Id,
                    Nombre = t.Usuario.Nombre,
                    Apellido = t.Usuario.Apellido,
                    Email = t.Usuario.Email
                } : null,
                Detalles = t.Detalles.Select(d => new TrasladoBodegaDetalleDTO
                {
                    Id = d.Id,
                    IdTraslado = d.IdTraslado,
                    IdProducto = d.IdProducto,
                    Cantidad = d.Cantidad,
                }).ToList()
            }).ToList();
        }

        public async Task<TrasladoBodegaMantDTO> ObtenerPorIdAsync(int idTraslado)
        {
            var traslado = await dbContext.TrasladoBodegas
                .Include(t => t.Detalles)
                .Include(t => t.Usuario)
                .FirstOrDefaultAsync(t => t.Id == idTraslado);

            if (traslado == null) return null;

            return new TrasladoBodegaMantDTO
            {
                Id = traslado.Id,
                IdBodegaOrigen = traslado.IdBodegaOrigen,
                IdBodegaDestino = traslado.IdBodegaDestino,
                Referencia = traslado.Referencia,
                Observaciones = traslado.Observaciones,
                Motivo = traslado.Motivo,
                IdUsuario = traslado.IdUsuario,
                FechaTraslado = traslado.FechaTraslado,
                Usuario = traslado.Usuario != null ? new UsuarioMantDTO
                {
                    Id = traslado.Usuario.Id,
                    Nombre = traslado.Usuario.Nombre,
                    Apellido = traslado.Usuario.Apellido,
                    Email = traslado.Usuario.Email
                    // otros campos si los necesitas
                } : null,
                Detalles = traslado.Detalles.Select(d => new TrasladoBodegaDetalleDTO
                {
                    Id = d.Id,
                    IdTraslado = d.IdTraslado,
                    IdProducto = d.IdProducto,
                    Cantidad = d.Cantidad
                }).ToList()
            };
        }

        public async Task<int> CrearAsync(TrasladoBodegaMantDTO dto)
        {
            // Validaciones de negocio
            if (dto.IdBodegaOrigen == dto.IdBodegaDestino)
                throw new Exception("La bodega de destino no puede ser la misma que la de origen.");
            if (dto.Detalles == null || !dto.Detalles.Any())
                throw new Exception("Debe incluir al menos un producto en el traslado.");

            using var transaction = await dbContext.Database.BeginTransactionAsync();

            try
            {
                // Crear traslado
                var traslado = new TrasladoBodega
                {
                    IdBodegaOrigen = dto.IdBodegaOrigen,
                    IdBodegaDestino = dto.IdBodegaDestino,
                    Referencia = dto.Referencia,
                    Observaciones = dto.Observaciones,
                    Motivo = dto.Motivo,
                    IdUsuario = dto.IdUsuario,
                    FechaTraslado = DateTime.Now,
                    Detalles = dto.Detalles.Select(d => new TrasladoBodegaDetalle
                    {
                        IdProducto = d.IdProducto,
                        Cantidad = d.Cantidad
                    }).ToList()
                };

                dbContext.TrasladoBodegas.Add(traslado);
                await dbContext.SaveChangesAsync();

                // Crear movimientos de inventario y actualizar stock
                foreach (var det in dto.Detalles)
                {
                    // ================= Salida de bodega origen =================
                    var movSalida = new MovimientosInventario
                    {
                        IdProducto = det.IdProducto,
                        IdBodega = dto.IdBodegaOrigen,
                        Cantidad = -det.Cantidad, // negativo para salida
                        Fecha = DateTime.Now,
                        Observaciones = "Traslado de bodega",
                        TipoMovimiento = 1,
                        IdVenta = 0,
                        IdCompra = 0,
                        Referencia = $"Traslado #{traslado.Id}"
                    };
                    dbContext.MovimientoInventarios.Add(movSalida);

                    // Reducir stock en bodega origen
                    var inventarioOrigen = await dbContext.Inventarios
                        .FirstOrDefaultAsync(i => i.IdProducto == det.IdProducto && i.IdBodega == dto.IdBodegaOrigen);
                    if (inventarioOrigen != null)
                    {
                        inventarioOrigen.Cantidad -= det.Cantidad;
                    }
                    else
                    {
                        throw new Exception($"El producto {det.IdProducto} no tiene stock en la bodega origen.");
                    }

                    // ================= Entrada en bodega destino =================
                    var movEntrada = new MovimientosInventario
                    {
                        IdProducto = det.IdProducto,
                        IdBodega = dto.IdBodegaDestino,
                        Cantidad = det.Cantidad, // positivo para entrada
                        Fecha = DateTime.Now,
                        Observaciones = "Traslado de bodega",
                        TipoMovimiento = 1,
                        IdVenta = 0,
                        IdCompra = 0,
                        Referencia = $"Traslado #{traslado.Id}"
                    };
                    dbContext.MovimientoInventarios.Add(movEntrada);

                    // Incrementar stock en bodega destino
                    var inventarioDestino = await dbContext.Inventarios
                        .FirstOrDefaultAsync(i => i.IdProducto == det.IdProducto && i.IdBodega == dto.IdBodegaDestino);
                    if (inventarioDestino != null)
                    {
                        inventarioDestino.Cantidad += det.Cantidad;
                    }
                    else
                    {
                        // Crear registro si no existe
                        dbContext.Inventarios.Add(new Inventario
                        {
                            IdProducto = det.IdProducto,
                            IdBodega = dto.IdBodegaDestino,
                            Cantidad = det.Cantidad
                        });
                    }
                }

                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return traslado.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }




        public async Task<int> ModificarAsync(TrasladoBodegaMantDTO dto)
        {
            var traslado = await dbContext.TrasladoBodegas
                .Include(t => t.Detalles)
                .Include(t => t.Usuario) // ⚡ para que traiga el usuario responsable
                .FirstOrDefaultAsync(t => t.Id == dto.Id);

            if (traslado == null) return 0;

            if (dto.IdBodegaOrigen == dto.IdBodegaDestino)
                throw new Exception("La bodega de destino no puede ser la misma que la de origen.");

            // Actualizar datos principales
            traslado.IdBodegaOrigen = dto.IdBodegaOrigen;
            traslado.IdBodegaDestino = dto.IdBodegaDestino;
            traslado.Referencia = dto.Referencia;
            traslado.Observaciones = dto.Observaciones;
            traslado.Motivo = dto.Motivo;
            traslado.IdUsuario = dto.IdUsuario;

            // Actualizar detalles (simplificado: eliminar y volver a insertar)
            dbContext.TrasladoBodegaDetalles.RemoveRange(traslado.Detalles);
            traslado.Detalles = dto.Detalles.Select(d => new TrasladoBodegaDetalle
            {
                IdProducto = d.IdProducto,
                Cantidad = d.Cantidad
            }).ToList();

            dbContext.TrasladoBodegas.Update(traslado);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<(bool Success, string ErrorMessage)> EliminarAsync(int idTraslado)
        {
            var traslado = await dbContext.TrasladoBodegas
                .Include(t => t.Detalles)
                .Include(t => t.Usuario) // ⚡ incluir usuario (opcional, útil si necesitas mostrar info antes de eliminar)
                .FirstOrDefaultAsync(t => t.Id == idTraslado);

            if (traslado == null)
                return (false, "Traslado no encontrado.");

            try
            {
                dbContext.TrasladoBodegaDetalles.RemoveRange(traslado.Detalles);
                dbContext.TrasladoBodegas.Remove(traslado);
                await dbContext.SaveChangesAsync();
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

    }
}
