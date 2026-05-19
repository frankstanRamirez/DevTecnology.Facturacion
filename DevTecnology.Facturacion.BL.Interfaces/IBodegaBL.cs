using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.BodegaDTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IBodegaBL
    {
        public Task<List<BodegaMantDTO>> ObtenerTodosAsync(BodegaBuscarDTO? bodegaBuscarDTO);
        public Task<List<BodegaMantDTO>> ObtenerBodegasPorProductoAsync(long idProducto,int? IdSucursal);
        public Task<BodegaMantDTO> ObtenerPorIdAsync(BodegaMantDTO pBodegaMantDTO);
        public Task<int> CrearAsync(BodegaMantDTO pBodegaMantDTO);
        public Task<int> ModificarAsync(BodegaMantDTO pBodegaMantDTO);
        public Task<(bool Success, string ErrorMessage)> EliminarAsync(BodegaMantDTO pBodegaMantDTO);
        public Task<PaginacionOutputDTO<List<BodegaMantDTO>>> BuscarAsync(BodegaBuscarDTO pBodegaBuscarDTO);
        Task<List<SucursalMantDTO>> ObtenerTodasSucursalesAsync();


    }
}
