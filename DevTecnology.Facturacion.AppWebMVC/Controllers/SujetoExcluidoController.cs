using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using System.Threading.Tasks;
using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    public class SujetoExcluidoController : Controller
    {
        private readonly ISujetoExcluidoBL sujetoExcluidoBL;
        private readonly IClienteBL clienteBL;
        private readonly ITipoDocumento tipoDocumento;
        private readonly ICodigoActividadBL codigoActividad;

        public SujetoExcluidoController(ISujetoExcluidoBL pSujetoExcluidoBL, IClienteBL pClienteBL, ITipoDocumento pTipoDocumento, ICodigoActividadBL pCodigoActividad)
        {
            sujetoExcluidoBL = pSujetoExcluidoBL ?? throw new ArgumentNullException(nameof(pSujetoExcluidoBL));
            clienteBL = pClienteBL;
            tipoDocumento = pTipoDocumento;
            codigoActividad = pCodigoActividad;
        }

        // GET: SujetoExcluidoController
        public async Task<ActionResult> Index(SujetoExcluidoBuscarDTO pSujeto = null)
        {
            if (pSujeto == null)
            {
                pSujeto = new SujetoExcluidoBuscarDTO();
            }

            if (pSujeto.Take == 0)
            {
                pSujeto.Take = 10;
            }

            var Paginacion = await sujetoExcluidoBL.BuscarAsync(pSujeto);

            ViewBag.TiposDocumento = await tipoDocumento.ObtenerTiposDocumentoAsync();
            ViewBag.CodigosActividad = await codigoActividad.ObtenerCodigosAsync();
            ViewBag.Departamentos = await clienteBL.ObtenerDepartamentosAsync();

            if (TempData.ContainsKey("ErrorMessage"))
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"];
            }

            return View(Paginacion.Data);
        }

        // GET: SujetoExcluidoController/Create
        public async Task<IActionResult> Mant(int id, ActionsUI pAccion)
        {
            if (!pAccion.EsValidAction())
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                ViewBag.TiposDocumento = await tipoDocumento.ObtenerTiposDocumentoAsync();
                ViewBag.CodigosActividad = await codigoActividad.ObtenerCodigosAsync();
                ViewBag.Departamentos = await clienteBL.ObtenerDepartamentosAsync();

                ViewBag.ActionsUI = pAccion;
                ViewBag.Error = "";

                var sujetoExcluidoMantDTO = new SujetoExcluidoMantDTO();
                if (pAccion.SiTraerDatos())
                {
                    sujetoExcluidoMantDTO = await sujetoExcluidoBL.ObtenerPorIdAsync(new SujetoExcluidoMantDTO { Id = id });
                   
                    ViewBag.DepartamentoSeleccionado = sujetoExcluidoMantDTO.Departamento; // Asignar el valor del nombre del departamento
                    ViewBag.MunicipioSeleccionado = sujetoExcluidoMantDTO.Municipio;
                }
                ViewBag.DepartamentoSeleccionado = "Sonsonate";

                return View(sujetoExcluidoMantDTO);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new SujetoExcluidoMantDTO());
            }
        }

        // POST: SujetoExcluidoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(SujetoExcluidoMantDTO pSujeto)
        {
            int result = await sujetoExcluidoBL.CrearAsync(pSujeto);
            return RedirectToAction(nameof(Index));
        }

        // POST: SujetoExcluidoController/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SujetoExcluidoMantDTO pSujetoExcluido)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await sujetoExcluidoBL.ModificarAsync(pSujetoExcluido);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ViewBag.Error = ex.Message;
                }
            }

            return View(pSujetoExcluido); // Error, but return the same object to try again
        }

        // POST: SujetoExcluidoController/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(SujetoExcluidoMantDTO pSujetoExcluido)
        {
            await sujetoExcluidoBL.EliminarAsync(pSujetoExcluido);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Detail(SujetoExcluidoMantDTO pSujeto)
        {
            return RedirectToAction(nameof(Mant), new { id = pSujeto.Id, Accion = (int)ActionsUI_Enums.MODIFICAR });
        }

        
        [HttpGet]
        public async Task<IActionResult> ObtenerDescripcionActividad(int idCodActividad)
        {
            try
            {
                var descripcion = await codigoActividad.ObtenerDescripcionPorCodigoAsync(idCodActividad.ToString());

                if (!string.IsNullOrEmpty(descripcion))
                {
                    return Json(new { descripcion });
                }

                return NotFound(new { error = "Descripción no encontrada" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
