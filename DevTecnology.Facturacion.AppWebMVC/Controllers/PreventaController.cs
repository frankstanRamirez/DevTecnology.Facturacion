using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.AppWebMVC.Utils;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.BL.DTOs.PreventaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Permiso("PREVENTA_VER")]
    public class PreventaController : Controller
    {
        readonly IPreventaBL preventaBL;
        readonly IClienteBL clienteBL;
        readonly IProductoBL productoBL;
        readonly IBodegaBL bodegaBL;
        readonly ICodigoQrService codigoQrService;

        public PreventaController(IPreventaBL pPreventaBL, IClienteBL pClienteBL, IProductoBL pProductoBL, IBodegaBL pBodegaBL, ICodigoQrService pCodigoQrService)
        {
            preventaBL = pPreventaBL;
            clienteBL = pClienteBL;
            productoBL = pProductoBL;
            bodegaBL = pBodegaBL;
            codigoQrService = pCodigoQrService;
        }

        public async Task<IActionResult> Index(PreventaBuscarDTO buscarDto)
        {
            buscarDto.IdSucursal = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            var result = await preventaBL.BuscarAsync(buscarDto);
            
            ViewBag.CodigoLike = buscarDto.CodigoLike;
            ViewBag.FechaInicio = buscarDto.FechaInicio;
            ViewBag.FechaFin = buscarDto.FechaFin;
            ViewBag.Estado = buscarDto.Estado;

            return View(result.Data);
        }

        [Permiso("PREVENTA_CREAR")]
        public async Task<IActionResult> Create()
        {
            var dto = new PreventaMantDTO
            {
                FechaCreacion = DateTime.Now,
                Codigo = "PV-######",
                IdSucursal = ClaimsPrincipalExtensions.ObtenerSucursalId(User)
            };
            
            ViewBag.Clientes = await clienteBL.ObtenerTodosAsync(new ClienteBuscarDTO { TipoCliente = 0 });
            return View(dto);
        }

        [HttpPost]
        [Permiso("PREVENTA_CREAR")]
        public async Task<IActionResult> Create(PreventaMantDTO model, bool imprimirTicket = true)
        {
            try
            {
                model.IdSucursal = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
                model.IdUsuario = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "Id")?.Value ?? "0");

                if (model.IdCliente == null || model.IdCliente <= 0)
                {
                    var clientes = await clienteBL.ObtenerTodosAsync(new ClienteBuscarDTO { });
                    var clienteVarios = clientes.FirstOrDefault(c => c.Nombre.Equals("Clientes Varios", StringComparison.OrdinalIgnoreCase));
                    if (clienteVarios != null) model.IdCliente = clienteVarios.Id;
                }

                var id = await preventaBL.GuardarPreventaAsync(model);

                return Json(new
                {
                    success = true,
                    id = id,
                    urlTicket = Url.Action("Ticket", new { id = id })
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [Permiso("PREVENTA_EDITAR")]
        public async Task<IActionResult> Edit(long id)
        {
            var preventa = await preventaBL.ObtenerPreventaPorIdAsync(id);
            if (preventa == null) return NotFound();
            if (preventa.Estado != 0) return RedirectToAction("Index"); // Solo borradores

            ViewBag.Clientes = await clienteBL.ObtenerTodosAsync(new ClienteBuscarDTO { TipoCliente = 0 });
            return View("Create", preventa); // Reutilizamos la vista Create
        }

        [HttpPost]
        [Permiso("PREVENTA_EDITAR")]
        public async Task<IActionResult> Edit(PreventaMantDTO model)
        {
            // Misma lógica que Create, el BL maneja la actualización si ID > 0
            return await Create(model);
        }

        [HttpPost]
        [Permiso("PREVENTA_CONFIRMAR")]
        public async Task<IActionResult> Confirmar(long id)
        {
            try
            {
                await preventaBL.CambiarEstadoAsync(id, 1); // 1 = Confirmada
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Permiso("PREVENTA_CANCELAR")]
        public async Task<IActionResult> Cancelar(long id)
        {
            try
            {
                await preventaBL.CambiarEstadoAsync(id, 2); // 2 = Cancelada
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Permiso("PREVENTA_CONVERTIR")]
        public async Task<IActionResult> Convertir(long id)
        {
            try
            {
                int idUsuario = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "Id")?.Value ?? "0");
                int idSucursal = ClaimsPrincipalExtensions.ObtenerSucursalId(User);

                // Convierte y retorna el ID de la venta generada
                long idVenta = await preventaBL.ConvertirAVentaAsync(id, idUsuario, idSucursal);

                return Json(new { success = true, idVenta = idVenta });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        public async Task<IActionResult> Ticket(long id)
        {
            var preventa = await preventaBL.ObtenerPreventaPorIdAsync(id);
            if (preventa == null) return NotFound();

            // Generar QR si es necesario
            // preventa.QRCodeBase64 = ...

            return new ViewAsPdf("Ticket", preventa)
            {
                PageSize = Rotativa.AspNetCore.Options.Size.A7,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }
    }
}
