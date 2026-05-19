using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    public class TestController : Controller
    {
        readonly IEmisorConfigBL _emisorConfigBL;
        readonly IIdentificacionConfigBL _idenbl;

        public TestController(IEmisorConfigBL emisorConfigBL, IIdentificacionConfigBL idenbl)
        {
            _emisorConfigBL = emisorConfigBL;
            _idenbl = idenbl;
        }
        public IActionResult Index()
        {
            return new ViewAsPdf("Index");
        }
        public async Task<IActionResult> ObtenerEmisor()
        {
            try
            {
                var emisor = await _emisorConfigBL.ObtenerPorNITAsync(new EmisorConfigDTO { NIT = "03181007241017" });
                if (emisor == null)
                {
                    return NotFound(new { mensaje = "Emisor no encontrado" });
                }

                return Ok(emisor); 
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }
        public async Task<IActionResult> ObtenerIdentificacion()
        {
            try
            {
                var emisor = await _idenbl.ObtenerPorIdAsync(new IdentificacionConfigDTO { Id = 1 });
                if (emisor == null)
                {
                    return NotFound(new { mensaje = "Identificación no encontrada" });
                }

                return Ok(emisor);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

    }
}
