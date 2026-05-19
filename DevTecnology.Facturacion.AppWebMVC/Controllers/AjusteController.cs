using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.BL.DTOs.BodegaDTOs;
using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.EN;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Permiso("AJUSTE")]
    public class AjusteController : Controller
    {
        readonly IInventarioBL inventarioBL;
        readonly IProductoBL productoBL;
        readonly IAjusteBL ajusteBL;
        readonly IUsuarioBL usuarioBL;
        readonly Credencial credencial;

        public AjusteController(IInventarioBL pInventarioBL, IProductoBL pProductoBL, IAjusteBL pAjusteBL, IUsuarioBL pUsuarioBL, Credencial pCredencial)
        {
            credencial = pCredencial;
            inventarioBL = pInventarioBL;
            productoBL = pProductoBL;
            usuarioBL = pUsuarioBL;
            ajusteBL = pAjusteBL;
        }
        // GET: AjusteController
        [Permiso("INDEX_AJUSTE")]
        public async Task<IActionResult> Index(AjusteBuscarDTO pAjuste = null)
        {
            credencial.Refrescar(User);
            if (!User.HasClaim("Permiso", "INDEX_AJUSTE"))
                return Forbid();
            if (pAjuste == null)
                pAjuste = new AjusteBuscarDTO();

            if (pAjuste.Take == 0)
                pAjuste.Take = 10;

            var paginacion = await ajusteBL.BuscarAsync(pAjuste);

            if (TempData.ContainsKey("ErrorMessage"))
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"];
            }

            return View(paginacion.Data);
        }
        // GET: AjusteController/Mant/5
        public async Task<ActionResult> Mant(int id, ActionsUI pAccion)
        {
            if (!pAccion.EsValidAction())
                return RedirectToAction(nameof(Index));

            ViewBag.Productos = await productoBL.ObtenerTodosAsync();
            ViewBag.ActionsUI = pAccion;
            ViewBag.Error = "";

            InventarioAjusteDTO ajuste = new InventarioAjusteDTO();

            if (pAccion.SiTraerDatos())
            {
                try
                {
                    ajuste = await ajusteBL.ObtenerPorIdAsync(id);
                }
                catch (Exception ex)
                {
                    ViewBag.Error = ex.Message;
                }
            }

            return View(ajuste);
        }

        // GET: AjusteController/Details/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Details(InventarioAjusteDTO pAjuste)
        {
            
          return RedirectToAction(nameof(Mant), new { id = pAjuste.Id, Accion = (int)ActionsUI_Enums.MODIFICAR });

        }
    }
}
