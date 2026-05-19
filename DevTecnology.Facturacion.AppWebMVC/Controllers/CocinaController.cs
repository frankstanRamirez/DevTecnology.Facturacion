using DevTecnology.Facturacion.AppWebMVC.Hubs;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.BL.DTOs.PedidoDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using static DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.PedidoMantDTO;

public class CocinaController : Controller
{
    private readonly IPedidoBL _pedidoBL;
    private readonly IHubContext<CocinaHub> _cocinaHubContext;
    private readonly IHubContext<CajeroHub> _cajeroHubContext;

    public CocinaController(IPedidoBL pedidoBL, IHubContext<CocinaHub> cocinaHub, IHubContext<CajeroHub> cajeroHub)
    {
        _pedidoBL = pedidoBL;
        _cocinaHubContext = cocinaHub;
        _cajeroHubContext = cajeroHub;
    }

    public async Task<IActionResult> Index()
    {
        var idsuc = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
        var pedidos = await _pedidoBL.ObtenerPedidosPorEstadoAsync(idsuc, PedidoMantDTO.EstadoPedido.EnCocina);
        return View(pedidos);
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        var pedido = await _pedidoBL.ObtenerPedidoPorIdAsync(id);
        if (pedido == null) return NotFound();
        return PartialView("_DetallePedido", pedido);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, byte nuevoEstado)
    {
        var sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);

        await _pedidoBL.CambiarEstadoPedidoAsync(id, nuevoEstado);

        if (nuevoEstado == (byte)EstadoPedido.Servido)
        {
            var pedidoDto = await _pedidoBL.ObtenerPedidoPorIdAsync(id);
            if (pedidoDto != null)
            {
                var pedidoData = new
                {
                    id = pedidoDto.Id,
                    fecha = pedidoDto.Fecha, 
                    estado = pedidoDto.Estado,
                    cliente = pedidoDto.Cliente,
                    Detalles = pedidoDto.Detalles,
                };

                // 🔹 Notificar a cajero para que lo agregue a su lista
                await _cajeroHubContext.Clients
                    .Group($"sucursal_{sucursalId}")
                    .SendAsync("RecibirPedidoCajero", pedidoData);



                await _cocinaHubContext.Clients
                  .Group($"sucursal_{sucursalId}")
                  .SendAsync("PedidoEstadoActualizado", id, nuevoEstado);

            }
        }
        else
        {
            await _cocinaHubContext.Clients
                .Group($"sucursal_{sucursalId}")
                .SendAsync("PedidoEstadoActualizado", id, nuevoEstado);
        }

        return Ok();
    }


}
