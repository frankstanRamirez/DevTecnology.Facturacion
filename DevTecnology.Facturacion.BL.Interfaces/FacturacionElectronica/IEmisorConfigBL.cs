using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica
{
    public interface IEmisorConfigBL
    {

        public Task<EmisorConfigDTO> ObtenerPorNITAsync(EmisorConfigDTO pEmisorConfigDTO);

    }
}
