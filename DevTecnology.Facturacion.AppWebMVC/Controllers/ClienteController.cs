using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Permiso("CLIENTES")]
    public class ClienteController : Controller
    {
        
        // GET: AnalistaController
        readonly IClienteBL clienteBL;
        readonly Credencial credencial;
        readonly ICodigoActividadBL codigoActividadBL;

        public ClienteController(IClienteBL pClienteBL, Credencial pCredencial, ICodigoActividadBL pCodigoActi)
        {
            credencial = pCredencial;
            clienteBL = pClienteBL;
            codigoActividadBL = pCodigoActi;
        }
        [Permiso("INDEX_CLIENTES")]
        public async Task<IActionResult> Index(ClienteBuscarDTO pCliente = null)
        {

            credencial.Refrescar(User);
            if (!User.HasClaim("Permiso", "INDEX_CLIENTES"))
                return Forbid();
            // Obtener rol y usuario autenticado
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "Id");
            var userIdSesion = userIdClaim?.Value;
            var userId = !string.IsNullOrEmpty(userIdSesion) ? Convert.ToInt32(userIdSesion) : 0;

            // Inicializar DTO si es null
            if (pCliente == null)
                pCliente = new ClienteBuscarDTO();

            pCliente.Rol_Equal = userRole;

            // Forzar que muestre solo clientes activos por defecto
            pCliente.Estado_Like = pCliente.Estado_Like == 0 ? 1 : pCliente.Estado_Like;

            // Lista de estados para el filtro
            var estados = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Activos" },
        new SelectListItem { Value = "0", Text = "Inactivos" }
    };
            ViewBag.Estados = new SelectList(estados, "Value", "Text", pCliente.Estado_Like);

          

            // Refrescar credenciales
            credencial.Refrescar(User);

            // Configurar cantidad de registros por defecto
            if (pCliente.Take == 0)
                pCliente.Take = 20;

            // Obtener listado de clientes con paginación y filtros
            var paginacion = await clienteBL.BuscarAsync(pCliente);

            // Mostrar mensaje de error si existe
            if (TempData.ContainsKey("ErrorMessage"))
                ViewBag.ErrorMessage = TempData["ErrorMessage"];

            // Retornar la vista con los datos paginados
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
                ClienteMantDTO clienteMantDTO = new ClienteMantDTO { 
                  
                    Email = null
                };

               
                if (pAccion.SiTraerDatos())
                {
                    try
                    {
                        clienteMantDTO = await clienteBL.ObtenerPorIdAsync(new ClienteMantDTO { Id = id });
                        ViewBag.DepartamentoSeleccionado = clienteMantDTO.Departamento; // Asignar el valor del nombre del departamento
                        ViewBag.MunicipioSeleccionado = clienteMantDTO.Domicilio;

                        ViewBag.ExistenFilasTelefonos = clienteMantDTO?.Telefono?.Count > 0;
                        ViewBag.ExistenFilasDirecciones = clienteMantDTO?.ClienteDireccion?.Count > 0;
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Error = ex.Message;
                    }
                }
                else
                {
                    clienteMantDTO = await clienteBL.UpdateCorrelativo(clienteMantDTO);
                    ViewBag.DepartamentoSeleccionado = "Sonsonate";
                    ViewBag.MunicipioSeleccionado = null;
                }
                return View(clienteMantDTO);
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }

        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteMantDTO pCliente)
        {
            credencial.Refrescar(User);
            if (pCliente.TipoCliente == (byte)0)
            {
                pCliente.IdCodActividad = null;
            }if (pCliente.IdCodActividad == 0)
            {
                pCliente.IdCodActividad = null;
            }
            pCliente.DescActividad = await codigoActividadBL.ObtenerDescripcionPorCodigoAsync(pCliente.IdCodActividad.ToString());
            int result = await clienteBL.CrearAsync(pCliente);
            if (result > 0)
                TempData["Mensaje"] = "Cliente creado correctamente.";
            else
                TempData["MensajeError"] = "No se pudo crear el cliente.";
            if (result == 0)
            {
                // Cliente ya existe, agregar mensaje de error al ViewBag
                TempData["MensajeError"] = "Cliente Ya Existente, Vuelve a Intentarlo.";
            }
            return RedirectToAction(nameof(Index));
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ClienteMantDTO pCliente)
        {
            credencial.Refrescar(User);
           
            pCliente.DescActividad = await codigoActividadBL.ObtenerDescripcionPorCodigoAsync(pCliente.IdCodActividad.ToString());
            int result = await clienteBL.ModificarAsync(pCliente);
            if (result > 0)
                TempData["Mensaje"] = "cliente modificado correctamente.";
            else
                TempData["MensajeError"] = "No se pudo modificado el cliente.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, ClienteMantDTO pCliente)
        {
            int result = await clienteBL.EliminarAsync(pCliente);

            if (result == -1)
            {
                TempData["MensajeError"] = "El cliente está en uso y no puede ser eliminado.";
            }
            else if (result > 0)
            {
                TempData["Mensaje"] = "Cliente desactivado exitosamente.";
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Activar(int id)
        {
            var producto = await clienteBL.ObtenerPorIdAsync(new ClienteMantDTO { Id = id });
            if (producto == null)
            {
                TempData["ErrorMessage"] = "Producto no encontrado.";
                return RedirectToAction(nameof(Index));
            }

            int result = await clienteBL.ActivarAsync(producto);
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
     
 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Detail(ClienteMantDTO pCliente)
        {
            return RedirectToAction(nameof(Mant), new { id = pCliente.Id, Accion = (int)ActionsUI_Enums.MODIFICAR });
        }
        [HttpPost]
        public async Task<IActionResult> ObtenerClientePorDUI(ClienteMantDTO pCliente)
        {
            var Solicitud = await clienteBL.ObtenerPorDUIAsync(new ClienteMantDTO { DUI = pCliente.DUI });

            return Json(Solicitud);
        }
        public async Task<IActionResult> ObtenerMunicipiosPorDepartamento(string depto)
        {
            var municipios = await  clienteBL.ObtenerMunicipiosPorDepartamentoAsync(depto);
            return Json(municipios);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerNombrePorId(int id)
        {
            var cliente = await clienteBL.ObtenerPorIdAsync(new ClienteMantDTO { Id = id});
            return Ok($"{cliente.Nombre} {cliente.Apellido}");
        }

        [HttpGet]
        public async Task<IActionResult> BuscarClientes(
        string Telefono = null,
        string Nombre_Cliente_Like = null,
        string Apellido_Cliente_Like = null,
        string Estado_Like = "1")
        {
            var pCliente = new ClienteBuscarDTO
            {
                Telefono = Telefono,
                Nombre_Cliente_Like = Nombre_Cliente_Like,
                Apellido_Cliente_Like = Apellido_Cliente_Like,
                Estado_Like = string.IsNullOrEmpty(Estado_Like) ? 1 : Convert.ToInt32(Estado_Like),
                Take = 100 
            };

            var paginacion = await clienteBL.BuscarAsync(pCliente);
            return Json(paginacion.Data.Select(c => new {
                id = c.Id,
                correlativo = c.Correlativo,
                dui = c.DUI,
                telefono = c.Telefono?.FirstOrDefault()?.Telefono,
                nombre = c.Nombre,
                apellido = c.Apellido
            }));
        }

        [HttpGet]
        public async Task<IActionResult> BuscarClientesVenta(
        string filtro, string Estado_Like = "1", string tipo = "0")
        {
            var pCliente = new ClienteBuscarDTO
            {
                Nombre_Cliente_Like = filtro,
                Apellido_Cliente_Like = filtro,
                Telefono = filtro,
                Estado_Like = 1,
                Take = 100,
                TipoCliente =Convert.ToByte(tipo)
            };

            var paginacion = await clienteBL.BuscarAsync(pCliente);
            return Json(paginacion.Data.Select(c => new {
                id = c.Id,
                correlativo = c.Correlativo,
                dui = c.DUI,
                email = c.Email,
                telefono = c.Telefono?.FirstOrDefault()?.Telefono,
                nombre = c.Nombre,
                apellido = c.Apellido,
                nombrecom = c.NombreComercial
            }));
        }
    



        [HttpPost]
        public async Task<IActionResult> CreateClienteDesdeVenta([FromBody] ClienteMantDTO model)
        {
            // Validación del modelo
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                                       .SelectMany(v => v.Errors)
                                       .Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join(", ", errors) });
            }

            // Validar que haya al menos un teléfono válido
            if (model.Telefono == null || !model.Telefono.Any(t => !string.IsNullOrWhiteSpace(t.Telefono)))
            {
                return Json(new { success = false, message = "Debe ingresar al menos un teléfono válido." });
            }

            // Validar que haya al menos una dirección válida
            if (model.ClienteDireccion == null || !model.ClienteDireccion.Any(d => !string.IsNullOrWhiteSpace(d.Direccion)))
            {
                return Json(new { success = false, message = "Debe ingresar al menos una dirección válida." });
            }

            try
            {
                // Si es cliente natural, no incluir Código de Actividad
                if (model.TipoCliente == 0)
                {
                    model.IdCodActividad = null;
                }

                // Crear cliente
                var idCliente = await clienteBL.CrearAsync(model);

                // Construir nombre completo según tipo de cliente
                string nombreCliente = model.TipoCliente == 0
                    ? $"{model.Nombre} {model.Apellido}".Trim()
                    : model.NombreComercial;

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        id = idCliente,
                        nombre = nombreCliente
                    }
                });
            }
            catch (Exception ex)
            {
                // Capturar excepción y enviar mensaje amigable
                return Json(new { success = false, message = "Ocurrió un error al guardar el cliente: " + ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> CrearModalCliente()
        {
            try
            {
                var pAccion = new ActionsUI { Accion = (int)ActionsUI_Enums.NUEVO };
                if (!pAccion.EsValidAction())
                {
                    return Content("Acción inválida");
                }

                ViewBag.ActionsUI = pAccion;
                ViewBag.CodigosActividad = await codigoActividadBL.ObtenerCodigosAsync(); // Lista cruda para _SelectCodActividad
                ViewBag.Departamentos = await clienteBL.ObtenerDepartamentosAsync(); // Lista cruda para _SelectDepartamento
                ViewBag.Error = "";

                var model = new ClienteMantDTO { Email = null };

                // Lógica de NUEVO como en Mant
                model = await clienteBL.UpdateCorrelativo(model);
                model.Telefono = new List<ClienteTelefonoMantDTO> { new ClienteTelefonoMantDTO() }; // Inicializa para partials
                model.ClienteDireccion = new List<ClienteDireccionMantDTO> { new ClienteDireccionMantDTO() };

                ViewBag.DepartamentoSeleccionado = "Sonsonate"; // Default como en Mant
                ViewBag.MunicipioSeleccionado = null;
                ViewBag.ExistenFilasTelefonos = model.Telefono?.Count > 0;
                ViewBag.ExistenFilasDirecciones = model.ClienteDireccion?.Count > 0;

                return PartialView("_MantClientePartial", model); // O _MantClientePartial si es el nombre
            }
            catch (Exception ex)
            {
                return Content($"Error cargando modal: {ex.Message}");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearModalCliente(ClienteMantDTO model)
        {
            try
            {
                ViewBag.ActionsUI = new ActionsUI { Accion = (int)ActionsUI_Enums.NUEVO };
                model.Telefono ??= new List<ClienteTelefonoMantDTO>();
                model.ClienteDireccion ??= new List<ClienteDireccionMantDTO>();

                if (!ModelState.IsValid)
                {
                    ViewBag.CodigosActividad = await codigoActividadBL.ObtenerCodigosAsync();
                    ViewBag.Departamentos = await clienteBL.ObtenerDepartamentosAsync();
                    ViewBag.DepartamentoSeleccionado = model.Departamento;
                    ViewBag.MunicipioSeleccionado = model.Domicilio;
                    ViewBag.ExistenFilasTelefonos = model.Telefono.Count > 0;
                    ViewBag.ExistenFilasDirecciones = model.ClienteDireccion.Count > 0;

                    return PartialView("_MantClientePartial", model);
                }

                int nuevoId = await clienteBL.CrearAsync(model);
                string nombreCompleto = model.NombreCompleto ??
                    (model.TipoCliente == 0 ? $"{model.Nombre} {model.Apellido}".Trim() : model.NombreComercial ?? "");

                return Json(new { success = true, id = nuevoId, nombreCompleto });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                ViewBag.ActionsUI = new ActionsUI { Accion = (int)ActionsUI_Enums.NUEVO };
                ViewBag.CodigosActividad = await codigoActividadBL.ObtenerCodigosAsync();
                ViewBag.Departamentos = await clienteBL.ObtenerDepartamentosAsync();
                ViewBag.ExistenFilasTelefonos = model?.Telefono?.Count > 0;
                ViewBag.ExistenFilasDirecciones = model?.ClienteDireccion?.Count > 0;

                return PartialView("_MantClientePartial", model);
            }
        }
    }
}
