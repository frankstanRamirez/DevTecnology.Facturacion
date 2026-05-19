using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using DevTecnology.Facturacion.EN.InventarioENs;
using DevTecnology.Facturacion.BL.DTOs.CategoriaDTOs;

namespace DevTecnology.Facturacion.DAL.FacturacionElectronica.FEFSE
{
    public class ProductoDAL : IProductoBL
    {
        readonly ASCOBRADbContext dbContext;

        readonly IInventarioBL inventarioDAL;
        readonly IProductoUnidadesBL unidadMedidaBL;
        public ProductoDAL(ASCOBRADbContext context, IInventarioBL inventarioBL, IProductoUnidadesBL pProductoUnidadMedidaBL)
        {
            dbContext = context;
            inventarioDAL = inventarioBL;
            unidadMedidaBL = pProductoUnidadMedidaBL;
        }

        internal IQueryable<Producto> QuerySelect(IQueryable<Producto> pQuery, ProductoBuscarDTO pProducto)
        {
            if (!string.IsNullOrWhiteSpace(pProducto.Codigo_Like))
                pQuery = pQuery.Where(s => s.Codigo.Contains(pProducto.Codigo_Like));
            if (!string.IsNullOrWhiteSpace(pProducto.Descripcion_Like))
                pQuery = pQuery.Where(s => s.Descripcion.Contains(pProducto.Descripcion_Like));
            
            // Ordenar por Id de manera descendente
            pQuery = pQuery.OrderByDescending(s => s.Id).AsQueryable();
            if (pProducto.Take > 0)
                pQuery = pQuery.Skip(pProducto.Skip).Take(pProducto.Take).AsQueryable();

            return pQuery;
        }
        public async Task<PaginacionOutputDTO<List<ProductoMantDTO>>> BuscarAsync(ProductoBuscarDTO pProductoBuscarDTO)
        {
            var result = new PaginacionOutputDTO<List<ProductoMantDTO>>
            {
                Data = new List<ProductoMantDTO>()
            };

            var select = dbContext.Productos.AsQueryable();

            // Interpretar filtro de estado
            int? estadoFiltro = null;

            if (!string.IsNullOrWhiteSpace(pProductoBuscarDTO.Estado_Like))
            {
                var estadoStr = pProductoBuscarDTO.Estado_Like.Trim().ToLower();

                // Primero intento parsear como número (0, 1, etc)
                if (int.TryParse(estadoStr, out int estadoInt))
                {
                    estadoFiltro = estadoInt;
                }
                else if (estadoStr == "activo")
                {
                    estadoFiltro = 1;
                }
                else if (estadoStr == "inactivo")
                {
                    estadoFiltro = 0;
                }
            }

            if (estadoFiltro.HasValue)
            {
                select = select.Where(p => p.Estado == estadoFiltro.Value);
            }

            // Aplica el resto de filtros y ordenamientos (asumo que QuerySelect maneja eso)
            select = QuerySelect(select, pProductoBuscarDTO);

            // Incluye las relaciones necesarias
            select = select
                     .Include(s => s.TipoItem)
                     .Include(s => s.UniMedida);

            var productos = await select.ToListAsync();

            if (productos.Count > 0)
            {
                if (pProductoBuscarDTO.IsCount)
                {
                    pProductoBuscarDTO.Take = 0;
                    var selectCount = dbContext.Productos.AsQueryable();

                    if (estadoFiltro.HasValue)
                        selectCount = selectCount.Where(p => p.Estado == estadoFiltro.Value);

                    result.Count = await QuerySelect(selectCount, pProductoBuscarDTO).CountAsync();
                }

                productos.ForEach(s => result.Data.Add(new ProductoMantDTO
                {
                    Id = s.Id,
                    Codigo = s.Codigo,
                    IdTipoItem = s.IdTipoItem,
                    IdUniMedida = s.IdUniMedida,
                    Descripcion = s.Descripcion,
                    PrecioUni = s.PrecioUni,
                    UniMedidas = new UnidadMedidaMantDTO { Value = s.UniMedida.Value },
                    TipoItems = new TipoItemMantDTO { Value = s.TipoItem.Value },
                    Estado = s.Estado,
                    UrlImagen = s.UrlImagen
                }));
            }

            return result;
        }


        public async Task<int> CrearAsync(ProductoMantDTO pProductoMantDTO)
        {
            using var transaction = await dbContext.Database.BeginTransactionAsync();

            try
            {
                var producto = new Producto
                {
                    Codigo = pProductoMantDTO.Codigo,
                    IdTipoItem = pProductoMantDTO.IdTipoItem == 0 ? 1 : pProductoMantDTO.IdTipoItem,
                    IdUniMedida = pProductoMantDTO.IdUniMedida,
                    Descripcion = pProductoMantDTO.Descripcion,
                    PrecioUni = pProductoMantDTO.PrecioUni,
                    TipoImpuesto = pProductoMantDTO.TipoImpuesto == 0 ? (byte)1 : pProductoMantDTO.TipoImpuesto,
                    EsCompuesto = pProductoMantDTO.EsCompuesto == 0 ? (byte)1 : pProductoMantDTO.EsCompuesto,
                    Estado = 1,
                    IdCategoria = pProductoMantDTO.IdCategoria,
                    VisibleEnVentas = pProductoMantDTO.VisibleEnVentas,
                    UrlImagen = pProductoMantDTO.UrlImagen,
                };


                dbContext.Add(producto);
                await dbContext.SaveChangesAsync();

                int productoId = producto.Id;

                // unidades alternativas 
                if (pProductoMantDTO.UnidadesAlternativas != null && pProductoMantDTO.UnidadesAlternativas.Any())
                {
                    foreach (var unidades in pProductoMantDTO.UnidadesAlternativas)
                    {
                        var unidadProducto = new ProductoUnidadesMantDTO();
                        unidadProducto.IdProducto = productoId;
                        unidadProducto.IdUniMedida = unidades.IdUniMedida;
                        unidadProducto.PrecioUni = unidades.PrecioUni;
                        unidadProducto.Numerador = unidades.Numerador;
                        unidadProducto.Denominador = unidades.Denominador;


                        await unidadMedidaBL.GuardarUnidadesProductoAsync(unidadProducto);
                    }
                }
                if (pProductoMantDTO.InventarioPorBodega != null && pProductoMantDTO.InventarioPorBodega.Any())
                {
                    foreach (var inventario in pProductoMantDTO.InventarioPorBodega)
                    {
                        var inventarioMov = new InventarioMantDTO();
                        inventarioMov.IdProducto = productoId;
                        inventarioMov.IdBodega = inventario.Id;
                        inventarioMov.Cantidad = inventario.CantidadInicial;

                        await inventarioDAL.GuardarInventarioYMovimientoAsync(inventarioMov);
                    }
                }

                //  subproductos 
                if (pProductoMantDTO.Subproductos != null && pProductoMantDTO.Subproductos.Any())
                {
                    foreach (var sub in pProductoMantDTO.Subproductos)
                    {
                        var subproducto = new SubProducto
                        {
                            IdProductoPadre = productoId,
                            IdProductoHijo = sub.IdProductoHijo,
                            Cantidad = sub.Cantidad,
                            IdUniMedida = sub.IdUniMedida,
                            IdBodega = sub.IdBodega,
                            
                        };

                        dbContext.Add(subproducto);
                    }

                    await dbContext.SaveChangesAsync();
                }
                await transaction.CommitAsync();
                return productoId;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<int> EliminarAsync(ProductoMantDTO pProductoMantDTO)
        {
            var producto = await dbContext.Productos.FirstOrDefaultAsync(s => s.Id == pProductoMantDTO.Id);

            if (producto != null)
            {
                producto.Estado = 0;
                dbContext.Productos.Update(producto);
                return await dbContext.SaveChangesAsync();
            }
            else
                return 0;
        }
        public async Task<int> ModificarAsync(ProductoMantDTO pProductoMantDTO)
        {
            using var transaction = await dbContext.Database.BeginTransactionAsync();

            try
            {
                var producto = await dbContext.Productos.FirstOrDefaultAsync(s => s.Id == pProductoMantDTO.Id);

                if (producto == null)
                    return 0;

                producto.Codigo = pProductoMantDTO.Codigo;
                producto.Descripcion = pProductoMantDTO.Descripcion;
                producto.IdTipoItem = pProductoMantDTO.IdTipoItem;
                producto.IdUniMedida = pProductoMantDTO.IdUniMedida;
                producto.PrecioUni = pProductoMantDTO.PrecioUni;
                producto.TipoImpuesto = pProductoMantDTO.TipoImpuesto;
                producto.EsCompuesto = (byte)pProductoMantDTO.EsCompuesto;
                producto.UrlImagen = pProductoMantDTO.UrlImagen;


                dbContext.Update(producto);
                await dbContext.SaveChangesAsync();

                int productoId = producto.Id;

                // Agregar o actualizar unidades alternativas
                if (pProductoMantDTO.UnidadesAlternativas != null && pProductoMantDTO.UnidadesAlternativas.Any())
                {
                    foreach (var unidad in pProductoMantDTO.UnidadesAlternativas)
                    {
                        var unidadExistente = await dbContext.ProductoUnidades
                            .FirstOrDefaultAsync(x =>
                                x.IdProducto == productoId &&
                                x.IdUniMedida == unidad.IdUniMedida);

                        if (unidadExistente == null)
                        {
                            // Nueva unidad, se inserta
                            var unidadProducto = new ProductoUnidadesMantDTO
                            {
                                IdProducto = productoId,
                                IdUniMedida = unidad.IdUniMedida,
                                PrecioUni = unidad.PrecioUni,
                                Numerador = unidad.Numerador,
                                Denominador = unidad.Denominador
                            };

                            await unidadMedidaBL.GuardarUnidadesProductoAsync(unidadProducto);
                        }
                        else
                        {
                            // Ya existe, se actualiza si hay cambios
                            bool requiereActualizacion =
                                unidadExistente.PrecioUni != unidad.PrecioUni ||
                                unidadExistente.Numerador != unidad.Numerador ||
                                unidadExistente.Denominador != unidad.Denominador;

                            if (requiereActualizacion)
                            {
                                unidadExistente.PrecioUni = unidad.PrecioUni;
                                unidadExistente.Numerador = unidad.Numerador;
                                unidadExistente.Denominador = unidad.Denominador;

                                dbContext.Update(unidadExistente);
                                await dbContext.SaveChangesAsync();
                            }
                        }
                    }
                }


                // Agregar nuevas bodegas/inventario
                if (pProductoMantDTO.InventarioPorBodega != null && pProductoMantDTO.InventarioPorBodega.Any())
                {
                    foreach (var inventario in pProductoMantDTO.InventarioPorBodega)
                    {
                        bool existe = await dbContext.Inventarios.AnyAsync(x =>
                            x.IdProducto == productoId &&
                            x.IdBodega == inventario.Id);

                        if (!existe)
                        {
                            var inventarioMov = new InventarioMantDTO
                            {
                                IdProducto = productoId,
                                IdBodega = inventario.Id,
                                Cantidad = inventario.CantidadInicial
                            };

                            await inventarioDAL.GuardarInventarioYMovimientoAsync(inventarioMov);
                        }
                    }
                }

                // Sincronizar subproductos (agregar, actualizar, eliminar)
                if (pProductoMantDTO.Subproductos != null)
                {
                    // Obtener subproductos actuales desde la BD
                    var subproductosActuales = await dbContext.SubProductos
                        .Where(x => x.IdProductoPadre == productoId)
                        .ToListAsync();

                    // IDs de los subproductos nuevos
                    var nuevosIds = pProductoMantDTO.Subproductos
                        .Select(x => x.IdProductoHijo)
                        .ToHashSet();

                    // Eliminar los que ya no están en el DTO
                    var subproductosAEliminar = subproductosActuales
                        .Where(x => !nuevosIds.Contains(x.IdProductoHijo))
                        .ToList();

                    dbContext.SubProductos.RemoveRange(subproductosAEliminar);

                    // Procesar los nuevos y actualizar los existentes
                    foreach (var sub in pProductoMantDTO.Subproductos)
                    {
                        var existente = subproductosActuales
                            .FirstOrDefault(x => x.IdProductoHijo == sub.IdProductoHijo);

                        if (existente == null)
                        {
                            // Agregar nuevo subproducto
                            var nuevoSub = new SubProducto
                            {
                                IdProductoPadre = productoId,
                                IdProductoHijo = sub.IdProductoHijo,
                                Cantidad = sub.Cantidad,
                                IdUniMedida = sub.IdUniMedida
                            };

                            dbContext.SubProductos.Add(nuevoSub);
                        }
                        else
                        {
                            // Actualizar si hay cambios
                            if (existente.Cantidad != sub.Cantidad ||
                                existente.IdUniMedida != sub.IdUniMedida)
                            {
                                existente.Cantidad = sub.Cantidad;
                                existente.IdUniMedida = sub.IdUniMedida;
                                dbContext.SubProductos.Update(existente);
                            }
                        }
                    }

                    await dbContext.SaveChangesAsync();
                }


                await transaction.CommitAsync();
                return productoId;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        public async Task<ProductoMantDTO> ObtenerPorIdAsync(ProductoMantDTO pProductoMantDTO)
        {
            var producto = await dbContext.Productos
                .Include(p => p.UniMedida)
                .Include(p => p.ProductoUnidades)
                .FirstOrDefaultAsync(s => s.Id == pProductoMantDTO.Id);

            if (producto != null)
            {
                // Unidades alternativas
                var unidadesAlternativas = producto.ProductoUnidades
                    .Select(u => new ProductoUnidadesMantDTO
                    {
                        IdUniMedida = u.IdUniMedida,
                        PrecioUni = u.PrecioUni,
                        Numerador = u.Numerador,
                        Denominador = u.Denominador,
                        IdProducto = u.IdProducto,
                        Id = u.Id
                    }).ToList();

                // Inventario por bodega
                var inventarioPorBodega = await dbContext.Inventarios
                    .Where(i => i.IdProducto == producto.Id)
                    .Select(i => new BodegaInventarioDTO
                    {
                        Id = i.IdBodega,
                        CantidadInicial = i.Cantidad
                    }).ToListAsync();

                // Subproductos
                var subproductosBase = await dbContext.SubProductos
                     .Where(s => s.IdProductoPadre == producto.Id)
                     .Select(s => new ProductoComponenteDTO
                     {
                         IdProductoHijo = s.IdProductoHijo,
                         Cantidad = s.Cantidad,
                         IdUniMedida = s.IdUniMedida,
                         Descripcion = s.ProductoHijo.Descripcion,
                         IdBodega = s.IdBodega
                     }).ToListAsync();

                foreach (var sub in subproductosBase)
                {
                    sub.UnidadesAlternativas = await dbContext.ProductoUnidades
                        .Where(u => u.IdProducto == sub.IdProductoHijo)
                        .Select(u => new ProductoUnidadesMantDTO
                        {
                            IdUniMedida = u.IdUniMedida,
                            Nombre = u.UnidadMedida.Value
                        }).ToListAsync();

                    sub.InventarioPorBodega = await dbContext.Inventarios
                        .Where(i => i.IdProducto == sub.IdProductoHijo)
                        .Select(i => new InventarioPorBodegaDTO
                        {
                            Id = i.IdBodega,
                            Nombre = i.Bodega.Nombre,
                            CantidadDisponible = i.Cantidad
                        }).ToListAsync();
                }
                return new ProductoMantDTO
                {
                    Id = producto.Id,
                    Codigo = producto.Codigo,
                    Descripcion = producto.Descripcion,
                    IdTipoItem = producto.IdTipoItem,
                    IdUniMedida = producto.IdUniMedida,
                    PrecioUni = producto.PrecioUni,
                    TipoImpuesto = producto.TipoImpuesto,
                    EsCompuesto = producto.EsCompuesto,
                    UnidadesAlternativas = unidadesAlternativas,
                    InventarioPorBodega = inventarioPorBodega,
                    Subproductos = subproductosBase,
                    UrlImagen = producto.UrlImagen,
                    VisibleEnVentas = producto.VisibleEnVentas,
                    IdCategoria = producto.IdCategoria,
                };
            }
            else
            {
                return new ProductoMantDTO();
            }
        }
    

        //public async Task<List<ProductoMantDTO>> ObtenerTodosAsync(int? idSucursal = null)
        //{
        //    var productos = dbContext.Productos.Where(p => p.Estado == 1).AsQueryable();

        //    if (idSucursal.HasValue)
        //    {
        //        productos = productos.Where(p =>
        //            dbContext.Inventarios.Any(i =>
        //                i.IdProducto == p.Id &&
        //                dbContext.Bodegas.Any(b => b.Id == i.IdBodega && b.IdSucursal == idSucursal)
        //            )
        //        );
        //    }

        //    var lista = await productos
        //        .Include(s => s.UniMedida)
        //        .ToListAsync();

        //    var result = new List<ProductoMantDTO>();
        //    lista.ForEach(s => result.Add(new ProductoMantDTO
        //    {
        //        Id = s.Id,
        //        Codigo = s.Codigo,
        //        IdTipoItem = s.IdTipoItem,
        //        IdUniMedida = s.IdUniMedida,
        //        Descripcion = s.Descripcion,
        //        PrecioUni = s.PrecioUni,
        //        TipoImpuesto = s.TipoImpuesto,
        //        UniMedidas = new UnidadMedidaMantDTO { Value = s.UniMedida.Value },
        //    }));
        //    return result;
        //}

        public async Task<List<ProductoAutocompleteDTO>> AutoCompleteProducto(string query, ProductoBuscarDTO pProductoBuscarDTO)
        {
            var select = dbContext.Productos.Where(p => p.Estado == 1).AsQueryable();

            select = select.Where(s => s.Codigo.Contains(query) ||
                                       s.Descripcion.Contains(query));
            if (pProductoBuscarDTO.IdSucursal.HasValue)
            {
                select = select.Where(p =>
                    dbContext.Inventarios.Any(i =>
                        i.IdProducto == p.Id &&
                        dbContext.Bodegas.Any(b => b.Id == i.IdBodega && b.IdSucursal == pProductoBuscarDTO.IdSucursal)
                    )
                );
            }
            var productos = await select.Take(30).ToListAsync();

            var list = productos.Select(s => new ProductoAutocompleteDTO
            {
                Id = s.Id,
                Codigo = s.Codigo,
                Descripcion = s.Descripcion,
                Label = $"{s.Codigo} - {s.Descripcion}",
                Precio = s.PrecioUni,
                TipoImpuesto = s.TipoImpuesto
            }).ToList();

            return list;
        }

        public async Task<List<UnidadMedidaMantDTO>> ObtenerUnidadesPorProductoAsync(long idProducto)
        {
            var unidadesRel = await dbContext.ProductoUnidades
                .Where(pu => pu.IdProducto == idProducto)
                .ToListAsync();

            if (unidadesRel == null || unidadesRel.Count == 0)
                return new List<UnidadMedidaMantDTO>();

            var idsUnidades = unidadesRel
                .Select(pu => pu.IdUniMedida)
                .Distinct()
                .ToList();

            var unidades = await dbContext.UnidadMedidas
                .Where(u => idsUnidades.Contains(u.Id))
                .ToListAsync();

            var list = new List<UnidadMedidaMantDTO>();
            foreach (var rel in unidadesRel)
            {
                var unidad = unidades.FirstOrDefault(u => u.Id == rel.IdUniMedida);
                if (unidad != null)
                {
                    list.Add(new UnidadMedidaMantDTO
                    {
                        Id = unidad.Id,
                        Value = unidad.Value,
                        PrecioUni = rel.PrecioUni
                    });
                }
            }

            return list;
        }
        public async Task<List<UnidadMedidaMantDTO>> ObtenerUnidadesPrecioPorProductoAsync(long idProducto)
        {
            var unidadesRel = await dbContext.ProductoUnidades
                .Where(pu => pu.IdProducto == idProducto)
                .ToListAsync();

            var idsUnidades = unidadesRel.Select(pu => pu.IdUniMedida).Distinct().ToList();

            var producto = await dbContext.Productos
                .Where(p => p.Id == idProducto)
                .Select(p => new {
                    IdUnidadPrincipal = p.IdUniMedida,
                    PrecioUni = p.PrecioUni
                })
                .FirstOrDefaultAsync();

            if (producto != null && !idsUnidades.Contains(producto.IdUnidadPrincipal))
            {
                idsUnidades.Insert(0, producto.IdUnidadPrincipal);
            }

            var unidades = await dbContext.UnidadMedidas
                .Where(u => idsUnidades.Contains(u.Id))
                .ToListAsync();

            var list = new List<UnidadMedidaMantDTO>();
            foreach (var u in unidades)
            {
                var esPrincipal = (u.Id == producto?.IdUnidadPrincipal);
                decimal precio = 0;

                if (esPrincipal)
                {
                    precio = producto.PrecioUni;
                }
                else
                {
                    var rel = unidadesRel.FirstOrDefault(pu => pu.IdUniMedida == u.Id);
                    if (rel != null)
                        precio = rel.PrecioUni;
                }

                list.Add(new UnidadMedidaMantDTO
                {
                    Id = u.Id,
                    Value = esPrincipal ? $"{u.Value} (Principal)" : u.Value,
                    PrecioUni = precio
                });
            }


            return list;
        }

        public async Task<int> ActivarAsync(ProductoMantDTO pProductoMantDTO)
        {
            var producto = await dbContext.Productos.FirstOrDefaultAsync(s => s.Id == pProductoMantDTO.Id);

            if (producto != null)
            {
                producto.Estado = 1;
                dbContext.Productos.Update(producto);
                return await dbContext.SaveChangesAsync();
            }
            else
                return 0;
        }

        public async Task<List<ProductoMantDTO>> ObtenerTodosAsync(int? idSucursal = null, bool incluirInactivos = false)
        {
            var productos = dbContext.Productos.AsQueryable();

            if (!incluirInactivos)
                productos = productos.Where(p => p.Estado == 1);

            if (idSucursal.HasValue)
            {
                productos = productos.Where(p =>
                    dbContext.Inventarios.Any(i =>
                        i.IdProducto == p.Id &&
                        dbContext.Bodegas.Any(b => b.Id == i.IdBodega && b.IdSucursal == idSucursal)
                    )
                );
            }

            var lista = await productos
                .Include(s => s.UniMedida).Include(s => s.Categoria)
                .ToListAsync();

            var result = new List<ProductoMantDTO>();
            lista.ForEach(s => result.Add(new ProductoMantDTO
            {
                Id = s.Id,
                Codigo = s.Codigo,
                IdTipoItem = s.IdTipoItem,
                IdUniMedida = s.IdUniMedida,
                Descripcion = s.Descripcion,
                PrecioUni = s.PrecioUni,
                TipoImpuesto = s.TipoImpuesto,
                Estado = s.Estado,
                UniMedidas = new UnidadMedidaMantDTO { Value = s.UniMedida.Value },
                Categoria = new CategoriaMantDTO {Id = s.Categoria.Id, Nombre = s.Categoria.Nombre}
            }));

            return result;
        }

        public async Task<List<ProductoMantDTO>> ObtenerTodosVentaAsync(int? idSucursal = null, bool incluirInactivos = false)
        {
            var productos = dbContext.Productos.AsQueryable();

            if (!incluirInactivos)
                productos = productos.Where(p => p.Estado == 1 && p.VisibleEnVentas == 1);

            if (idSucursal.HasValue)
            {
                productos = productos.Where(p =>
                    dbContext.Inventarios.Any(i =>
                        i.IdProducto == p.Id &&
                        dbContext.Bodegas.Any(b => b.Id == i.IdBodega && b.IdSucursal == idSucursal)
                    )
                );
            }

            var lista = await productos
                .Include(s => s.UniMedida).Include(s => s.Categoria)
                .ToListAsync();

            var result = new List<ProductoMantDTO>();
            lista.ForEach(s => result.Add(new ProductoMantDTO
            {
                Id = s.Id,
                Codigo = s.Codigo,
                IdTipoItem = s.IdTipoItem,
                IdUniMedida = s.IdUniMedida,
                Descripcion = s.Descripcion,
                PrecioUni = s.PrecioUni,
                TipoImpuesto = s.TipoImpuesto,
                Estado = s.Estado,
                UrlImagen = s.UrlImagen,
                UniMedidas = new UnidadMedidaMantDTO { Value = s.UniMedida.Value },
                Categoria = new CategoriaMantDTO { Id = s.Categoria.Id, Nombre = s.Categoria.Nombre }
            }));

            return result;
        }
    }
}