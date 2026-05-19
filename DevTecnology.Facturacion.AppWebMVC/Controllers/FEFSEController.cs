using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE;
using DevTecnology.Facturacion.AppWebMVC.Models.Helper;
using DevTecnology.Facturacion.AppWebMVC.Models.Mail;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.AppWebMVC.Utils;
using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.BL.DTOs.VentaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Rotativa.AspNetCore;
using System.Text.Json;

namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class FEFSEController : Controller
    {
        readonly ISujetoExcluidoBL sujetoExcluidoBL;
        readonly IProductoBL productoBL;
        readonly FEFSEService fEFSEService;
        readonly ICodigoQrService _codigoQrService;
        readonly IFEGOSVDataBL fEGOSVDATABL;
        readonly IUnidadMedidaBL unidadMedidaBL;
        private readonly IConfiguration _configuration;
        readonly ISucursalBL sucursalBL;

        public FEFSEController(ISujetoExcluidoBL pSujetoExcluidoBL, IProductoBL pProductoBL,
            ICodigoQrService pCodigoQrService, IUnidadMedidaBL pUnidadMedidaBL,
            IFEGOSVDataBL pFEGOSVDATABL, FEFSEService pFEFSEService, IConfiguration configuration, ISucursalBL sucursalBL)
        {
            sujetoExcluidoBL = pSujetoExcluidoBL;
            productoBL = pProductoBL;
            fEFSEService = pFEFSEService;
            fEGOSVDATABL = pFEGOSVDATABL;
            _codigoQrService = pCodigoQrService;
            unidadMedidaBL = pUnidadMedidaBL;
            _configuration = configuration;
            this.sucursalBL = sucursalBL;
        }
        // [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "ADMINISTRADOR,OPERARIO,ANALISTA")]
        /* public async Task<IActionResult> Index(ClienteBuscarDTO pCliente = null)
         {
             return View();
         }*/


        //public async Task<IActionResult> Imprimir()
        //{

        //    var documento = new Documento();
        //    documento.QRCodeBase64 = await GenerateQRCodeBase64(fe.CodigoGeneracion);
        //    return new ViewAsPdf("ImprimirFESE", documento);
        //}

        public async Task<IActionResult> FinalizarFactura(string codigGeneracion) {
            long idFactura = 0;
            var feData = await fEGOSVDATABL.BuscarAsync(new BL.DTOs.FEDTOs.FEGOSVDataSearchDTO { CodigoGeneracion_Equal = codigGeneracion });
            if (feData != null && feData.Data != null && feData.Data.Count > 0)
            {
                var facturaSubExcluido = feData.Data.ToList().OrderByDescending(s=> s.FechaEmision).FirstOrDefault();
                if (facturaSubExcluido != null && facturaSubExcluido.CodigoGeneracion == codigGeneracion)
                {
                    idFactura = facturaSubExcluido.Id;
                }
            }
            ViewBag.Id = idFactura;
            return View("CompletarFEFSE");
        }       


        private async Task  CargarCombos() {
            ViewBag.SubjectosExcluidos = await sujetoExcluidoBL.ObtenerTodosAsync();
            var productos = await productoBL.ObtenerTodosAsync();
            ViewBag.Productos = productos;
        }
        public async Task<IActionResult> Create()
        {
            var model = new Documento();
            model.Identificacion = new Identificacion();           
            model.Identificacion.CodigoGeneracion = FEFSEService.GenerarCodigoGeneracion();
            model.Resumen = new Resumen();
            model.Resumen.IsRenta = 1;
            model.FechaEmision = DateTime.Now.ConvertSV();
            await CargarCombos();
            ViewBag.Error = "";
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Create(Documento documento)
        {
            try
            {
                if (documento.IdSubjectoExcluido <= 0)
                    throw new Exception("El subjecto excluido es obligatorio");
                if (documento.CuerpoDocumento == null || documento.CuerpoDocumento.Count == 0)
                    throw new Exception("La factura de subjecto excluido debe llevar items agredos");
                var sucursalClaim = User.Claims.FirstOrDefault(c => c.Type == "IdSucursal")?.Value;
                int sucursalId = 0;
                if (int.TryParse(sucursalClaim, out var id))
                {
                    sucursalId = id;

                }
                var result = await fEFSEService.GenerarFactura(documento, sucursalId);
                return RedirectToAction("FinalizarFactura", new { codigGeneracion = result.CodigoGeneracion });               
            }
            catch(Exception ex)
            {
                ViewBag.Error = ex.Message;
                await TelegramLogger.SendLogAsync($"Excepción: {ex.Message}\n{ex.StackTrace}");
                await CargarCombos();
                return View(documento);
            }          
        }
        [HttpPost]
        public async Task<IActionResult> AddItems(Documento documento)
        {
            int numItem = 1;
            if (documento.CuerpoDocumento == null)          
                documento.CuerpoDocumento = new List<CuerpoDocumento>();
            if (documento.Resumen == null)
                documento.Resumen = new Resumen();
            else if (documento.CuerpoDocumento.Count > 0)
                numItem += documento.CuerpoDocumento.Count;
            var producto = await productoBL.ObtenerPorIdAsync(new ProductoMantDTO { Id = documento.IdProducto });
            var compra = documento.Cantidad * documento.PrecioUni;
            compra = FEFSEService.ValidateAndRound(compra, 0m, 100000000000m, 0.00000001m);
            documento.CuerpoDocumento.Add(new CuerpoDocumento
            {
                NumItem = numItem,
                Cantidad = documento.Cantidad,
                Codigo = producto.Codigo,
                UniMedida = producto.IdUniMedida,
                UnidadMedida = documento.UnidadMedida,
                Descripcion = producto.Descripcion,
                TipoItem = producto.IdTipoItem,
                PrecioUni = documento.PrecioUni,
                Compra = compra
            });
            FEFSEService.UpdateResumen(documento);
            return View("_DetCuerpoDocumento", documento);
        }
        [HttpPost]
        public IActionResult DeleteItem(int id,  Documento documento)
        {
            var elementoDel = documento.CuerpoDocumento.FirstOrDefault(x => x.NumItem == id);
            if (elementoDel != null)
                documento.CuerpoDocumento.Remove(elementoDel); 
            if(documento.CuerpoDocumento!=null && documento.CuerpoDocumento.Count > 0)
            {
                int num = 0;
                foreach(var item in documento.CuerpoDocumento)
                {
                    num++;
                    item.NumItem=num;
                }
            }
            FEFSEService.UpdateResumen(documento);
            return View("_DetCuerpoDocumento", documento);
        }
        [HttpPost]
        public IActionResult NoIncluirRenta(Documento documento)
        {          
            documento.Resumen.IsRenta = 0;
            FEFSEService.UpdateResumen(documento);
            return View("_DetCuerpoDocumento", documento);
        }
















        private async Task<string> GenerateQRCodeBase64(string text)
        {
            var codigoQr = new CodigoQr { Texto = text };
            var qrCodeBytes = await _codigoQrService.GenerarQr(codigoQr);
            return Convert.ToBase64String(qrCodeBytes);
        }
        private async Task AsignarUnidadMedidad(Documento documento)
        {
            if (documento.CuerpoDocumento != null && documento.CuerpoDocumento.Count > 0)
            {
                var unidadesMedidas = await unidadMedidaBL.ObtenerTodosAsync();
                var dic = unidadesMedidas.ToDictionary(s => s.Id, s => s);
                foreach (var item in documento.CuerpoDocumento)
                {
                    if (item.UniMedida > 0 && dic.ContainsKey(item.UniMedida))
                        item.UnidadMedida = dic[item.UniMedida].Value;
                }
            }
        }

        public async Task<IActionResult> ImprimirSendEmail(int id)
        {
            int sucursalId = User.ObtenerSucursalId();
            var sucursal = await sucursalBL.ObtenerPorIdAsync(sucursalId);
            if (sucursal == null) return BadRequest("Sucursal no encontrada");

            var fe = await fEGOSVDATABL.ObtenerPorIdAsync(new BL.DTOs.FEDTOs.FEGOSVDataMantDTO { Id = id });

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

            Documento documento = JsonSerializer.Deserialize<Documento>(fe.DocumentoJSON, options);
            documento.SelloRecibido = fe.SelloRecibido;
            documento.FirmaElectronica = fe.DocumentoFirmado;

            await AsignarUnidadMedidad(documento);

            documento.LogoBase64 = sucursal?.LogoBytes != null
             ? Convert.ToBase64String(sucursal.LogoBytes)
             : null;

            string jsonDocumento = JsonSerializer.Serialize(documento, options);
            byte[] jsonBytes = System.Text.Encoding.UTF8.GetBytes(jsonDocumento);

            string consultadte = UrlConsultaFE.ConstruirUrlConsulta(_configuration, fe.CodigoGeneracion, fe.FechaEmision);

            documento.QRCodeBase64 = await GenerateQRCodeBase64(consultadte);

            var pdfBytes = await ObtenerBytes(id, documento);

            await SendMailFEFSE.MailSendAsync(documento, sucursal, pdfBytes, jsonBytes, controller: this, botonUrl: consultadte);

            return new ViewAsPdf("ImprimirFESE", documento)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }




        private static readonly MemoryCache _cache = new MemoryCache(new MemoryCacheOptions());
        public async Task<byte[]> ObtenerBytes(int id,Documento documento)
        {
            byte[] bytes;
            var key = string.Format("FEFSE_{0}",id);
            if (!_cache.TryGetValue(key, out bytes))
            {
                bytes = await GenerarPDFAsync(documento);

                _cache.Set(key, bytes, TimeSpan.FromMinutes(1)); // Ajusta el tiempo de expiración según sea necesario
            }

            return bytes;
        }
        


        private async Task<byte[]> GenerarPDFAsync(Documento pAbono)
        {
            //var abono = await resolucionCreditoBL.ObtenerAbonoPorId(pAbono.Id);

            ViewAsPdf doc = new ViewAsPdf("ImprimirFESE", pAbono)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
            return await doc.BuildFile(ControllerContext);
        }


        public async Task<IActionResult> Imprimir(int id)
        {

            // var documento = FEFSEService.GetDatos();
            var fe = await fEGOSVDATABL.ObtenerPorIdAsync(new BL.DTOs.FEDTOs.FEGOSVDataMantDTO { Id = id });
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true // Para formato legible
            };
            Documento documento = JsonSerializer.Deserialize<Documento>(fe.DocumentoJSON, options);
            documento.SelloRecibido = fe.SelloRecibido;
            documento.FirmaElectronica = fe.DocumentoFirmado;
            await AsignarUnidadMedidad(documento);
            documento.QRCodeBase64 = await GenerateQRCodeBase64(fe.CodigoGeneracion);
            return new ViewAsPdf("ImprimirFESE", documento)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }

        private Documento datos()
        {
            return new Documento
            {
                Identificacion = new Identificacion
                {
                    Version = 1,
                    Ambiente = "01",
                    TipoDte = "01",
                    NumeroControl = "DTE-01-M001P001-000000004566611",
                    CodigoGeneracion = "947399EE-00F5-4AA2-99BF-1501CE4CFD2C",
                    TipoModelo = 1,
                    TipoOperacion = 1,
                    FecEmi = DateTime.Now.ToShortDateString(),
                    HorEmi = DateTime.Now.ToString("12:56:11"),
                    TipoMoneda = "USD"
                },
                Emisor = new Emisor
                {
                    Nit = "0318-100724-101-7",
                    Nrc = "351157-1",
                    Nombre = "FONDOS DIVERSIFICADOS SOCIEDAD ANONIMA DE CAPITAL VARIABLE",
                    CodActividad = "64190",
                    DescActividad = "Tipos de credito ncp",
                    Direccion = new Models.FacturacionElectronica.FEFSE.Direccion
                    {
                        Departamento = "06",
                        Municipio = "23",
                        Complemento = "BOULEVAR LAS PALMERAS PLAZA COMERCIAL" +
                        " EL ARCO LOCAL #1O EL SALVADOR, C.A. ACAJUTLA SONSONATE"
                    },
                    Telefono = "77476857",
                    Correo = "fondosdiversificados@gmail.com",
                    CodEstableMH = "M001",
                    CodPuntoVentaMH = "P001"
                },
                SujetoExcluido = new SujetoExcluido
                {
                    TipoDocumento = "DUI",
                    NumDocumento = "12345678-0",
                    Nombre = "Cliente de Prueba",
                    Telefono = "9876-5432",
                    Correo = "walter.mena@esfe.agape.edu.sv",
                    Direccion = new Direccion
                    {
                        Departamento = "San Salvador",
                        Municipio = "Soyapango",
                        Complemento = "Colonia Ejemplo"
                    }
                },
                CuerpoDocumento = new List<CuerpoDocumento>
                {
                    new CuerpoDocumento
                    {
                        NumItem = 1,
                        Codigo = "P001",
                        TipoItem = 1,
                        Cantidad = 2,
                        UniMedida = 1,
                        Descripcion = "Producto de Ejemplo",
                        PrecioUni = 50.00M,
                        MontoDescu = 5.00M,
                        Compra = 95.00M
                    }
                },
                Resumen = new Resumen
                {
                    TotalCompra = 100.00M,
                    Descu = 5.00M,
                    TotalDescu = 95.00M,
                    SubTotal = 95.00M,
                    IvaRete1 = 0.00M,
                    ReteRenta = 0.00M,
                    TotalPagar = 95.00M,
                    TotalLetras = "Noventa y cinco dólares"
                }

            };
        }
    }
}
