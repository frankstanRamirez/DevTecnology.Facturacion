using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.CCFE;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FE;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturaElectronica;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.NCDTOs;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.EN.FEENs;
using System.Text.Json;
using System.Text.Json.Serialization; 

namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.NC
{
    public class NCService
    {
        readonly CacheService cacheService;
        readonly IVentaBL ventaBL;

        readonly IFirmadorFESV firmadorFESV;
        readonly IGOFESV gOFESV;
        readonly IFEGOSVDataBL fEGOSVDataBL;
        readonly IIdentificacionConfigBL identificacionConfigBL;
        readonly UtilFacturaElectronica utilFacturaElectronica;
        readonly IEmisorConfigBL emisorConfigBL;
        readonly IConfiguration configuration;

        public NCService(CacheService pCacheService, IVentaBL pVentaBL,
             IEmisorConfigBL pEmisorConfigBL,
             IConfiguration pConfiguration,
             IFirmadorFESV pFirmadorFESV, IGOFESV pGOFESV, UtilFacturaElectronica pUtilFacturaElectronica,
             IFEGOSVDataBL pFEGOSVData, IIdentificacionConfigBL pIdentificacionConfigBL)
        {
            cacheService = pCacheService;
            ventaBL = pVentaBL;
            firmadorFESV = pFirmadorFESV;
            gOFESV = pGOFESV;
            fEGOSVDataBL = pFEGOSVData;
            identificacionConfigBL = pIdentificacionConfigBL;
            utilFacturaElectronica = pUtilFacturaElectronica;
            emisorConfigBL = pEmisorConfigBL;
            configuration = pConfiguration;
        }

        public static decimal ValidateAndRound(decimal value, decimal minimum, decimal maximum, decimal multipleOf)
        {
            if (value < minimum || value >= maximum)
            {
                throw new ArgumentOutOfRangeException(nameof(value), $"ivaItem debe estar entre {minimum} y {maximum}.");
            }
            decimal roundedValue = Math.Round(value / multipleOf) * multipleOf;
            if (roundedValue % multipleOf != 0)
            {
                throw new InvalidOperationException("ivaItem debe ser un múltiplo de 0.00000001.");
            }
            return roundedValue;
        }

        public static string GenerarCodigoGeneracion()
        {
            Guid nuevoGuid = Guid.NewGuid();
            return nuevoGuid.ToString().ToUpper();
        }

        private async Task AsignarIdentificacion(DocumentoNC documento, FEGOSVDataMantDTO fEGOSVDataMantDTO)
        {
            string tipoDte = "05";
            int numDTECorrelativo = await fEGOSVDataBL.ObtenerCorrelativo(tipoDte, fEGOSVDataMantDTO.IdSucursal);
            documento.Identificacion = new IdentificacionNC
            {
                Version = 3,
                Ambiente = gOFESV.ObtenerAmbiente(),
                TipoDte = tipoDte,
                // Corregido: El numeroControl debe generarse y tener un valor.
                NumeroControl = "DTE-" + tipoDte + "-M001P001-" + numDTECorrelativo.ToString().PadLeft(15, '0'),
                CodigoGeneracion = GenerarCodigoGeneracion(),
                TipoModelo = 1,
                TipoOperacion = 1,
                TipoContingencia = null,
                MotivoContin = null,
                FecEmi = fEGOSVDataMantDTO.FechaEmision.ToString("yyyy-MM-dd"),
                HorEmi = fEGOSVDataMantDTO.FechaEmision.ToString("HH:mm:ss"),
                TipoMoneda = "USD"
            };
        }

        private async Task AsignarEmisor(DocumentoNC documento)
        {
            var emisorConfig = await emisorConfigBL.ObtenerPorNITAsync(new EmisorConfigDTO { NIT = configuration["FE:Firmador:NIT"] });
            documento.Emisor = new EmisorNC(emisorConfig);
        }

        public async Task<bool> EnviarDTEAlGobierno(DocumentoNC documento, FEGOSVDataMantDTO entidad)
        {
            var result = false;
            var resultFirmador = await firmadorFESV.Firmar(documento);
            if (resultFirmador != null && resultFirmador.Status == "OK")
            {
                entidad.DocumentoFirmado = resultFirmador.Documento;
                entidad.DocumentoJSON = resultFirmador.JsonDTE;
                var tokenAuth = "";
                if (!cacheService.Exists("tokenFE"))
                {
                    var resultAuth = await gOFESV.Auth();
                    if (resultAuth != null && resultAuth.Token != null && resultAuth.Token.Length > 0)
                    {
                        cacheService.Set("tokenFE", resultAuth.Token, TimeSpan.FromHours(8));
                    }
                    else
                        throw new Exception("Error al obtener token desde la api del gobierno");
                }
                tokenAuth = cacheService.Get("tokenFE");
                if (tokenAuth != null && tokenAuth.Length > 0)
                {
                    var resultRecDTE = await gOFESV.RecepcionDTE(tokenAuth, new GOFERecepcionDTEInputDTO
                    {
                        Documento = entidad.DocumentoFirmado,
                        TipoDte = documento.Identificacion.TipoDte,
                        Version = documento.Identificacion.Version,
                        Ambiente = documento.Identificacion.Ambiente,
                        CodigoGeneracion = documento.Identificacion.CodigoGeneracion,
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
                else
                    throw new Exception("Error al obtener token desde la api del gobierno");
            }
            else
                throw new Exception("Error al conectarse a la api de facturacion");

            return result;
        }


        public (decimal SubTotal, decimal IvaItem) CalcularBaseEIVA(decimal cantidad, decimal precioUnitario, int tipoImpuesto, decimal porcentajeIVA = 0.13m)
        {
            decimal subtotalBruto = cantidad * precioUnitario;
            decimal baseImponible = 0m;
            decimal ivaItem = 0m;

            switch (tipoImpuesto)
            {
                case 1: // Gravado con IVA incluido
                    baseImponible = subtotalBruto / (1 + porcentajeIVA);
                    ivaItem = subtotalBruto - baseImponible;
                    baseImponible = Math.Round(baseImponible, 4, MidpointRounding.AwayFromZero);
                    ivaItem = Math.Round(ivaItem, 4, MidpointRounding.AwayFromZero);
                    break;
                case 2: // Exento
                case 3: // No sujeto
                    baseImponible = subtotalBruto;
                    ivaItem = 0m;
                    break;
                default:
                    throw new Exception($"TipoImpuesto inválido: {tipoImpuesto}");
            }
            return (baseImponible, ivaItem);
        }

        public async Task<GenerarNCResult> GenerarDocumento(NotaCreditoDTO notaCredito)
        {
            var documento = new DocumentoNC();
            var entidad = new FEGOSVDataMantDTO();
            long idEntidad = 0;

            try
            {
                // 1. Obtener documento original
                var docOriginal = await fEGOSVDataBL.ObtenerPorIdAsync(
                    new FEGOSVDataMantDTO { Id = notaCredito.IdDocumentoOriginal }
                );

                if (docOriginal == null)
                    throw new Exception("Documento original no encontrado.");

                // 2. Verificar si ya existe NC
                var ncExistente = await fEGOSVDataBL.BuscarAsync(new FEGOSVDataSearchDTO
                {
                    IdRow_Equal = docOriginal.Id,
                    Tabla_Equal = "NC",
                    Invalidacion_Equal = 1
                });

                if (ncExistente?.Data?.Any() == true)
                    throw new Exception("Ya existe una nota de crédito para este documento.");

                // 3. Preparar entidad
                entidad.IdRow = docOriginal.Id;
                entidad.Tabla = docOriginal.Tabla;
                entidad.Comentario = $"#NC de Documento: {docOriginal.CodigoGeneracion}";
                entidad.FechaEmision = DateTime.Now;
                entidad.IdSucursal = 1;

                // 4. Decodificar documento original
                DocumentoCCFE docFactura = null;
                if (!string.IsNullOrWhiteSpace(docOriginal.DocumentoJSON))
                {
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    docFactura = JsonSerializer.Deserialize<DocumentoCCFE>(docOriginal.DocumentoJSON, options);
                }

                if (docFactura == null)
                    throw new Exception("El documento original no contiene datos válidos.");

                // 5. Construir NC
                // Se ha movido el método AsignarIdentificacion para que la lógica de generación del número de control sea la correcta
                await AsignarIdentificacion(documento, entidad);

                documento.DocumentoRelacionado = new List<DocumentoRelacionadoNC>
                {
                    new DocumentoRelacionadoNC
                    {
                        TipoDocumento = "03", // Factura
                        NumeroDocumento = docFactura.Identificacion.CodigoGeneracion,
                        FechaEmision = docFactura.Identificacion.FecEmi,
                        TipoGeneracion = 2

                    }
                };


                // Corregido: Se llama al método para asignar el emisor, que ya está implementado correctamente.
                await AsignarEmisor(documento);

                documento.Receptor = new ReceptorNC
                {
                    NIT = docFactura.Receptor.NIT,
                    Nrc = docFactura.Receptor.Nrc?.ToString(),
                    Nombre = docFactura.Receptor.Nombre,
                    NombreComercial = docFactura.Receptor.NombreComercial,
                    Direccion = new DireccionNC
                    {
                        Departamento = docFactura.Receptor.Direccion.Departamento,
                        Municipio = docFactura.Receptor.Direccion.Municipio,
                        Complemento = docFactura.Receptor.Direccion.Complemento
                    },
                    CodActividad = docFactura.Receptor.CodActividad?.ToString() ?? "",
                    DescActividad = docFactura.Receptor.DescActividad?.ToString() ?? "",
                    Telefono = docFactura.Receptor.Telefono,
                    Correo = docFactura.Receptor.Correo
                };
                if (docFactura.CuerpoDocumento == null)
                {
                    throw new Exception("docFactura.CuerpoDocumento es null");
                }

                int nullCount = docFactura.CuerpoDocumento.Count(c => c == null);
                if (nullCount > 0)
                {
                    throw new Exception($"Se encontraron {nullCount} elementos nulos en CuerpoDocumento");
                }

                documento.CuerpoDocumento = docFactura.CuerpoDocumento.Select((c, index) => new CuerpoDocumentoNC
                {
                    NumItem = index + 1,
                    TipoItem = 1, // Siempre 1 para bienes
                    NumeroDocumento = docOriginal.CodigoGeneracion, // del documento relacionado
                    Cantidad = Math.Round(c.Cantidad, 2),
                    UniMedida = c.UniMedida,
                    Descripcion = string.IsNullOrWhiteSpace(c.Descripcion) ? "Ajuste por devolución" : c.Descripcion,
                    PrecioUni = Math.Round(c.PrecioUni, 2),
                    MontoDescu = Math.Round(c.MontoDescu, 2),
                    VentaGravada = Math.Round(c.VentaGravada, 2),
                    VentaExenta = Math.Round(c.VentaExenta, 2),
                    VentaNoSuj = Math.Round(c.VentaNoSuj, 2),
                    Codigo = "00" ,
                    Tributos = new List<string> { "20" }
                }).ToList();


                // 6. Calcular el resumen y construir el objeto
                if (documento.CuerpoDocumento == null)
                    documento.CuerpoDocumento = new List<CuerpoDocumentoNC>();


                var moneda = new Moneda();
                decimal totalGravada = documento.CuerpoDocumento.Sum(c => c?.VentaGravada ?? 0);
                decimal totalExenta = documento.CuerpoDocumento.Sum(c => c?.VentaExenta ?? 0);
                decimal totalNoSujeta = documento.CuerpoDocumento.Sum(c => c?.VentaNoSuj ?? 0);
                decimal totalDescuento = documento.CuerpoDocumento.Sum(c => c?.MontoDescu ?? 0);

                // Tributo IVA 13%
                decimal totalIVA = Math.Round(totalGravada * 0.13m, 2);

                decimal subTotal = totalGravada + totalExenta + totalNoSujeta;
                decimal montoTotalOperacion = subTotal + totalIVA - totalDescuento;

                documento.Resumen = new ResumenNC
                {
                    TotalGravada = totalGravada,
                    TotalExenta = totalExenta,
                    TotalNoSuj = totalNoSujeta,
                    TotalDescu = totalDescuento,
                    SubTotal = subTotal,
                    SubTotalVentas = subTotal, // opcional
                    MontoTotalOperacion = montoTotalOperacion,
                    TotalLetras = moneda.Convertir(montoTotalOperacion.ToString(), true, "U.S. DOLARES"),
                    CondicionOperacion = 1,
                    Tributos = new List<TributoNC>
                    {
                        new TributoNC
                        {
                            Codigo = "20",
                            Descripcion = "Impuesto al Valor Agregado 13%",
                            Valor = totalIVA
                        }
                    }
                };


                // 7. Enviar al gobierno
                var enviado = await EnviarDTEAlGobierno(documento, entidad);

                // 8. Guardar registro en base
                if (enviado)
                {
                    entidad.TipoDte = "05";
                    idEntidad = await fEGOSVDataBL.CrearAsync(entidad);

                    //docOriginal.Estado = "CON_NC";
                    //docOriginal.Comentario = $"Documento asociado a Nota de Crédito #{entidad.Id}";
                    //await fEGOSVDataBL.ModificarAsync(docOriginal);
                }

                entidad.Id = idEntidad;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }

            return new GenerarNCResult { Documento = documento, Entidad = entidad };
        }
    }
}