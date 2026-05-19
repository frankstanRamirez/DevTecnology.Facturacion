using DevTecnology.Facturacion.BL.DTOs.PedidoDTOs;
using DevTecnology.Facturacion.EN;
using Microsoft.AspNetCore.SignalR;

namespace DevTecnology.Facturacion.AppWebMVC.Hubs
{
    public class CocinaHub : Hub
    {
        public async Task UnirseASucursal(int idSucursal)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"sucursal_{idSucursal}");
        }
        public async Task RecibirPedido(PedidoMantDTO pedido)
        {
            if (pedido != null)
            {
                await Clients.Group($"sucursal_{pedido.IdSucursal}").SendAsync("NuevoPedido", pedido);
            }
        }

        public async Task ActualizarEstadoPedido(int idPedido, byte nuevoEstado, int sucursalId)
        {
            await Clients.Group($"sucursal_{sucursalId}")
                         .SendAsync("EstadoPedidoActualizado", idPedido, nuevoEstado);
        }
    }
}
