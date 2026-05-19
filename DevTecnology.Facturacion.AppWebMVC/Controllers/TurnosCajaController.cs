using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Security;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN.CajaENs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;
using static DevTecnology.Facturacion.BL.DTOs.CajaDTOs.TurnoCajaMantDTO;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    public class TurnosCajaController : Controller
    {
        private readonly ITurnosCajaBL turnoCajaBL;
        private readonly ICajaBL cajaBL;
        private readonly IUsuarioBL usuarioBL;
        private readonly Credencial credencial;

        public TurnosCajaController(ITurnosCajaBL pTurnoCajaBL, ICajaBL pCajaBL, IUsuarioBL pUsuarioBL, Credencial pCredencial)
        {
            turnoCajaBL = pTurnoCajaBL;
            cajaBL = pCajaBL;
            usuarioBL = pUsuarioBL;
            credencial = pCredencial;

        }
        // GET: TurnoCajaController/Index
        [Permiso("INDEX_TURNO")]
        public async Task<IActionResult> Index(TurnoCajaBuscarDTO pTurno = null)
        {
            if (!User.HasClaim("Permiso", "INDEX_TURNO"))
                return Forbid();
            credencial.Refrescar(User);

            var sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            var idUsuario = ClaimsPrincipalExtensions.ObtenerIdUser(User);

            pTurno.IdSucursal = sucursalId;

            if (!User.IsInRole("ADMINISTRADOR"))
                pTurno.IdUsuario = idUsuario;

            var listUsuarios = await usuarioBL.BuscarAsync(new UsuarioBuscarDTO());
            var usuarios = listUsuarios.Data;
            ViewBag.Usuarios = new SelectList(usuarios, "Id", "Nombre");
            var paginacion = await turnoCajaBL.BuscarAsync(pTurno);

            return View(paginacion.Data);
        }


        public async Task<ActionResult> Mant(int id, ActionsUI pAccion)
        {
            if (pAccion.EsValidAction())
            {
                ViewBag.ActionsUI = pAccion;
                ViewBag.Error = "";
                int? sucursalId = ClaimsPrincipalExtensions.ObtenerSucursalId(User);

                var idUsuario = ClaimsPrincipalExtensions.ObtenerIdUser(User);

                // Obtener cajas disponibles para la sucursal (si es necesario)
                ViewBag.Cajas = await cajaBL.ObtenerCajasPorSucursalAsync(sucursalId.Value);
                ViewBag.UserName = await usuarioBL.ObtenerPorIdAsync(new UsuarioMantDTO { Id = idUsuario });

                TurnoCajaMantDTO turnoCajaMantDTO = new TurnoCajaMantDTO()
                {
                    IdUsuario = idUsuario,
                    FechaApertura = DateTime.Now,
                };

                if (pAccion.SiTraerDatos() && id > 0)
                {
                    turnoCajaMantDTO.IdCaja = id;
                    try
                    {
                        turnoCajaMantDTO = await turnoCajaBL.ObtenerTurnoPorIdAsync(id);
                        if (pAccion.Accion == (int)ActionsUI_Enums.CERRAR_TURNO)
                        {
                            turnoCajaMantDTO.FechaCierre = DateTime.Now;
                            var totalVentas = await turnoCajaBL.ObtenerTotalVentasDelTurnoAsync(turnoCajaMantDTO.Id);
                            ViewBag.TotalVentasTurno = totalVentas;

                        }
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Error = ex.Message;
                    }
                }
                return View(turnoCajaMantDTO);
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: TurnoCajaController/AbrirTurno
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AbrirTurno(TurnoCajaMantDTO pTurnoCajaMantDTO)
        {
            try
            {
                pTurnoCajaMantDTO.IdUsuario = ClaimsPrincipalExtensions.ObtenerIdUser(User);
                var turnoCajaDTO = await turnoCajaBL.AbrirTurnoAsync(pTurnoCajaMantDTO);

                TempData["Mensaje"] = "Turno abierto correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] = ex.Message;
                return RedirectToAction(nameof(Mant), new { id = pTurnoCajaMantDTO.Id, Accion = (int)ActionsUI_Enums.ABRIR_TURNO });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CerrarTurno(TurnoCajaMantDTO pTurnoCajaMantDTO)
        {
            try
            {
                pTurnoCajaMantDTO.IdUsuario = ClaimsPrincipalExtensions.ObtenerIdUser(User);

                var turnoCajaDTO = await turnoCajaBL.CerrarTurnoAsync(pTurnoCajaMantDTO);

                TempData["Mensaje"] = "Turno cerrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] = ex.Message;
                return RedirectToAction(nameof(Mant), new { id = pTurnoCajaMantDTO.Id, Accion = (int)ActionsUI_Enums.CERRAR_TURNO });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarArqueoParcial([FromBody] ArqueoCajaDTO arqueoDTO)
        {
            if (arqueoDTO == null || arqueoDTO.IdTurno <= 0)
                return Json(new { success = false, message = "ID de turno inválido." });

            try
            {

                arqueoDTO.IdUsuario = ClaimsPrincipalExtensions.ObtenerIdUser(User);
                var turno = await turnoCajaBL.ObtenerTurnoPorIdAsync(arqueoDTO.IdTurno);

                if (turno == null)
                {
                    return NotFound("Turno no encontrado para este arqueo.");
                }

                var totalVentas = await turnoCajaBL.ObtenerTotalVentasDelTurnoAsync(arqueoDTO.IdTurno);

                ViewBag.FondoInicial = turno.MontoApertura;
                ViewBag.TotalVentas = totalVentas;

                var idArqueo = await turnoCajaBL.RegistrarArqueoParcialAsync(arqueoDTO);

                var url = Url.Action("ImprimirTicket", "TurnosCaja", new { idArqueo });

                return Json(new { success = true, urlComprobante = url });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> MantDetalle(int id)
        {
            try
            {
                var turno = await turnoCajaBL.ObtenerTurnoPorIdAsync(id);
                if (turno == null)
                    return RedirectToAction(nameof(Index));

                var arqueos = await turnoCajaBL.ObtenerArqueosPorTurnoAsync(id);
                ViewBag.Arqueos = arqueos;

                var totalVentas = await turnoCajaBL.ObtenerTotalVentasDelTurnoAsync(id);
                ViewBag.TotalVentasTurno = totalVentas;

                return View(turno);
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
        public async Task<IActionResult> ImprimirTicket(int idArqueo)
        {
            var arqueo = await turnoCajaBL.ObtenerArqueoPorIdAsync(idArqueo);

            if (arqueo == null)
            {
                return NotFound("Arqueo no encontrado.");
            }

            var pdf = new ViewAsPdf("TicketArqueo", arqueo)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0),
                PageSize = Rotativa.AspNetCore.Options.Size.A7
            };

            var pdfBytes = await pdf.BuildFile(ControllerContext);

            return File(pdfBytes, "application/pdf");
        }

    }
}
