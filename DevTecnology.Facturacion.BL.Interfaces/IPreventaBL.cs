using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.PreventaDTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IPreventaBL
    {
        Task<long> GuardarPreventaAsync(PreventaMantDTO preventaDto);
        Task<PaginacionOutputDTO<List<PreventaMantDTO>>> BuscarAsync(PreventaBuscarDTO buscarDto);
        Task<PreventaMantDTO> ObtenerPreventaPorIdAsync(long id);
        Task<long> ConvertirAVentaAsync(long idPreventa, int idUsuario, int idSucursal);
        Task CambiarEstadoAsync(long idPreventa, byte nuevoEstado);
    }
}
