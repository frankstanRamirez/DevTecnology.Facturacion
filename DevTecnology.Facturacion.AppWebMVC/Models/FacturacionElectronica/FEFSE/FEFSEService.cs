using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DocumentFormat.OpenXml.Spreadsheet;

namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE
{
	public class FEFSEService
	{
		readonly CacheService cacheService;
		readonly IFirmadorFESV firmadorFESV;
		readonly IGOFESV gOFESV;
		readonly IFEGOSVDataBL fEGOSVDataBL;   
        readonly ISujetoExcluidoBL sujetoExcluidoBL;
        readonly IClienteBL clienteBL;
        readonly UtilFacturaElectronica utilFacturaElectronica;
        readonly IEmisorConfigBL emisorConfigBL;
        readonly IConfiguration configuration;

        public FEFSEService(CacheService pCacheService,
             IEmisorConfigBL pEmisorConfigBL,
             IConfiguration pConfiguration,
             IFirmadorFESV pFirmadorFESV, IGOFESV pGOFESV, IClienteBL pClienteBL, UtilFacturaElectronica pUtilFacturaElectronica,
             IFEGOSVDataBL pFEGOSVData, ISujetoExcluidoBL pSujetoExcluidoBL)
		{
			cacheService = pCacheService;
			firmadorFESV = pFirmadorFESV;
			gOFESV = pGOFESV;
			fEGOSVDataBL = pFEGOSVData;
            sujetoExcluidoBL = pSujetoExcluidoBL;
            clienteBL = pClienteBL;
            utilFacturaElectronica = pUtilFacturaElectronica;
            emisorConfigBL = pEmisorConfigBL;
            configuration = pConfiguration;
        }
		public static decimal ValidateAndRound(decimal value, decimal minimum, decimal maximum, decimal multipleOf)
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
        public static void UpdateResumen(Documento documento) {
            decimal totalCompra = documento.CuerpoDocumento.Sum(s => s.Compra);
            totalCompra = ValidateAndRound(totalCompra, 0m, 100000000000m, 0.01m);
            decimal subTotal = totalCompra;
            decimal renta = 0m;
            if (documento.Resumen.IsRenta == 1)
            {
                renta = subTotal * 0.1m;
                renta = ValidateAndRound(renta, 0m, 100000000000m, 0.01m);
            }           
            decimal totalAPagar = subTotal - renta;
            totalAPagar = ValidateAndRound(totalAPagar, 0m, 100000000000m, 0.01m);
            // Actualizar datos del resumen
            documento.Resumen.TotalCompra = totalCompra;
            documento.Resumen.SubTotal = subTotal;
            documento.Resumen.ReteRenta = renta;
            documento.Resumen.TotalPagar = totalAPagar;
            documento.Resumen.IvaRete1 = 0;
            var moneda = new Moneda();
            documento.Resumen.TotalLetras= moneda.Convertir(totalAPagar.ToString(), true, "U.S. DOLARES");
        }
        private async Task AsignarIdentificacion(Documento documento, FEGOSVDataMantDTO fEGOSVDataMantDTO)
        {
            documento.Identificacion.TipoDte = "14";
            int numDTECorrelativo = await fEGOSVDataBL.ObtenerCorrelativo(documento.Identificacion.TipoDte, fEGOSVDataMantDTO.IdSucursal);
            documento.Identificacion.Version = 1;
            documento.Identificacion.Ambiente = gOFESV.ObtenerAmbiente();           
            documento.Identificacion.NumeroControl = "DTE-14-M001P001-" + numDTECorrelativo.ToString().PadLeft(15, '0');
            if (string.IsNullOrWhiteSpace(documento.Identificacion.CodigoGeneracion))
                documento.Identificacion.CodigoGeneracion = GenerarCodigoGeneracion();
            documento.Identificacion.TipoModelo = 1;
            documento.Identificacion.TipoOperacion = 1;
            documento.Identificacion.TipoContingencia = null;
            documento.Identificacion.MotivoContin = null;
            documento.Identificacion.FecEmi = new DateTime(fEGOSVDataMantDTO.FechaEmision.Year, fEGOSVDataMantDTO.FechaEmision.Month, fEGOSVDataMantDTO.FechaEmision.Day).ToString("yyyy-MM-dd");
            documento.Identificacion.HorEmi = fEGOSVDataMantDTO.FechaEmision.ToString("HH:mm:ss");
            documento.Identificacion.TipoMoneda = "USD";
        }
        private async Task AsignarSubjectoExcluido(Documento documento) {
            var subjectoExcluido = await sujetoExcluidoBL.ObtenerPorIdAsync(new SujetoExcluidoMantDTO { Id = documento.IdSubjectoExcluido });
            documento.SujetoExcluido = new SujetoExcluido
            {
                TipoDocumento = subjectoExcluido.IdTipoDocumento.ToString().PadLeft(2,'0'),
                NumDocumento = subjectoExcluido.NumDocumento,
                Nombre = subjectoExcluido.Nombre,
                CodActividad = subjectoExcluido.IdCodActividad.ToString().PadLeft(5, '0'),
                DescActividad = subjectoExcluido.DescActividad,
                Direccion = new Direccion
                {
                    Departamento = await utilFacturaElectronica.GetCodeDepartamento(subjectoExcluido.Departamento),
                    Municipio = await utilFacturaElectronica.GetCodeMunicipio(subjectoExcluido.Departamento,subjectoExcluido.Municipio),
                    Complemento = subjectoExcluido.Complemento
                },
                Telefono = subjectoExcluido.Telefono,
                Correo = subjectoExcluido.Correo
            };

        }
        private async Task AsignarEmisor(Documento documento)
        {
            var emisorConfig = await emisorConfigBL.ObtenerPorNITAsync(new EmisorConfigDTO { NIT = configuration["FE:Firmador:NIT"] });
            documento.Emisor = new Emisor(emisorConfig);
        }
        public async Task<FEGOSVDataMantDTO> GenerarFactura(Documento documento, int Suc) {
            var result = false;
            var entidad = new FEGOSVDataMantDTO();

            entidad.FechaEmision = documento.FechaEmision;
            entidad.IdSucursal = Suc;
            await AsignarIdentificacion(documento, entidad);
            await AsignarEmisor(documento);
            await AsignarSubjectoExcluido(documento);
            documento.Apendice = null;           

            var resultFirmador = await firmadorFESV.Firmar(documento);
            if (resultFirmador != null && resultFirmador.Status == "OK")
            {
                var documentoFirmado = resultFirmador.Documento;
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
                    else
                        throw new Exception("Error al obtener token desde la api del gobierno");
                }
                tokenAuth = cacheService.Get("tokenFE");
                if (tokenAuth != null && tokenAuth.Length > 0)
                {
                    var resultRecDTE = await gOFESV.RecepcionDTE(tokenAuth, new GOFERecepcionDTEInputDTO
                    {
                        Documento = documentoFirmado,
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
                        entidad.TipoDte = documento.Identificacion.TipoDte;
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
            {
                throw new Exception("Error al conectarse a la api de facturacion");
            }               
            if (result)
            {
                await fEGOSVDataBL.CrearAsync(entidad);
            }
            return entidad;
        }

	}
}
