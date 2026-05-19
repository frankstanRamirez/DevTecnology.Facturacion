using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.SignalR;

namespace DevTecnology.Facturacion.AppWebMVC.Hubs
{
    public class CajeroHub : Hub
    {
        public async Task UnirseASucursal(int sucursalId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"sucursal_{sucursalId}");
        }
        public async Task NotificarNuevoPedido(int sucursalId, object pedido)
        {
            await Clients.Group($"sucursal_{sucursalId}")
                         .SendAsync("RecibirPedidoCajero", pedido);
        }

        public async Task ConfirmarPedidoCobrado(int sucursalId, int pedidoId)
        {
            await Clients.Group($"sucursal_{sucursalId}")
                         .SendAsync("PedidoCobrado", pedidoId);
        }
    }
}
