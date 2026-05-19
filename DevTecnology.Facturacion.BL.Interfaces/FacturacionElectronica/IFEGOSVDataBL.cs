using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IFEGOSVDataBL
    {
        public Task<Int64> CrearAsync(FEGOSVDataMantDTO pFEGOSVDataMantDTO);
        public Task<int> ModificarAsync(FEGOSVDataMantDTO pFEGOSVDataMantDTO);
        public Task<int> EliminarAsync(FEGOSVDataMantDTO pFEGOSVDataMantDTO);
        public Task<FEGOSVDataMantDTO> ObtenerPorIdAsync(FEGOSVDataMantDTO pFEGOSVDataMantDTO);
        public Task<PaginacionOutputDTO<List<FEGOSVDataMantDTO>>> BuscarAsync(FEGOSVDataSearchDTO pFEGOSVDataSearchDTO);
        public Task<int> ObtenerCorrelativo(string tipoDTE,int IdSucursal);

        public Task<int> InvalidarAsync(FEGOSVDataInvalidacionMantDTO fEGOSVDataInvalidacionMantDTO);
        public Task<int> CrearContigenciaAsync(FEGOSVDataContigenciaMantDTO fEGOSVDataContigenciaMantDTO);
        public Task<FEGOSVDataContigenciaMantDTO> ObtenerContigenciaPorSelloRecibido(string sello);
        public Task<FEGOSVDataContigenciaMantDTO> ObtenerContigenciaPorId(long id);
        public Task<int> ActualizarDatosDespuesDeContigenciayObtenerSelloAsync(FEGOSVDataMantDTO s);
        public Task<FEGOSVDataMantDTO> ObtenerDTEPorIdAsync(FEGOSVDataMantDTO pFEGOSVDataMantDTO);

    }
}
