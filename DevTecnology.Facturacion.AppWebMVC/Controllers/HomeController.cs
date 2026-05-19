using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.Menu;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class HomeController : Controller
    {
        readonly ISucursalBL sucursalBL;
        readonly IVentaBL ventaBL;
        readonly ICompraBL compraBL;
        readonly IInventarioBL inventarioBL;
        readonly IClienteBL clienteBL;

        public HomeController(ISucursalBL pSucursal, IVentaBL pVentaBL,
            ICompraBL pCompraBL, IInventarioBL pInven, IClienteBL pClienteBL)
        {
            sucursalBL = pSucursal;
            ventaBL = pVentaBL;
            compraBL = pCompraBL;
            inventarioBL = pInven;
            clienteBL = pClienteBL;
        }

        public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta)
        {
            var idUsuario = int.Parse(User.FindFirst("Id").Value);
            var idSucursalClaim = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            ViewBag.Sucursales = await sucursalBL.ObtenerSucursalesPorUsuarioAsync(idUsuario);

            decimal totalVentasHoy = await ventaBL.ObtenerTotalVentasHoyAsync(idSucursalClaim);
            decimal totalComprasHoy = await compraBL.ObtenerTotalCompraHoyAsync();

            ViewBag.TotalVentasHoy = totalVentasHoy;
            ViewBag.TotalComprasHoy = totalComprasHoy;

            // Fechas por defecto para filtro del reporte
            var fechaInicio = desde ?? DateTime.Today.AddMonths(-1);
            var fechaFin = hasta ?? DateTime.Today;

            // Obtener datos del inventario vendido con componentes
            var datosInventario = await inventarioBL.ObtenerReporteInventarioConComponentesAsync(fechaInicio, fechaFin);

            // Totalizar por producto
            var totales = datosInventario
                .GroupBy(d => d.Producto)
                .Select(g => new TotalProductoDTO
                {
                    Producto = g.Key,
                    TotalCantidad = g.Sum(x => x.Cantidad)
                })
                .ToList();

            // Serializar para gráfica
            var listaProductos = totales.Select(t => t.Producto).ToList();
            var listaCantidades = totales.Select(t => t.TotalCantidad).ToList();

            // Pasar JSON serializado al ViewBag
            ViewBag.ProductosJson = JsonSerializer.Serialize(listaProductos);
            ViewBag.CantidadesJson = JsonSerializer.Serialize(listaCantidades);

            // Total de clientes activos
            ViewBag.TotalClientes = await clienteBL.ContarClientesActivosAsync();

            // Totales de ventas y compras anuladas
            ViewBag.TotalVentasAnuladas = await ventaBL.ObtenerTotalVentasAnuladasHoyAsync(idSucursalClaim);
            ViewBag.TotalComprasAnuladas = await compraBL.ObtenerTotalComprasAnuladasHoyAsync();




            return View();


        }



        [HttpGet]
        public async Task<IActionResult> ObtenerDatosGraficos()
        {
            try
            {
                var datosInventario = await inventarioBL.ObtenerReporteInventarioConComponentesAsync(DateTime.Today, DateTime.Now);

                // Log para depuración
                Console.WriteLine($"Datos de inventario encontrados: {datosInventario.Count}");

                if (!datosInventario.Any())
                    return Json(new { fecha = DateTime.Today, productos = new string[0], cantidades = new int[0] });

                var totales = datosInventario
                    .GroupBy(d => d.Producto)
                    .Select(g => new TotalProductoDTO
                    {
                        Producto = g.Key,
                        TotalCantidad = g.Sum(x => x.Cantidad)
                    })
                    .ToList();

                var listaProductos = totales.Select(t => t.Producto).ToList();
                var listaCantidades = totales.Select(t => t.TotalCantidad).ToList();

                // Log para depuración
                Console.WriteLine($"Productos: {string.Join(", ", listaProductos)}");
                Console.WriteLine($"Cantidades: {string.Join(", ", listaCantidades)}");

                return Json(new
                {
                    fecha = DateTime.Today,
                    productos = listaProductos,
                    cantidades = listaCantidades
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, new { error = "Error al obtener los datos: " + ex.Message });
            }
        }




        //    public async Task<IActionResult> TotalCreditosMoraA()
        //    {
        //        credencial.Refrescar(User);
        //        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "Id");

        //        ResolucionCreditoBuscarDTO dtoBuscar = new ResolucionCreditoBuscarDTO();
        //        var userIdSesion = userIdClaim.Value;
        //        var userId = Convert.ToInt32(userIdSesion);
        //        var idAnalista = await analistaBL.ObtenerIdAnalistaAsync(userId);
        //        dtoBuscar.IdAnalista_Equal = idAnalista;
        //        var list = await resolucionCreditoBL.ObtenerDatosReporteCreditoRees(dtoBuscar);
        //        int cantidadCreditos = list.Count;

        //        return Json(new { CantidadCreditosMora = cantidadCreditos, Lista = list });
        //    }
        //    public IActionResult Privacy()
        //    {
        //        return View();
        //    }       
    }
}
