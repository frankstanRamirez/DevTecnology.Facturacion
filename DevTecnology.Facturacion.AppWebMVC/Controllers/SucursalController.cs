using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Helper;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Permiso("SUCURSALES")]
    public class SucursalController : Controller
    {
        private readonly ISucursalBL sucursalBL;
        private readonly Credencial credencial;

        public SucursalController(ISucursalBL pSucursalBL, Credencial pCredencial)
        {
            sucursalBL = pSucursalBL;
            credencial = pCredencial;
        }

        [Permiso("INDEX_SUCURSAL")]
        public async Task<IActionResult> Index(SucursalBuscarDTO pSucursal)
        {
            if (!User.HasClaim("Permiso", "INDEX_SUCURSAL"))
                return Forbid();
            credencial.Refrescar(User);

            if (pSucursal == null)
                pSucursal = new SucursalBuscarDTO();

            if (pSucursal.Take == 0)
                pSucursal.Take = 10;

            var paginacion = await sucursalBL.BuscarAsync(pSucursal);

            var sucursale = await sucursalBL.ObtenerTodosAsync();

            if (TempData.ContainsKey("ErrorMessage"))
                ViewBag.ErrorMessage = TempData["ErrorMessage"];

            return View(paginacion.Data);
        }
        public async Task<ActionResult> Mant(int id, ActionsUI pAction)
        {
            if (pAction.EsValidAction())
            {
                ViewBag.Sucursal = await sucursalBL.ObtenerTodosAsync();
                ViewBag.ActionUI = pAction;
                ViewBag.Error = "";

                SucursalMantDTO sucursalMantDTO = new SucursalMantDTO();

                if (pAction.SiTraerDatos())
                {
                    try
                    {
                        sucursalMantDTO = await sucursalBL.ObtenerPorIdAsync(id);

                        if (sucursalMantDTO.LogoBytes != null && sucursalMantDTO.LogoBytes.Length > 0)
                        {
                            sucursalMantDTO.ImagenBase64 = ImageHelper.ConvertirBytesABase64(sucursalMantDTO.LogoBytes);
                        }
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Error = ex.Message;
                    }
                }
                return View(sucursalMantDTO);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Detail(SucursalMantDTO pSucursal)
        {
            return RedirectToAction(nameof(Mant), new { id = pSucursal.Id, Accion = (int)ActionsUI_Enums.MODIFICAR });
        }
        public ActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(SucursalMantDTO pSucursal)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(pSucursal.ImagenBase64))
                {
                    pSucursal.LogoBytes = ImageHelper.ConvertirBase64ABytes(pSucursal.ImagenBase64);
                }

                int result = await sucursalBL.CrearAsync(pSucursal);

                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Sucursal creada exitosamente";
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = "Error al crear la sucursal";
                return View("Mant", pSucursal);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("ImagenBase64", ex.Message);
                return View("Mant",pSucursal);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error inesperado: " + ex.Message;
                return View("Mant", pSucursal);
            }
        }

        public async Task<ActionResult> Edit(int id)
        {
            var sucursal = await sucursalBL.ObtenerPorIdAsync(id);

            if (sucursal.LogoBytes != null && sucursal.LogoBytes.Length > 0)
            {
                sucursal.ImagenBase64 = ImageHelper.ConvertirBytesABase64(sucursal.LogoBytes);
            }

            return View(sucursal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, SucursalMantDTO sucursalMantDTO)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(sucursalMantDTO.ImagenBase64))
                {
                    sucursalMantDTO.LogoBytes = ImageHelper.ConvertirBase64ABytes(sucursalMantDTO.ImagenBase64);
                }
                else
                {
                    var sucursalActual = await sucursalBL.ObtenerPorIdAsync(id);

                    if (string.IsNullOrEmpty(sucursalMantDTO.ImagenBase64) &&
                        sucursalActual.LogoBytes != null)
                    {
                        sucursalMantDTO.LogoBytes = sucursalActual.LogoBytes;
                    }
                }

                int result = await sucursalBL.ModificarAsync(sucursalMantDTO);

                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Sucursal modificada exitosamente";
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = "Error al modificar la sucursal";
                return View(sucursalMantDTO);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("ImagenBase64", ex.Message);
                return View(sucursalMantDTO);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error inesperado: " + ex.Message;
                return View(sucursalMantDTO);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerLogo(int id)
        {
            var sucursal = await sucursalBL.ObtenerPorIdAsync(id);

            if (sucursal?.LogoBytes == null || sucursal.LogoBytes.Length == 0)
                return NotFound();

            var mimeType = ImageHelper.DetectarMimeType(sucursal.LogoBytes);
            return File(sucursal.LogoBytes, mimeType);
        }
    }

}

