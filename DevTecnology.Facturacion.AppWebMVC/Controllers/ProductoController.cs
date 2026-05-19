using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.DAL;
using DevTecnology.Facturacion.DAL.FacturacionElectronica.FEFSE;
using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.EN.CompraENs;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NuGet.ProjectModel;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Permiso("PRODUCTOS")]
    public class ProductoController : Controller
    {
        private readonly IProductoBL productoBL;
        private readonly ITipoItemBL tipoItemBL;
        private readonly IUnidadMedidaBL unidadMedidaBL;
        private readonly IBodegaBL bodegaBL;
        private readonly ICategoriaBL categoriaBL;
        private readonly IWebHostEnvironment _env;
        readonly Credencial credencial;

        public ProductoController(IProductoBL pProductoBL,
                                  ITipoItemBL pTipoItemBL,
                                  IUnidadMedidaBL pIUnidadMedidaBL,
                                  IBodegaBL pBodegaBL,
                                  ICategoriaBL pCategoriaBL, Credencial pCredencial, IWebHostEnvironment env)
        {
            productoBL = pProductoBL;
            tipoItemBL = pTipoItemBL;
            unidadMedidaBL = pIUnidadMedidaBL;
            bodegaBL = pBodegaBL;
            credencial = pCredencial;
            categoriaBL = pCategoriaBL;
            _env = env;
        }


        [Permiso("INDEX_PRODUCTO")]
        public async Task<ActionResult> Index(ProductoBuscarDTO pProducto = null)
        {
              credencial.Refrescar(User);
            if (!User.HasClaim("Permiso", "INDEX_PRODUCTO"))
                return Forbid();
            pProducto ??= new ProductoBuscarDTO();

            if (pProducto.Take == 0)
                pProducto.Take = 10;

            // Asignar por defecto estado activo si no viene filtro
            if (string.IsNullOrEmpty(pProducto.Estado_Like))
            {
                pProducto.Estado_Like = "1"; // Mostrar solo activos por defecto
            }

            int? sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            pProducto.IdSucursal = sucursalId ?? 0;

            // Lista para filtro Estado con valor seleccionado
            var estados = new List<SelectListItem>
            {

                new SelectListItem { Value = "1", Text = "Activos" },
                new SelectListItem { Value = "0", Text = "Inactivos" }
            };

            ViewBag.Estados = new SelectList(estados, "Value", "Text", pProducto.Estado_Like);
            ViewBag.Categorias = new SelectList(await categoriaBL.ObtenerCategoriasAsync(), "Id", "Nombre");


            var paginacion = await productoBL.BuscarAsync(pProducto);

            ViewBag.TipoItem = await tipoItemBL.ObtenerTodosAsync();
            ViewBag.UnidadMedida = await unidadMedidaBL.ObtenerTodosAsync();

            if (TempData.ContainsKey("ErrorMessage"))
                ViewBag.ErrorMessage = TempData["ErrorMessage"];

            if (TempData.ContainsKey("SuccessMessage"))
                ViewBag.SuccessMessage = TempData["SuccessMessage"];

            return View(paginacion.Data);
        }





        public async Task<ActionResult> Mant(int id, ActionsUI pAccion)
        {
            if (!pAccion.EsValidAction())
                return RedirectToAction(nameof(Index));

            ViewBag.TipoItem = await tipoItemBL.ObtenerTodosAsync();
            ViewBag.UnidadMedida = await unidadMedidaBL.ObtenerTodosAsync();
            var idSuc = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            ViewBag.Bodegas = await bodegaBL.ObtenerTodosAsync(new BL.DTOs.BodegaDTOs.BodegaBuscarDTO { IdSucursal = idSuc });
            ViewBag.Productos = await productoBL.ObtenerTodosAsync();
            ViewBag.ActionsUI = pAccion;
            ViewBag.Categorias = new SelectList(await categoriaBL.ObtenerCategoriasAsync(), "Id", "Nombre");

            ViewBag.Error = "";

            ProductoMantDTO productoMantDTO = new();

            if (pAccion.SiTraerDatos())
            {
                try
                {
                    productoMantDTO = await productoBL.ObtenerPorIdAsync(new ProductoMantDTO { Id = id });
                }
                catch (System.Exception ex)
                {
                    ViewBag.Error = ex.Message;
                }
            }

            return View(productoMantDTO);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Detail(ProductoMantDTO pProducto)
        {
            return RedirectToAction(nameof(Mant), new { id = pProducto.Id, Accion = (int)ActionsUI_Enums.MODIFICAR });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(ProductoMantDTO pProducto, IFormFile LogoFile)
        {
            if (LogoFile != null && LogoFile.Length > 0)
            {
                var rutaImagen = await GuardarArchivoImagenAsync(LogoFile, pProducto.Descripcion);
                if (rutaImagen == null)
                {
                    ModelState.AddModelError("LogoFile", "Solo se permiten imágenes .jpg, .jpeg o .png.");
                    return View(pProducto);
                }
                pProducto.UrlImagen = rutaImagen;
            }
            else
            {
                pProducto.UrlImagen = string.Empty;
            }
            int result = await productoBL.CrearAsync(pProducto);
            ViewBag.Categorias = new SelectList(await categoriaBL.ObtenerCategoriasAsync(), "Id", "Nombre");

            if (result > 0)
            {
                TempData["Mensaje"] = "Producto creado exitosamente.";
                return RedirectToAction(nameof(Index));
            }

            TempData["MensajeError"] = "Error al crear el producto.";
            return View(pProducto);
        }

        public async Task<ActionResult> Edit(int id)
        {
            var producto = await productoBL.ObtenerPorIdAsync(new ProductoMantDTO { Id = id });
            ViewBag.Categorias = new SelectList(await categoriaBL.ObtenerCategoriasAsync(), "Id", "Nombre");
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, ProductoMantDTO pProducto, IFormFile? LogoFile)
        {
            if (LogoFile != null && LogoFile.Length > 0)
            {
                var productoActual = await productoBL.ObtenerPorIdAsync(new ProductoMantDTO { Id = id });

                if (productoActual != null && !string.IsNullOrEmpty(productoActual.UrlImagen))
                {
                    string rutaVieja = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        productoActual.UrlImagen.Replace("/", Path.DirectorySeparatorChar.ToString())
                    );

                    if (System.IO.File.Exists(rutaVieja))
                    {
                        try
                        {
                            System.IO.File.Delete(rutaVieja);
                        }
                        catch (Exception ex)
                        {
                            TempData["ErrorEliminarArchivo"] = "No se pudo eliminar la imagen anterior: " + ex.Message;
                        }
                    }
                }
                var rutaImagen = await GuardarArchivoImagenAsync(LogoFile, pProducto.Descripcion);
                if (rutaImagen == null)
                {
                    ModelState.AddModelError("LogoFile", "Solo se permiten imágenes .jpg, .jpeg o .png.");
                    return View(pProducto);
                }
                pProducto.UrlImagen = rutaImagen;
            }
            else
            {
                // Si no se subió imagen nueva, mantener la anterior (evitar que sea null)
                pProducto.UrlImagen = pProducto.UrlImagen ?? string.Empty;
            }
            int result = await productoBL.ModificarAsync(pProducto);
            ViewBag.Categorias = new SelectList(await categoriaBL.ObtenerCategoriasAsync(), "Id", "Nombre");

            if (result > 0)
            {
                TempData["Mensaje"] = "Producto modificado exitosamente.";
                return RedirectToAction(nameof(Index));
            }

            TempData["MensajeError"] = "Error al modificar el producto.";
            return View(pProducto);
        }

        public async Task<ActionResult> Delete(int id)
        {
            var producto = await productoBL.ObtenerPorIdAsync(new ProductoMantDTO { Id = id });
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, ProductoMantDTO pProducto)
        {
            int result = await productoBL.EliminarAsync(pProducto);
            if (result == -1)
            {
                TempData["MensajeError"] = "El producto está en uso y no puede ser eliminado.";
            }
            else if (result > 0)
            {
                TempData["Mensaje"] = "Producto desactivado exitosamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Activar(int id)
        {
            var producto = await productoBL.ObtenerPorIdAsync(new ProductoMantDTO { Id = id });
            if (producto == null)
            {
                TempData["ErrorMessage"] = "Producto no encontrado.";
                return RedirectToAction(nameof(Index));
            }

            int result = await productoBL.ActivarAsync(producto);
            if (result > 0)
            {
                TempData["Mensaje"] = "Producto activado exitosamente.";
            }
            else
            {
                TempData["MensajeError"] = "Error al activar el producto.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> AutoCompleteProducto(string query)
        {
            var result = await productoBL.AutoCompleteProducto(query, new ProductoBuscarDTO());

            var response = result.Select(s => new
            {
                id = s.Id,
                codigo = s.Codigo,
                descripcion = s.Descripcion,
                label = s.Label
            });

            return Json(response);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerBodegasUnidadesProducto(int idProducto)
        {
            var sucursalClaim = User.Claims.FirstOrDefault(c => c.Type == "IdSucursal")?.Value;
            int? sucursalId = null;
            if (int.TryParse(sucursalClaim, out var id))
            {
                sucursalId = id;
            }

            var bodegas = await bodegaBL.ObtenerBodegasPorProductoAsync(idProducto, sucursalId);
            var unidades = await productoBL.ObtenerUnidadesPorProductoAsync(idProducto);

            return Json(new { bodegas, unidades });
        }

        private async Task<string?> GuardarArchivoImagenAsync(IFormFile archivo, string nombreBase)
        {
            var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();

            if (!extensionesPermitidas.Contains(extension))
                return null;

            string carpeta = "img";
            string rutaUploads = Path.Combine(_env.WebRootPath, carpeta);

            if (!Directory.Exists(rutaUploads))
                Directory.CreateDirectory(rutaUploads);

            string nombreLimpio = string.Concat(nombreBase
                .Where(c => !Path.GetInvalidFileNameChars().Contains(c)))
                .Replace(" ", "_")
                .ToLower();

            string fileName = $"img_{nombreLimpio}{extension}";
            string rutaCompleta = Path.Combine(rutaUploads, fileName);

            using var stream = new FileStream(rutaCompleta, FileMode.Create);
            await archivo.CopyToAsync(stream);

            // Devuelve la ruta relativa que usarás en <img src="">
            return Path.Combine(carpeta, fileName).Replace("\\", "/");
        }
    }
}
