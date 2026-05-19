using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IArqueoCajaBL
    {
        public Task<List<ArqueoCajaDTO>> ObtenerTodosAsync(ArqueoCajaBuscarDTO pArqueoBuscarDTO);

        public Task<PaginacionOutputDTO<List<ArqueoCajaDTO>>> BuscarAsync(ArqueoCajaBuscarDTO pArqueoBuscarDTO);
    }
}
