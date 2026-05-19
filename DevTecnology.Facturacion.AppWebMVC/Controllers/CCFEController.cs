using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.CCFE;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturaElectronica;
using DevTecnology.Facturacion.AppWebMVC.Models.Mail;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.AppWebMVC.Utils;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore;
using System.Text.Json;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    public class CCFEController : Controller
    {
        readonly IFEBL _fEBL;
        readonly Credencial _credencial;
        readonly IFirmadorFESV _firmadorFESV;
        readonly IGOFESV _gOFESV;
        readonly IFEGOSVDataBL fEGOSVDataBL;
        readonly ICodigoQrService _codigoQrService;
        readonly IFEGOSVDataBL fEGOSVDATABL;
        readonly IUnidadMedidaBL unidadMedidaBL;
        readonly FEService fEService;
        readonly ISucursalBL _sucursalBL;
        public CCFEController(IFEBL fEBL, IFirmadorFESV firmadorFESV, IGOFESV gOFESV,
            IUnidadMedidaBL pUnidadMedidaBL, FEService fEService,
            Credencial credencial, IFEGOSVDataBL pFEGOSVData, 
            ICodigoQrService codigoQrService, IFEGOSVDataBL fEGOSVDATABL, ISucursalBL sucursalBL)
        {
            _fEBL = fEBL;
            _credencial = credencial;
            _firmadorFESV = firmadorFESV;
            _gOFESV = gOFESV;
            fEGOSVDataBL = pFEGOSVData;
            _codigoQrService = codigoQrService;
            this.fEGOSVDATABL = fEGOSVDATABL;
            unidadMedidaBL = pUnidadMedidaBL;
            this.fEService = fEService;
            _sucursalBL = sucursalBL;
        }
        // GET: CCFEController
        public ActionResult Index()
        {
            return View();
        }

        // GET: CCFEController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CCFEController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CCFEController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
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

        // GET: CCFEController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: CCFEController/Edit/5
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

        // GET: CCFEController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CCFEController/Delete/5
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
        private async Task AsignarUnidadMedidad(DocumentoCCFE documento)
        {
            if (documento.CuerpoDocumento != null && documento.CuerpoDocumento.Count > 0)
            {
                var unidadesMedidas = await unidadMedidaBL.ObtenerTodosAsync();
                var dic = unidadesMedidas.ToDictionary(s => s.Id, s => s);
                foreach (var item in documento.CuerpoDocumento)
                {
                    if (item.UniMedida > 0 && dic.ContainsKey(item.UniMedida))
                        item.UnidadMedida = dic[item.UniMedida].Value;
                }
            }
        }

        private async Task<string> GenerateQRCodeBase64(string text)
        {
            var codigoQr = new CodigoQr { Texto = text };
            var qrCodeBytes = await _codigoQrService.GenerarQr(codigoQr);
            return Convert.ToBase64String(qrCodeBytes);
        }
        public async Task<IActionResult> ImprimirSendEmailMostraricket(int id)
        {
            var fe = await fEGOSVDATABL.ObtenerPorIdAsync(new FEGOSVDataMantDTO { Id = id });
            var idSucu = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            var sucursal = await _sucursalBL.ObtenerPorIdAsync(idSucu);

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

            DocumentoCCFE documento = JsonSerializer.Deserialize<DocumentoCCFE>(fe.DocumentoJSON, options);
            documento.Sello = fe.SelloRecibido;
            documento.Firma = fe.DocumentoFirmado;
            await AsignarUnidadMedidad(documento);

            string jsonDocumento = JsonSerializer.Serialize(documento, options);
            byte[] jsonBytes = System.Text.Encoding.UTF8.GetBytes(jsonDocumento);

            documento.QRCodeBase64 = await GenerateQRCodeBase64(fe.CodigoGeneracion);

            var pdfMail= new ViewAsPdf("ImprimirCCFE", documento)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0),
            };
            var pdfTicket = new ViewAsPdf("TicketCCFE", documento)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0),
                PageSize = Rotativa.AspNetCore.Options.Size.A7
            };

            var pdfBytesCFFE = await pdfMail.BuildFile(ControllerContext);
            var pdfBytesTickerCCFE = await pdfTicket.BuildFile(ControllerContext);

            await TelegramLogger.SendDocumentBytesAsync(pdfBytesCFFE, documento.Receptor.Nombre + ".pdf", "Documento PDF");

            if (!string.IsNullOrEmpty(documento.Receptor.Correo))
            {
                SendMailCCFE.MailSendAsync(documento, sucursal,pdfBytesCFFE, jsonBytes);
            }

            return File(pdfBytesTickerCCFE, "application/pdf");
        }

    }
}
