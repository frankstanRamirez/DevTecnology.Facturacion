using DevTecnology.Facturacion.AppWebMVC.Hubs;
using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.MesaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using static DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.MesaDTOs.MesaMantDTO;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    public class MesaController : Controller
    {
        private readonly IMesaBL mesaBL;
        private readonly IMesaTokenBL mesaTokenBL;
        private readonly Credencial credencial;
        private readonly IHubContext<MesaHub> mesaHubContext; 

        public MesaController(IMesaBL pMesaBL, IMesaTokenBL pMesaTokenBL, Credencial pCredencial, IHubContext<MesaHub> pMesaHubContext)
        {
            mesaBL = pMesaBL;
            mesaTokenBL = pMesaTokenBL;
            credencial = pCredencial;
            mesaHubContext = pMesaHubContext; 
        }

        //  VISTA GENERAL PARA MESEROS
        //[Authorize(Roles = "MESERO")]
        public async Task<IActionResult> Index()
        {
            credencial.Refrescar(User);

            var mesas = await mesaBL.ObtenerMesasAsync();
            return View("MesasMesero", mesas);
        }

        //  VISTA PARA CLIENTES – ACCESO POR TOKEN QR
        [AllowAnonymous]
        public async Task<IActionResult> Cliente(string token) // token fijo del QR
        {
            var mesaTokenFijo = await mesaTokenBL.ObtenerPorTokenFijoAsync(token);
            var mesaTokenDTO = new MesaTokenDTO
            {
                Id = mesaTokenFijo.Id,
                IdMesa = mesaTokenFijo.IdMesa,
                Token = mesaTokenFijo.Token,
                Activo = mesaTokenFijo.Activo
            };
            if (mesaTokenFijo == null)
            {
                ViewBag.ErrorMessage = "Token inválido o mesa no encontrada.";
                return View("Error");
            }

            var mesa = await mesaBL.ObtenerPorIdAsync(mesaTokenFijo.IdMesa);
            if (mesa == null)
            {
                ViewBag.ErrorMessage = "Mesa no encontrada.";
                return View("Error");
            }

            // Leer token dinámico de cliente en sesión
            var tokenCliente = HttpContext.Session.GetString("TokenMesaCliente");

            if (mesa.Estado == EstadoMesa.Disponible)
            {
                // Mesa libre → asignar token dinámico nuevo para este cliente
                var tokenDinamico = Guid.NewGuid().ToString("N");
                await mesaTokenBL.CrearTokenDinamicoAsync(mesa.Id, tokenDinamico);

                // Cambiar estado mesa a Ocupada
                await mesaBL.CambiarEstadoAsync(mesa.Id, (byte)EstadoMesa.Ocupada);

                // Guardar token dinámico en sesión para validar acceso futuro
                HttpContext.Session.SetString("TokenMesaCliente", tokenDinamico);

                // Notificar a todos clientes
                await mesaHubContext.Clients.All.SendAsync("MesaEstadoActualizado", mesa.Id, (byte)EstadoMesa.Ocupada);

                // Mostrar vista mesa cliente
                return View("MesaCliente", mesaTokenDTO);
            }
            else
            {
                // Mesa ocupada → validar que el token dinámico del cliente coincida con alguno activo para esta mesa
                if (string.IsNullOrEmpty(tokenCliente))
                {
                    ViewBag.ErrorMessage = "Mesa ocupada por otro cliente.";
                    return View("Error");
                }

                var esValido = await mesaTokenBL.ValidarTokenDinamicoAsync(mesa.Id, tokenCliente);
                if (!esValido)
                {
                    ViewBag.ErrorMessage = "Mesa ocupada por otro cliente.";
                    return View("Error");
                }

                return View("MesaCliente", mesaTokenDTO);
            }
        }

        [HttpPost]
        public async Task<IActionResult> LiberarMesa()
        {
            var tokenCliente = HttpContext.Session.GetString("TokenMesaCliente");
            if (string.IsNullOrEmpty(tokenCliente))
                return BadRequest("No hay sesión activa.");

            var tokenDinamico = await mesaTokenBL.ObtenerPorTokenDinamicoAsync(tokenCliente);
            if (tokenDinamico == null)
                return BadRequest("Token inválido.");

            var mesaId = tokenDinamico.IdMesa;

            // Eliminar o desactivar token dinámico
            await mesaTokenBL.DesactivarTokenAsync(tokenCliente);

            // Cambiar estado mesa a Disponible
            await mesaBL.CambiarEstadoAsync(mesaId, (byte)EstadoMesa.Disponible);

            // Limpiar sesión
            HttpContext.Session.Remove("TokenMesaCliente");

            // Notificar a todos clientes
            await mesaHubContext.Clients.All.SendAsync("MesaEstadoActualizado", mesaId, (byte)EstadoMesa.Disponible);

            return Ok();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> FinalizarMesa([FromBody] FinalizarMesaRequest request)
        {
            // Liberar la mesa
            await mesaBL.CambiarEstadoAsync(request.IdMesa, (byte)EstadoMesa.Disponible);

            // Desactivar token
            await mesaTokenBL.DesactivarTokenAsync(request.Token);

            // Notificar a meseros en tiempo real
            await mesaHubContext.Clients.All.SendAsync("ActualizarEstadoMesas");

            return Ok();
        }

        public class FinalizarMesaRequest
        {
            public int IdMesa { get; set; }
            public string Token { get; set; }
        }

        //  CARGA PARCIAL PARA ESTADO DE MESAS EN TIEMPO REAL (AJAX o SignalR)
        [Authorize(Roles = "MESERO")]
        public async Task<IActionResult> EstadoMesasParcial()
        {
            var mesas = await mesaBL.ObtenerMesasAsync();
            return PartialView("_EstadoMesasPartial", mesas);
        }

        //  CAMBIAR ESTADO (Mesero puede liberar/ocupar mesa)
        //[Authorize(Roles = "MESERO")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int idMesa, int nuevoEstado)
        {
            var resultado = await mesaBL.CambiarEstadoAsync(idMesa, (byte)nuevoEstado);
            if (!resultado)
                return BadRequest();

            // 📢 Avisar a todos los clientes
            await mesaHubContext.Clients.All.SendAsync("MesaEstadoActualizado", idMesa, nuevoEstado);

            return Ok();
        }



        public class CambiarEstadoRequest
        {
            public int IdMesa { get; set; }
            public byte NuevoEstado { get; set; }
        }


    }
}
