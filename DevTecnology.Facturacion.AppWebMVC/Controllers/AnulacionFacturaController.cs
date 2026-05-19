using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.Anulacion;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class AnulacionFacturaController : Controller
    {
        private readonly ITipoDocumento tipoDocumentoBL;
        readonly IFEGOSVDataBL fEGOSVDATABL;
        readonly AnulacionFacturaService anulacionFacturaService;
        public AnulacionFacturaController(ITipoDocumento pTipoDocumento, IFEGOSVDataBL pFEGOSVDATABL, AnulacionFacturaService pAnulacionFacturaService)
        {
            tipoDocumentoBL = pTipoDocumento;
            fEGOSVDATABL = pFEGOSVDATABL;
            anulacionFacturaService = pAnulacionFacturaService;
        }
        private async Task iniciarDatosAlCrear(long id, AnulacionFactura anulacionFactura)
        {
            var fe = await fEGOSVDATABL.ObtenerPorIdAsync(new BL.DTOs.FEDTOs.FEGOSVDataMantDTO { Id = id });
            ViewBag.TiposDocumentos = await tipoDocumentoBL.ObtenerTiposDocumentoAsync();
            anulacionFactura.SelloAnular = fe.SelloRecibido;
            anulacionFactura.CodigoGeneracionAnular = fe.CodigoGeneracion;
            anulacionFactura.FechaEmisionAnular = fe.FechaEmision;
            anulacionFactura.TipoDTE = fe.TipoDte;
        }
        public async Task<IActionResult> Create(long id)
        {
            ViewBag.Error = "";
            AnulacionFactura anulacionFactura = new AnulacionFactura();
            await iniciarDatosAlCrear(id, anulacionFactura);
            anulacionFactura.IdFactura = id;
            anulacionFactura.Identificacion = new Models.FacturacionElectronica.Anulacion.Identificacion();
            anulacionFactura.Identificacion.CodigoGeneracion = FEFSEService.GenerarCodigoGeneracion();
            anulacionFactura.Motivo = new Motivo();
            anulacionFactura.Motivo.NombreResponsable = "Walter Ernesto Mena";
            anulacionFactura.Motivo.TipDocResponsable = "13";
            anulacionFactura.Motivo.NumDocResponsable = "05912506-9";
            return View(anulacionFactura);
        }
        [HttpPost]
        public async Task<IActionResult> Create(AnulacionFactura anulacionFactura)
        {
            try
            {
                var result = await anulacionFacturaService.InvalidarFactura(anulacionFactura);
                if (result.Invalidacion != 2 || result.FEGOSVDataInvalidaciones == null || result.FEGOSVDataInvalidaciones.Count == 0)
                    throw new Exception("Sucedio un error al intentar registrar la invalidacion");
                return RedirectToAction("FinalizarInvalidacion", new { id = result.Id });

            }
            catch (Exception ex)
            {
                await iniciarDatosAlCrear(anulacionFactura.IdFactura, anulacionFactura);
                ViewBag.Error = ex.Message;
                await TelegramLogger.SendLogAsync($"Excepción: {ex.Message}\n{ex.StackTrace}");
                return View(anulacionFactura);
            }
        }
        public IActionResult FinalizarInvalidacion(long id)
        {
            ViewBag.IdFactura=id;
            return View();
        }
    }
}
