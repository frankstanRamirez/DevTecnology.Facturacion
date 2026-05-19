using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IAjusteBL
    {
        Task<List<InventarioAjusteDTO>> ObtenerTodosAsync(AjusteBuscarDTO ajusteBuscarDTO);
        Task<InventarioAjusteDTO> ObtenerPorIdAsync(int idAjuste);
        public Task<PaginacionOutputDTO<List<InventarioAjusteDTO>>> BuscarAsync(AjusteBuscarDTO pProveedorBuscarDTO);
    }
}
