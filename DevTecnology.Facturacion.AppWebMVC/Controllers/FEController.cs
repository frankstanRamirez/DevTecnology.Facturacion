using ClosedXML.Excel;
using DevTecnology.Facturacion.AppWebMVC.Models;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturaElectronica;
using DevTecnology.Facturacion.AppWebMVC.Models.Helper;
using DevTecnology.Facturacion.AppWebMVC.Models.Mail;
using DevTecnology.Facturacion.AppWebMVC.Models.Utils;
using DevTecnology.Facturacion.AppWebMVC.Utils;
using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.DAL;
using DevTecnology.Facturacion.DAL.FacturacionElectronica;
using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.EN.FEENs;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.VariantTypes;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Rotativa.AspNetCore;
using System.Globalization;
using System.Text.Json;
using closeXML=ClosedXML.Excel;
using usingContigencia = DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.Contigencias;
using UsingFEFSE= DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE;
namespace DevTecnology.Facturacion.AppWebMVC.Controllers
{
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class FEController : Controller
    {
        readonly IFEBL _fEBL;
        readonly Credencial _credencial;
        readonly IFirmadorFESV _firmadorFESV;
        readonly IGOFESV _gOFESV;
        readonly IFEGOSVDataBL fEGOSVDataBL;
        readonly ICodigoQrService _codigoQrService;
        readonly IFEGOSVDataBL fEGOSVDATABL;
        readonly IUnidadMedidaBL unidadMedidaBL;
        readonly FEService fEService;
        readonly ISucursalBL _sucursalBL;
        private readonly IConfiguration _configuration;

        public FEController(IFEBL fEBL, IFirmadorFESV firmadorFESV, IGOFESV gOFESV,
            IUnidadMedidaBL pUnidadMedidaBL, FEService fEService,
            Credencial credencial, IConfiguration configuration, IFEGOSVDataBL pFEGOSVData, ICodigoQrService codigoQrService, IFEGOSVDataBL fEGOSVDATABL, ISucursalBL sucursalBL)
        {
            _fEBL = fEBL;
            _credencial = credencial;
            _firmadorFESV = firmadorFESV;
            _gOFESV = gOFESV;
            fEGOSVDataBL = pFEGOSVData;
            _codigoQrService = codigoQrService;
            this.fEGOSVDATABL = fEGOSVDATABL;
            unidadMedidaBL = pUnidadMedidaBL;
            this.fEService = fEService;
            _sucursalBL = sucursalBL;
            _configuration = configuration; 

        }

        // Método para generar el código QR en base64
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
            var fe = await fEGOSVDATABL.ObtenerPorIdAsync(new FEGOSVDataMantDTO { Id = id });
            int sucursalId = User.ObtenerSucursalId();
            var sucursal = await _sucursalBL.ObtenerPorIdAsync(sucursalId);
            if (sucursal == null) return BadRequest("Sucursal no encontrada");
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true // Para formato legible
            };
            Documento documento = JsonSerializer.Deserialize<Documento>(fe.DocumentoJSON, options);
            documento.Sello = fe.SelloRecibido;
            documento.Firma = fe.DocumentoFirmado;
            await AsignarUnidadMedidad(documento);
            string jsonDocumento = JsonSerializer.Serialize(documento, options);
            byte[] jsonBytes = System.Text.Encoding.UTF8.GetBytes(jsonDocumento);
            // Generar datos del documento
            //Documento documento = datos(); // Este método debe retornar un objeto de tipo Documento
            string consultadte = UrlConsultaFE.ConstruirUrlConsulta(_configuration, fe.CodigoGeneracion, fe.FechaEmision);

            // Generar el código QR y asignarlo al modelo
            documento.QRCodeBase64 = await GenerateQRCodeBase64(consultadte);
            var bytes = await GenerarBytes(id, documento);  // Pasando la instancia correcta de documentoGenerado

            await TelegramLogger.SendDocumentBytesAsync(bytes, documento.Receptor.Nombre + ".pdf", "Documento");
            await MailHelper.MailSendAsync(documento, sucursal, bytes, jsonBytes, this, consultadte);

            //SendMail.Send(documento, sucursal, bytes, jsonBytes);
            // Pasar el modelo a la vista
            return new ViewAsPdf("Imprimir", documento)
            {

                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }

        public async Task<IActionResult> Imprimir(int id)
        {
            var fe = await fEGOSVDATABL.ObtenerPorIdAsync(new FEGOSVDataMantDTO { Id = id });
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true // Para formato legible
            };
            Documento documento = JsonSerializer.Deserialize<Documento>(fe.DocumentoJSON, options);
            documento.Sello = fe.SelloRecibido;
            documento.Firma = fe.DocumentoFirmado;
            await AsignarUnidadMedidad(documento);
            string consultadte = UrlConsultaFE.ConstruirUrlConsulta(_configuration, fe.CodigoGeneracion, fe.FechaEmision);

            documento.QRCodeBase64 = await GenerateQRCodeBase64(consultadte);

            var sucursal = await _sucursalBL.ObtenerPorIdAsync(fe.IdSucursal);

        

            return new ViewAsPdf("Imprimir", documento)
            {

                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }


        [HttpGet]
       
        public async Task<IActionResult> Auth()
        {
            /* FEBuscarDTO fEMantDTO = new FEBuscarDTO();
             var result = await _fEBL.BuscarAsync(fEMantDTO);
             return Json(result.Data.FirstOrDefault());*/
            var result = await _gOFESV.Auth();
            return Json(result);
        }
        public async Task<IActionResult> Index(FEGOSVDataSearchDTO pSearch = null) {
            _credencial.Refrescar(User);
            if (pSearch == null)
                pSearch = new FEGOSVDataSearchDTO();
            if (pSearch.Take == 0)
                pSearch.Take = 10;
            if (pSearch.Take == -1)
                pSearch.Take = int.MaxValue;
            var paginacion = await fEGOSVDataBL.BuscarAsync(pSearch);
            return View("Index1", paginacion.Data);
        }

        private static readonly MemoryCache _cache = new MemoryCache(new MemoryCacheOptions());
        public async Task<byte[]> GenerarBytes(int id, Documento documento)
        {
            byte[] bytes;
            var key = string.Format("FEE_{0}", id);
            if (!_cache.TryGetValue(key, out bytes))
            {
                bytes = await GenerarPDFAsync(documento);

                _cache.Set(key, bytes, TimeSpan.FromMinutes(1)); // Ajusta el tiempo de expiración según sea necesario
            }

            return bytes;
        }
        private async Task<byte[]> GenerarPDFAsync(Documento documento)
        {
            //var abono = await resolucionCreditoBL.ObtenerAbonoPorId(pAbono.Id);

            ViewAsPdf doc = new ViewAsPdf("Imprimir", documento)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
            return await doc.BuildFile(ControllerContext);
        }

        public async Task<IActionResult> DescargarJson(int id)
        {
            var fe = await fEGOSVDATABL.ObtenerPorIdAsync(new FEGOSVDataMantDTO { Id = id });
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
            /*var json = JsonSerializer.Deserialize<JsonElement>(fe.DocumentoJSON, options);
            return Json(json, options);*/
            if (fe.TipoDte == "01")
            {
                Documento documento = JsonSerializer.Deserialize<Documento>(fe.DocumentoJSON, options);
                documento.Sello = fe.SelloRecibido;
                documento.Firma = fe.DocumentoFirmado;
                return Json(documento, options);
            }
            else if (fe.TipoDte == "14")
            {
                UsingFEFSE.Documento documentofefese = JsonSerializer.Deserialize<UsingFEFSE.Documento>(fe.DocumentoJSON, options);
                documentofefese.SelloRecibido = fe.SelloRecibido;
                documentofefese.FirmaElectronica = fe.DocumentoFirmado;
                return Json(documentofefese, options);
            }
            else if (fe.TipoDte == "03")
            {
                UsingFEFSE.Documento documentofefese = JsonSerializer.Deserialize<UsingFEFSE.Documento>(fe.DocumentoJSON, options);
                documentofefese.SelloRecibido = fe.SelloRecibido;
                documentofefese.FirmaElectronica = fe.DocumentoFirmado;
                return Json(documentofefese, options);
            }
            else {
                var json = JsonSerializer.Deserialize<JsonElement>(fe.DocumentoJSON, options);
                return Json(json, options);
            }
        }
        public async Task<IActionResult> DescargarJsonRespuestaAPI(int id)
        {
            var fe = await fEGOSVDATABL.ObtenerPorIdAsync(new FEGOSVDataMantDTO { Id = id });

            if (string.IsNullOrEmpty(fe.RespuestaAPIGobJSON))
            {
                return BadRequest(new { message = "No se encontró información en RespuestaAPIGOBJSON." });
            }

            try
            {
                var jsonElement = JsonSerializer.Deserialize<JsonElement>(fe.RespuestaAPIGobJSON);
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true
                };

                return Json(jsonElement, options);
            }
            catch (JsonException)
            {
                return BadRequest(new { message = "El contenido de RespuestaAPIGOBJSON no es un JSON válido." });
            }
        }

        // Json invalidaciones

        public async Task<IActionResult> DescargarJsonInvalidaciones(int id)
        {
            var fe = await fEGOSVDATABL.ObtenerPorIdAsync(new FEGOSVDataMantDTO { Id = id });
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
            var list = new List<JsonElement>();
            if (fe.FEGOSVDataInvalidaciones != null && fe.FEGOSVDataInvalidaciones.Count > 0)
            {
                foreach (var item in fe.FEGOSVDataInvalidaciones)
                {
                    list.Add(JsonSerializer.Deserialize<JsonElement>(item.DocumentoJSON, options));
                }
            }
            return Json(list, options);
        }
        public async Task<IActionResult> DescargarJsonRespuestaAPIInvalidaciones(int id)
        {
            var fe = await fEGOSVDATABL.ObtenerPorIdAsync(new FEGOSVDataMantDTO { Id = id });
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
            var list = new List<JsonElement>();
            if (fe.FEGOSVDataInvalidaciones != null && fe.FEGOSVDataInvalidaciones.Count > 0)
            {
                foreach (var item in fe.FEGOSVDataInvalidaciones)
                {
                    list.Add(JsonSerializer.Deserialize<JsonElement>(item.RespuestaAPIGobJSON, options));
                }
            }
            return Json(list, options);
        }
        public async Task<IActionResult> EnviarDTEResueltoEnContigencia(long id)
        {
            try
            {
                var fe = await fEGOSVDATABL.ObtenerPorIdAsync(new FEGOSVDataMantDTO { Id = id });
                if (fe != null && fe.IdContigencia != null && fe.IdContigencia > 0 && fe.Contigencia == 3 && fe.Id == id)
                {
                    var contigencia = await fEGOSVDataBL.ObtenerContigenciaPorId(fe.IdContigencia.Value);
                    if (contigencia != null && contigencia.Id == fe.IdContigencia.Value)
                    {
                        var options = new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            WriteIndented = true
                        };
                        Documento? jsonFE = JsonSerializer.Deserialize<Documento>(fe.DocumentoJSON, options);
                        usingContigencia.ReporteContingencia? jsonCotigencia = JsonSerializer.Deserialize<usingContigencia.ReporteContingencia>(contigencia.DocumentoJSON, options);
                        if (jsonFE != null && jsonCotigencia != null)
                        {
                            jsonFE.Identificacion.TipoContingencia = jsonCotigencia.Motivo.TipoContingencia;
                            jsonFE.Identificacion.MotivoContin = jsonCotigencia.Motivo.MotivoContingencia;
                            var result = await fEService.EnviarDTEAlGobierno(jsonFE, fe);
                            if (result)
                            {
                                int resultUpdate = await fEGOSVDATABL.ActualizarDatosDespuesDeContigenciayObtenerSelloAsync(fe);
                                if (resultUpdate != 0)
                                    return View("CompleteDTE");
                                else
                                    throw new Exception("Sucedio un error al actualizar la factura");
                            }
                            else
                                throw new Exception("No se logro enviar el dte al servidor del gobierno");
                        }
                        else
                            throw new Exception("No se logro obtener los json de la factura actual o del evento de contigencia asociado");
                    }
                    else
                        throw new Exception("La factura no tiene un evento de contigencia asociado");
                }
                else
                    throw new Exception("La factura no se encuentra o la contigencia fue resuelta");
            }
            catch (Exception ex) {
                return Content("ERROR: " + ex.Message);
            }
        }
        public ActionResult TEstComplete()
        {
            return View("CompleteDTE");
        }
        public IActionResult CheckFacturasGO()
        {
            FEGOSVDataSearchDTO fEGOSVDataSearchDTO = new FEGOSVDataSearchDTO();
            var fa = DateTime.Now.ConvertSV();
            fEGOSVDataSearchDTO.FechaEmision_Start = fa.Date;
            fEGOSVDataSearchDTO.FechaEmision_End = fa;
            return View(fEGOSVDataSearchDTO);
        }
        private DateTime ConvertirDateTime(string fecha)
        {
            DateTime fechaDateTime;
            if (fecha != null && fecha.Trim().Length > 0)
            {
                string formato = "dd/MM/yyyy HH:mm:ss";
                CultureInfo cultura = CultureInfo.InvariantCulture;
                if (!DateTime.TryParseExact(fecha, formato, cultura, DateTimeStyles.None, out fechaDateTime))
                    fechaDateTime = DateTime.MinValue;
            }
            else
                fechaDateTime = DateTime.MinValue;
            return fechaDateTime;
        }
        [HttpPost]
        public async Task<IActionResult> CheckFacturasGO(FEGOSVDataSearchDTO fEGOSVDataSearchDTO)
        {
            fEGOSVDataSearchDTO.Invalidacion_Equal = 1;
            fEGOSVDataSearchDTO.TipoDte_Equal = "01";
            var fe = await fEGOSVDataBL.BuscarAsync(fEGOSVDataSearchDTO);
            var workbook = new closeXML.XLWorkbook();
            int numCol = 0;
            Func<int> getCol = () =>
            {
                numCol++;
                return numCol;
            };
            var c = new
            {
                CodigoGeneracion = getCol(),
                Sello = getCol(),
                FechaEmision = getCol(),
                FechaTransmision = getCol(),
                NombreCliente = getCol(),
                TotalIVA = getCol(),
                TotalGravado = getCol(),
                TotalNoSubjecta = getCol(),
                TotalPagar = getCol(),
                PorcentajeIVA = getCol(),
                ProcentajeIntereses = getCol(),
                Comentario = getCol(),
                Estado=getCol(),
            };
            var worksheet = workbook.Worksheets.Add("Balance de facturas");
            int row = 2;
            // Llenar el libro de trabajo de Excel con los datos del informe
            worksheet.Cell(row, c.CodigoGeneracion).Value = "Codigo de generacion";
            worksheet.Cell(row, c.FechaEmision).Value = "Fecha de emision";
            worksheet.Cell(row, c.FechaTransmision).Value = "Fecha de transmision";
            worksheet.Cell(row, c.Sello).Value = "Sello";
            worksheet.Cell(row, c.NombreCliente).Value = "Cliente";
            worksheet.Cell(row, c.TotalPagar).Value = "Total pagar";
            worksheet.Cell(row, c.TotalIVA).Value = "Total IVA";
            worksheet.Cell(row, c.TotalGravado).Value = "Total Gravado";
            worksheet.Cell(row, c.TotalNoSubjecta).Value = "Total No subjecta";
            worksheet.Cell(row, c.PorcentajeIVA).Value = "% IVA";
            worksheet.Cell(row, c.ProcentajeIntereses).Value = "% Intereses";
            worksheet.Cell(row, c.Comentario).Value = "Comentarios";
            worksheet.Cell(row, c.Estado).Value = "Estado";
            // Llenar otras celdas según sea necesario

            // Encabezados de las transacciones           
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
            decimal totalesIVA = 0m;
            decimal totalGRavado = 0m;
            decimal totalNoSubjecta = 0m;
            decimal totalPagar = 0m;
            foreach (var d in fe.Data)
            {
                Documento? jsonFE = JsonSerializer.Deserialize<Documento>(d.DocumentoJSON, options);
                row++;
                worksheet.Cell(row, c.CodigoGeneracion).Value = d.CodigoGeneracion;
                worksheet.Cell(row, c.FechaEmision).Value = d.FechaEmision.ConvertSV().Date;
                var fechaProcesamiento = ConvertirDateTime(d.FhProcesamiento);
                if (fechaProcesamiento.Date != DateTime.MinValue)
                    worksheet.Cell(row, c.FechaTransmision).Value = fechaProcesamiento;
                worksheet.Cell(row, c.Sello).Value = d.SelloRecibido;
                worksheet.Cell(row, c.Comentario).Value =d.Comentario ;
                worksheet.Cell(row, c.Estado).Value = d.Estado;
                if (jsonFE != null)
                {
                    worksheet.Cell(row, c.NombreCliente).Value = jsonFE.Receptor.Nombre;
                    worksheet.Cell(row, c.TotalPagar).Value = jsonFE.Resumen.TotalPagar;
                    totalPagar += jsonFE.Resumen.TotalPagar;
                    worksheet.Cell(row, c.TotalIVA).Value = jsonFE.Resumen.TotalIva;
                    totalesIVA += jsonFE.Resumen.TotalIva;
                    worksheet.Cell(row, c.TotalGravado).Value = jsonFE.Resumen.TotalGravada;
                    totalGRavado += jsonFE.Resumen.TotalGravada;
                    worksheet.Cell(row, c.TotalNoSubjecta).Value = jsonFE.Resumen.TotalNoSuj;
                    totalNoSubjecta += jsonFE.Resumen.TotalNoSuj;
                    var iva = jsonFE.CuerpoDocumento.Sum(s => s.IvaItem);
                    var totalGravado = jsonFE.CuerpoDocumento.Sum(s => s.VentaGravada);
                    var totalNoSubjecto = jsonFE.CuerpoDocumento.Sum(s => s.VentaNoSuj);

                    decimal porcentajeIVA = 0;
                    decimal porcentajeIntereses = 0;

                    if ((totalGravado - iva) != 0)
                    {
                        porcentajeIVA = iva / (totalGravado - iva);
                    }

                    if (totalNoSubjecto != 0)
                    {
                        porcentajeIntereses = totalGravado / totalNoSubjecto;
                    }
                    worksheet.Cell(row, c.PorcentajeIVA).Style.NumberFormat.Format = "0.0%";
                    worksheet.Cell(row, c.PorcentajeIVA).Value = porcentajeIVA;

                    worksheet.Cell(row, c.ProcentajeIntereses).Style.NumberFormat.Format = "0.0%";
                    worksheet.Cell(row, c.ProcentajeIntereses).Value = porcentajeIntereses;                   
                }

            }
            worksheet.Cell(1, c.TotalPagar).Value = totalPagar;
            worksheet.Cell(1, c.TotalNoSubjecta).Value = totalNoSubjecta;
            worksheet.Cell(1, c.TotalGravado).Value = totalGRavado;
            worksheet.Cell(1, c.TotalIVA).Value = totalesIVA;
            // Guardar el libro de trabajo de Excel en un MemoryStream
            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                var content = stream.ToArray();

                // Devolver el archivo Excel como un FileStreamResult
                return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CheckFacturas.xlsx");
            }
        }
        public IActionResult CorrecionCuentas()
        {
            return View();
        }
       

        public async Task<IActionResult> GenerateReport()
        {
            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Reporte de Ventas");

            // Ajuste de columnas y bordes
            worksheet.Column("A").Width = 15;
            worksheet.Column("B").Width = 15;
            worksheet.Column("C").Width = 15;
            worksheet.Column("D").Width = 30;
            worksheet.Column("E").Width = 30;
            worksheet.Column("F").Width = 15;
            worksheet.Column("G").Width = 25;
            worksheet.Column("H").Width = 30;
            worksheet.Column("I").Width = 25;
            worksheet.Column("J").Width = 30;
            worksheet.Column("K").Width = 30;

            int row = 1;

            // Encabezado principal fusionado
            worksheet.Range(row, 1, row, 11).Merge().Value = "LIBRO O REGISTRO DE OPERACIONES DE VENTAS A CONSUMIDORES";
            worksheet.Range(row, 1, row, 11).Style.Font.Bold = true;
            worksheet.Range(row, 1, row, 11).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            row += 2;

            // Información del mes, año, nombre y N.C.R.
            worksheet.Cell(row, 1).Value = "MES: ENERO";
            worksheet.Cell(row, 3).Value = "AÑO: 2024";
            worksheet.Cell(row, 5).Value = "NOMBRE DEL CONTRIBUYENTE: RENE ORLANDO PINEDA REINOSA";
            worksheet.Cell(row, 9).Value = "N.C.R.: 109029-9";

            row += 2;

            // Encabezados de la tabla
            worksheet.Cell(row, 1).Value = "FECHA";
            worksheet.Range(row, 2, row, 3).Merge().Value = "DOCUMENTOS EMITIDOS";
            worksheet.Cell(row, 4).Value = "No. CAJA Ó COMPUTARIZADO";
            worksheet.Cell(row, 5).Value = "VENTAS NO SUJETAS";
            worksheet.Cell(row, 6).Value = "VENTAS EXENTAS";
            worksheet.Cell(row, 7).Value = "I.V.A. RETENIDO";
            worksheet.Cell(row, 8).Value = "VENTAS INTERNAS GRAVADAS";
            worksheet.Cell(row, 9).Value = "EXONERACIÓN CHEQ";
            worksheet.Cell(row, 10).Value = "TOTAL VENTAS DIARIAS PROPIAS";
            worksheet.Cell(row, 11).Value = "VENTAS A CUENTA DE TERCEROS";

            // Aplicar bordes a los encabezados
            worksheet.Range(row, 1, row, 11).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            worksheet.Range(row, 1, row, 11).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            worksheet.Range(row, 1, row, 11).Style.Font.Bold = true;
            worksheet.Range(row, 1, row, 11).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            row++;

            // Subencabezados de documentos emitidos
            worksheet.Cell(row, 2).Value = "DEL Nº";
            worksheet.Cell(row, 3).Value = "AL Nº";

            // Aplicar bordes
            worksheet.Range(row, 1, row, 11).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            worksheet.Range(row, 1, row, 11).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            worksheet.Range(row, 1, row, 11).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            row++;

            // Datos ficticios para el reporte
            var datos = new[]
            {
        new { Fecha = "1/3/2024", DelNo = "00071", AlNo = "00071", NoCajaSistema = "00071", VentasNoSujetas = 0m, VentasExentas = 0m, IVARetenido = 0m, VentasInternasGravadas = 716.75m, ExoneracionCheq = 0m, TotalVentasDiariasPropias = 716.75m, VentasTerceros = 0m }
    };

            decimal totalVentasDiariasPropias = 0m;

            foreach (var d in datos)
            {
                worksheet.Cell(row, 1).Value = d.Fecha;
                worksheet.Cell(row, 2).Value = d.DelNo;
                worksheet.Cell(row, 3).Value = d.AlNo;
                worksheet.Cell(row, 4).Value = d.NoCajaSistema;
                worksheet.Cell(row, 5).Value = d.VentasNoSujetas;
                worksheet.Cell(row, 6).Value = d.VentasExentas;
                worksheet.Cell(row, 7).Value = d.IVARetenido;
                worksheet.Cell(row, 8).Value = d.VentasInternasGravadas;
                worksheet.Cell(row, 9).Value = d.ExoneracionCheq;
                worksheet.Cell(row, 10).Value = d.TotalVentasDiariasPropias;
                worksheet.Cell(row, 11).Value = d.VentasTerceros;

                totalVentasDiariasPropias += d.TotalVentasDiariasPropias;

                // Aplicar bordes a las celdas de datos
                worksheet.Range(row, 1, row, 11).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Range(row, 1, row, 11).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                // Aplicar borde inferior punteado solo a la columna de fecha
                worksheet.Cell(row, 1).Style.Border.BottomBorder = XLBorderStyleValues.Dotted;

                row++;
            }

            // Agregar dos filas vacías con bordes
            for (int i = 0; i < 2; i++)
            {
                worksheet.Range(row, 1, row, 11).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Range(row, 1, row, 11).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                row++;
            }

            // Fila de totales
            worksheet.Range(row, 1, row, 4).Merge().Value = "TOTALES DEL MES $";
            worksheet.Range(row, 1, row, 4).Style.Font.Bold = true;
            worksheet.Cell(row, 5).Value = "-";
            worksheet.Cell(row, 6).Value = "-";
            worksheet.Cell(row, 7).Value = "-";
            worksheet.Cell(row, 8).Value = totalVentasDiariasPropias;
            worksheet.Cell(row, 9).Value = "-";
            worksheet.Cell(row, 10).Value = totalVentasDiariasPropias;
            worksheet.Cell(row, 11).Value = "-";

            worksheet.Range(row, 1, row, 11).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            worksheet.Range(row, 1, row, 11).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            row += 2;

            // Sección de firma
            worksheet.Cell(row, 1).Value = "Nombre y Firma del Contador o Contribuyente:";

            row += 3;

            // Cálculo del Débito Fiscal
            worksheet.Range(row, 9, row, 11).Merge().Value = "CÁLCULO DEL DÉBITO FISCAL";
            worksheet.Range(row, 9, row, 11).Style.Font.Bold = true;
            worksheet.Range(row, 9, row, 11).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Range(row, 9, row, 11).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

            row++;

            worksheet.Cell(row, 9).Value = "V. Gravadas";
            worksheet.Cell(row, 10).Value = totalVentasDiariasPropias;

            row++;
            worksheet.Cell(row, 9).Value = "1.13 Ventas Netas";
            worksheet.Cell(row, 10).Value = totalVentasDiariasPropias / 1.13m;

            row++;
            worksheet.Cell(row, 9).Value = "IVA";
            worksheet.Cell(row, 10).Value = totalVentasDiariasPropias - (totalVentasDiariasPropias / 1.13m);

            row++;
            worksheet.Cell(row, 9).Value = "Venta Total";
            worksheet.Cell(row, 10).Value = totalVentasDiariasPropias;

            // Guardar el archivo en memoria y devolverlo
            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                var content = stream.ToArray();
                return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ReporteVentas.xlsx");
            }

        }

        public async Task<IActionResult> ImprimirSendEmailMostraricket(int id)
        {
            var fe = await fEGOSVDATABL.ObtenerPorIdAsync(new FEGOSVDataMantDTO { Id = id });
            var idSucu = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            var sucursal = await _sucursalBL.ObtenerPorIdAsync(idSucu);

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

            Documento documento = JsonSerializer.Deserialize<Documento>(fe.DocumentoJSON, options);
            documento.Sello = fe.SelloRecibido;
            documento.Firma = fe.DocumentoFirmado;
            await AsignarUnidadMedidad(documento);

            string jsonDocumento = JsonSerializer.Serialize(documento, options);
            byte[] jsonBytes = System.Text.Encoding.UTF8.GetBytes(jsonDocumento);

            string urlFinal = UrlConsultaFE.ConstruirUrlConsulta(_configuration, fe.CodigoGeneracion, fe.FechaEmision);
            documento.QRCodeBase64 = await GenerateQRCodeBase64(urlFinal);

            var pdfTicket = new ViewAsPdf("TicketFE", documento)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0),
                PageSize = Rotativa.AspNetCore.Options.Size.A7
            };
            var pdfDTE = new ViewAsPdf("Imprimir", documento)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0),
            };

            var pdfBytesDTE = await pdfDTE.BuildFile(ControllerContext);
            var pdfBytesTicket = await pdfTicket.BuildFile(ControllerContext);

            _ = Task.Run(async () =>
            {
                try
                {
                    await TelegramLogger.SendDocumentBytesAsync(pdfBytesDTE, $"{documento.Receptor.Nombre}.pdf", "Documento PDF");

                    if (!string.IsNullOrEmpty(documento.Receptor.Correo))
                    {
                        SendMail.Send(documento, sucursal, pdfBytesDTE, jsonBytes);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error enviando correo/telegram: {ex.Message}");
                }
            });

            return File(pdfBytesTicket, "application/pdf");
        }
        public async Task<IActionResult> ImprimirTicketDTE(long id)
        {
            var fe = await fEGOSVDATABL.ObtenerDTEPorIdAsync(new FEGOSVDataMantDTO { Id = id });
            var idSucu = ClaimsPrincipalExtensions.ObtenerSucursalId(User);
            var sucursal = await _sucursalBL.ObtenerPorIdAsync(idSucu);
            Console.Write(idSucu);
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

            Documento documento = JsonSerializer.Deserialize<Documento>(fe.DocumentoJSON, options);
            documento.Sello = fe.SelloRecibido;
            documento.Firma = fe.DocumentoFirmado;
            await AsignarUnidadMedidad(documento);

            string jsonDocumento = JsonSerializer.Serialize(documento, options);
            byte[] jsonBytes = System.Text.Encoding.UTF8.GetBytes(jsonDocumento);

            string urlFinal = UrlConsultaFE.ConstruirUrlConsulta(_configuration, fe.CodigoGeneracion, fe.FechaEmision);


            documento.QRCodeBase64 = await GenerateQRCodeBase64(urlFinal);
            var pdfTicket = new ViewAsPdf("TicketFE", documento)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0),
                PageSize = Rotativa.AspNetCore.Options.Size.A7
            };
            var pdfDTE = new ViewAsPdf("Imprimir", documento)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0),
            };

            var pdfBytesDTE = await pdfDTE.BuildFile(ControllerContext);
            var pdfBytesTicket = await pdfTicket.BuildFile(ControllerContext);

            return File(pdfBytesTicket, "application/pdf");
        }

    }
}




