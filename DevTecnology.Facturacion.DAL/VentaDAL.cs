using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using DevTecnology.Facturacion.BL.DTOs.VentaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.EN.CajaENs;
using DevTecnology.Facturacion.EN.VentaENs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration; 


namespace DevTecnology.Facturacion.DAL
{
    internal class VentaDAL : IVentaBL
    {
        readonly ASCOBRADbContext dbContext;
        readonly IInventarioBL inventarioBL;
        private readonly IConfiguration _config;

        public VentaDAL(ASCOBRADbContext pDbContext, IInventarioBL pInventarioBL, IConfiguration config)
        {
            dbContext = pDbContext;
            inventarioBL = pInventarioBL;
            _config = config;

        }

        internal IQueryable<Venta> QuerySelect(IQueryable<Venta> pQuery, VentaBuscarDTO pventasBuscarDTO)
        {
            if (!string.IsNullOrWhiteSpace(pventasBuscarDTO.Venta_Corrlativo_Like))
                pQuery = pQuery.Where(s => s.Correlativo.Contains(pventasBuscarDTO.Venta_Corrlativo_Like));

            if (DateTime.TryParse(pventasBuscarDTO.FechaInicio, out var fechaInicio))
            {
                pQuery = pQuery.Where(s => s.FechaVenta >= fechaInicio);
            }

            if (DateTime.TryParse(pventasBuscarDTO.FechaFinal, out var fechaFin))
            {
                fechaFin = fechaFin.Date.AddDays(1);
                pQuery = pQuery.Where(s => s.FechaVenta < fechaFin);
            }

            if (pventasBuscarDTO.Estado.HasValue)
            {
                pQuery = pQuery.Where(s => s.Estado == pventasBuscarDTO.Estado.Value);
            }
            else
            {
               
                pQuery = pQuery.Where(s => s.Estado == 1);
            }
            if (pventasBuscarDTO.Venta_Tipo_Like > 0)
                pQuery = pQuery.Where(s => s.CondicionOperacion == pventasBuscarDTO.Venta_Tipo_Like);

            pQuery = pQuery.OrderByDescending(s => s.Id);

            if (pventasBuscarDTO.Take > 0)
                pQuery = pQuery.Skip(pventasBuscarDTO.Skip).Take(pventasBuscarDTO.Take);

            return pQuery;
        }


        public async Task<VentaMantDTO> ObtenerVentaPorIdParaFE(long id)
        {
            var venta = await dbContext.Ventas
                 .Where(v => v.Id == id)
                 .Include(v => v.Cliente)
                     .ThenInclude(c => c.ClienteDireccion)
                 .Include(v => v.Cliente)
                     .ThenInclude(c => c.ClienteTelefono)
                 .Include(v => v.DetalleVenta)
                 .FirstOrDefaultAsync();


            if (venta != null)
            {
                return new VentaMantDTO
                {
                    Id = venta.Id,
                    Correlativo = venta.Correlativo,
                    FechaVenta = venta.FechaVenta,
                    IdCliente = venta.IdCliente,
                    TipoDocumentoDTE = venta.TipoDocumentoDTE,
                    CondicionOperacion = venta.CondicionOperacion,
                    TieneFacturaElectronica = venta.TieneFacturaElectronica,
                    Invalidacion = venta.Invalidacion.Value,
                    TieneFacturaInvalidada = venta.TieneFacturaInvalidada,
                    TotalNoSujeto = venta.TotalNoSujeto,
                    TotalExenta = venta.TotalExenta,
                    TotalGravada = venta.TotalGravada,
                    TotalIVA = venta.TotalIVA,
                    MontoTotalOperacion = venta.MontoTotalOperacion,
                    Comentarios = venta.Comentarios,
                    IdSucursal = venta.IdSucursal,
                    ClienteAnonimoNombre = venta.Cliente == null ? venta.NombreCliente : null,
                    ClienteAnonimoCorreo = venta.Cliente == null ? venta.CorreoCliente : null,
                    EntregoCliente = venta.EntregoCliente,
                    Cambio = venta.Cambio,


                    Cliente = venta.Cliente != null ? new ClienteMantDTO
                    {
                        Id = venta.Cliente.Id,
                        Nombre = venta.Cliente.Nombre,
                        Apellido = venta.Cliente.Apellido,
                        DUI = venta.Cliente.DUI,
                        Email = venta.Cliente.Email,
                        NombreComercial = venta.Cliente.NombreComercial,
                        Departamento = venta.Cliente.Departamento,
                        Domicilio = venta.Cliente.Domicilio,
                        NIT = venta.Cliente.NIT,
                        NRC = venta.Cliente.NRC,
                        IdCodActividad = venta.Cliente.IdCodActividad,
                        DescActividad = venta.Cliente.DescActividad,
                        ClienteDireccion = venta.Cliente.ClienteDireccion.Select(d => new ClienteDireccionMantDTO
                        {
                            Id = d.Id,
                            IdCliente = d.IdCliente,
                            Direccion = d.Direccion
                        }).ToList(),
                        Telefono = venta.Cliente.ClienteTelefono.Select(d => new ClienteTelefonoMantDTO
                        {
                            Id = d.Id,
                            IdCliente = d.IdCliente,
                            Telefono = d.Telefono
                        }).ToList()
                    } : null,
                    DetalleVentas = venta.DetalleVenta.Select(d => new DetalleVentaMantDTO
                    {
                        Id = d.Id,
                        Descripcion = d.Descripcion,
                        IdProducto = d.IdProducto,
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario,
                        SubTotal = d.SubTotal,
                        EsGravado = d.EsGravado,
                        VentaExenta = d.VentaExenta,
                        IvaItem = d.IvaItem,
                        VentaGravada = d.VentaGravada,
                        VentaNoSujeta = d.VentaNoSujeta,
                        TipoItem = d.TipoItem,
                        IdUniMedida = d.UnidadMedida,
                        MontoDescuento = d.MontoDescuento,
                        TipoImpuesto = d.TipoImpuesto,
                        DescuentoPorcentaje = d.DescuentoPorcentaje
                    }).ToList()
                };
            }
            else
            {
                return new VentaMantDTO(); 
            }
        }
        public async Task<VentaMantDTO> UpdateCorrelativo(VentaMantDTO pVenta, bool IsUpdate = false)
        {
            var correlativo = await dbContext.Correlativos
                .Where(s => s.Tipo == pVenta.TipoCorrelativo && s.IdSucursal == pVenta.IdSucursal) 
                .FirstOrDefaultAsync();

            if (correlativo != null)
            {
              
                correlativo.Valor += 1;

                if (IsUpdate)
                {
                    correlativo.UltFechaActualizacion = DateTime.Now;
                    await dbContext.SaveChangesAsync();

                }
                dbContext.Correlativos.Update(correlativo);

                pVenta.Correlativo = correlativo.Valor.ToString().PadLeft(8, '0');
          

            }

            return pVenta;
        }

        //public async Task<long> GuardarVentaAsync(VentaMantDTO ventaMantDTO)
        //{
        //    using var transaction = await dbContext.Database.BeginTransactionAsync();
        //    ventaMantDTO = await UpdateCorrelativo(ventaMantDTO, true);

        //    try
        //    {
        //        ventaMantDTO.FechaVenta = DateTime.Now;

        //        var venta = new Venta
        //        {
        //            Correlativo = ventaMantDTO.Correlativo,
        //            FechaVenta = ventaMantDTO.FechaVenta,
        //            IdCliente = ventaMantDTO.IdCliente > 0 ? ventaMantDTO.IdCliente : null,
        //            TipoDocumentoDTE = ventaMantDTO.TipoDocumentoDTE,
        //            CondicionOperacion = ventaMantDTO.CondicionOperacion,
        //            TieneFacturaElectronica = ventaMantDTO.TieneFacturaElectronica,
        //            Invalidacion = ventaMantDTO.Invalidacion,
        //            TieneFacturaInvalidada = ventaMantDTO.TieneFacturaInvalidada,
        //            TotalNoSujeto = ventaMantDTO.TotalNoSujeto,
        //            TotalExenta = ventaMantDTO.TotalExenta,
        //            TotalGravada = ventaMantDTO.TotalGravada,
        //            TotalIVA = ventaMantDTO.TotalIVA,
        //            MontoTotalOperacion = ventaMantDTO.MontoTotalOperacion,
        //            Comentarios = ventaMantDTO.Comentarios,
        //            CorreoCliente = ventaMantDTO.ClienteAnonimoCorreo,
        //            NombreCliente = ventaMantDTO.ClienteAnonimoNombre,
        //            IdSucursal = ventaMantDTO.IdSucursal,
        //            PlazoCredito = ventaMantDTO.PlazoCredito,
        //            UnidadPlazoCredito = ventaMantDTO.UnidadPlazoCredito,
        //            Estado = 1,
        //            EntregoCliente = ventaMantDTO.EntregoCliente,
        //            Cambio = ventaMantDTO.Cambio,

        //        };

        //        await dbContext.Ventas.AddAsync(venta);
        //        await dbContext.SaveChangesAsync();

        //        foreach (var detalleDTO in ventaMantDTO.DetalleVentas)
        //        {
        //            var detalle = new DetalleVenta
        //            {
        //                IdVenta = venta.Id,
        //                IdProducto = detalleDTO.IdProducto,
        //                Descripcion = detalleDTO.Descripcion ?? "",
        //                Cantidad = detalleDTO.Cantidad,
        //                PrecioUnitario = detalleDTO.PrecioUnitario,
        //                SubTotal = detalleDTO.Cantidad * detalleDTO.PrecioUnitario,
        //                TipoImpuesto = detalleDTO.TipoImpuesto,
        //                MontoDescuento = detalleDTO.MontoDescuento,
        //                UnidadMedida = detalleDTO.IdUniMedida,
        //                IvaItem = detalleDTO.IvaItem,
        //                VentaExenta = detalleDTO.VentaExenta,
        //                VentaGravada = detalleDTO.VentaGravada,
        //                VentaNoSujeta = detalleDTO.VentaNoSujeta,
        //                IdBodega = detalleDTO.IdBodega,
        //                DescuentoPorcentaje = detalleDTO.DescuentoPorcentaje,

        //            };

        //            await dbContext.DetalleVentas.AddAsync(detalle);

        //            var inventarioDTO = new InventarioMantDTO
        //            {
        //                IdProducto = detalleDTO.IdProducto,
        //                IdBodega = detalleDTO.IdBodega,
        //                Cantidad = detalleDTO.Cantidad, 
        //                IdVenta = venta.Id,
        //                InventarioMovimientoMantDTO = new InventarioMovimientoMantDTO
        //                {
        //                    Referencia = $"Venta {venta.Id}",
        //                    Observaciones = "Descontar inventario por venta",
        //                    TipoMovimiento = InventarioMovimientoMantDTO.EnumTipoMovimiento.VENTA
        //                },
        //                IdUniMedida = detalleDTO.IdUniMedida
        //            };

        //            await inventarioBL.ActualizarInventarioPorVentaAsync(inventarioDTO);
        //        }
        //        if (venta.CondicionOperacion == 1) // contado
        //        {
        //            var turnoAbierto = await dbContext.CajaTurnos
        //                .FirstOrDefaultAsync(t => t.Estado == TurnoCajaMantDTO.ENUMEstado.ABIERTO);

        //            if (turnoAbierto == null)
        //                throw new InvalidOperationException("No hay turno de caja abierto.");

        //            // Asignar la venta al turno
        //            venta.IdTurnoCaja = turnoAbierto.Id;
        //            dbContext.Ventas.Update(venta); // marcar para actualizar

        //            var movimiento = new MovimientoCaja
        //            {
        //                IdTurno = turnoAbierto.Id,
        //                Tipo = ENUMMovimiento.INGRESO,
        //                Concepto = "Venta contado",
        //                Referencia = $"Venta {venta.Id}",
        //                Monto = venta.MontoTotalOperacion,
        //                Fecha = DateTime.Now,
        //                IdUsuario = turnoAbierto.IdUsuario
        //            };

        //            await dbContext.MovimientoCajas.AddAsync(movimiento);
        //            await dbContext.SaveChangesAsync();
        //        }

        //        await dbContext.SaveChangesAsync();
        //        await transaction.CommitAsync();

        //        return venta.Id;
        //    }
        //    catch (Exception)
        //    {
        //        await transaction.RollbackAsync();
        //        throw;
        //    }
        //}

        public async Task<long> GuardarVentaAsync(VentaMantDTO ventaMantDTO)
        {
            var valor = _config["ConfiguracionSistema:UsarCaja"];
            bool usarCaja = !string.IsNullOrEmpty(valor) && bool.Parse(valor);

            using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                ventaMantDTO = await UpdateCorrelativo(ventaMantDTO, true);
                ventaMantDTO.FechaVenta = DateTime.Now;
                var venta = new Venta
                {
                    Correlativo = ventaMantDTO.Correlativo,
                    FechaVenta = ventaMantDTO.FechaVenta,
                    IdCliente = ventaMantDTO.IdCliente > 0 ? ventaMantDTO.IdCliente : null,
                    TipoDocumentoDTE = ventaMantDTO.TipoDocumentoDTE,
                    CondicionOperacion = ventaMantDTO.CondicionOperacion,
                    FormaPago = ventaMantDTO.FormaPago,
                    TieneFacturaElectronica = ventaMantDTO.TieneFacturaElectronica,
                    Invalidacion = ventaMantDTO.Invalidacion,
                    TieneFacturaInvalidada = ventaMantDTO.TieneFacturaInvalidada,
                    TotalNoSujeto = ventaMantDTO.TotalNoSujeto,
                    TotalExenta = ventaMantDTO.TotalExenta,
                    TotalGravada = ventaMantDTO.TotalGravada,
                    TotalIVA = ventaMantDTO.TotalIVA,
                    MontoTotalOperacion = ventaMantDTO.MontoTotalOperacion,
                    Comentarios = ventaMantDTO.Comentarios,
                    CorreoCliente = ventaMantDTO.ClienteAnonimoCorreo,
                    NombreCliente = ventaMantDTO.ClienteAnonimoNombre,
                    IdSucursal = ventaMantDTO.IdSucursal,
                    PlazoCredito = ventaMantDTO.PlazoCredito,
                    UnidadPlazoCredito = ventaMantDTO.UnidadPlazoCredito,
                    Estado = 1,
                    EntregoCliente = ventaMantDTO.EntregoCliente,
                    Cambio = ventaMantDTO.Cambio,
                };

                if (usarCaja && ventaMantDTO.CondicionOperacion == 1)
                {
                    var turnoAbierto = await dbContext.CajaTurnos
                        .FirstOrDefaultAsync(t => t.Estado == TurnoCajaMantDTO.ENUMEstado.ABIERTO);
                    if (turnoAbierto == null)
                        throw new InvalidOperationException("No hay turno de caja abierto.");
                    venta.IdTurnoCaja = turnoAbierto.Id;
                }
                else
                {
                    venta.IdTurnoCaja = null; 
                }

                await dbContext.Ventas.AddAsync(venta);
                await dbContext.SaveChangesAsync(); 

                foreach (var detalleDTO in ventaMantDTO.DetalleVentas)
                {
                    if (detalleDTO.Cantidad <= 0 || detalleDTO.PrecioUnitario <= 0)
                        throw new InvalidOperationException("Cantidad o precio unitario no válido.");

                    var detalle = new DetalleVenta
                    {
                        IdVenta = venta.Id,
                        IdProducto = detalleDTO.IdProducto,
                        Descripcion = detalleDTO.Descripcion ?? "",
                        Cantidad = detalleDTO.Cantidad,
                        PrecioUnitario = detalleDTO.PrecioUnitario,
                        SubTotal = detalleDTO.Cantidad * detalleDTO.PrecioUnitario,
                        TipoImpuesto = detalleDTO.TipoImpuesto,
                        MontoDescuento = detalleDTO.MontoDescuento,
                        UnidadMedida = detalleDTO.IdUniMedida,
                        IvaItem = detalleDTO.IvaItem,
                        VentaExenta = detalleDTO.VentaExenta,
                        VentaGravada = detalleDTO.VentaGravada,
                        VentaNoSujeta = detalleDTO.VentaNoSujeta,
                        IdBodega = detalleDTO.IdBodega,
                        DescuentoPorcentaje = detalleDTO.DescuentoPorcentaje,
                    };
                    await dbContext.DetalleVentas.AddAsync(detalle);

                    var inventarioDTO = new InventarioMantDTO
                    {
                        IdProducto = detalleDTO.IdProducto,
                        IdBodega = detalleDTO.IdBodega,
                        Cantidad = detalleDTO.Cantidad,
                        IdVenta = venta.Id,
                        InventarioMovimientoMantDTO = new InventarioMovimientoMantDTO
                        {
                            Referencia = $"Venta {venta.Id}",
                            Observaciones = "Descontar inventario por venta",
                            TipoMovimiento = InventarioMovimientoMantDTO.EnumTipoMovimiento.VENTA
                        },
                        IdUniMedida = detalleDTO.IdUniMedida
                    };
                    await inventarioBL.ActualizarInventarioPorVentaAsync(inventarioDTO);
                }

                if (usarCaja && ventaMantDTO.CondicionOperacion == 1)
                {
                    var turnoAbierto = await dbContext.CajaTurnos
                        .FirstOrDefaultAsync(t => t.Estado == TurnoCajaMantDTO.ENUMEstado.ABIERTO);
                    var movimiento = new MovimientoCaja
                    {
                        IdTurno = turnoAbierto.Id,
                        Tipo = ENUMMovimiento.INGRESO,
                        Concepto = "Venta contado",
                        Referencia = $"Venta {venta.Id}",
                        Monto = venta.MontoTotalOperacion,
                        Fecha = DateTime.Now,
                        IdUsuario = turnoAbierto.IdUsuario
                    };
                    await dbContext.MovimientoCajas.AddAsync(movimiento);
                }

                // Guarda todo lo demás
                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return venta.Id;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<PaginacionOutputDTO<List<VentaMantDTO>>> BuscarAsync(VentaBuscarDTO pventaBuscarDTO)
        {
            var result = new PaginacionOutputDTO<List<VentaMantDTO>>();
            result.Data = new List<VentaMantDTO>();

            var select = dbContext.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.DetalleVenta) // 👈 Incluimos detalles
                    .ThenInclude(d => d.Producto) // opcional: si necesitas nombre del producto
                .Where(v => v.IdSucursal == pventaBuscarDTO.IdSucursal && v.Estado == 1);

            // Aplica filtros
            select = QuerySelect(select, pventaBuscarDTO);

            // Ejecuta la consulta principal
            var ventas = await select
                .OrderByDescending(v => v.FechaVenta)
                .ToListAsync();
            if (ventas.Count > 0)
            {
                // Si se requiere el conteo total
                if (pventaBuscarDTO.IsCount)
                {
                    pventaBuscarDTO.Take = 0; // Quita la paginación para contar todo
                    var selectCount = dbContext.Ventas.AsQueryable();
                    result.Count = await QuerySelect(selectCount, pventaBuscarDTO).CountAsync();
                }

                // 👉 Obtenemos los IDs de las ventas que trajimos
                var ventasIds = ventas.Select(v => v.Id).ToList();

                // 👉 Traemos solo las ventas que tienen DTE en FEGOSVData
                var ventasConDTE = await dbContext.FEGOSVData
                    .Where(fe => ventasIds.Contains(fe.IdRow) && fe.Tabla == "ventas")
                    .Select(fe => fe.IdRow)
                    .Distinct()
                    .ToListAsync();

                // 👉 Ahora mapeamos
                foreach (var v in ventas)
                {
                    result.Data.Add(new VentaMantDTO
                    {
                        Id = v.Id,
                        Correlativo = v.Correlativo,
                        FechaVenta = v.FechaVenta,
                        Comentarios = v.Comentarios,
                        MontoTotalOperacion = v.MontoTotalOperacion,
                        TipoDocumentoDTE = v.TipoDocumentoDTE,
                        CondicionOperacion = v.CondicionOperacion,
                        TieneFacturaElectronica = v.TieneFacturaElectronica,
                        IdSucursal = v.IdSucursal,
                        TieneDTE = ventasConDTE.Contains(v.Id), // 👈 se marca aquí
                        Cliente = v.Cliente != null ? new ClienteMantDTO
                        {
                            Id = v.Cliente.Id,
                            Nombre = v.Cliente.Nombre
                        } : null,
                        DetalleVentas = v.DetalleVenta?.Select(d => new DetalleVentaMantDTO
                        {
                            Id = d.Id,
                            Descripcion = d.Producto?.Descripcion ?? "(sin nombre)",
                            Cantidad = d.Cantidad,
                            PrecioUnitario = d.PrecioUnitario
                        }).ToList()
                    });
                }
            }

            return result;
        }

        public async Task<VentaMantDTO> ObtenerVentaPorIdAsync(int id)
        {
            var venta = await dbContext.Ventas
                                 .Include(v => v.Cliente)
                                 .Include(v => v.DetalleVenta) 
                                 .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
            {
                throw new Exception($"No se encontró la venta con Id {id}");
            }
            venta.Cliente ??= new Cliente();



            if (venta == null)
            {
                return null; 
            }

            var detalles = await dbContext.DetalleVentas
                .Where(d => d.IdVenta == id)
                .ToListAsync();

            var ventaMantDTO = new VentaMantDTO
            {
                Id = venta.Id,
                Correlativo = venta.Correlativo,
                FechaVenta = venta.FechaVenta,
                IdCliente = venta.IdCliente,
                TipoDocumentoDTE = venta.TipoDocumentoDTE,
                CondicionOperacion = venta.CondicionOperacion,
                TieneFacturaElectronica = venta.TieneFacturaElectronica,
                Invalidacion = venta.Invalidacion.Value,
                TieneFacturaInvalidada = venta.TieneFacturaInvalidada,
                TotalNoSujeto = venta.TotalNoSujeto,
                TotalExenta = venta.TotalExenta,
                TotalGravada = venta.TotalGravada,
                TotalIVA = venta.TotalIVA,
                MontoTotalOperacion = venta.MontoTotalOperacion,
                Comentarios = venta.Comentarios,
                ClienteAnonimoCorreo = venta.CorreoCliente,
                ClienteAnonimoNombre = venta.NombreCliente,
                EntregoCliente = venta.EntregoCliente,
                Cambio = venta.Cambio,
                IdSucursal = venta.IdSucursal,
                Cliente = new ClienteMantDTO
                {
                    Id = venta.Cliente.Id,
                    Nombre = venta.Cliente.Nombre,
                    Apellido = venta.Cliente.Apellido,

                },
                DetalleVentas = detalles.Select(d => new DetalleVentaMantDTO
                {
                    Id = d.Id,
                    IdProducto = d.IdProducto,
                    Descripcion = d.Descripcion,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    SubTotal = d.SubTotal,
                    TipoImpuesto = d.TipoImpuesto,
                    MontoDescuento = d.MontoDescuento,
                    IdUniMedida = d.UnidadMedida,
                    IvaItem = d.IvaItem,
                    VentaExenta = d.VentaExenta,
                    VentaGravada = d.VentaGravada,
                    VentaNoSujeta = d.VentaNoSujeta,
                    IdBodega = d.IdBodega,
                    DescuentoPorcentaje = d.DescuentoPorcentaje
                }).ToList()
            };

            return ventaMantDTO;
        }
        public async Task<decimal> ObtenerTotalVentasHoyAsync(int? id)
        {
            var hoy = DateTime.Today;
            var mañana = hoy.AddDays(1);

            return await dbContext.Ventas
                .Where(v => v.FechaVenta >= hoy && v.FechaVenta < mañana && v.IdSucursal == id && v.Estado == 1 )
                .SumAsync(v => (decimal?)v.MontoTotalOperacion) ?? 0m;
        }

        public async Task AnularVentaAsync(long idVenta)
        {
            using var transaction = await dbContext.Database.BeginTransactionAsync();

            try
            {
                // Obtener la venta y sus detalles
                var venta = await dbContext.Ventas
                    .Include(v => v.DetalleVenta)
                    .FirstOrDefaultAsync(v => v.Id == idVenta);

                if (venta == null)
                    throw new Exception($"Venta con Id {idVenta} no encontrada.");

                if (venta.Invalidacion == 1)
                    throw new Exception("La venta ya fue anulada.");

                // Devolver inventario para cada detalle de la venta
                foreach (var detalle in venta.DetalleVenta)
                {
                    var inventarioDTO = new InventarioMantDTO
                    {
                        IdProducto = detalle.IdProducto,
                        IdBodega = detalle.IdBodega,
                        Cantidad = detalle.Cantidad,
                        IdVenta = venta.Id,
                        IdUniMedida = detalle.UnidadMedida,
                        InventarioMovimientoMantDTO = new InventarioMovimientoMantDTO
                        {
                            Referencia = $"Anulación venta {venta.Id}",
                            Observaciones = "Devolución de inventario por anulación de venta"
                        }
                    };

                    // Asegurarse de que el método devuelva stock y haga SaveChanges
                    await inventarioBL.DevolverInventarioPorAnulacionVentaAsync(inventarioDTO);
                }

                // Marcar venta como anulada
                venta.Invalidacion = 1;
                venta.Estado = 0;
                venta.TieneFacturaInvalidada = true; // si aplica
                                                     // EF ya rastrea cambios, no hace falta dbContext.Update(venta)

                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception($"Error al anular la venta: {ex.Message}");
            }
        }


        public async Task<int> ObtenerTotalVentasAnuladasHoyAsync(int idSucursal)
        {
            var hoy = DateTime.Today;
            var mañana = hoy.AddDays(1);

            return await dbContext.Ventas
                .Where(v => v.IdSucursal == idSucursal
                            && v.FechaVenta >= hoy
                            && v.FechaVenta < mañana
                            && v.Estado == 0).CountAsync();
        }
        public async Task MarcarVentaFacturadaAsync(long idVenta)
        {
            var venta = await dbContext.Ventas
                .FirstOrDefaultAsync(v => v.Id == idVenta);

            if (venta == null)
                throw new Exception($"No se encontró la venta con Id {idVenta}");

            venta.TieneFacturaElectronica = true;

            // Opcional: fecha o auditoría si existe
            // venta.FechaFacturacionElectronica = DateTime.Now;

            dbContext.Ventas.Update(venta);
            await dbContext.SaveChangesAsync();
        }

    }
}

