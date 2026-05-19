using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.DAL;
using DevTecnology.Facturacion.EN;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Rotativa.AspNetCore;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Authorize]
    public class ArqueoCajaController : Controller
    {
        readonly IArqueoCajaBL arqueoCajaBL;
        readonly Credencial credencial;
        readonly ISucursalBL sucursalBL;
        readonly IUsuarioBL usuarioBL;

        public ArqueoCajaController(IArqueoCajaBL pArqueoCajaBL, Credencial pCredencial, ISucursalBL pSucursalBL, IUsuarioBL pUsuarioBL)
        {
            credencial = pCredencial;
            arqueoCajaBL = pArqueoCajaBL;
            sucursalBL = pSucursalBL;
            usuarioBL = pUsuarioBL;
        }

        [Permiso("INDEX_ARQUEO_CAJA")]
        public async Task<IActionResult> Index(ArqueoCajaBuscarDTO pArqueo = null)
        {
            credencial.Refrescar(User);
            if (!User.HasClaim("Permiso", "INDEX_ARQUEO_CAJA"))
                return Forbid(); 
            var listUsuarios = await usuarioBL.BuscarAsync(new UsuarioBuscarDTO());
            var usuarios = listUsuarios.Data;
            ViewBag.Usuarios = new SelectList(usuarios, "Id", "Nombre");

            var paginacion = await arqueoCajaBL.BuscarAsync(pArqueo);
            return View(paginacion.Data);
        }

        [HttpGet]
        public async Task<IActionResult> GenerarReportePDF(ArqueoCajaBuscarDTO filtro)
        {
            var resultado = await arqueoCajaBL.BuscarAsync(filtro);
            var idSucursalClaim = User.Claims.FirstOrDefault(c => c.Type == "IdSucursal")?.Value;
            if (!int.TryParse(idSucursalClaim, out int idSucursal))
                return BadRequest("No se pudo determinar la sucursal.");

            var sucursal = await sucursalBL.ObtenerPorIdAsync(idSucursal);

            var totales = resultado.Data
                .GroupBy(x => x.Tipo)
                .Select(g => new
                {
                    Tipo = g.Key.ToString(),
                    MontoContadoTotal = g.Sum(x => x.MontoContado),
                    MontoEsperadoTotal = g.Sum(x => x.MontoEsperado),
                    DiferenciaTotal = g.Sum(x => x.Diferencia)
                })
                .Cast<object>()
                .ToList();

            var logo = "";
            var request = HttpContext.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";
            ViewData["LogoURL"] = logo;

            var viewDataDictionary = new ViewDataDictionary(ViewData);
            viewDataDictionary["LogoURL"] = logo;

            var modelo = (resultado.Data, totales);

            return new ViewAsPdf("ReporteArqueosPDF", modelo)
            {
                FileName = "Arqueos.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
                ContentDisposition = Rotativa.AspNetCore.Options.ContentDisposition.Inline,
                ViewData = viewDataDictionary
            };
        }

    }
}
