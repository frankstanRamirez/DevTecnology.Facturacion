using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN.CompraENs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using DevTecnology.Facturacion.BL.DTOs.ProveedorDTOs;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Permiso("PROVEEDOR")]
    public class ProveedorController : Controller
    {
        readonly IProveedorBL proveedorBL;
        readonly Credencial credencial;
        readonly ICodigoActividadBL codigoActividadBL;
        readonly IClienteBL clienteBL;


        public ProveedorController(IProveedorBL pProveedor, Credencial pCredencial,
            ICodigoActividadBL pCodigoActi, IClienteBL clienteBL)
        {
            credencial = pCredencial;
            proveedorBL = pProveedor;
            codigoActividadBL = pCodigoActi;
            this.clienteBL = clienteBL;
            credencial = pCredencial;
        }

        [Permiso("INDEX_PROVEEDOR")]
        public async Task<IActionResult> Index(ProveedorBuscarDTO pProveedor = null)
        {

            credencial.Refrescar(User);
            if (!User.HasClaim("Permiso", "INDEX_PROVEEDOR"))
                return Forbid();
            credencial.Refrescar(User);
            if (pProveedor == null)
                pProveedor = new ProveedorBuscarDTO();
            if (pProveedor.Take == 0)
                pProveedor.Take = 10;
          

            var paginacion = await proveedorBL.BuscarAsync(pProveedor);
            if (TempData.ContainsKey("ErrorMessage"))
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"];
            }
            return View(paginacion.Data);
        }

        public async Task<IActionResult> Mant(int id, ActionsUI pAccion)
        {
            if (pAccion.EsValidAction())
            {
                ViewBag.ActionsUI = pAccion;
                ViewBag.CodigosActividad = await codigoActividadBL.ObtenerCodigosAsync();
                ViewBag.Departamentos = await clienteBL.ObtenerDepartamentosAsync();
                ViewBag.Error = "";
                ProveedorMantDTO proveedorMantDDTO = new ProveedorMantDTO
                {
                    Correo = null
                };


                if (pAccion.SiTraerDatos())
                {
                    try
                    {
                        proveedorMantDDTO = await proveedorBL.ObtenerPorIdAsync(new ProveedorMantDTO { Id = id });
                        ViewBag.DepartamentoSeleccionado = proveedorMantDDTO.Departamento;
                        ViewBag.MunicipioSeleccionado = proveedorMantDDTO.Municipio;

                    }
                    catch (Exception ex)
                    {
                        ViewBag.Error = ex.Message;
                    }
                }
                else
                {
                    ViewBag.DepartamentoSeleccionado = "Sonsonate";
                    ViewBag.MunicipioSeleccionado = null;
                }
                return View(proveedorMantDDTO);
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

        }
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProveedorMantDTO pProveedor)
        {
            credencial.Refrescar(User);

            int result = await proveedorBL.CrearAsync(pProveedor);
            if (result > 0)
                TempData["Mensaje"] = "Proveedor, creado exitosamente";
            if (result == 0)
            {
                TempData["MensajeError"] = "Sucedio un error al guardar,Verifica los datos y Vuelve a Intentarlo.";
            }
            return RedirectToAction(nameof(Index));
        }
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProveedorMantDTO pProveedor)
        {
            credencial.Refrescar(User);
            int result = await proveedorBL.ModificarAsync(pProveedor);
            return RedirectToAction(nameof(Index));
        }
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(ProveedorMantDTO pProveedor)
        {
            credencial.Refrescar(User);
            int result = await proveedorBL.EliminarAsync(pProveedor);
            if (result == -1)
            {
                TempData["MensajeError"] = "Sucedio un error, contactar con soporte.";
            }
            else if (result > 0)
            {
                TempData["Mensaje"] = "Registro eliminado Exitosamente.";
            }
            return RedirectToAction(nameof(Index));
        }
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Detail(ProveedorMantDTO pProveedor)
        {
            return RedirectToAction(nameof(Mant), new { id = pProveedor.Id, Accion = (int)ActionsUI_Enums.MODIFICAR });
        }
        [HttpPost]
        public async Task<IActionResult> ObtenerProveedorNIT(ProveedorMantDTO pProveedor)
        {
            var proveedor = await proveedorBL.ObtenerPorNITAsync(new ProveedorMantDTO { NIT = pProveedor.NIT });

            return Json(proveedor);
        }
        public async Task<IActionResult> ObtenerMunicipiosPorDepartamento(string depto)
        {
            var municipios = await clienteBL.ObtenerMunicipiosPorDepartamentoAsync(depto);
            return Json(municipios);
        }
        [HttpGet]
        public IActionResult SubirJson()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubirJson(IFormFile archivoJson)
        {
            if (archivoJson == null || archivoJson.Length == 0)
            {
                ViewBag.Mensaje = "Por favor, selecciona un archivo JSON.";
                return View();
            }

            try
            {
                using (var reader = new StreamReader(archivoJson.OpenReadStream()))
                {
                    var jsonContent = await reader.ReadToEndAsync();
                    Console.WriteLine(jsonContent);

                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var container = JsonSerializer.Deserialize<JsonContainer>(jsonContent, options);

                    if (container?.Emisor != null)
                    {
                        ViewBag.Emisor = container.Emisor;
                        ViewBag.Mensaje = "Archivo JSON procesado correctamente.";
                    }
                    else
                    {
                        ViewBag.Mensaje = "El archivo JSON no contiene una sección de emisor válida.";
                    }
                }
            }
            catch (JsonException ex)
            {
                ViewBag.Mensaje = $"El archivo no es un JSON válido: {ex.Message}";
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = $"Ocurrió un error: {ex.Message}";
            }

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Activar(int id)
        {
            var proveedor = await proveedorBL.ObtenerPorIdAsync(new ProveedorMantDTO { Id = id });
            if (proveedor == null)
            {
                TempData["ErrorMessage"] = "  Proveedor no encontrado.";
                return RedirectToAction(nameof(Index));
            }

            int result = await proveedorBL.ActivarAsync(proveedor);
            if (result > 0)
            {
                TempData["Mensaje"] = "proveedor activado exitosamente.";
            }
            else
            {
                TempData["MensajeError"] = "Error al activar el proveedor.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET modal para crear proveedor
        public async Task<IActionResult> MantProveedorModal(int? id, ActionsUI pAccion)
        {
            ViewBag.ActionsUI = pAccion;
            ViewBag.CodigosActividad = await codigoActividadBL.ObtenerCodigosAsync();
            ViewBag.Departamentos = await clienteBL.ObtenerDepartamentosAsync();
            ViewBag.Error = "";

            ProveedorMantDTO proveedor = new ProveedorMantDTO();

            if (id.HasValue && pAccion.SiTraerDatos())
            {
                proveedor = await proveedorBL.ObtenerPorIdAsync(new ProveedorMantDTO { Id = id.Value });
                ViewBag.DepartamentoSeleccionado = proveedor.Departamento;
                ViewBag.MunicipioSeleccionado = proveedor.Municipio;
            }
            else
            {
                ViewBag.DepartamentoSeleccionado = "Sonsonate";
                ViewBag.MunicipioSeleccionado = null;
            }

            return PartialView("_MantProveedorModalPartial", proveedor);
        }
        // POST AJAX para guardar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarProveedorModal(ProveedorMantDTO model)
        {
            try
            {
                ViewBag.ActionsUI = new ActionsUI { Accion = (int)ActionsUI_Enums.NUEVO };

                if (!ModelState.IsValid)
                {
                    ViewBag.CodigosActividad = await codigoActividadBL.ObtenerCodigosAsync();
                    ViewBag.Departamentos = await clienteBL.ObtenerDepartamentosAsync();
                    ViewBag.DepartamentoSeleccionado = model.Departamento;
                    ViewBag.MunicipioSeleccionado = model.Municipio;

                    return PartialView("_MantProveedorModalPartial", model);
                }

                int idNuevo = await proveedorBL.CrearAsync(model);

                return Json(new
                {
                    success = true,
                    id = idNuevo,
                    nombreComercial = model.NombreComercial
                });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                ViewBag.ActionsUI = new ActionsUI { Accion = (int)ActionsUI_Enums.NUEVO };
                ViewBag.CodigosActividad = await codigoActividadBL.ObtenerCodigosAsync();
                ViewBag.Departamentos = await clienteBL.ObtenerDepartamentosAsync();
                ViewBag.DepartamentoSeleccionado = model.Departamento;
                ViewBag.MunicipioSeleccionado = model.Municipio;

                return PartialView("_MantProveedorModalPartial", model);
            }
        }
    }
}
