using ClosedXML.Excel;
using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.BL.DTOs.CompraDTOs;
using DevTecnology.Facturacion.BL.DTOs.ProveedorDTOs;
using DevTecnology.Facturacion.BL.DTOs.VentaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.EN.VentaENs;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Permiso("COMPRAS")]
    public class CompraController : Controller
    {
        readonly IBodegaBL bodegaBL;
        readonly IUnidadMedidaBL unidadMedidaBL;
        readonly IProveedorBL proveedorBL;
        readonly ICompraBL compraBL;
        readonly IClienteBL clienteBL;
        readonly Credencial credencial;
        readonly ISucursalBL sucursalBL;
        public CompraController(IBodegaBL pBodegaBL,
            IUnidadMedidaBL pUnidadMedidaBL,
            IProveedorBL pProveedroBL, ICompraBL pCompraBL, Credencial pCredencial, IClienteBL pClienteBL, ISucursalBL pSucursalBL)
        {
            bodegaBL = pBodegaBL;
            unidadMedidaBL = pUnidadMedidaBL;
            proveedorBL = pProveedroBL;
            compraBL = pCompraBL;
            credencial = pCredencial;
            clienteBL = pClienteBL;
            sucursalBL = pSucursalBL;
        }
        // GET: CompraController
        [HttpGet]
        [Permiso("INDEX_COMPRA")]
        public async Task<IActionResult> Index(CompraBuscarDTO filtro = null, byte? estado = 1)
        {

            credencial.Refrescar(User);
            if (!User.HasClaim("Permiso", "INDEX_COMPRA"))
                return Forbid();
            if (filtro == null)
                filtro = new CompraBuscarDTO();

            filtro.Take = filtro.Take <= 0 ? 20 : filtro.Take;
            filtro.Estado = estado;

            var resultado = await compraBL.BuscarAsync(filtro);

            var proveedores = await proveedorBL.ObtenerTodosAsync(new ProveedorBuscarDTO { Estado = 1 });
            ViewBag.Proveedores = proveedores;
            ViewBag.Filtro = filtro;
            ViewBag.Count = resultado.Count;

            return View(resultado.Data);
        }



        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        public async Task<IActionResult> Mant(int id, ActionsUI pAccion)
        {
            if (!pAccion.EsValidAction())
                return RedirectToAction(nameof(Index));

            ViewBag.ActionsUI = pAccion;
            ViewBag.Error = "";
            ViewBag.MSG = "";
            var idSucu = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            ViewBag.Bodegas = await bodegaBL.ObtenerTodosAsync(new BL.DTOs.BodegaDTOs.BodegaBuscarDTO { IdSucursal = idSucu });
            ViewBag.CatalogoUnidades = await unidadMedidaBL.ObtenerTodosAsync();
            ViewBag.Proveedores = await proveedorBL.ObtenerTodosAsync(new ProveedorBuscarDTO { Estado = 1 });
            int? sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);

            CompraMantDTO compraDTO = new CompraMantDTO
            {
                FechaCompra = DateTime.Now,
                DetalleCompras = new List<DetalleCompraMantDTO>(),
                IdSucursal = sucursalId ?? 0
            };

            if (pAccion.SiTraerDatos())
            {
                try
                {
                    compraDTO = await compraBL.ObtenerCompraPorIdAsync(id);
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Error al obtener la compra: " + ex.Message;
                }
            }
            else
            {
                compraDTO = await compraBL.UpdateCorrelativo(compraDTO);

            }

            return View(compraDTO);
        }

        // GET: CompraController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CompraController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CompraController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CompraMantDTO pCompra)
        {
            int? sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            pCompra.IdSucursal = sucursalId ?? 0;
            long result = await compraBL.GuardarCompraAsync(pCompra);

            return RedirectToAction(nameof(Index));
        }

        // GET: CompraController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: CompraController/Edit/5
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

        // GET: CompraController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CompraController/Delete/5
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Anular(long id)
        {
            try
            {
                await compraBL.AnularCompraAsync(id);
                TempData["SuccessMessage"] = "Compra anulada correctamente.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al anular la compra: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportarFactura(IFormFile archivoJson)
        {
            if (archivoJson == null || archivoJson.Length == 0)
            {
                TempData["MensajeError"] = "No se ha seleccionado ningún archivo JSON.";
                return RedirectToAction(nameof(Index));
            }
            try
            {
                string contenidoJson;
                using (var reader = new StreamReader(archivoJson.OpenReadStream()))
                {
                    contenidoJson = await reader.ReadToEndAsync();
                }

                var factura = JsonSerializer.Deserialize<FacturaDTO>(contenidoJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (factura == null)
                {
                    TempData["MensajeError"] = "El archivo JSON no tiene el formato correcto.";
                    return RedirectToAction(nameof(Index));
                }

                if (factura.emisor == null)
                    factura.emisor = new EmisorDTEDTO();

                if (factura.emisor.direccion == null)
                    factura.emisor.direccion = new DireccionDTO();

                var departamentos = await clienteBL.ObtenerDepartamentosAsync();

                if (!string.IsNullOrEmpty(factura.emisor.direccion.departamento))
                {
                    var dep = departamentos.FirstOrDefault(d => d.Codigo == factura.emisor.direccion.departamento);
                    if (dep != null)
                    {
                        factura.emisor.direccion.departamento = dep.Nombre;

                        var municipios = await clienteBL.ObtenerMunicipiosPorDepartamentoAsync(dep.Nombre);

                        if (!string.IsNullOrEmpty(factura.emisor.direccion.municipio))
                        {
                            var muni = municipios.FirstOrDefault(m => m.Codigo == factura.emisor.direccion.municipio);
                            if (muni != null)
                            {
                                factura.emisor.direccion.municipio = muni.Nombre;
                            }
                        }
                    }
                }
                var sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);

                var idCompra = await compraBL.ImportarCompraJsonAsync(factura, sucursalId);

                TempData["Mensaje"] = $"Compra importada correctamente. ID: {idCompra}";
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] = $"Error al importar la factura: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> LibroCompras(CompraBuscarDTO filtro)
        {
            if (filtro == null)
                filtro = new CompraBuscarDTO();

            int? sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);

            filtro.IdSucursal = sucursalId.Value;

            if (!filtro.FechaDesde.HasValue || !filtro.FechaHasta.HasValue)
            {
                return View(new List<LibroCompraDTO>());
            }

            var libro = await compraBL.GenerarLibroComprasAsync(filtro);
            return View(libro.Data);
        }

        public async Task<IActionResult> ExportarLibroCompras(CompraBuscarDTO filtro)
        {
            int? sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            if (filtro?.FechaDesde == null || filtro?.FechaHasta == null)
            {
                TempData["MensajeError"] = "Debe seleccionar un rango de fechas para exportar el documento.";
                return RedirectToAction(nameof(LibroCompras));
            }

            filtro.IdSucursal = sucursalId.Value;
            var libro = await compraBL.GenerarLibroComprasAsync(filtro);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("LibroCompras");

            var sucursal = await sucursalBL.ObtenerPorIdAsync(filtro.IdSucursal);
            string nombreSucursal = sucursal != null ? sucursal.Nombre : "Sucursal no encontrada";

            // --- Encabezado ---
            ws.Range("A1:I1").Merge().Value = "Nombre del Contribuyente: Mi Empresa S.A. de C.V.";
            ws.Range("A2:I2").Merge().Value = "NIT: 0614-290990-101-0   |   NCR: 987654-3";
            ws.Range("A3:I3").Merge().Value = $"Sucursal: {nombreSucursal}";
            ws.Range("A4:I4").Merge().Value = $"Período: {filtro.FechaDesde:dd/MM/yyyy} - {filtro.FechaHasta:dd/MM/yyyy}";
            ws.Range("A5:I5").Merge().Value = "Tipo de libro: Libro de Compras";
            ws.Range("A6:I6").Merge().Value = $"Fecha de emisión: {DateTime.Now:dd/MM/yyyy}";

            // Formato del encabezado
            ws.Range("A1:I6").Style.Font.Bold = true;
            ws.Range("A1:I6").Style.Font.FontSize = 12;
            ws.Range("A1:I6").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // --- Encabezado de columnas ---
            int fila = 8;
            ws.Cell(fila, 1).Value = "Correlativo";
            ws.Cell(fila, 2).Value = "Fecha";
            ws.Cell(fila, 3).Value = "Número Control DTE";
            ws.Cell(fila, 4).Value = "Proveedor";
            ws.Cell(fila, 5).Value = "Total Gravada";
            ws.Cell(fila, 6).Value = "Total Exenta";
            ws.Cell(fila, 7).Value = "Total No Sujeto";
            ws.Cell(fila, 8).Value = "IVA";
            ws.Cell(fila, 9).Value = "Monto Total";

            // Formato de columnas
            ws.Range(fila, 1, fila, 9).Style.Font.Bold = true;
            ws.Range(fila, 1, fila, 9).Style.Fill.BackgroundColor = XLColor.LightGray;
            ws.Range(fila, 1, fila, 9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range(fila, 1, fila, 9).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(fila, 1, fila, 9).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            // --- Detalle de compras ---
            fila++;
            int filaInicioDetalle = fila;

            foreach (var item in libro.Data)
            {
                ws.Cell(fila, 1).Value = item.CorrelativoInterno;
                ws.Cell(fila, 2).Value = item.FechaCompra.ToString("dd/MM/yyyy");
                ws.Cell(fila, 3).Value = item.NumeroControlDTE;
                ws.Cell(fila, 4).Value = item.NombreProveedor;
                ws.Cell(fila, 5).Value = item.TotalGravado;
                ws.Cell(fila, 6).Value = item.TotalExento;
                ws.Cell(fila, 7).Value = item.TotalNoSujeto;
                ws.Cell(fila, 8).Value = item.IVA;
                ws.Cell(fila, 9).Value = item.MontoTotalOperacion;

                // Bordes del detalle
                ws.Range(fila, 1, fila, 9).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range(fila, 1, fila, 9).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                fila++;
            }

            // --- Totales finales ---
            ws.Cell(fila, 4).Value = "TOTALES:";
            ws.Cell(fila, 4).Style.Font.Bold = true;
            ws.Cell(fila, 5).FormulaA1 = $"=SUM(E{filaInicioDetalle}:E{fila - 1})";
            ws.Cell(fila, 6).FormulaA1 = $"=SUM(F{filaInicioDetalle}:F{fila - 1})";
            ws.Cell(fila, 7).FormulaA1 = $"=SUM(G{filaInicioDetalle}:G{fila - 1})";
            ws.Cell(fila, 8).FormulaA1 = $"=SUM(H{filaInicioDetalle}:H{fila - 1})";
            ws.Cell(fila, 9).FormulaA1 = $"=SUM(I{filaInicioDetalle}:I{fila - 1})";

            ws.Range(fila, 4, fila, 9).Style.Font.Bold = true;
            ws.Range(fila, 4, fila, 9).Style.Fill.BackgroundColor = XLColor.LightGray;
            ws.Range(fila, 4, fila, 9).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(fila, 4, fila, 9).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            var columnasDinero = new[] { 5, 6, 7, 8, 9 };
            foreach (var col in columnasDinero)
            {
                // Desde la fila de detalle hasta la fila de totales
                ws.Range(filaInicioDetalle, col, fila, col).Style.NumberFormat.Format = "$#,##0.00";
            }
            ws.Columns().AdjustToContents();

            var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            string nombreArchivo = $"LibroCompras_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        nombreArchivo);
        }

    }
}
