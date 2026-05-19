using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Permiso("CAJA")]
    public class CajaController : Controller
    {
        private readonly ICajaBL cajaBL;
        private readonly IBodegaBL bodegaBL;
        private readonly ISucursalBL sucursalBL;
        private readonly Credencial credencial;

        public CajaController(ICajaBL pCajaBL, IBodegaBL pBodegaBL, ISucursalBL pSucursalBL, Credencial pCredencial)
        {
            cajaBL = pCajaBL;
            bodegaBL = pBodegaBL;
            sucursalBL = pSucursalBL;
            credencial = pCredencial;
        }
        // GET: CajaController
        [Permiso("INDEX_CAJA")]
        public async Task<IActionResult> Index(CajaBuscarDTO pCaja)
        {
            credencial.Refrescar(User);
            if (!User.HasClaim("Permiso", "INDEX_CAJA"))
                return Forbid();
            if (pCaja == null)
                pCaja = new CajaBuscarDTO();
            if (pCaja.Take == 0)
                pCaja.Take = 10;

            //Filtrar por sucursal si no es administrador

            if (!User.IsInRole("ADMINISTRADOR"))
            {
                var sucursalClaim = User.Claims.FirstOrDefault(c => c.Type == "IdSucursal")?.Value;
                if (int.TryParse(sucursalClaim, out int idSucursal))
                    pCaja.IdSucursal = idSucursal;
            }
            var paginacion = await cajaBL.BuscarAsync(pCaja);

            var sucursales = await bodegaBL.ObtenerTodasSucursalesAsync();

            foreach (var caja in paginacion.Data)
            {
                caja.Sucursal = sucursales.FirstOrDefault(s => s.Id == caja.IdSucursal);
            }

            if (TempData.ContainsKey("ErrorMessage"))
            {
                ViewBag.ErrorMessaga = TempData["ErrorMessage"];
            }
            return View(paginacion.Data);
        }

        public async Task<ActionResult> Mant(int id, ActionsUI pAccion)
        {
            if (pAccion.EsValidAction())
            {
                //ViewBag.Sucursales = await bodegaBL.ObtenerTodasSucursalesAsync();
                ViewBag.ActionsUI = pAccion;
                ViewBag.Error = "";
                var idSucu = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
                int? sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);

                SucursalMantDTO sucursal = null;
                if (sucursalId.HasValue)
                {
                    sucursal = await sucursalBL.ObtenerPorIdAsync(sucursalId.Value);
                }
                CajaMantDTO cajaMantDTO = new CajaMantDTO()
                {
                    IdSucursal = sucursalId ?? 0,
                    Sucursal = sucursal
                };

                if (pAccion.SiTraerDatos())
                {
                    try
                    {
                        cajaMantDTO = await cajaBL.ObtenerCajaPorIdAsync(new CajaMantDTO { Id = id });
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Error = ex.Message;
                    }
                }
                return View(cajaMantDTO);
            }
            return RedirectToAction(nameof(Index));
        }
        // GET: CajaController/Details/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Details(CajaMantDTO pCajaMantDTO)
        {
            return RedirectToAction(nameof(Mant), new { id = pCajaMantDTO.Id, Accion = (int)ActionsUI_Enums.MODIFICAR });
        }
        // POST: CajaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CajaMantDTO pCajaMantDTO)
        {
            int? sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            pCajaMantDTO.IdSucursal = sucursalId ?? 0;
            int result = await cajaBL.CrearCajaAsync(pCajaMantDTO);
            if (result > 0)
                TempData["Mensaje"] = "Caja creada correctamente";
            if (result > 0)
            {
                return RedirectToAction(nameof(Index));
            }
            TempData["MensajeError"] = "Erro al crear una nueva caja";
            return View(pCajaMantDTO);
        }

        // POST: CajaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, CajaMantDTO pCaja)
        {
            int result = await cajaBL.ModificarCajaAsycn(pCaja);

            if (result > 0)
                TempData["Mensaje"] = "Caja modificada correctamente.";
            if (result > 0)
            {
                return RedirectToAction(nameof(Index));
            }
            TempData["MensajeError"] = "Error al modificar la caja.";
            return View();
        }

        // GET: CajaController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CajaController/Delete/5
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
