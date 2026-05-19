using DevTecnology.Facturacion.BL.DTOs.BodegaDTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface ITrasladoBodegaBL
    {
        Task<List<TrasladoBodegaMantDTO>> ObtenerTodosAsync(int? idBodegaOrigen = null, int? idBodegaDestino = null);
        Task<TrasladoBodegaMantDTO> ObtenerPorIdAsync(int idTraslado);
        Task<int> CrearAsync(TrasladoBodegaMantDTO trasladoBodegaMantDTO);
        Task<int> ModificarAsync(TrasladoBodegaMantDTO trasladoBodegaMantDTO);
        Task<(bool Success, string ErrorMessage)> EliminarAsync(int idTraslado);
    }
}
