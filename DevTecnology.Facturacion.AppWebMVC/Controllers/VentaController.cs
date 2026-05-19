using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FE;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturaElectronica;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.AppWebMVC.Utils;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using DevTecnology.Facturacion.BL.DTOs.VentaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.EN.FacturacionElectronica;
using DevTecnology.Facturacion.EN.FEENs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using static DevTecnology.Facturacion.BL.DTOs.VentaDTOs.VentaMantDTO;
using static QRCoder.PayloadGenerator;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Permiso("VENTAS")]
    public class VentaController : Controller
    {
        readonly IClienteBL clienteBL;
        readonly IProductoBL productoBL;
        readonly IVentaBL ventaBL;
        readonly IInventarioBL inventarioBL;
        readonly FEService fEService;
        readonly IFEGOSVDataBL fEGOSVDATABL;
        readonly IBodegaBL bodegaBL;
        readonly ICodigoQrService _codigoQrService;
        readonly ICodigoActividadBL codigoActividadBL;
        readonly Credencial credencial;
        private readonly IConfiguration _configuration;
        readonly ISucursalBL  sucursalBL;

        public VentaController(IVentaBL pVentaBL, IProductoBL producto,
            IClienteBL cliente, FEService pFEService,
            IFEGOSVDataBL pFEGoSVDataBL, 
            IBodegaBL pBodegaBL, IConfiguration configuration, 
            ISucursalBL pSucursalBL, ICodigoQrService codigoQrService,
                IInventarioBL pInve, ICodigoActividadBL pCodigoActi)
        {
            fEService = pFEService;
            fEGOSVDATABL = pFEGoSVDataBL;
            ventaBL = pVentaBL;
            clienteBL = cliente;
            productoBL = producto;
            bodegaBL = pBodegaBL;
            _configuration = configuration;
            _codigoQrService = codigoQrService;
            sucursalBL = pSucursalBL;
            inventarioBL = pInve;
            codigoActividadBL = pCodigoActi;
        }


   

        public async Task<IActionResult> Create()
        {

            var ventaMantDTO = new VentaMantDTO()
            {
                FechaVenta = DateTime.Now,
                Correlativo = "####",
                Cliente = new ClienteMantDTO()
                {
                    Telefono = new List<ClienteTelefonoMantDTO>(),        
                    ClienteDireccion = new List<ClienteDireccionMantDTO>()
                }
            };
            var sucursalClaim = User.Claims.FirstOrDefault(c => c.Type == "IdSucursal")?.Value;
            int? sucursalId = null;
            if (int.TryParse(sucursalClaim, out var id))
            {
                sucursalId = id;
                ventaMantDTO.IdSucursal = id;
                ventaMantDTO.TipoCorrelativo = 2;

            }
            ventaMantDTO = await ventaBL.UpdateCorrelativo(ventaMantDTO);
            ViewBag.Clientes = await clienteBL.ObtenerTodosAsync(new ClienteBuscarDTO { TipoCliente = 0 });
            ViewBag.CodigosActividad = await codigoActividadBL.ObtenerCodigosAsync() ?? new List<CodigoActividadMantDTO>();
            ViewBag.Departamentos = await clienteBL.ObtenerDepartamentosAsync();
            ViewBag.Municipios = new List<string>();
            ViewBag.ActionsUI = new { Accion = 1 };


            ViewBag.Clientes = await clienteBL.ObtenerTodosAsync(new ClienteBuscarDTO { TipoCliente = 0 }); //no
            return View(ventaMantDTO);
        }
        public async Task<IActionResult> CCFE()
        {
            var ventaMantDTO = new VentaMantDTO()
            {
                FechaVenta = DateTime.Now,
                Correlativo = "####",
                Cliente = new ClienteMantDTO()
            };
            int? sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);


            ventaMantDTO.IdSucursal = sucursalId ?? 0;
            ventaMantDTO.TipoCorrelativo = (byte)ENUMTipoCorrelativo.CREDITOFISCAL;

            
            ventaMantDTO = await ventaBL.UpdateCorrelativo(ventaMantDTO);

            ViewBag.Clientes = await clienteBL.ObtenerTodosAsync(new ClienteBuscarDTO { TipoCliente = 1});//CONTRIBUYENTES
            return View(ventaMantDTO);
        }

        // GET: VentaController
        [Permiso("INDEX_VENTA")]
        public async Task<IActionResult> Index(VentaBuscarDTO pVenta = null)
        {
            if (!User.HasClaim("Permiso", "INDEX_VENTA"))
                return Forbid();
            if (pVenta == null)
                pVenta = new VentaBuscarDTO();
            var idSucursalClaim = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            pVenta.IdSucursal=idSucursalClaim;
            var resultado = await ventaBL.BuscarAsync(pVenta);

            ViewBag.Venta_Corrlativo_Like = pVenta.Venta_Corrlativo_Like;
            ViewBag.FechaInicio = pVenta.FechaInicio;
            ViewBag.FechaFinal = pVenta.FechaFinal;
            ViewBag.Venta_Tipo_Like = pVenta.Venta_Tipo_Like;

            if (TempData["SuccessMessage"] != null)
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            if (TempData["ErrorMessage"] != null)
                ViewBag.ErrorMessage = TempData["ErrorMessage"];

            TempData.Clear(); // ✅ Limpia los mensajes después de leerlos

            return View(resultado.Data);
        }

        // GET: VentaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            VentaMantDTO model,
            string ClienteAnonimoNombre,
            string ClienteAnonimoCorreo,
            bool ImprimirComprobante = false)
        {
            try
            {
                // 🏢 Obtener sucursal del usuario autenticado
                var sucursalClaim = User.Claims.FirstOrDefault(c => c.Type == "IdSucursal")?.Value;
                if (int.TryParse(sucursalClaim, out var idSucursal))
                    model.IdSucursal = idSucursal;

                // 👤 Verificar cliente seleccionado o usar/crear "Clientes Varios"
                if (model.IdCliente == null || model.IdCliente <= 0)
                {
                    // Intentar obtener el cliente "Clientes Varios"
                    var clientes = await clienteBL.ObtenerTodosAsync(new ClienteBuscarDTO { });
                    var clienteVarios = clientes.FirstOrDefault(c =>
                        !string.IsNullOrWhiteSpace(c.Nombre) &&
                        c.Nombre.Equals("Clientes Varios", StringComparison.OrdinalIgnoreCase));

                    // Si no existe, crear automáticamente el cliente "Clientes Varios"
                    if (clienteVarios == null)
                    {
                        var nuevoCliente = new ClienteMantDTO
                        {
                            Nombre = "Clientes Varios",
                            Domicilio = "Izalco",
                            Departamento = "Sonsonate",
                            Email = "walthermena0799@gmail.com",
                            Estado = 1,
                            DUI = "000000000",
                            NIT = "000000000",
                            Apellido = "",
                            Complemento = "Izalco,Sonsonate",
                            ClienteDireccion = new List<ClienteDireccionMantDTO>
                            {
                                new ClienteDireccionMantDTO
                                {
                                    Direccion = "Izalco"
                                }
                            },
                            Telefono = new List<ClienteTelefonoMantDTO>
                            {
                                new ClienteTelefonoMantDTO
                                {
                                    Telefono = "74379432"
                                }
                            }

                        };

                        var nuevoId = await clienteBL.CrearAsync(nuevoCliente);
                        model.IdCliente = nuevoId;
                    }
                    else
                    {
                        model.IdCliente = clienteVarios.Id;
                    }
                }

              
                model.TipoCorrelativo = model.TipoDocumentoDTE == (byte)ENUMTipoDTE.CREDITOFISCAL ? 04 : 02;

             
                var idVenta = await ventaBL.GuardarVentaAsync(model);

           
                var facturacionElectronicaActiva = _configuration["FE:FacturacionElectronicaActiva"];
                if (facturacionElectronicaActiva == "01")
                {
                    try
                    {
                        var generarFacturaVentaDTE = new GenerarFacturaVentaDTE
                        {
                            IdVenta = idVenta,
                            FechaEmisionAlternativa = null,
                            IsContigencia = false,
                            ClienteAnonimoNombre = model.Cliente == null ? ClienteAnonimoNombre : null,
                            ClienteAnonimoCorreo = model.Cliente == null ? ClienteAnonimoCorreo : null,
                            IdSucursal = model.IdSucursal
                        };

                        var resultFactura = model.TipoDocumentoDTE switch
                        {
                            (byte)ENUMTipoDTE.CONSUMIDORFINAL => await fEService.GenerarFacturarFromVenta(generarFacturaVentaDTE),
                            (byte)ENUMTipoDTE.CREDITOFISCAL => await fEService.GenerarFacturaFromVentaCCFE(generarFacturaVentaDTE),
                            _ => null
                        };

                        if (resultFactura == null || resultFactura.Id <= 0)
                            throw new Exception("Error generando factura electrónica.");
                        await ventaBL.MarcarVentaFacturadaAsync(idVenta);

                        if (ImprimirComprobante)
                        {
                            var url = Url.Action(
                                "ImprimirSendEmailMostraricket",
                                model.TipoDocumentoDTE == (byte)ENUMTipoDTE.CONSUMIDORFINAL ? "FE" : "CCFE",
                                new { id = resultFactura.Id }
                            );

                            return Json(new { success = true, urlComprobante = url });
                        }

                        return Json(new { success = true });
                    }
                    catch (Exception exDTE)
                    {
                        // Si falla el DTE, la venta ya está guardada
                        return Json(new
                        {
                            success = false,
                            message = $"La venta se guardó, pero no se pudo generar la factura electrónica. Motivo: {exDTE.Message}",
                            ventaId = idVenta
                        });
                    }
                }

                // 🧾 Si FE no está activa, solo imprimir ticket normal
                var urlVenta = Url.Action("ImprimirTicket", "Venta", new { id = idVenta });
                return Json(new { success = true, urlComprobante = urlVenta });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error procesando la venta: {ex.Message}" });
            }
        }

        private async Task<string> GenerateQRCodeBase64(string text)
        {
            var codigoQr = new CodigoQr { Texto = text };
            var qrCodeBytes = await _codigoQrService.GenerarQr(codigoQr);
            return Convert.ToBase64String(qrCodeBytes);
        }
        public async Task<IActionResult> ImprimirTicket(int id, ActionsUI pAccion)
        {
            var venta = await ventaBL.ObtenerVentaPorIdAsync(id);

            if (venta == null)
            {
                return NotFound();
            }
            venta.QRCodeBase64 = await GenerateQRCodeBase64("DEV");

            var pdf = new ViewAsPdf("TicketVenta", venta)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0),
                PageSize = Rotativa.AspNetCore.Options.Size.A7
            };

            var pdfBytes = await pdf.BuildFile(ControllerContext);

            return File(pdfBytes, "application/pdf");
        }

        // GET: VentaController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: VentaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: VentaController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: VentaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        //public async Task<IActionResult> AutoCompleteCliente(string query, ClienteBuscarDTO pCliente = null)
        //{

        //    var list = await solicitudCreditoBL.AutoCompleteCliente(query, pCliente);
        //    return Json(list);
        //}


        public TotalesVenta RecalcularTotales(List<DetalleVentaMantDTO> detalles)
        {
            decimal totalGravada = 0m;
            decimal totalIVA = 0m;
            decimal totalExenta = 0m;
            decimal totalNoSujeto = 0m;

            foreach (var item in detalles)
            {
                decimal subtotal = item.Cantidad * item.PrecioUnitario;
                decimal baseImponible = 0m;
                decimal iva = 0m;

                switch (item.TipoImpuesto)
                {
                    case 1: // Gravado con IVA incluido
                        baseImponible = Math.Round(subtotal / 1.13m, 4, MidpointRounding.AwayFromZero);
                        iva = Math.Round(baseImponible * 0.13m, 4, MidpointRounding.AwayFromZero);
                        totalGravada += baseImponible;
                        totalIVA += iva;
                        break;

                    case 2: // Exento
                        baseImponible = Math.Round(subtotal, 4, MidpointRounding.AwayFromZero);
                        totalExenta += baseImponible;
                        break;

                    case 3: // No sujeto
                        baseImponible = Math.Round(subtotal, 4, MidpointRounding.AwayFromZero);
                        totalNoSujeto += baseImponible;
                        break;
                }

                item.SubTotal = baseImponible;
                item.IvaItem = iva;
            }

            decimal montoTotalOperacion = totalGravada + totalIVA + totalExenta + totalNoSujeto;

            return new TotalesVenta
            {
                TotalGravada = totalGravada,
                TotalIVA = totalIVA,
                TotalExenta = totalExenta,
                TotalNoSujeto = totalNoSujeto,
                MontoTotalOperacion = montoTotalOperacion
            };
        }

        public async Task<IActionResult> GenerarFacturaElectronicaCF(long id, DateTime? fechaEmision = null)
        {
            try
            {
                GenerarFacturaVentaDTE generarFacturaAbonoDTE = new GenerarFacturaVentaDTE
                {
                    IdVenta = id,
                    FechaEmisionAlternativa = fechaEmision,
                    IsContigencia = false
                };
                var result = await fEService.GenerarFacturarFromVenta(generarFacturaAbonoDTE);
                var facturaExiste = await fEGOSVDATABL.BuscarAsync(new FEGOSVDataSearchDTO { IdRow_Equal = id, Tabla_Equal = "ventas", Invalidacion_Equal = 1 });
                if (facturaExiste != null && facturaExiste.Data != null && facturaExiste.Data.Count > 0)
                {
                    var firstFactura = facturaExiste.Data.FirstOrDefault();
                    if (firstFactura.IdRow == id && firstFactura.Tabla == "ventas")
                    {
                        return RedirectToAction("ImprimirSendEmailMostrarComprobante", "FE", new { id = firstFactura.Id });
                    }
                }
                return Content("No se encontro el registro de la nueva factura generada, revisar en el registro de facturas y comunicar el error a su jefe inmediato");
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }
        [HttpGet]
        public async Task<IActionResult> AutoCompleteProductoVenta(string query)
        {
            var idSucursalClaim = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            var dto = new ProductoBuscarDTO
            {
                IdSucursal = idSucursalClaim
            };

            var result = await productoBL.AutoCompleteProducto(query, dto);

            var response = result.Select(s => new
            {
                id = s.Id,
                codigo = s.Codigo,
                descripcion = s.Descripcion,
                label = s.Label,
                precio = s.Precio,
                tipoImpuesto = s.TipoImpuesto
            });

            return Json(response);
        }
        [HttpGet]
        public async Task<IActionResult> ObtenerBodegasUnidadesProducto(int idProducto)
        {
            var sucursalClaim = User.Claims.FirstOrDefault(c => c.Type == "IdSucursal")?.Value;
            int? sucursalId = null;
            if (int.TryParse(sucursalClaim, out var id))
            {
                sucursalId = id;
            }

            var bodegas = await bodegaBL.ObtenerBodegasPorProductoAsync(idProducto, sucursalId);

            var unidades = await productoBL.ObtenerUnidadesPrecioPorProductoAsync(idProducto);

            return Json(new { bodegas, unidades });
        }

        //Reorte de en PDF
        [HttpGet]
        public async Task<IActionResult> ExportarPdf(VentaBuscarDTO filtro)
        {
            var idSucursalClaim = User.Claims.FirstOrDefault(c => c.Type == "IdSucursal")?.Value;
            if (!int.TryParse(idSucursalClaim, out int idSucursal))
                return BadRequest("No se pudo determinar la sucursal.");

            var sucursal = await sucursalBL.ObtenerPorIdAsync(idSucursal);

            var logo = "";
          
            filtro.IdSucursal = idSucursal;
            var resultado = await ventaBL.BuscarAsync(filtro);
            var ventas = resultado.Data ?? new List<VentaMantDTO>();

            var viewDataDictionary = new ViewDataDictionary<List<VentaMantDTO>>(ViewData, ventas);
            viewDataDictionary["SucursalNombre"] = sucursal?.Nombre ?? "Sucursal no especificada";
            viewDataDictionary["LogoURL"] = logo;

            return new ViewAsPdf("VentaReportePDF", ventas)
            {
                FileName = $"ReporteVentas_{DateTime.Now:yyyyMMdd}.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(20, 10, 20, 10),
                ViewData = viewDataDictionary
            };
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnularVenta(long id)
        {
            try
            {
                // Llamar a la lógica de negocio para anular venta y devolver stock
                await ventaBL.AnularVentaAsync(id);

                TempData["SuccessMessage"] = "Venta anulada correctamente y stock actualizado.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al anular la venta: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> GenerarReporte(DateTime desde, DateTime hasta)
        {
            hasta = hasta.Date.AddDays(1).AddTicks(-1);

            var datos = await inventarioBL.ObtenerReporteInventarioConComponentesAsync(desde, hasta);

            var totalesPorProducto = datos
                .GroupBy(d => d.Producto)
                .Select(g => new TotalProductoDTO
                {
                    Producto = g.Key,
                    TotalCantidad = g.Sum(x => x.Cantidad)
                })
                .ToList();


            var modelo = new InventarioReporteViewModel
            {
                Detalles = datos,
                Totales = totalesPorProducto
            };

            return new ViewAsPdf("ReporteInventario", modelo)
            {
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
            };
        }

        public async Task<IActionResult> Ventas()
        {
            return View();
        }

        public async Task<IActionResult> GuardarFacturaElectronicaContigencia(int id)
        {
            try
            {
                GenerarFacturaVentaDTE generarFacturaAbonoDTE = new GenerarFacturaVentaDTE
                {
                    IdVenta = id,
                    IsContigencia = true
                };
                var result = await fEService.GenerarFacturarFromVenta(generarFacturaAbonoDTE);
                var facturaExiste = await fEGOSVDATABL.BuscarAsync(new FEGOSVDataSearchDTO { IdRow_Equal = id, Tabla_Equal = "ventas", Invalidacion_Equal = 1, Contigencia_Equal = 2 });
                if (facturaExiste != null && facturaExiste.Data != null && facturaExiste.Data.Count > 0)
                {
                    var firstFactura = facturaExiste.Data.FirstOrDefault();
                    if (firstFactura.IdRow == id && firstFactura.Tabla == "ventas")
                    {
                        return RedirectToAction("ConfirmacionGuardadoContigencia", "ContigenciaFE");
                    }
                }
                return Content("No se encontro el registro de la nueva factura generada, revisar en el registro de facturas y comunicar el error a su jefe inmediato");
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }

    }

}
