using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica;
using DevTecnology.Facturacion.BL.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;

namespace DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica
{
    public interface ISujetoExcluidoBL
    {
        Task<int> CrearAsync(SujetoExcluidoMantDTO pSujetoExcluido);
        Task<int> ModificarAsync(SujetoExcluidoMantDTO pSujetoExcluido);
        Task<int> EliminarAsync(SujetoExcluidoMantDTO pSujetoExcluido);
        Task<SujetoExcluidoMantDTO> ObtenerPorIdAsync(SujetoExcluidoMantDTO pSujetoExcluido);
        Task<PaginacionOutputDTO<List<SujetoExcluidoMantDTO>>> BuscarAsync(SujetoExcluidoBuscarDTO pSujetoExcluido);
        Task<List<SujetoExcluidoMantDTO>> ObtenerTodosAsync();
       
        Task<string> ObtenerOInsertarDescripcionPorCodigoAsync(string codigoActividad);
    }
}
