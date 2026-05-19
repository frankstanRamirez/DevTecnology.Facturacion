
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using System.Text.Json;
using DevTecnology.Facturacion.BL.DTOs;
using FEDTOs = DevTecnology.Facturacion.AppWebMVC.Models.FacturaElectronica;
using FEFSEDTOs = DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE;
using FEFSEServices = DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE;
namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.Anulacion
{
    public class AnulacionFacturaService
    {
        readonly IFirmadorFESV firmadorFESV;
        readonly IGOFESV gOFESV;
        readonly IFEGOSVDataBL fEGOSVDataBL;
        readonly IEmisorConfigBL emisorConfigBL;
        readonly IConfiguration configuration;
        readonly CacheService cacheService;
        public AnulacionFacturaService(IFirmadorFESV pFirmadorFESV, IGOFESV pGOFESV, CacheService pCacheService,
             IConfiguration pConfiguration, IFEGOSVDataBL pFEGOSVDataBL, IEmisorConfigBL pEmisorConfigBL)
        {
            cacheService = pCacheService;
            firmadorFESV = pFirmadorFESV;
            fEGOSVDataBL = pFEGOSVDataBL;
            gOFESV = pGOFESV;
            emisorConfigBL = pEmisorConfigBL;
            configuration = pConfiguration;
        }
        private void AsignarIdentificacion(AnulacionFactura anulacionFactura, FEGOSVDataInvalidacionMantDTO fEGOSVDataInvalidacionMantDTO) {
            if (anulacionFactura.Identificacion == null)
            {
                anulacionFactura.Identificacion = new Identificacion
                {
                    CodigoGeneracion = FEFSEServices.FEFSEService.GenerarCodigoGeneracion()
                };
            }           
            DateTime fechaActual = DateTime.Now.ConvertSV();
            anulacionFactura.Identificacion.Version = 2;
            anulacionFactura.Identificacion.Ambiente = gOFESV.ObtenerAmbiente();
            anulacionFactura.Identificacion.FecAnula = new DateTime(fechaActual.Year, fechaActual.Month, fechaActual.Day).ToString("yyyy-MM-dd");
            anulacionFactura.Identificacion.HorAnula = fechaActual.ToString("HH:mm:ss");
            fEGOSVDataInvalidacionMantDTO.FechaEmision=fechaActual;
        }
        private async Task AsignarEmisor(AnulacionFactura anulacionFactura)
        {
            var emisorConfig = await emisorConfigBL.ObtenerPorNITAsync(new EmisorConfigDTO { NIT = configuration["FE:Firmador:NIT"] });
            anulacionFactura.Emisor = new Emisor(emisorConfig);
        }
        private void AsignarDocumento(AnulacionFactura anulacionFactura, FEGOSVDataMantDTO fEGOSVDataMantDTO) {
            anulacionFactura.Documento = new Documento
            {
                CodigoGeneracion = fEGOSVDataMantDTO.CodigoGeneracion,               
                SelloRecibido = fEGOSVDataMantDTO.SelloRecibido,
                TipoDte = fEGOSVDataMantDTO.TipoDte,
            };
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true // Para formato legible
            };
            // 01= Factura
            if (anulacionFactura.Documento.TipoDte == "01")
            {               
                FEDTOs.Documento feDocumento = JsonSerializer.Deserialize<FEDTOs.Documento>(fEGOSVDataMantDTO.DocumentoJSON, options);
                anulacionFactura.Documento.NumeroControl = feDocumento.Identificacion.NumeroControl;
                anulacionFactura.Documento.Nombre = feDocumento.Receptor.Nombre;
                anulacionFactura.Documento.NumDocumento = feDocumento.Receptor.NumDocumento;
                anulacionFactura.Documento.TipoDocumento = feDocumento.Receptor.TipoDocumento;
                anulacionFactura.Documento.Telefono = feDocumento.Receptor.Telefono;
                anulacionFactura.Documento.Correo = feDocumento.Receptor.Correo;
                anulacionFactura.Documento.MontoIva= feDocumento.Resumen.TotalIva;
                anulacionFactura.Documento.FecEmi=feDocumento.Identificacion.FecEmi;
            }
            // 14 = Factura de sujeto excluido
            else if (anulacionFactura.Documento.TipoDte == "14")
            {
                FEFSEDTOs.Documento fefseDocumento = JsonSerializer.Deserialize<FEFSEDTOs.Documento>(fEGOSVDataMantDTO.DocumentoJSON, options);
                anulacionFactura.Documento.NumeroControl = fefseDocumento.Identificacion.NumeroControl;
                anulacionFactura.Documento.Nombre = fefseDocumento.SujetoExcluido.Nombre;
                anulacionFactura.Documento.NumDocumento = fefseDocumento.SujetoExcluido.NumDocumento;
                anulacionFactura.Documento.TipoDocumento = fefseDocumento.SujetoExcluido.TipoDocumento;
                anulacionFactura.Documento.Telefono = fefseDocumento.SujetoExcluido.Telefono;
                anulacionFactura.Documento.Correo = fefseDocumento.SujetoExcluido.Correo;
                anulacionFactura.Documento.MontoIva = fefseDocumento.Resumen.IvaRete1;
                anulacionFactura.Documento.FecEmi = fefseDocumento.Identificacion.FecEmi;
            }
        }
        public async Task<FEGOSVDataMantDTO> InvalidarFactura(AnulacionFactura anulacionFactura)
        {
            var entidad = new FEGOSVDataInvalidacionMantDTO();
            var result = false;
            if (anulacionFactura.IdFactura <= 0)
                throw new Exception("ERROR No se encontro la factura a invalidar");
            var feGOData =await fEGOSVDataBL.ObtenerPorIdAsync(new FEGOSVDataMantDTO { Id = anulacionFactura.IdFactura });
            if (anulacionFactura.IdFactura != feGOData.Id)
                throw new Exception("ERROR No se encontro la factura a invalidar");
            if (feGOData.Invalidacion==2)
                throw new Exception("ERROR la factura ya se encuentra invalidada");
            AsignarIdentificacion(anulacionFactura,entidad);
            await AsignarEmisor(anulacionFactura);
            AsignarDocumento(anulacionFactura,feGOData);
            var resultFirmador = await firmadorFESV.Firmar(anulacionFactura);

            if (resultFirmador != null && resultFirmador.Status == "OK")
            {
                var documentoFirmado = resultFirmador.Documento;
                entidad.IdFEGOSV = anulacionFactura.IdFactura;
                entidad.DocumentoFirmado = documentoFirmado;
                entidad.DocumentoJSON = resultFirmador.JsonDTE;                
                var tokenAuth = "";
                if (!cacheService.Exists("tokenFE"))
                {
                    var resultAuth = await gOFESV.Auth();
                    if (resultAuth != null && resultAuth.Token != null && resultAuth.Token.Length > 0)
                    {
                        cacheService.Set("tokenFE", resultAuth.Token, TimeSpan.FromHours(8));
                    }
                }
                tokenAuth = cacheService.Get("tokenFE");
                if (tokenAuth != null && tokenAuth.Length > 0)
                {
                    var resultRecDTE = await gOFESV.AnularDTE(tokenAuth, new GOFEAnularDTEInputDTO
                    {
                        Documento = documentoFirmado,
                        Version = anulacionFactura.Identificacion.Version,
                        Ambiente = anulacionFactura.Identificacion.Ambiente,
                        IdEnvio = 1
                    });
                    if (resultRecDTE != null && resultRecDTE.Estado == "PROCESADO" &&
                         resultRecDTE.SelloRecibido != null && resultRecDTE.SelloRecibido.Length > 0)
                    {
                        entidad.SelloRecibido = resultRecDTE.SelloRecibido;
                        entidad.RespuestaAPIGobJSON = resultRecDTE.Result;
                        entidad.Estado = resultRecDTE.Estado;
                        entidad.CodigoGeneracion = resultRecDTE.CodigoGeneracion;
                        entidad.FhProcesamiento = resultRecDTE.FhProcesamiento;
                        result = true;
                    }
                    else
                    {
                        throw new Exception(resultRecDTE?.Result);
                    }
                }
            }
            if (result)
            {
                await fEGOSVDataBL.InvalidarAsync(entidad);
            }
            var feGODataResult = await fEGOSVDataBL.ObtenerPorIdAsync(new FEGOSVDataMantDTO { Id = anulacionFactura.IdFactura });
            return feGODataResult;
        }
        public AnulacionFactura ObtenerDatosIniciales()
        {
            AnulacionFactura anulacionFactura = new AnulacionFactura
            {
                Identificacion = new Identificacion
                {
                    Version = 2,
                    Ambiente = "01",
                    CodigoGeneracion = "f47ac10b-58cc-4372-a567-0e02b2c3d479",
                    FecAnula = new DateTime(2024, 10, 27).ToString("yyyy-MM-dd"), //Directamente con new DateTime
                    HorAnula = "10:30:00"
                },
                Emisor = new Emisor
                {
                    Nit = "06141208951024",
                    Nombre = "Nombre del Emisor",
                    TipoEstablecimiento = "01",
                    NomEstablecimiento = "Nombre del Establecimiento",
                    CodEstableMH = "0001",
                    CodEstable = "001",
                    CodPuntoVentaMH = "0001",
                    CodPuntoVenta = "01",
                    Telefono = "22222222",
                    Correo = "correo@emisor.com"
                },
                Documento = new Documento
                {
                    TipoDte = "01",
                    CodigoGeneracion = "a1b2c3d4-e5f6-7890-1234-567890abcdef",
                    SelloRecibido = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX",
                    NumeroControl = "DTE-01-XXXXXXXX-XXXXXXXXXXXXXXX",
                    FecEmi = new DateTime(2024, 10, 26).ToString("yyyy-MM-dd"),//Directamente con new DateTime
                    MontoIva = 10.75m, // Se agrega la m para indicar que es decimal
                    CodigoGeneracionR = null,
                    TipoDocumento = "36",
                    NumDocumento = "06141208951024",
                    Nombre = "Nombre del Receptor",
                    Telefono = "77777777",
                    Correo = "correo@receptor.com"
                },
                Motivo = new Motivo
                {
                    TipoAnulacion = 1,
                    MotivoAnulacion = null,
                    NombreResponsable = "Nombre del Responsable",
                    TipDocResponsable = "13",
                    NumDocResponsable = "XXXXXXXX",
                    NombreSolicita = "Nombre del Solicitante",
                    TipDocSolicita = "13",
                    NumDocSolicita = "YYYYYYYY"
                }
            };
            return anulacionFactura;
        }
    }
}
