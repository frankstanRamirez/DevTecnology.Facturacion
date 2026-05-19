using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.BL.DTOs.BodegaDTOs;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.DAL;
using DevTecnology.Facturacion.EN.CompraENs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Permiso("AJUSTE")]
    public class InventarioController : Controller
    {
        readonly IInventarioBL inventarioBL;
        readonly ISucursalBL sucursalBL;
        readonly IBodegaBL bodegaBL;
        readonly IProductoBL productoBL;
        readonly Credencial credencial;
      
        public InventarioController(IInventarioBL pInventarioBL, ISucursalBL pSucursalBL, IBodegaBL pBodegaBL, IProductoBL pProductoBL, Credencial pCredencial)
        {
            inventarioBL = pInventarioBL;
            sucursalBL = pSucursalBL;
            bodegaBL = pBodegaBL;
            credencial = pCredencial;
            productoBL = pProductoBL;
        }

        // GET: Kardex por producto
        [Permiso("INDEX_KARDEX")]
        public async Task<IActionResult> Kardex(int idProducto = 0, int? idBodega = null, DateTime? desde = null, DateTime? hasta = null)
        {
            // Cargar listas de productos y bodegas
            ViewBag.Productos = await productoBL.ObtenerTodosAsync();
            ViewBag.Bodegas = await bodegaBL.ObtenerTodosAsync(null);
            ViewBag.IdBodega = idBodega;

            if (idProducto == 0)
                return View(new List<KardexProductoDTO>()); // No mostrar nada si no se ha seleccionado producto

            var kardex = await inventarioBL.ObtenerKardexAsync(idProducto, idBodega, desde, hasta);

            ViewBag.Producto = await productoBL.ObtenerPorIdAsync(new ProductoMantDTO { Id = idProducto });
            ViewBag.Bodega = idBodega.HasValue ? (await bodegaBL.ObtenerPorIdAsync(new BodegaMantDTO { Id = idBodega.Value })).Nombre : "Todas";

            return View(kardex);
        }

        // Generar PDF del Kardex
        [HttpGet]
        [Permiso("REPORTE_KARDEX")]
        public async Task<IActionResult> KardexPDF(int idProducto, int? idBodega = null, DateTime? desde = null, DateTime? hasta = null)
        {
            // Obtener el kardex
            var kardex = await inventarioBL.ObtenerKardexAsync(idProducto, idBodega, desde, hasta);

            // Obtener producto de forma segura
            var producto = await productoBL.ObtenerPorIdAsync(new ProductoMantDTO { Id = idProducto });
            var nombreProducto = producto != null ? producto.Descripcion : "Producto Desconocido";

            // Obtener nombre de bodega
            string nombreBodega;
            if (idBodega.HasValue)
            {
                var bodega = await bodegaBL.ObtenerPorIdAsync(new BodegaMantDTO { Id = idBodega.Value });
                nombreBodega = bodega != null ? bodega.Nombre : "Desconocida";
            }
            else
            {
                nombreBodega = "Todas";
            }

            // Crear ViewModel anónimo para pasar todos los datos a la vista
            var viewModel = new
            {
                Kardex = kardex ?? new List<KardexProductoDTO>(),
                Producto = producto,
                NombreProducto = nombreProducto,
                Bodega = nombreBodega
            };

            return new ViewAsPdf("KardexPDF", viewModel)
            {
                FileName = $"Kardex_{nombreProducto}.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
                ContentDisposition = Rotativa.AspNetCore.Options.ContentDisposition.Inline
            };
        }

        // GET: InventarioController
        [Permiso("REPORTE_INVENTARIO")]
        public async Task<IActionResult> Index(InventarioFiltroDTO filtro)
        {
            // Validar filtros: ignorar 0 para no filtrar

            credencial.Refrescar(User);
            if (!User.HasClaim("Permiso", "REPORTE_INVENTARIO"))
                return Forbid();
            if (filtro.IdSucursal.HasValue && filtro.IdSucursal.Value == 0)
                filtro.IdSucursal = null;

            if (filtro.IdBodega.HasValue && filtro.IdBodega.Value == 0)
                filtro.IdBodega = null;

            var inventario = await inventarioBL.ObtenerReporteInventarioAsync(filtro);

            ViewBag.Sucursales = new SelectList(
                await sucursalBL.ObtenerTodosAsync(),
                "Id", "Nombre",
                filtro.IdSucursal
            );
            var idSuc = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            ViewBag.Bodegas = new SelectList(
                await bodegaBL.ObtenerTodosAsync(new BL.DTOs.BodegaDTOs.BodegaBuscarDTO { IdSucursal = idSuc }),
                "Id", "Nombre",
                filtro.IdBodega
            );

            return View(inventario);
        }



        [HttpGet]
        public async Task<IActionResult> GenerarReportePDF(InventarioFiltroDTO filtro)
        {
            // Validar filtros para evitar filtrado con 0
            if (filtro.IdSucursal.HasValue && filtro.IdSucursal.Value == 0)
                filtro.IdSucursal = null;

            if (filtro.IdBodega.HasValue && filtro.IdBodega.Value == 0)
                filtro.IdBodega = null;

            var inventario = await inventarioBL.ObtenerReporteInventarioAsync(filtro);

            return new ViewAsPdf("ReporteInventarioPDF", inventario)
            {
                FileName = "ReporteInventario.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
                ContentDisposition = Rotativa.AspNetCore.Options.ContentDisposition.Inline
            };
        }

        // Resto de acciones (Details, Create, Edit, Delete) sin cambios
        public ActionResult Details(int id) => View();
        public ActionResult Create() => View();



        // POST: InventarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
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

        // GET: InventarioController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: InventarioController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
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

        // GET: InventarioController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: InventarioController/Delete/5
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
        [HttpPost]
        public async Task<IActionResult> Trasladar(TrasladoBodegaDTO dto)
        {


            try
            {
                var resultado = await inventarioBL.TrasladarInventarioAsync(dto);

                if (resultado == true)
                {
                    return Json(new { success = true, message = "Traslado realizado correctamente." });
                }

                return Json(new { success = false, message = "No se realizó el traslado." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> Traslado()
        {
            return View();
        }

        //Ajuste de Inventario
        [Permiso("AJUSTE")]
        [HttpGet]
        public async Task<IActionResult> Ajuste()
        {
            if (!User.HasClaim("Permiso", "INDEX_AJUSTE"))
                return Forbid();
            credencial.Refrescar(User);
            
            var idSucursal = ClaimsPrincipalExtensions.ObtenerSucursalId(User);

            ViewBag.IdSucursalUsuario = idSucursal;
            //ViewBag.Productos = await productoBL.ObtenerTodosAsync();
            //ViewBag.Bodegas = await bodegaBL.ObtenerTodosAsync(new BL.DTOs.BodegaDTOs.BodegaBuscarDTO { IdSucursal = idSucursal });
            int? sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);

            return View(new InventarioAjusteDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ajuste(InventarioAjusteDTO dto)
        {
            try
            {
                if (dto.AjusteDetalles == null || !dto.AjusteDetalles.Any())
                    throw new Exception("Debe registrar al menos un producto en el ajuste.");

                int idUsuario = int.Parse(User.Claims.First(c => c.Type == "Id").Value);

                bool resultado = await inventarioBL.AjusteInventarioAsync(dto, idUsuario);

                if (resultado)
                    TempData["Mensaje"] = "Ajuste registrado correctamente.";
                else
                    TempData["MensajeError"] = "No se pudo registrar el ajuste.";

                return RedirectToAction(nameof(Ajuste));
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] = ex.Message;
                return RedirectToAction(nameof(Ajuste));
            }

        }

        [HttpGet]
        public async Task<IActionResult> AutoCompleteProductoAjuste(string query)
        {
            var idSucursalClaim = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            var dto = new ProductoBuscarDTO
            {
                IdSucursal = idSucursalClaim
            };

            var result = await productoBL.AutoCompleteProducto(query, dto);

            var response = result.Select(s => new
            {
                id = s.Id,
                codigo = s.Codigo,
                descripcion = s.Descripcion,
                label = s.Label,
                precio = s.Precio,
                tipoImpuesto = s.TipoImpuesto
            });

            return Json(response);
        }
    }
}
