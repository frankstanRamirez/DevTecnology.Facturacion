using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.Contigencias;
using refFEFSE = DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE;
using Microsoft.AspNetCore.Mvc;
using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using System.Text.Json;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    public class ContigenciaFEController : Controller
    {
        readonly IFEGOSVDataBL fEGOSVDATABL;
        readonly ContigenciaService contigenciaService;
        public ContigenciaFEController(IFEGOSVDataBL pFEGOSVDATABL, ContigenciaService contigenciaService)
        {
            fEGOSVDATABL = pFEGOSVDATABL;
            this.contigenciaService = contigenciaService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult ConfirmacionGuardadoContigencia()
        {
            return View("MensajeAddConti");
        }
        [HttpPost]
        public async Task<IActionResult> AddDTEContigencia(ReporteContingencia reporteContingencia)
        {
            reporteContingencia.DetalleDTE = new List<DetalleDTE>();
            var facturasEnContigencia = await fEGOSVDATABL.BuscarAsync(new BL.DTOs.FEDTOs.FEGOSVDataSearchDTO
            {
                Invalidacion_Equal = 1,
                FechaEmision_Start = reporteContingencia.Motivo.FechaInicio,
                FechaEmision_End = reporteContingencia.Motivo.FechaFin,
                Contigencia_Equal = 2,
                Take = 50
            });
            if (facturasEnContigencia != null && facturasEnContigencia.Data != null)
            {
                int numItem = 0;
                foreach (var item in facturasEnContigencia.Data)
                {
                    numItem++;
                    if (item.Contigencia == 2 && string.IsNullOrWhiteSpace(item.SelloRecibido))
                    {
                        reporteContingencia.DetalleDTE.Add(new DetalleDTE
                        {
                            NoItem = numItem,
                            CodigoGeneracion = item.CodigoGeneracion,
                            TipoDoc = item.TipoDte,
                            IdFactura = item.Id,
                            ComentarioFactura = item.Comentario,
                            FechaEmisionDTE = item.FechaEmision
                        });
                    }
                }
            }
            return View("_DetDTE", reporteContingencia);
        }
        [HttpPost]
        public IActionResult DeleteItem(int id, ReporteContingencia reporteContingencia)
        {
            var elementoDel = reporteContingencia.DetalleDTE.FirstOrDefault(x => x.NoItem == id);
            if (elementoDel != null)
                reporteContingencia.DetalleDTE.Remove(elementoDel);
            if (reporteContingencia.DetalleDTE!=null && reporteContingencia.DetalleDTE.Count > 0)
            {
                int num = 0;
                foreach (var item in reporteContingencia.DetalleDTE)
                {
                    num++;
                    item.NoItem = num;
                }
            }
            return View("_DetDTE", reporteContingencia);
        }
        public IActionResult Create()
        {
            ViewBag.Error = "";
            var fechaActual = DateTime.Now.ConvertSV();
            var fechaInicio = new DateTime(fechaActual.Year, fechaActual.Month, fechaActual.Day, 7, 0, 0);
            if (fechaActual < fechaInicio)
                fechaInicio = fechaActual;
            ReporteContingencia contigencia = new ReporteContingencia();
            contigencia.Identificacion = new Identificacion();
            contigencia.Identificacion.CodigoGeneracion = refFEFSE.FEFSEService.GenerarCodigoGeneracion();
            contigencia.Motivo = new Motivo();
            contigencia.Motivo.FechaInicio = fechaInicio;
            contigencia.Motivo.FechaFin = fechaActual;
            contigencia.Motivo.TipoContingencia = 2;
            return View(contigencia);
        }

        [RequestFormLimits(ValueCountLimit = int.MaxValue, MultipartBodyLengthLimit = long.MaxValue)]
        [DisableRequestSizeLimit]
        [HttpPost]
        public async Task<IActionResult> Create(ReporteContingencia reporteContingencia)
        {
            try
            {
                if (reporteContingencia.DetalleDTE == null || reporteContingencia.DetalleDTE.Count == 0)
                {
                    ModelState.AddModelError("", "Es necesario agregar las facturas a resolver en contingencia. Procure ingresar las fechas correctas de inicio y fin de la contingencia.");
                    return View(reporteContingencia);
                }
                foreach (var item in reporteContingencia.DetalleDTE)
                {
                    if (item.FechaEmisionDTE < reporteContingencia.Motivo.FechaInicio || item.FechaEmisionDTE > reporteContingencia.Motivo.FechaFin)
                    {
                        ModelState.AddModelError("", "Hay facturas que no estan comprendida en el período de la contingencia (fechas de inicio y fin). Por favor, una vez modificada la fecha, volver a incorporar las facturas.");
                        return View(reporteContingencia);
                    }
                }
                if (reporteContingencia.Emisor == null)
                    reporteContingencia.Emisor = new Emisor();
                reporteContingencia.Emisor.NombreResponsable = "Walter Ernesto Mena Calderón";
                reporteContingencia.Emisor.TipoDocResponsable = "13";
                reporteContingencia.Emisor.NumeroDocResponsable = "05912506-9";
                var contigenciaResult = await contigenciaService.GenerarEventoContigencia(reporteContingencia);
                var contigenciaData = await fEGOSVDATABL.ObtenerContigenciaPorSelloRecibido(contigenciaResult.SelloRecibido);
                if (contigenciaData.Id > 0 && contigenciaData.SelloRecibido == contigenciaResult.SelloRecibido)
                    return RedirectToAction("FinalizarContigencia", new { id = contigenciaData.Id });
                else
                    throw new Exception("ERROR: Sucedio un error no se encontro el registro del evento de contigencia y el sello");
            }
            catch (Exception ex) {
                ViewBag.Error = ex.Message;
                return View(reporteContingencia);
            }
        }
        public IActionResult FinalizarContigencia(long id)
        {
            ViewBag.Id = id;
            return View("CompleteEventoContigencia");
        }
        // Json invalidaciones

        public async Task<IActionResult> DescargarJson(long id)
        {
            var contigenciaData = await fEGOSVDATABL.ObtenerContigenciaPorId(id);
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
            var objJson = JsonSerializer.Deserialize<JsonElement>(contigenciaData.DocumentoJSON, options);        
            return Json(objJson, options);
        }
        public async Task<IActionResult> DescargarJsonRespuestaAPI(long id)
        {
            var contigenciaData = await fEGOSVDATABL.ObtenerContigenciaPorId(id);
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
            var objJson = JsonSerializer.Deserialize<JsonElement>(contigenciaData.RespuestaAPIGobJSON, options);
            return Json(objJson, options);
        }
    }
}
