using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IFEBL
    {
        public Task<int> CrearAsync(FEMantDTO pFE);
        public Task<PaginacionOutputDTO<List<FEMantDTO>>> BuscarAsync(FEBuscarDTO pFE);
    }
}
