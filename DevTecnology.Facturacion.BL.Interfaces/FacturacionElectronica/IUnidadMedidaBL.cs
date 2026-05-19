using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica
{
    public interface IUnidadMedidaBL
    {
        public Task<List<UnidadMedidaMantDTO>> ObtenerTodosAsync();

    }
}
