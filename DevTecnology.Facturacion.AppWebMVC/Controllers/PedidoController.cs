using DevTecnology.Facturacion.AppWebMVC.Hubs;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.BL.DTOs.PedidoDTOs;
using DevTecnology.Facturacion.BL.DTOs.VentaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.EN.PedidoENs;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using static DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.PedidoMantDTO;
using static DevTecnology.Facturacion.BL.DTOs.VentaDTOs.VentaMantDTO;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    public class PedidoController : Controller
    {
        private readonly IPedidoBL _pedidoBL;
        private readonly IProductoBL _productoBL;
        private readonly IUsuarioBL _usuarioBL;
        private readonly IHubContext<CocinaHub> cocinaHubContext;
        private readonly IVentaBL _ventaBL;

        public PedidoController(IPedidoBL pedidoBL,IVentaBL pVenta, IProductoBL productoBL, IUsuarioBL usuarioBL, IHubContext<CocinaHub> cocinaHub)
        {
            _pedidoBL = pedidoBL;
            _productoBL = productoBL;
            _usuarioBL = usuarioBL;
            cocinaHubContext = cocinaHub;
            _ventaBL = pVenta;
        }
        // GET: PedidoController
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Mant(int? idMesa, string tipo = "MESA")
        {
            // Obtener todos los productos disponibles para la vista
            var productos = await _productoBL.ObtenerTodosVentaAsync();

            // Preparar el DTO del pedido con los datos iniciales
            var pedidoDto = new PedidoMantDTO();

            // Lógica para el tipo de pedido
            if (tipo.ToUpper() == "LLEVAR")
            {
                pedidoDto.IdMesa = 0;
            }
            else if (idMesa.HasValue && idMesa.Value > 0)
            {
                // Flujo normal para mesas
                pedidoDto.IdMesa = idMesa.Value;
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

            var idSuc = ClaimsPrincipalExtensions.ObtenerSucursalId(User);

            pedidoDto.IdSucursal = idSuc;
      

            return View((productos, pedidoDto));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guardar(PedidoMantDTO dto)
        {
            try
            {

                var idsuc = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
                var idUser = ClaimsPrincipalExtensions.ObtenerIdUser(User);
                dto.Estado = PedidoMantDTO.EstadoPedido.EnCocina;
                dto.Fecha = DateTime.Now;
                dto.IdSucursal = idsuc;
                dto.IdUsuario = idUser;
                dto.IdMesa = 1;

                var idPedido = await _pedidoBL.GuardarPedidoAsync(dto);
                dto.Id = idPedido;
                await cocinaHubContext.Clients
                 .Group($"sucursal_{idsuc}")
                 .SendAsync("NuevoPedido", dto);

                var pedido = await _pedidoBL.ObtenerPedidoPorIdAsync(idPedido);
                if (pedido == null) return NotFound();

                decimal montoTotalOperacion = 0;
                decimal totalDescuentos = 0;
                var detalleVentas = pedido.Detalles.Select(d =>
                {
                    var subtotalProducto = d.Cantidad * d.PrecioUnitario;
                    var montoDescuentoProducto = (d.PrecioUnitario * (d.PorcentajeDescuento ?? 0) / 100) * d.Cantidad;
                    Console.WriteLine(montoDescuentoProducto);
                    var subtotalConDescuento = subtotalProducto - montoDescuentoProducto;

                    return new DetalleVentaMantDTO
                    {
                        IdProducto = d.IdProducto,
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario,
                        SubTotal = subtotalProducto,
                        MontoDescuento = montoDescuentoProducto,
                        VentaGravada = subtotalConDescuento,
                        DescuentoPorcentaje = d.PorcentajeDescuento ?? 0,
                        IdUniMedida = d.UnidaMedida,
                        IdBodega = 1,
                        Descripcion = d.Producto?.Descripcion ?? "Producto" 
                    };
                }).ToList();



                // suma de todos los subtotales con descuento
                montoTotalOperacion = detalleVentas.Sum(d => d.SubTotal - d.MontoDescuento);

                var venta = new VentaMantDTO
                {
                    Correlativo = "####",
                    IdSucursal = idsuc,
                    IdCliente = dto.IdCliente,
                    FechaVenta = DateTime.Now,
                    TotalNoSujeto = 0, 
                    TotalExenta = 0, 
                    TotalGravada = montoTotalOperacion, 
                    TotalIVA = 0, 
                    MontoTotalOperacion = montoTotalOperacion,
                    DetalleVentas = detalleVentas,
                    TipoDocumentoDTE = 0,
                    CondicionOperacion = 1
                };

                venta.EntregoCliente = dto.MontoEntregado;
                venta.Cambio = dto.MontoEntregado - venta.MontoTotalOperacion;


                venta.TipoCorrelativo = (byte)ENUMTipoCorrelativo.CONSUMIDORFINAL;
                venta = await _ventaBL.UpdateCorrelativo(venta);


                var idVenta = await _ventaBL.GuardarVentaAsync(venta);

                await _pedidoBL.CambiarEstadoPedidoAsync(idPedido, (byte)EstadoPedido.Facturado);

                // Devolver una respuesta JSON 
                return Json(new
                {
                    success = true,
                    id = idPedido,
                    message = "Pedido guardado exitosamente.",
                    urlTicket = Url.Action("ImprimirTicket", "Venta", new { id = idVenta }) 
                });
            }
            catch (Exception ex)
            {
                // Manejar la excepción y devolver una respuesta de error
                return StatusCode(500, new { message = "Error al guardar el pedido: " + ex.Message });
            }
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Guardar(PedidoMantDTO dto)
        //{
        //    try
        //    {

        //        var idsuc = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
        //        var idUser = ClaimsPrincipalExtensions.ObtenerIdUser(User);
        //        dto.Estado = PedidoMantDTO.EstadoPedido.EnCocina;
        //        dto.Fecha = DateTime.Now;
        //        dto.IdSucursal = idsuc;
        //        dto.IdUsuario = idUser;
        //        dto.IdMesa = 1;

        //        var idPedido = await _pedidoBL.GuardarPedidoAsync(dto);
        //        dto.Id = idPedido;
        //        await cocinaHubContext.Clients
        //         .Group($"sucursal_{idsuc}")
        //         .SendAsync("NuevoPedido", dto);

        //        var pedido = await _pedidoBL.ObtenerPedidoPorIdAsync(idPedido);
        //        if (pedido == null) return NotFound();

        //        decimal montoTotalOperacion = 0;
        //        decimal totalDescuentos = 0;

        //        var detalleVentas = pedido.Detalles.Select(d =>
        //        {
        //            // Cálculo de subtotal por producto (sin descuento)
        //            var subtotalProducto = d.Cantidad * d.PrecioUnitario;

        //            // Cálculo del descuento por producto
        //            var descuentoProducto = d.PrecioUnitario * (d.PorcentajeDescuento ?? 0) / 100;
        //            var montoDescuentoProducto = descuentoProducto * d.Cantidad;
        //            totalDescuentos += montoDescuentoProducto;

        //            // Cálculo del subtotal después de descuento
        //            var subtotalConDescuento = subtotalProducto - montoDescuentoProducto;

        //            return new DetalleVentaMantDTO
        //            {
        //                IdProducto = d.IdProducto,
        //                Cantidad = d.Cantidad,
        //                PrecioUnitario = d.PrecioUnitario,
        //                SubTotal = subtotalProducto,
        //                MontoDescuento = montoDescuentoProducto,
        //                DescuentoPorcentaje = d.PorcentajeDescuento ?? 0,
        //                EsGravado = false, // No se usa
        //                VentaExenta = 0, // No se usa
        //                VentaGravada = subtotalConDescuento, // No se usa
        //                VentaNoSujeta = 0, // No se usa
        //                IvaItem = 0, // No se usa
        //                IdUniMedida = d.UnidaMedida,
        //                IdBodega = 1,
        //                TipoItem = 1
        //            };
        //        }).ToList();

        //        // suma de todos los subtotales con descuento
        //        montoTotalOperacion = detalleVentas.Sum(d => d.SubTotal - d.MontoDescuento);

        //        var venta = new VentaMantDTO
        //        {
        //            Correlativo = "####",
        //            IdSucursal = idsuc,
        //            IdCliente = 0,
        //            FechaVenta = DateTime.Now,
        //            TotalNoSujeto = 0,
        //            TotalExenta = 0,
        //            TotalGravada = montoTotalOperacion,
        //            TotalIVA = 0,
        //            MontoTotalOperacion = montoTotalOperacion,
        //            DetalleVentas = detalleVentas,
        //            TipoDocumentoDTE = 0,
        //            CondicionOperacion = 1
        //        };


        //        venta.TipoCorrelativo = (byte)ENUMTipoCorrelativo.CONSUMIDORFINAL;
        //        venta = await _ventaBL.UpdateCorrelativo(venta);


        //        var idVenta = await _ventaBL.GuardarVentaAsync(venta);

        //        await _pedidoBL.CambiarEstadoPedidoAsync(idPedido, (byte)EstadoPedido.Facturado);

        //        // Devolver una respuesta JSON con el ID del nuevo pedido
        //        return Json(new { success = true, id = idPedido, message = "Pedido guardado exitosamente." });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Manejar la excepción y devolver una respuesta de error
        //        return StatusCode(500, new { message = "Error al guardar el pedido: " + ex.Message });
        //    }
        //}

        // GET: PedidoController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: PedidoController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PedidoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PedidoController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: PedidoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PedidoController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PedidoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
