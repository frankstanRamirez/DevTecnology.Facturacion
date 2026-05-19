using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.BL.DTOs.BodegaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using Microsoft.AspNetCore.Mvc;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{

    [Permiso("TRASLADO")]
    public class TrasladoBodegaController : Controller
    {
        private readonly ITrasladoBodegaBL trasladoBodegaBL;
        private readonly IBodegaBL bodegaBL;
        private readonly IProductoBL productoBL;
        private readonly Credencial credencial;

        public TrasladoBodegaController(ITrasladoBodegaBL pTrasladoBodegaBL, IBodegaBL pBodegaBL, IProductoBL pProductoBL, Credencial pCredencial)
        {
            trasladoBodegaBL = pTrasladoBodegaBL;
            bodegaBL = pBodegaBL;
            productoBL = pProductoBL;
            credencial = pCredencial;
        }


        [Permiso("INDEX_TRASLADO")]
        public async Task<IActionResult> Index(int? idBodegaOrigen = null, int? idBodegaDestino = null)
        {
            if (!User.HasClaim("Permiso", "INDEX_TRASLADO"))
                return Forbid();
            credencial.Refrescar(User);

            var traslados = await trasladoBodegaBL.ObtenerTodosAsync(idBodegaOrigen, idBodegaDestino);
            var bodegas = await bodegaBL.ObtenerTodosAsync(null);

            foreach (var traslado in traslados)
            {
                traslado.BodegaOrigen = bodegas.FirstOrDefault(b => b.Id == traslado.IdBodegaOrigen);
                traslado.BodegaDestino = bodegas.FirstOrDefault(b => b.Id == traslado.IdBodegaDestino);
            }

            if (TempData.ContainsKey("ErrorMessage"))
                ViewBag.ErrorMessage = TempData["ErrorMessage"];
                ViewBag.UsuarioId = User.FindFirst("Id")?.Value;

            return View(traslados);
        }

        public async Task<ActionResult> Mant(int id, ActionsUI pAccion)
        {
            if (pAccion.EsValidAction())
            {
                ViewBag.Bodegas = await bodegaBL.ObtenerTodosAsync(null);
                ViewBag.Productos = await productoBL.ObtenerTodosAsync();
                ViewBag.ActionsUI = pAccion;
                ViewBag.Error = "";

                TrasladoBodegaMantDTO traslado = new TrasladoBodegaMantDTO();

                if (pAccion.SiTraerDatos())
                {
                    try
                    {
                        traslado = await trasladoBodegaBL.ObtenerPorIdAsync(id);
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Error = ex.Message;
                    }
                }

                return View(traslado);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(TrasladoBodegaMantDTO pTraslado)
        {
            try
            {
                // ⚡ Inyectar aquí el Id del usuario logueado
                pTraslado.IdUsuario = int.Parse(User.FindFirst("Id")?.Value ?? "0");

                int result = await trasladoBodegaBL.CrearAsync(pTraslado);
                if (result > 0)
                    TempData["Mensaje"] = "Traslado creado correctamente.";
                else
                    TempData["MensajeError"] = "Error al crear el traslado.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] = ex.Message;
                ViewBag.Bodegas = await bodegaBL.ObtenerTodosAsync(null);
                return View("Mant", pTraslado);
            }
        }



        public async Task<ActionResult> Edit(int id)
        {
            var traslado = await trasladoBodegaBL.ObtenerPorIdAsync(id);
            ViewBag.Bodegas = await bodegaBL.ObtenerTodosAsync(null);
            return View(traslado);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, TrasladoBodegaMantDTO pTraslado)
        {
            try
            {
                int result = await trasladoBodegaBL.ModificarAsync(pTraslado);

                if (result > 0)
                    TempData["Mensaje"] = "Traslado modificado correctamente.";
                else
                    TempData["MensajeError"] = "Error al modificar el traslado.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] = ex.Message;
                ViewBag.Bodegas = await bodegaBL.ObtenerTodosAsync(null);
                return View("Mant", pTraslado);
            }
        }

        public async Task<ActionResult> Delete(int id)
        {
            var traslado = await trasladoBodegaBL.ObtenerPorIdAsync(id);
            return View(traslado);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var resultado = await trasladoBodegaBL.EliminarAsync(id);

            if (resultado.Success)
                TempData["Mensaje"] = "Eliminado correctamente.";
            else
                TempData["MensajeError"] = resultado.ErrorMessage;

            return RedirectToAction(nameof(Index));
        }
    }
}
