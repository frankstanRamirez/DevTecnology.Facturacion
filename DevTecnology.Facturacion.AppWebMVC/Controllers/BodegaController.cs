using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.BL.DTOs.BodegaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    public class BodegaController : Controller
    {
        private readonly IBodegaBL bodegaBL;
        private readonly Credencial credencial;

        public BodegaController(IBodegaBL pBodegaBL, Credencial pCredencial)
        {
            bodegaBL = pBodegaBL;
            credencial = pCredencial;
        }

        [Permiso("INDEX_BODEGA")]
        public async Task<IActionResult> Index(BodegaBuscarDTO pBodega = null)
        {
            credencial.Refrescar(User);
            if (!User.HasClaim("Permiso", "INDEX_BODEGA"))
                return Forbid();
            if (pBodega == null)
                pBodega = new BodegaBuscarDTO();

            if (pBodega.Take == 0)
                pBodega.Take = 10;

            // Filtrar por sucursal si no es administrador
            //if (!User.IsInRole("ADMINISTRADOR"))
            //{
            //    var sucursalClaim = User.Claims.FirstOrDefault(c => c.Type == "IdSucursal")?.Value;
            //    if (int.TryParse(sucursalClaim, out int idSucursal))
            //        pBodega.IdSucursal = idSucursal;
            //}

            var paginacion = await bodegaBL.BuscarAsync(pBodega);

          
            var sucursales = await bodegaBL.ObtenerTodasSucursalesAsync();

          
            foreach (var bodega in paginacion.Data)
            {
                bodega.Sucursal = sucursales.FirstOrDefault(s => s.Id == bodega.IdSucursal);
            }

            if (TempData.ContainsKey("ErrorMessage"))
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"];
            }

            return View(paginacion.Data);
        }

        public async Task<ActionResult> Mant(int id, ActionsUI pAccion)
        {
            if (pAccion.EsValidAction())
            {
                ViewBag.Sucursales = await bodegaBL.ObtenerTodasSucursalesAsync();

                ViewBag.ActionsUI = pAccion;
                ViewBag.Error = "";

                BodegaMantDTO bodegaMantDTO = new BodegaMantDTO();

                if (pAccion.SiTraerDatos())
                {
                    try
                    {
                        bodegaMantDTO = await bodegaBL.ObtenerPorIdAsync(new BodegaMantDTO { Id = id });
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Error = ex.Message;
                    }
                }

                return View(bodegaMantDTO);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Detail(BodegaMantDTO pBodega)
        {
            return RedirectToAction(nameof(Mant), new { id = pBodega.Id, Accion = (int)ActionsUI_Enums.MODIFICAR });
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(BodegaMantDTO pBodega)
        {
            int result = await bodegaBL.CrearAsync(pBodega);
            if (result > 0)
                TempData["Mensaje"] = "Bodega creada correctamente.";
            if (result > 0)
            {
                return RedirectToAction(nameof(Index));
            }

            TempData["MensajeError"] = "Error al crear una nueva bodega.";
            return View(pBodega);
        }

        public async Task<ActionResult> Edit(int id)
        {
            var bodega = await bodegaBL.ObtenerPorIdAsync(new BodegaMantDTO { Id = id });
            return View(bodega);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, BodegaMantDTO pBodega)
        {
            int result = await bodegaBL.ModificarAsync(pBodega);
            if (result > 0)
                TempData["Mensaje"] = "Bodega modificada correctamente.";
            if (result > 0)
            {
                return RedirectToAction(nameof(Index));
            }

            TempData["MensajeError"] = "Error al modificar la bodega.";
            return View(pBodega);
        }

        public async Task<ActionResult> Delete(int id)
        {
            var bodega = await bodegaBL.ObtenerPorIdAsync(new BodegaMantDTO { Id = id });
            return View(bodega);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, BodegaMantDTO pBodega)
        {
            var resultado = await bodegaBL.EliminarAsync(new BodegaMantDTO { Id = id });

            if (resultado.Success)
                TempData["Mensaje"] = "Eliminado correctamente.";
            else
                TempData["MensajeError"] = resultado.ErrorMessage;


            return RedirectToAction(nameof(Index));
        }
    }
}
