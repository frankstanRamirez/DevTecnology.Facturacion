using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.BL.DTOs.CompraDTOs;
using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using DevTecnology.Facturacion.BL.DTOs.ProveedorDTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.BL.DTOs.VentaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.EN.CompraENs;
using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using DevTecnology.Facturacion.EN.InventarioENs;
using DevTecnology.Facturacion.EN.ProveedorENs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.DAL
{
    public class CompraDAL : ICompraBL
    {
        readonly ASCOBRADbContext dbContext;
        public readonly IInventarioBL inventarioBL;
        public CompraDAL(ASCOBRADbContext context, IInventarioBL inventarioBL)
        {
            dbContext = context;
            this.inventarioBL = inventarioBL;
        }
        internal IQueryable<Compra> QuerySelect(IQueryable<Compra> query, CompraBuscarDTO filtro)
        {
            if (filtro.Estado.HasValue)
            {
                query = query.Where(c => c.Estado == filtro.Estado.Value);
            }

            if (!string.IsNullOrWhiteSpace(filtro.Correlativo_Like))
                query = query.Where(c => c.Correlativo.Contains(filtro.Correlativo_Like));

            if (filtro.IdProveedor.HasValue)
                query = query.Where(c => c.IdProveedor == filtro.IdProveedor.Value);

            if (filtro.TipoDocumentoDTE.HasValue)
                query = query.Where(c => c.TipoDocumentoDTE == filtro.TipoDocumentoDTE);

            if (filtro.FechaDesde.HasValue)
                query = query.Where(c => c.FechaCompra >= filtro.FechaDesde.Value);

            if (filtro.FechaHasta.HasValue)
                query = query.Where(c => c.FechaCompra <= filtro.FechaHasta.Value);

            query = query.OrderByDescending(c => c.Id);

            if (filtro.Take > 0)
                query = query.Skip(filtro.Skip).Take(filtro.Take);

            return query;
        }
        public async Task<PaginacionOutputDTO<List<CompraMantDTO>>> BuscarAsync(CompraBuscarDTO filtro)
        {
            var result = new PaginacionOutputDTO<List<CompraMantDTO>>();
            result.Data = new List<CompraMantDTO>();

            var query = dbContext.Compras
            .Include(c => c.Proveedor)
            .AsQueryable();

            query = QuerySelect(query, filtro);

            var compras = await query.ToListAsync();

            if (compras.Count > 0)
            {
                if (filtro.IsCount)
                {
                    filtro.Take = 0;
                    var countQuery = dbContext.Compras.AsQueryable();
                    result.Count = await QuerySelect(countQuery, filtro).CountAsync();
                }

                result.Data = compras.Select(c => new CompraMantDTO
                {
                    Id = c.Id,
                    Correlativo = c.Correlativo,
                    FechaCompra = c.FechaCompra,
                    IdProveedor = c.IdProveedor,
                    TipoDocumentoDTE = c.TipoDocumentoDTE,
                    CondicionOperacion = c.CondicionOperacion,
                    TotalNoSujeto = c.TotalNoSujeto,
                    TotalExenta = c.TotalExenta,
                    TotalGravada = c.TotalGravada,
                    TotalIVA = c.TotalIVA,
                    MontoTotalOperacion = c.MontoTotalOperacion,
                    Comentarios = c.Comentarios,
                    IdSucursal = c.IdSucursal,
                    Estado = c.Estado,

                    Proveedor = c.Proveedor != null ? new ProveedorMantDTO
                    {
                        Id = c.Proveedor.Id,
                        Nombre = c.Proveedor.Nombre
                    } : null
                }).ToList();

            }

            return result;
        }

        public async Task<CompraMantDTO> ObtenerCompraPorIdAsync(int id)
        {
            var compra = await dbContext.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.DetalleCompras)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (compra == null) return null;

            return new CompraMantDTO
            {
                Id = compra.Id,
                Correlativo = compra.Correlativo,
                FechaCompra = compra.FechaCompra,
                IdProveedor = compra.IdProveedor,
                TipoDocumentoDTE = compra.TipoDocumentoDTE,
                CondicionOperacion = compra.CondicionOperacion,
                TotalNoSujeto = compra.TotalNoSujeto,
                TotalExenta = compra.TotalExenta,
                TotalGravada = compra.TotalGravada,
                TotalIVA = compra.TotalIVA,
                MontoTotalOperacion = compra.MontoTotalOperacion,
                Comentarios = compra.Comentarios,
                IdSucursal = compra.IdSucursal,
                Estado = compra.Estado,
                Proveedor = compra.Proveedor != null ? new ProveedorMantDTO
                {
                    Id = compra.Proveedor.Id,
                    Nombre = compra.Proveedor.Nombre
                } : null,
                DetalleCompras = compra.DetalleCompras.Select(d => new DetalleCompraMantDTO
                {
                    IdProducto = d.IdProducto,
                    Descripcion = d.Descripcion,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    UnidadMedida = d.UnidadMedida,
                    IvaItem = d.IvaItem,
                    VentaExenta = d.VentaExenta,
                    VentaGravada = d.VentaGravada,
                    VentaNoSujeta = d.VentaNoSujeta,
                    TipoItem = d.TipoItem,
                    IdBodega = d.IdBodega
                }).ToList()
            };
        }


        public async Task<CompraMantDTO> UpdateCorrelativo(CompraMantDTO pCompra, bool IsUpdate = false)
        {
            var correlativo = await dbContext.Correlativos.Where(s => s.Tipo == 4 && s.IdSucursal == pCompra.IdSucursal).FirstOrDefaultAsync();
            if (correlativo != null)
            {
                correlativo.Valor += 1;
                if (IsUpdate)
                {
                    correlativo.UltFechaActualizacion = DateTime.Now;
                    dbContext.Correlativos.Update(correlativo);
                }
                pCompra.Correlativo = correlativo.Valor.ToString().PadLeft(8, '0');
            }
            return pCompra;
        }
        public async Task<long> GuardarCompraAsync(CompraMantDTO compraMantDTO)
        {
            using var transaction = await dbContext.Database.BeginTransactionAsync();
            compraMantDTO = await UpdateCorrelativo(compraMantDTO, true);

            try
            {
                var compra = new Compra
                {
                    Correlativo = compraMantDTO.Correlativo,
                    NumeroControlDTE = compraMantDTO.NumeroControlDTE,
                    FechaCompra = compraMantDTO.FechaCompra,
                    IdProveedor = compraMantDTO.IdProveedor,
                    TipoDocumentoDTE = compraMantDTO.TipoDocumentoDTE,
                    CondicionOperacion = compraMantDTO.CondicionOperacion,
                    TotalNoSujeto = compraMantDTO.TotalNoSujeto,
                    TotalExenta = compraMantDTO.TotalExenta,
                    TotalGravada = compraMantDTO.TotalGravada,
                    TotalIVA = compraMantDTO.TotalIVA,
                    MontoTotalOperacion = compraMantDTO.MontoTotalOperacion,
                    Comentarios = compraMantDTO.Comentarios,
                    IdSucursal = compraMantDTO.IdSucursal,
                    Estado = 1
                };

                await dbContext.Compras.AddAsync(compra);
                await dbContext.SaveChangesAsync();

                foreach (var detalleDTO in compraMantDTO.DetalleCompras)
                {
                    var detalle = new DetalleCompra
                    {
                        IdCompra = compra.Id,
                        IdProducto = detalleDTO.IdProducto,
                        Descripcion = detalleDTO.Descripcion ?? "",
                        Cantidad = detalleDTO.Cantidad,
                        PrecioUnitario = detalleDTO.PrecioUnitario,
                        SubTotal = detalleDTO.Cantidad * detalleDTO.PrecioUnitario,
                        TipoImpuesto = detalleDTO.TipoImpuesto,
                        MontoDescuento = 0m,
                        UnidadMedida = detalleDTO.UnidadMedida,
                        IvaItem = detalleDTO.IvaItem,
                        VentaExenta = detalleDTO.VentaExenta,
                        VentaGravada = detalleDTO.VentaGravada,
                        VentaNoSujeta = detalleDTO.VentaNoSujeta,
                        IdBodega = detalleDTO.IdBodega,
                        TipoItem = detalleDTO.TipoItem,

                    };

                    await dbContext.DetalleCompras.AddAsync(detalle);

                    var inventarioDTO = new InventarioMantDTO
                    {
                        IdProducto = detalleDTO.IdProducto,
                        IdBodega = detalleDTO.IdBodega,
                        Cantidad = detalleDTO.Cantidad,
                        IdCompra = compra.Id,
                        InventarioMovimientoMantDTO = new InventarioMovimientoMantDTO
                        {
                            Referencia = $"compra {compra.Id}",
                            Observaciones = "Aumento de inventario por compra"
                        },
                        IdUniMedida = detalleDTO.UnidadMedida
                    };

                    await inventarioBL.ActualizarInventarioPorCompraAsync(inventarioDTO);
                }

                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return compra.Id;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task AnularCompraAsync(long idCompra)
        {
            using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                var compra = await dbContext.Compras
                    .Include(c => c.DetalleCompras)
                    .FirstOrDefaultAsync(c => c.Id == idCompra);

                if (compra == null)
                    throw new Exception("Compra no encontrada.");

                if (compra.Estado == 0) // Si ya está anulada
                    throw new Exception("La compra ya ha sido anulada.");

                foreach (var detalle in compra.DetalleCompras)
                {
                    var inventarioDTO = new InventarioMantDTO
                    {
                        IdProducto = detalle.IdProducto,
                        IdBodega = detalle.IdBodega,
                        Cantidad = detalle.Cantidad,
                        IdCompra = compra.Id,
                        IdUniMedida = detalle.UnidadMedida,
                        InventarioMovimientoMantDTO = new InventarioMovimientoMantDTO
                        {
                            Referencia = $"Anulacion compra {compra.Id}",
                            Observaciones = "Salida por anulación de compra"
                        }
                    };

                    await inventarioBL.RestarInventarioPorCompraAnuladaAsync(inventarioDTO);
                }

                compra.Estado = 0;
                dbContext.Compras.Update(compra);

                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<decimal> ObtenerTotalCompraHoyAsync()
        {
            var hoy = DateTime.Today;
            var mañana = hoy.AddDays(1);

            return await dbContext.Compras
                .Where(v => v.FechaCompra >= hoy && v.FechaCompra < mañana && v.Estado == 1)
                .SumAsync(v => (decimal?)v.MontoTotalOperacion) ?? 0m;
        }

        public async Task<decimal> ObtenerTotalComprasAnuladasHoyAsync()
        {
            var hoy = DateTime.Today;
            var mañana = hoy.AddDays(1);

            return await dbContext.Compras
                .Where(c => c.FechaCompra >= hoy
                            && c.FechaCompra < mañana
                            && c.Estado == 0)
                .SumAsync(c => c.MontoTotalOperacion);
        }


        public async Task<long> ImportarCompraJsonAsync(FacturaDTO dte, int sucursalId)
        {

            var existe = await dbContext.Compras
                .AnyAsync(c => c.NumeroControlDTE == dte.identificacion.numeroControl);
            if (existe)
            {
                throw new Exception($"La factura con Número de Control {dte.identificacion.numeroControl} ya fue importada.");
            }

            try
            {
                var proveedor = await dbContext.Proveedores
                    .FirstOrDefaultAsync(p => p.NIT == dte.emisor.nit);

                if (proveedor == null)
                {
                    proveedor = new Proveedor
                    {
                        Nombre = dte.emisor.nombre,
                        NIT = dte.emisor.nit,
                        NRC = dte.emisor.nrc,
                        Telefono = dte.emisor.telefono,
                        Correo = dte.emisor.correo,
                        NombreComercial = dte.emisor.nombreComercial,
                        TipoEstablecimiento = dte.emisor.tipoEstablecimiento,
                        CodEstable = dte.emisor.codEstable,
                        CodPuntoVenta = dte.emisor.codPuntoVenta,
                        CodEstableMH = dte.emisor.codEstableMH,
                        CodPuntoVentaMH = dte.emisor.codPuntoVentaMH,
                        IdCodActividad = int.TryParse(dte.emisor.codActividad, out int cod) ? cod : (int?)null,
                        DescActividad = dte.emisor.descActividad,
                        Departamento = dte.emisor.direccion?.departamento,
                        Municipio = dte.emisor.direccion?.municipio,
                        Complemento = dte.emisor.direccion?.complemento,
                        Estado = 1
                    };

                    dbContext.Proveedores.Add(proveedor);
                    await dbContext.SaveChangesAsync();
                }

                DateTime fechaCompra = DateTime.Now;
                if (DateTime.TryParse(dte?.identificacion?.fecEmi, out DateTime fechaEmision))
                {
                    fechaCompra = fechaEmision;
                }

                var compraMantDTO = new CompraMantDTO
                {
                    FechaCompra = fechaCompra,
                    NumeroControlDTE = dte.identificacion.numeroControl,
                    IdProveedor = proveedor.Id,
                    CondicionOperacion = dte.resumen.condicionOperacion ?? 0,
                    TipoDocumentoDTE = (byte)(int.TryParse(dte.identificacion.tipoDte, out int tipo) ? tipo : 0),
                    TotalGravada = dte.resumen?.totalGravada ?? 0m,
                    TotalIVA = dte.resumen?.totalIva ?? 0m,
                    MontoTotalOperacion = dte.resumen?.montoTotalOperacion ?? 0m,
                    Comentarios = $"Factura electrónica importada (Control DTE: {dte.identificacion.numeroControl})",
                    IdSucursal = sucursalId,
                    Estado = 1,
                    DetalleCompras = new List<DetalleCompraMantDTO>()
                };

                // --- Detalle y productos ---
                foreach (var d in dte.cuerpoDocumento)
                {
                    var producto = await dbContext.Productos
                        .FirstOrDefaultAsync(p =>
                            (!string.IsNullOrEmpty(d.codigo) && p.Codigo == d.codigo)
                            || p.Descripcion == d.descripcion);

                    if (producto == null)
                    {
                        var categoriaDefault = await dbContext.Categorias
                            .FirstOrDefaultAsync(c => c.Nombre == "VARIOS");
                        if (categoriaDefault == null)
                        {
                            categoriaDefault = new Categoria { Nombre = "VARIOS" };
                            dbContext.Categorias.Add(categoriaDefault);
                            await dbContext.SaveChangesAsync();
                        }
                        var tipoItems = await dbContext.TipoItems
                            .FirstOrDefaultAsync(t => t.Id == d.tipoItem);
                        producto = new Producto
                        {
                            Descripcion = d.descripcion,
                            Codigo = d.codigo ?? "",
                            IdTipoItem = tipoItems.Id,
                            PrecioUni = d.precioUni ?? 0m,
                            IdUniMedida = (byte)(d.uniMedida),
                            IdCategoria = categoriaDefault.Id,
                            Estado = 1
                        };

                        dbContext.Productos.Add(producto);
                        await dbContext.SaveChangesAsync();
                    }

                    compraMantDTO.DetalleCompras.Add(new DetalleCompraMantDTO
                    {
                        IdProducto = producto.Id,
                        Descripcion = d.descripcion,
                        Cantidad = d.cantidad ?? 0m,
                        PrecioUnitario = d.precioUni ?? 0m,
                        IvaItem = d.ivaItem ?? 0m,
                        VentaGravada = d.ventaGravada ?? 0m,
                        VentaExenta = d.ventaExenta ?? 0m,
                        VentaNoSujeta = d.ventaNoSuj ?? 0m,
                        MontoDescuento = d.montoDescu ?? 0m,
                        UnidadMedida = (byte)(d.uniMedida),
                        TipoItem = (byte)(d.tipoItem ),
                        IdBodega = 1
                    });
                }

                var compraId = await GuardarCompraAsync(compraMantDTO);

                return compraId;
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                throw new Exception($"Error al importar la factura: {inner}");
            }
        }

        public async Task<PaginacionOutputDTO<List<LibroCompraDTO>>> GenerarLibroComprasAsync(CompraBuscarDTO pCompra)
        {
            var result = new PaginacionOutputDTO<List<LibroCompraDTO>>();
            result.Data = new List<LibroCompraDTO>();

            var query = dbContext.Compras
                .Include(c => c.Proveedor)
                .AsQueryable();

            query = QuerySelect(query, pCompra);

            var compras = await query.ToListAsync();

            if (compras.Count > 0)
            {
                if (pCompra.IsCount)
                {
                    pCompra.Take = 0;
                    var countQuery = dbContext.Compras
                        .Where(c => c.TipoDocumentoDTE == 3)
                        .AsQueryable();
                }

                result.Data = compras.Select(c => new LibroCompraDTO
                {
                    FechaCompra = c.FechaCompra,
                    NumeroControlDTE = c.NumeroControlDTE,
                    CorrelativoInterno = c.Correlativo,
                    TipoDTE = c.TipoDocumentoDTE,
                    NITProveedor = c.Proveedor?.NIT ?? "",
                    NombreProveedor = c.Proveedor?.Nombre ?? "",
                    TotalGravado = c.TotalGravada,
                    TotalExento = c.TotalExenta,
                    TotalNoSujeto = c.TotalNoSujeto,
                    IVA = c.TotalIVA,
                    MontoTotalOperacion = c.MontoTotalOperacion,
                    Comentarios = c.Comentarios
                }).ToList();
            }

            return result;
        }

    }
}
