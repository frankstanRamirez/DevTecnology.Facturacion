using Microsoft.AspNetCore.SignalR;

namespace DevTecnology.Facturacion.AppWebMVC.Hubs
{
    public class NombreUsuarioIdProvider : IUserIdProvider
    {
        public string GetUserId(HubConnectionContext connection)
        {
            return connection.User?.FindFirst("Id")?.Value; 
        }
    }
}
