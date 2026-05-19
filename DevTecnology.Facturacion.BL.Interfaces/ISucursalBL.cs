using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.BL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface ISucursalBL
    {
        public Task<List<SucursalMantDTO>> ObtenerSucursalesPorUsuarioAsync(int idUsuario);
        public  Task<SucursalMantDTO?> ObtenerPorIdAsync(int? id);
        public Task<List<SucursalMantDTO>> ObtenerTodosAsync();
        public Task<int> CrearAsync(SucursalMantDTO pSucursalMantDTO);
        public Task<int> ModificarAsync(SucursalMantDTO pSucursalMantDTO);
        public Task<PaginacionOutputDTO<List<SucursalMantDTO>>> BuscarAsync(SucursalBuscarDTO pSucursalBuscarDTO);

    }
}
