using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface ICajaBL
    {
        Task<List<CajaMantDTO>> ObtenerCajasAsync(CajaBuscarDTO pcajaBucarDTO);
        Task<int> CrearCajaAsync(CajaMantDTO pCajaMantDTO);
        Task<int> ModificarCajaAsycn(CajaMantDTO pCajaMantDTO);
        public Task<PaginacionOutputDTO<List<CajaMantDTO>>> BuscarAsync(CajaBuscarDTO pCajaBuscarDTO);
        Task<CajaMantDTO> ObtenerCajaPorIdAsync(CajaMantDTO pCajaMantDTO);
        Task<List<CajaMantDTO>> ObtenerCajasPorSucursalAsync(int idSucursal);
    }
}
