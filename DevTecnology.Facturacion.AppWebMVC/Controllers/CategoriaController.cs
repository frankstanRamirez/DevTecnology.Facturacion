using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.BL.DTOs.CategoriaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Permiso("CATEGORIA")]
    public class CategoriaController : Controller
    {
        private readonly ICategoriaBL _categoriaBL;
        private readonly Credencial _credencial;

        public CategoriaController(ICategoriaBL categoriaBL, Credencial credencial)
        {
            _categoriaBL = categoriaBL;
            _credencial = credencial;
        }

        [Permiso("INDEX_CATEGORIA")]
        public async Task<IActionResult> Index()
        {
            if (!User.HasClaim("Permiso", "INDEX_CATEGORIA"))
                return Forbid();
            _credencial.Refrescar(User);

            var categorias = await _categoriaBL.ObtenerCategoriasAsync();

            if (TempData.ContainsKey("ErrorMessage"))
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"];
            }

            return View(categorias);
        }

        public async Task<IActionResult> Mant(int id, ActionsUI pAccion)
        {
            if (pAccion.EsValidAction())
            {
                ViewBag.ActionsUI = pAccion;
                ViewBag.Error = "";

                CategoriaMantDTO categoriaDTO = new CategoriaMantDTO();

                if (pAccion.SiTraerDatos())
                {
                    try
                    {
                        categoriaDTO = await _categoriaBL.ObtenerPorIdAsync(id);
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Error = ex.Message;
                    }
                }

                return View(categoriaDTO);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Detail(CategoriaMantDTO categoria)
        {
            return RedirectToAction(nameof(Mant), new { id = categoria.Id, Accion = (int)ActionsUI_Enums.MODIFICAR });
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoriaMantDTO categoria)
        {
            var result = await _categoriaBL.CrearAsync(categoria);
            if (result > 0)
            {
                TempData["Mensaje"] = "Categoria creada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            TempData["MensajeError"] = "Error al crear la categoría.";
            return View(categoria);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var categoria = await _categoriaBL.ObtenerPorIdAsync(id);
            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoriaMantDTO categoria)
        {
            var result = await _categoriaBL.ActualizarAsync(categoria);
            if (result)
            {
                TempData["Mensaje"] = "Categoria modificada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            TempData["MensajeError"] = "Error al modificar la categoria.";
            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _categoriaBL.EliminarAsync(id);

            if (result)
                TempData["Mensaje"] = "Categoria eliminada correctamente.";
            else
                TempData["MensajeError"] = "Error al eliminar la categoría.";

            return RedirectToAction(nameof(Index));
        }

   
    }
}
