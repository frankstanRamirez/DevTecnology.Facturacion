using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.AppWebMVC.Hubs
{
    public class MesaHub : Hub
    {
        // Método para que los clientes se suscriban a recibir actualizaciones (opcional)
        public async Task Suscribirse()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "MesasGrupo");
        }

        // Método para notificar que hubo un cambio de estado en las mesas
        public async Task NotificarCambioEstado()
        {
            // Envía a todos los clientes conectados la señal para actualizar la info
            await Clients.All.SendAsync("ActualizarEstadoMesas");
        }
        public async Task EnviarCambioEstado(int idMesa, int nuevoEstado)
        {
            await Clients.All.SendAsync("MesaEstadoActualizado", idMesa, nuevoEstado);
        }
    }
}
