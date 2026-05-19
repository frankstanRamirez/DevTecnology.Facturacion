using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.Anulacion;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.NC;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.NCDTOs;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.EN.FacturacionElectronica;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    public class NotaCreditoController : Controller
    {
        readonly IFEGOSVDataBL fEGOSVDataBL;
        private readonly ITipoDocumento tipoDocumentoBL;
        readonly NCService nCService;
        public NotaCreditoController (IFEGOSVDataBL pFEGOSVDataBL, ITipoDocumento pTipoDocumento, NCService pNCService)
        {
            fEGOSVDataBL = pFEGOSVDataBL;
            tipoDocumentoBL = pTipoDocumento;
            nCService = pNCService;
        }
        // GET: NotaCreditoController
        public ActionResult Index()
        {
            return View();
        }

        // GET: NotaCreditoController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }
        private async Task iniciarDatosAlCrear(long id, AnulacionFactura anulacionFactura)
        {
            var fe = await fEGOSVDataBL.ObtenerPorIdAsync(new BL.DTOs.FEDTOs.FEGOSVDataMantDTO { Id = id });
            ViewBag.TiposDocumentos = await tipoDocumentoBL.ObtenerTiposDocumentoAsync();
            anulacionFactura.SelloAnular = fe.SelloRecibido;
            anulacionFactura.CodigoGeneracionAnular = fe.CodigoGeneracion;
            anulacionFactura.FechaEmisionAnular = fe.FechaEmision;
            anulacionFactura.TipoDTE = fe.TipoDte;
        }
        // GET: NotaCreditoController/Create
        public async Task<IActionResult> Create(long id)
        {

            var fe = await fEGOSVDataBL.ObtenerPorIdAsync(new FEGOSVDataMantDTO { Id = id });

            if (fe == null || string.IsNullOrEmpty(fe.DocumentoJSON))
                return NotFound("Documento no encontrado");

            // Deserializamos el JSON del documento original
            var doc = JsonSerializer.Deserialize<FacturaJson>(fe.DocumentoJSON, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (doc == null)
                return BadRequest("No se pudo deserializar el documento");

            // Armamos el DTO de Nota de Crédito
            var model = new NotaCreditoDTO
            {
                IdDocumentoOriginal = fe.Id,
                CodigoGeneracionOriginal = fe.CodigoGeneracion,
                NumeroControlOriginal = doc.identificacion.numeroControl,
                FechaEmisionOriginal = fe.FechaEmision,
                DocumentoJsonOriginal = fe.DocumentoJSON,
                CodigoGeneracionNotaCredito = Guid.NewGuid().ToString(),

                // Lista de items
                Items = doc.cuerpoDocumento?.Select(c => new ItemDTO
                {
                    NumItem = c.numItem,
                    Descripcion = c.descripcion,
                    Cantidad = c.cantidad,
                    PrecioUnitario = c.precioUni,
                    Monto = c.ventaGravada
                }).ToList() ?? new List<ItemDTO>(),

                // Resumen
                Resumen = new ResumenDTO
                {
                    SubTotal = doc.resumen?.subTotal ?? 0,
                    Iva = doc.resumen?.tributos?.Sum(t => t.valor) ?? 0,
                    Total = doc.resumen?.totalPagar ?? 0
                }
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerarNotaCredito(NotaCreditoDTO notaCredito)
        {
            try
            {
                // 1️⃣ Generar el Documento NC
                var result = await nCService.GenerarDocumento(notaCredito);
                var documento = result.Documento;
                var entidad = result.Entidad;

                bool enviado = false;

                if (documento != null)
                {
                    if (entidad.Estado == "PROCESADO")
                    {
                        enviado = true;
                    }
                    else
                    {
                        entidad.Estado = "RECHAZADO";
                    }
                }
                else
                {
                    entidad.Estado = "FALLO_GENERACION";
                }

                // Serializar documento
                entidad.DocumentoJSON = JsonSerializer.Serialize(documento, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = false
                });

                // Determinar estado final
                if (enviado)
                    entidad.Estado = "PROCESADO";
                else if (entidad.Estado != "RECHAZADO" && entidad.Estado != "FALLO_GENERACION")
                    entidad.Estado = "FALLO_ENVIO";

                // 2️⃣ Guardar NC
                //entidad.Id = await fEGOSVDataBL.CrearAsync(entidad);

                // 3️⃣ Actualizar documento original (solo aquí)
                var docOriginal = await fEGOSVDataBL.ObtenerPorIdAsync(new FEGOSVDataMantDTO
                {
                    Id = notaCredito.IdDocumentoOriginal
                });

                if (docOriginal != null && docOriginal.Id != 0)
                {
                    docOriginal.Estado = "CON_NC"; // marcar como anulado
                    docOriginal.Invalidacion = 3;
                    docOriginal.Comentario = $"Documento asociado a Nota de Crédito #{entidad.Id}";
                    await fEGOSVDataBL.ModificarAsync(docOriginal);
                }

                return Json(new
                {
                    Exito = enviado,
                    Documento = documento,
                    Estado = entidad.Estado,
                    IdRegistro = entidad.Id
                });
            }
            catch (Exception ex)
            {
                await TelegramLogger.SendLogAsync($"Excepción: {ex.Message}\n{ex.StackTrace}");
                Response.StatusCode = 500;
                return Json(new { Exito = false, Mensaje = ex.Message });
            }
        }

        public IActionResult FinalizarNotaCredito(long id)
        {
            ViewBag.IdNotaCredito = id;
            return View();
        }


        // GET: NotaCreditoController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: NotaCreditoController/Edit/5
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

        // GET: NotaCreditoController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: NotaCreditoController/Delete/5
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
    }
}
