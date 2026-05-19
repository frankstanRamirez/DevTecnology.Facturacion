using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using refFEFSE = DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE;

namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.Contigencias
{
    public class ContigenciaService
    {
        readonly CacheService cacheService;
        readonly IFirmadorFESV firmadorFESV;
        readonly IGOFESV gOFESV;
        readonly IFEGOSVDataBL fEGOSVDataBL;
        readonly IEmisorConfigBL emisorConfigBL;
        readonly IConfiguration configuration;
        public ContigenciaService(CacheService pCacheService, IFirmadorFESV pFirmadorFESV,
            IEmisorConfigBL pEmisorConfigBL, IFEGOSVDataBL pFEGOSVDataBL, IConfiguration pConfiguration,
            IGOFESV pGOFESV)
        {
            cacheService = pCacheService;
            firmadorFESV = pFirmadorFESV;
            gOFESV = pGOFESV;
            fEGOSVDataBL = pFEGOSVDataBL;
            emisorConfigBL = pEmisorConfigBL;
            configuration = pConfiguration;
        }
        private void AsignarIdentificacion(ReporteContingencia reporteContingencia,FEGOSVDataContigenciaMantDTO fEGOSVDataContigenciaMantDTO)
        {
            if (reporteContingencia.Identificacion == null)
            {
                reporteContingencia.Identificacion = new Identificacion
                {
                    CodigoGeneracion = refFEFSE.FEFSEService.GenerarCodigoGeneracion()
                };
            }
            DateTime fechaActual = DateTime.Now.ConvertSV();
            reporteContingencia.Identificacion.Version = 3;
            reporteContingencia.Identificacion.Ambiente = gOFESV.ObtenerAmbiente();
            reporteContingencia.Identificacion.FTransmision = new DateTime(fechaActual.Year, fechaActual.Month, fechaActual.Day).ToString("yyyy-MM-dd");
            reporteContingencia.Identificacion.HTransmision = fechaActual.ToString("HH:mm:ss");
            fEGOSVDataContigenciaMantDTO.FechaEmision = fechaActual;
        }
        private async Task AsignarEmisor(ReporteContingencia reporteContingencia)
        {
            // NombreResponsable, TipoDocResponsable, NumeroDocResponsable Estos campos no los tiene emisor  config enviarlos manualmente
            var emisorConfig = await emisorConfigBL.ObtenerPorNITAsync(new EmisorConfigDTO { NIT = configuration["FE:Firmador:NIT"] });            
            reporteContingencia.Emisor.AsignarInfoConfig(emisorConfig);
        }
        private void UpdateMotivo(ReporteContingencia reporteContingencia) {
            var fI = reporteContingencia.Motivo.FechaInicio;
            var fF = reporteContingencia.Motivo.FechaFin;
            reporteContingencia.Motivo.FInicio= new DateTime(fI.Year, fI.Month, fI.Day).ToString("yyyy-MM-dd");
            reporteContingencia.Motivo.HInicio = fI.ToString("HH:mm:ss");
            reporteContingencia.Motivo.FFin = new DateTime(fF.Year, fF.Month, fF.Day).ToString("yyyy-MM-dd");
            reporteContingencia.Motivo.HFin = fF.ToString("HH:mm:ss");
        }
        private void AddFEGOSVDatas(FEGOSVDataContigenciaMantDTO entidad,ReporteContingencia reporteContingencia)
        {
            entidad.Facturas = new List<FEGOSVDataMantDTO>();
            foreach(var item in reporteContingencia.DetalleDTE)
            {
                entidad.Facturas.Add(new FEGOSVDataMantDTO { Id = item.IdFactura });
            }
        }
        public async Task<FEGOSVDataContigenciaMantDTO> GenerarEventoContigencia(ReporteContingencia reporteContingencia) {
            var result = false;
            FEGOSVDataContigenciaMantDTO entidad = new FEGOSVDataContigenciaMantDTO();
            AsignarIdentificacion(reporteContingencia, entidad);
            await AsignarEmisor(reporteContingencia);
            UpdateMotivo(reporteContingencia);
            AddFEGOSVDatas(entidad, reporteContingencia);
            var resultFirmador = await firmadorFESV.Firmar(reporteContingencia);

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
                }
                tokenAuth = cacheService.Get("tokenFE");
                if (tokenAuth != null && tokenAuth.Length > 0)
                {
                    var resultRecDTE = await gOFESV.EnviarEventoContigencia(tokenAuth, new GOFEContigenciaDTEInputDTO
                    {
                        Documento = documentoFirmado,
                        Nit = reporteContingencia.Emisor.Nit,                        
                    });
                    if (resultRecDTE != null && resultRecDTE.Estado == "RECIBIDO" &&
                         resultRecDTE.SelloRecibido != null && resultRecDTE.SelloRecibido.Length > 0)
                    {
                       entidad.SelloRecibido = resultRecDTE.SelloRecibido;
                       entidad.RespuestaAPIGobJSON = resultRecDTE.Result;
                       entidad.Estado = resultRecDTE.Estado;                     
                       entidad.FhProcesamiento = resultRecDTE.FechaHora;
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
                await fEGOSVDataBL.CrearContigenciaAsync(entidad);
            }          
            return entidad;
        }
    }
}
