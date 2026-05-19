using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica
{
    public interface IIdentificacionConfigBL
    {
        public Task<IdentificacionConfigDTO> ObtenerPorIdAsync(IdentificacionConfigDTO pIdentificacionConfigDTO);

    }
}
