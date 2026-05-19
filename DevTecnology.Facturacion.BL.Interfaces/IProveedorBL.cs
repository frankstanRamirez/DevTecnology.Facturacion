using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.ProveedorDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IProveedorBL
    {
        public Task<int> CrearAsync(ProveedorMantDTO pProveedor);
        public Task<int> ModificarAsync(ProveedorMantDTO pProveedor);
        public Task<int> EliminarAsync(ProveedorMantDTO pProveedor);
        public Task<ProveedorMantDTO> ObtenerPorIdAsync(ProveedorMantDTO pProveedor);
        public Task<PaginacionOutputDTO<List<ProveedorMantDTO>>> BuscarAsync(ProveedorBuscarDTO pProveedorBuscarDTO);
        public Task<ProveedorMantDTO> ObtenerPorNITAsync(ProveedorMantDTO pProveedor);
        public Task<List<ProveedorMantDTO>> ObtenerTodosAsync(ProveedorBuscarDTO pProveedorBuscarDTO);
        Task<int> ActivarAsync(ProveedorMantDTO pProveedorMantDTO);

    }
}
