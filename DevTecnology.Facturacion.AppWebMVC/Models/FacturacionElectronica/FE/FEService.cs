using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.CCFE;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FE;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE;
using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.Helper;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.EN.FEENs;
using DevTecnology.Facturacion.EN.VentaENs;
using Humanizer;
using System.Text.Json;
using static DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.CCFE.ResumenTributoDTO;
namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturaElectronica
{
    public class FEService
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
        public FEService(CacheService pCacheService,IVentaBL pVentaBL,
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
        public static decimal ValidateAndRound(decimal value,decimal minimum,decimal maximum,decimal multipleOf)
        {
            /*const decimal minimum = 0;
            const decimal maximum = 100000000000m;
            const decimal multipleOf = 0.00000001m;*/

            // Validar rango
            if (value < minimum || value >= maximum)
            {
                throw new ArgumentOutOfRangeException(nameof(value), $"ivaItem debe estar entre {minimum} y {maximum}.");
            }

            // Redondear al múltiplo más cercano
            decimal roundedValue = Math.Round(value / multipleOf) * multipleOf;

            // Verificar si es un múltiplo
            if (roundedValue % multipleOf != 0)
            {
                throw new InvalidOperationException("ivaItem debe ser un múltiplo de 0.00000001.");
            }

            return roundedValue; // Retorna el valor redondeado
        }
        public static string GenerarCodigoGeneracion()
        {
            // Genera un nuevo Guid y lo devuelve como string
            Guid nuevoGuid = Guid.NewGuid();
            return nuevoGuid.ToString().ToUpper();
        }
        private async Task AsignarIdentificacion(Documento documento, FEGOSVDataMantDTO fEGOSVDataMantDTO ) {
            string tipoDte = "01";
            int numDTECorrelativo = await fEGOSVDataBL.ObtenerCorrelativo(tipoDte, fEGOSVDataMantDTO.IdSucursal);
            documento.Identificacion = new Identificacion
            {
                Version = 1,
                Ambiente = gOFESV.ObtenerAmbiente(),
                TipoDte = tipoDte,
                NumeroControl = "DTE-01-M001P001-" + numDTECorrelativo.ToString().PadLeft(15, '0'),
                CodigoGeneracion = GenerarCodigoGeneracion(),
                TipoModelo = 1,
                TipoOperacion = 1,
                TipoContingencia = null,
                MotivoContin = null,
                FecEmi = new DateTime(fEGOSVDataMantDTO.FechaEmision.Year, fEGOSVDataMantDTO.FechaEmision.Month, fEGOSVDataMantDTO.FechaEmision.Day).ToString("yyyy-MM-dd"),
                HorEmi = fEGOSVDataMantDTO.FechaEmision.ToString("HH:mm:ss"),
                TipoMoneda = "USD"
            };
        }
        private async Task AsignarIdentificacionCCFE(DocumentoCCFE documento, FEGOSVDataMantDTO fEGOSVDataMantDTO)
        {
            string tipoDte = "03";
            int numDTECorrelativo = await fEGOSVDataBL.ObtenerCorrelativo(tipoDte, fEGOSVDataMantDTO.IdSucursal);
            documento.Identificacion = new IdentificacionCCFE
            {
                Version = 3,
                Ambiente = gOFESV.ObtenerAmbiente(),
                TipoDte = tipoDte,
                NumeroControl = "DTE-03-M001P001-" + numDTECorrelativo.ToString().PadLeft(15, '0'),
                CodigoGeneracion = GenerarCodigoGeneracion(),
                TipoModelo = 1,
                TipoOperacion = 1,
                TipoContingencia = null,
                MotivoContin = null,
                FecEmi = new DateTime(fEGOSVDataMantDTO.FechaEmision.Year, fEGOSVDataMantDTO.FechaEmision.Month, fEGOSVDataMantDTO.FechaEmision.Day).ToString("yyyy-MM-dd"),
                HorEmi = fEGOSVDataMantDTO.FechaEmision.ToString("HH:mm:ss"),
                TipoMoneda = "USD"
            };
        }
        private async Task AsignarEmisor(Documento documento) {
            var emisorConfig = await emisorConfigBL.ObtenerPorNITAsync(new EmisorConfigDTO { NIT = configuration["FE:Firmador:NIT"] });
            documento.Emisor = new Emisor(emisorConfig);            
        }
        private async Task AsignarEmisorCFFE(DocumentoCCFE documento)
        {
            var emisorConfig = await emisorConfigBL.ObtenerPorNITAsync(new EmisorConfigDTO { NIT = configuration["FE:Firmador:NIT"] });
            documento.Emisor = new EmisorCCFE(emisorConfig);
        }
        public async Task<bool> EnviarDTEAlGobierno(Documento documento,FEGOSVDataMantDTO entidad) {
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
                        var errorJson = resultRecDTE?.Result;
                        var mensaje = DTEErrorHelper.ObtenerMensajeError(errorJson);
                        throw new Exception(mensaje);
                    }


                }
                else
                    throw new Exception("Error al obtener token desde la api del gobierno");
            }
            else
                throw new Exception("Error al conectarse a la api de facturacion");
           
            return result;
        }
        public async Task<bool> EnviarDTECCFEAlGobierno(DocumentoCCFE documento, FEGOSVDataMantDTO entidad)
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


        /// <summary>
        /// Generates an Electronic Tax Document (DTE) from a sales record.
        /// </summary>
        /// <param name="generarFacturaVentaDTE">DTO containing the ID of the sale and optional emission date/contingency flag.</param>
        /// <returns>A FEGOSVDataMantDTO object representing the generated DTE record.</returns>
        /// <exception cref="Exception">Thrown if the sale has already been invoiced.</exception>
        public async Task<FEGOSVDataMantDTO> GenerarFacturarFromVenta(GenerarFacturaVentaDTE generarFacturaVentaDTE)
        {
            var result = false;
            var entidad = new FEGOSVDataMantDTO();
            Int64 idEntidad = 0;
            try
            {
                var venta = await ventaBL.ObtenerVentaPorIdParaFE(generarFacturaVentaDTE.IdVenta);
                if (venta == null)
                {
                    throw new Exception("VALIDACION: Venta no encontrada.");
                }
                var facturaExiste = await fEGOSVDataBL.BuscarAsync(new FEGOSVDataSearchDTO { IdRow_Equal = venta.Id, Tabla_Equal = "ventas", Invalidacion_Equal = 1 });
                if (facturaExiste != null && facturaExiste.Data != null && facturaExiste.Data.Count > 0)
                {
                    var firstFactura = facturaExiste.Data.FirstOrDefault();
                    if (firstFactura.IdRow == venta.Id && firstFactura.Tabla == "ventas")
                    {
                        throw new Exception("VALIDACION: La venta ya fue facturada.");
                    }
                }

                // 3. Asignar datos generales del DTE
                entidad.IdRow = venta.Id;
                entidad.Tabla = "ventas";
                entidad.Comentario = "#Venta: " + venta.Correlativo;

                var cliente = venta.Cliente;
                entidad.Comentario += " Cliente: " + cliente.Nombre + " " + cliente.Apellido;

                var direccion = new ClienteDireccionMantDTO();
                var telefono = new ClienteTelefonoMantDTO();

                if (cliente.Telefono != null && cliente.Telefono.Count > 0)
                    telefono = cliente.Telefono.FirstOrDefault();
                if (cliente.ClienteDireccion != null && cliente.ClienteDireccion.Count > 0)
                    direccion = cliente.ClienteDireccion.FirstOrDefault();

                var fechaVenta = venta.FechaVenta;
                string duiReceptor = null;
                if (!string.IsNullOrEmpty(cliente.DUI))
                {
                    if (!cliente.DUI.Contains("-"))
                    {
                        duiReceptor = cliente.DUI.Insert(8, "-");
                    }
                    else if (cliente.DUI.Length == 10) // DUI should be 10 characters with hyphen (e.g., 12345678-9)
                    {
                        duiReceptor = cliente.DUI;
                    }
                }

                entidad.FechaEmision = fechaVenta;
                if (generarFacturaVentaDTE.FechaEmisionAlternativa != null && generarFacturaVentaDTE.FechaEmisionAlternativa.Value.Year > 1000)
                    entidad.FechaEmision = generarFacturaVentaDTE.FechaEmisionAlternativa.Value;

                var documento = new Documento();
                entidad.IdSucursal = venta.IdSucursal;
                await AsignarIdentificacion(documento, entidad);
                entidad.TipoDte = documento.Identificacion.TipoDte;
                documento.DocumentoRelacionado = null;
                await AsignarEmisor(documento);

                documento.Receptor = new Receptor
                {
                    Direccion = new Direccion
                    {
                        Departamento = await utilFacturaElectronica.GetCodeDepartamento(cliente.Departamento),
                        Municipio = await utilFacturaElectronica.GetCodeMunicipio(cliente.Departamento, cliente.Domicilio),
                        Complemento = direccion.Direccion
                    },
                    TipoDocumento = duiReceptor != null ? "13" : null, // 13 for DUI in El Salvador
                    NumDocumento = duiReceptor,
                    Nrc = null, // Set if the client has an NRC
                    Nombre = cliente?.Apellido + "," + cliente?.Nombre + " " + cliente?.NombreComercial,
                    CodActividad = null, // Set if you have an activity code for the client
                    DescActividad = null, // Set if you have an activity description for the client
                    Telefono = telefono.Telefono,
                    Correo = cliente.Email
                };
                documento.OtrosDocumentos = null;
                documento.VentaTercero = null;

                // 4. Llenar el CuerpoDocumento con los detalles de la venta
                documento.CuerpoDocumento = new List<CuerpoDocumento>();
                int itemNum = 1;
                foreach (var detalle in venta.DetalleVentas)
                {
                   
                    documento.CuerpoDocumento.Add(new CuerpoDocumento
                    {
                        NumItem = itemNum++,
                        TipoItem = 1, // 1 for Bienes, 2 for Servicios (adjust as needed based on your product/service)
                        NumeroDocumento = null,
                        CodTributo = null,
                        Descripcion = detalle.Descripcion,
                        Cantidad = ValidateAndRound(detalle.Cantidad, 0m, 100000000000m, 0.00000001m),
                        UniMedida = detalle.IdUniMedida, // Assuming "Unit" as a common unit of measure (check DTE catalog for appropriate code)
                        PrecioUni = ValidateAndRound(detalle.PrecioUnitario, 0m, 100000000000m, 0.00000001m),
                        MontoDescu = 0.0m, // Apply discounts if applicable
                        VentaNoSuj = ValidateAndRound(detalle.VentaNoSujeta, 0m, 100000000000m, 0.00000001m),
                        VentaExenta = ValidateAndRound(detalle.VentaExenta, 0m, 100000000000m, 0.00000001m),
                        VentaGravada = ValidateAndRound(detalle.VentaGravada, 0m, 100000000000m, 0.00000001m),
                        Tributos = null, // Use if specific taxes apply
                        Psv = 0.0m, // If PSV (Percepción de Servicios) applies
                        NoGravado = 0.0m, // If non-taxable income (other than no-subject)
                        IvaItem = ValidateAndRound(detalle.IvaItem, 0m, 100000000000m, 0.00000001m),
                        Codigo = null // Product code if available
                    });
                }

                // 5. Calcular totales para el Resumen
                decimal totalNoSuj = ValidateAndRound(documento.CuerpoDocumento.Sum(s => s.VentaNoSuj), 0m, 100000000000m, 0.01m);
                decimal totalExenta = ValidateAndRound(documento.CuerpoDocumento.Sum(s => s.VentaExenta), 0m, 100000000000m, 0.01m);
                decimal totalGravada = ValidateAndRound(documento.CuerpoDocumento.Sum(s => s.VentaGravada), 0m, 100000000000m, 0.01m);
                decimal subTotalVentas = ValidateAndRound(totalNoSuj + totalExenta + totalGravada, 0m, 100000000000m, 0.01m);
                decimal totalIVA = ValidateAndRound(documento.CuerpoDocumento.Sum(s => s.IvaItem), 0m, 100000000000m, 0.01m);
                decimal montoTotalOperacion = subTotalVentas; // Assuming no discounts for simplicity here

                var moneda = new Moneda();
                documento.Resumen = new Resumen
                {
                    TotalNoSuj = totalNoSuj,
                    TotalExenta = totalExenta,
                    TotalGravada = totalGravada,
                    SubTotalVentas = subTotalVentas,
                    DescuNoSuj = 0.0m, // Populate if discounts are applied
                    DescuExenta = 0.0m,
                    DescuGravada = 0.0m,
                    TotalDescu = 0.0m,
                    PorcentajeDescuento = 0.0m,
                    Tributos = null,
                    SubTotal = subTotalVentas, // SubTotal should be sum of VentaNoSuj + VentaExenta + VentaGravada after discounts
                    IvaRete1 = 0.0m, // If IVA withholding applies
                    ReteRenta = 0.0m, // If income tax withholding applies
                    MontoTotalOperacion = montoTotalOperacion,
                    TotalNoGravado = 0.0m, // Sum of items that are neither subject to nor exempt from tax (e.g., external income)
                    TotalPagar = montoTotalOperacion,
                    TotalLetras = moneda.Convertir(montoTotalOperacion.ToString(), true, "U.S. DOLARES"),
                    TotalIva = totalIVA,
                    SaldoFavor = 0.0m, // If there's a balance in favor of the client
                    CondicionOperacion = 1, // 1 for contado (cash), 2 for crédito (credit), 3 for other (check DTE spec)
                    Pagos = null, // Details of payments if applicable
                    NumPagoElectronico = null // If paid electronically
                };

                // 6. Asignar Extension y Apendice
                documento.Extension = new Extension
                {
                    NombEntrega = null,
                    DocuEntrega = null,
                    NombRecibe = null,
                    DocuRecibe = null,
                    Observaciones = null,
                    PlacaVehiculo = null
                };
                documento.Apendice = null;

                // 7. Enviar DTE o guardar para contingencia
                if (generarFacturaVentaDTE.IsContigencia == false)
                    result = await EnviarDTEAlGobierno(documento, entidad);
                else
                {
                    entidad.Contigencia = 2; // 2 (transmission by contingency)
                    result = true;
                    documento.Identificacion.TipoOperacion = 2; // 2 (transmission by contingency)
                    documento.Identificacion.TipoModelo = 2; // “2 modelo de facturación Diferido”
                    var options = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        WriteIndented = true // For readable format
                    };
                    entidad.DocumentoJSON = JsonSerializer.Serialize(documento, options);
                    entidad.CodigoGeneracion = documento.Identificacion.CodigoGeneracion;
                    entidad.Estado = "EN CONTIGENCIA";
                }

                // 8. Guardar el registro del DTE
                if (result)
                {
                   idEntidad =   await fEGOSVDataBL.CrearAsync(entidad);
                }

            }
            catch (Exception ex)
            {
                // Imprime la excepción real
                Console.WriteLine(ex);
                throw;
            }



            // 2. Verificar si la venta ya fue facturada
            entidad.Id = idEntidad;
            return entidad;
        }
        public async Task<FEGOSVDataMantDTO> GenerarFacturaFromVentaCCFE(GenerarFacturaVentaDTE generarFacturaVentaDTE)
        {
            var entidad = new FEGOSVDataMantDTO();
            Int64 idEntidad = 0;
            bool result = false;

            try
            {
                var venta = await ventaBL.ObtenerVentaPorIdParaFE(generarFacturaVentaDTE.IdVenta);
                if (venta == null)
                    throw new Exception("VALIDACIÓN: Venta no encontrada.");

                var facturaExiste = await fEGOSVDataBL.BuscarAsync(new FEGOSVDataSearchDTO
                {
                    IdRow_Equal = venta.Id,
                    Tabla_Equal = "ventas",
                    Invalidacion_Equal = 1
                });

                if (facturaExiste?.Data?.Any(f => f.IdRow == venta.Id && f.Tabla == "ventas") == true)
                    throw new Exception("VALIDACIÓN: La venta ya fue facturada.");

                var cliente = venta.Cliente;

                // Validaciones específicas para CCFE
                if (string.IsNullOrEmpty(cliente.NIT) || string.IsNullOrEmpty(cliente.NRC))
                    throw new Exception("VALIDACIÓN: El cliente debe tener NIT y NRC para emitir CCFE.");

                // Datos base
                entidad.IdRow = venta.Id;
                entidad.Tabla = "ventas";
                entidad.Comentario = $"#Venta: {venta.Correlativo} Cliente: {cliente.Nombre} {cliente.Apellido}";
                entidad.FechaEmision = generarFacturaVentaDTE.FechaEmisionAlternativa?.Year > 1000
                    ? generarFacturaVentaDTE.FechaEmisionAlternativa.Value
                    : venta.FechaVenta;

                var direccion = cliente.ClienteDireccion?.FirstOrDefault();
                var telefono = cliente.Telefono?.FirstOrDefault();

                var documento = new DocumentoCCFE();
                entidad.IdSucursal = venta.IdSucursal;
                entidad.TipoDte = "03"; // CCFE

                await AsignarIdentificacionCCFE(documento, entidad);
                documento.Identificacion.TipoDte = "03"; // CCFE
                documento.DocumentoRelacionado = null;
                await AsignarEmisorCFFE(documento);

                documento.Receptor = new ReceptorCCFE
                {
                    NIT = cliente.NIT,
                    Nrc = cliente.NRC,
                    NombreComercial = cliente.NombreComercial ?? $"{cliente.Nombre} {cliente.Apellido}",
                    Nombre = cliente.NombreComercial,
                    Correo = cliente.Email,
                    Telefono = telefono?.Telefono,
                    CodActividad = cliente.IdCodActividad.ToString(),
                    DescActividad = cliente.DescActividad,
                    Direccion = new DireccionCCFE
                    {
                        Departamento = await utilFacturaElectronica.GetCodeDepartamento(cliente.Departamento),
                        Municipio = await utilFacturaElectronica.GetCodeMunicipio(cliente.Departamento, cliente.Domicilio),
                        Complemento = direccion?.Direccion
                    }

                };

                documento.CuerpoDocumento = new List<CuerpoDocumentoCCFE>();
                int itemNum = 1;

                foreach (var detalle in venta.DetalleVentas)
                {
                    var precioSinIva = detalle.PrecioUnitario; // ya viene sin IVA
                    var ventaGravada = Math.Round(precioSinIva * detalle.Cantidad, 4, MidpointRounding.AwayFromZero);

                    documento.CuerpoDocumento.Add(new CuerpoDocumentoCCFE
                    {
                        NumItem = itemNum++,
                        TipoItem = 1,
                        Descripcion = detalle.Descripcion,
                        Cantidad = ValidateAndRound(detalle.Cantidad, 0m, 100000000000m, 0.00000001m),
                        UniMedida = detalle.IdUniMedida,
                        PrecioUni = ValidateAndRound(precioSinIva, 0m, 100000000000m, 0.00000001m),
                        MontoDescu = 0.0m,
                        VentaNoSuj = ValidateAndRound(detalle.VentaNoSujeta, 0m, 100000000000m, 0.00000001m),
                        VentaExenta = ValidateAndRound(detalle.VentaExenta, 0m, 100000000000m, 0.00000001m),
                        VentaGravada = ValidateAndRound(ventaGravada, 0m, 100000000000m, 0.00000001m),
                        Tributos = new List<string> { "20" }, // IVA 13%
                    });
                }

                decimal totNoSuj = ValidateAndRound(documento.CuerpoDocumento.Sum(x => x.VentaNoSuj), 0m, 100000000000m, 0.01m);
                decimal totExenta = ValidateAndRound(documento.CuerpoDocumento.Sum(s => s.VentaExenta), 0m, 100000000000m, 0.01m);
                decimal totGravada = ValidateAndRound(documento.CuerpoDocumento.Sum(s => s.VentaGravada), 0m, 100000000000m, 0.01m);
                decimal subVentas = totNoSuj + totExenta + totGravada;
                //decimal totalIVA = Math.Round(totGravada * 0.13m, 2);
                decimal totalIVA = ValidateAndRound(venta.TotalIVA, 0m, 100000000000m, 0.01m);


                var moneda = new Moneda();
                var resumen = new ResumenCCFE
                {
                    TotalNoSuj = totNoSuj,
                    TotalExenta = totExenta,
                    TotalGravada = totGravada,
                    SubTotalVentas = subVentas,
                    TotalDescu = 0,
                    PorcentajeDescuento = 0,
                    SubTotal = subVentas,
                    IvaRete1 = 0,
                    ReteRenta = 0,
                    IvaPerci1 = 0,          
                    MontoTotalOperacion = venta.MontoTotalOperacion,
                    TotalNoGravado = 0,
                    TotalPagar = venta.MontoTotalOperacion,
                    TotalLetras = new Moneda().Convertir(venta.MontoTotalOperacion.ToString(), true, "U.S. DOLARES"),
                    SaldoFavor = 0,
                    CondicionOperacion = venta.CondicionOperacion,   // 1 contado, 2 crédito
                    Tributos = new List<ResumenTributoDTO>{
                        new ResumenTributoDTO{ Codigo="20", Descripcion="IVA 13 %", Valor = totalIVA }
                    }
                };
                if (venta.CondicionOperacion == 2)
                {
                    resumen.Pagos = new List<PagoDTO>{
                       new PagoDTO{
                            Codigo   = venta.UnidadPlazoCredito,  // catálogo 01‑06
                            MontoPago= subVentas,
                            Plazo    = venta.PlazoCredito,
                            Periodo  = 1
                       }
                    };
                }
                documento.Resumen = resumen;
                documento.Extension = new ExtensionCCFE();
                documento.Apendice = null;

                if (!generarFacturaVentaDTE.IsContigencia)
                {
                    result = await EnviarDTECCFEAlGobierno(documento, entidad);
                }
                else
                {
                    entidad.Contigencia = 2;
                    result = true;
                    documento.Identificacion.TipoOperacion = 2;
                    documento.Identificacion.TipoModelo = 2;
                    var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true };
                    entidad.DocumentoJSON = JsonSerializer.Serialize(documento, options);
                    entidad.CodigoGeneracion = documento.Identificacion.CodigoGeneracion;
                    entidad.Estado = "EN CONTIGENCIA";
                }

                if (result)
                    idEntidad = await fEGOSVDataBL.CrearAsync(entidad);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }

            entidad.Id = idEntidad;
            return entidad;
        }

      
        /// <summary>
        /// Calcula la base imponible (subtotal sin IVA) y el IVA de un item.
        /// Si el tipo es gravado, desglosa el IVA del total.
        /// Si es exento o no sujeto, solo devuelve el subtotal y 0 IVA.
        /// </summary>
        /// <param name="cantidad">Cantidad del producto</param>
        /// <param name="precioUnitario">Precio unitario del producto</param>
        /// <param name="tipoImpuesto">1 = Gravado con IVA incluido, 2 = Exento, 3 = No sujeto</param>
        /// <param name="porcentajeIVA">Porcentaje de IVA, por defecto 13%</param>
        /// <returns>Tuple con SubTotal base imponible y IvaItem</returns>
        public (decimal SubTotal, decimal IvaItem) CalcularBaseEIVA(decimal cantidad, decimal precioUnitario, int tipoImpuesto, decimal porcentajeIVA = 0.13m)
        {
            decimal subtotalBruto = cantidad * precioUnitario;
            decimal baseImponible = 0m;
            decimal ivaItem = 0m;

            switch (tipoImpuesto)
            {
                case 1: // Gravado con IVA incluido
                        // Fórmula general: Base = Total / (1 + IVA)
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


    }
}

/*
 Respaldo informacion de emisor
 documento.Emisor = new Emisor
            {
                Nit = "03181007241017",
                Nrc = "3511571",
                Nombre = "FONDOS DIVERSIFICADOS, SOCIEDAD ANONIMA DE CAPITAL VARIABLE",
                CodActividad = "64922",
                DescActividad = "Tipos de crédito ncp",
                NombreComercial = "FONDII S.A DE C.V",
                TipoEstablecimiento = "02",
                Direccion = new Direccion
                {
                    Departamento = "03",
                    Municipio = "15",
                    Complemento = "BOULEVAR LAS PALMERAS PLAZA COMERCIAL EL ARCO LOCAL #10, EL SALVADOR, C.A."
                },
                Telefono = "77476857",
                Correo = "fondosdiversificados@gmail.com",
                CodEstableMH = null,
                CodEstable = null,
                CodPuntoVentaMH = null,
                CodPuntoVenta = null
            };
 
 
 */