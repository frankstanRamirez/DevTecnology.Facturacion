using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface ITurnosCajaBL
    {
        Task<TurnoCajaMantDTO> AbrirTurnoAsync(TurnoCajaMantDTO turno);
        Task<TurnoCajaMantDTO> CerrarTurnoAsync(TurnoCajaMantDTO turno);
        Task<List<TurnoCajaMantDTO>> ObtenerTurnosPorCajaAsync(int idCaja);
        Task<TurnoCajaMantDTO> ObtenerTurnoPorIdAsync(long idTurno);
        Task<List<TurnoCajaMantDTO>> ObtenerTurnosPorSucursalAsync(int idSucursal);
        Task<decimal> ObtenerTotalVentasDelTurnoAsync(long idTurnoCaja);
        Task<TurnoCajaMantDTO> RevisarTurnoAsync(TurnoCajaMantDTO turno);
        Task<long> RegistrarArqueoParcialAsync(ArqueoCajaDTO arqueoDTO);
        Task<PaginacionOutputDTO<List<TurnoCajaMantDTO>>> BuscarAsync(TurnoCajaBuscarDTO pTurnoBuscarDTO);
        Task<List<ArqueoCajaDTO>> ObtenerArqueosPorTurnoAsync(long idTurno);
        Task<ArqueoCajaDTO> ObtenerArqueoPorIdAsync(long idArqueo);
    }
}
