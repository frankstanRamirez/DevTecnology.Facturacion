using DevTecnology.Facturacion.AppWebMVC.Hubs;
using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.BL.DTOs.PedidoDTOs;
using DevTecnology.Facturacion.BL.DTOs.VentaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN.VentaENs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using static DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.PedidoMantDTO;
using static DevTecnology.Facturacion.BL.DTOs.VentaDTOs.VentaMantDTO;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{

    [Permiso("CAJA")]
    public class CajeroController : Controller
    {
        private readonly IPedidoBL _pedidoBL;
        private readonly IHubContext<CocinaHub> _hubContext;
        private readonly IVentaBL _VentaBL;

        public CajeroController(IPedidoBL pedidoBL, IHubContext<CocinaHub> hubContext, IVentaBL ventaBL)
        {
            _pedidoBL = pedidoBL;
            _hubContext = hubContext;
            _VentaBL = ventaBL;
        }

        [Permiso("INDEX_CAJA")]
        public async Task<IActionResult> Index()
        {
            var sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            var pedidosServidos = await _pedidoBL.ObtenerPedidosPorEstadoAsync(sucursalId, EstadoPedido.Servido);
            return View(pedidosServidos);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstadoAFacturado(long id)
        {
            var sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);

            var pedido = await _pedidoBL.ObtenerPedidoPorIdAsync(id);
            if (pedido == null) return NotFound();

            var venta = new VentaMantDTO
            {
                Correlativo = "####",
                IdSucursal = sucursalId,
                IdCliente = 0,
                FechaVenta = DateTime.Now,
                DetalleVentas = pedido.Detalles.Select(d => new DetalleVentaMantDTO
                {
                    IdProducto = d.IdProducto,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    IdUniMedida = d.IdUni,
                    
                }).ToList()
            };
            venta.IdSucursal = sucursalId;
            venta.TipoCorrelativo = (byte)ENUMTipoCorrelativo.CONSUMIDORFINAL;
            venta = await _VentaBL.UpdateCorrelativo(venta);


            var idVenta = await _VentaBL.GuardarVentaAsync(venta);

            await _pedidoBL.CambiarEstadoPedidoAsync(id, (byte)EstadoPedido.Facturado);

            await _hubContext.Clients.Group($"sucursal_{sucursalId}")
                .SendAsync("PedidoEstadoActualizado", id, (byte)EstadoPedido.Facturado);

            return Json(new { success = true, idVenta });
        }
        public async Task<IActionResult> Detalle(long id)
        {
            var pedido = await _pedidoBL.ObtenerPedidoPorIdAsync(id);
            if (pedido == null)
                return NotFound();

            return PartialView("_DetallePedidoPartial", pedido);
        }

    }
}
