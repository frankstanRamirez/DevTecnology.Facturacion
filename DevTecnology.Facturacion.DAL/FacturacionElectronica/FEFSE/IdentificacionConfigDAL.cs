using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.DAL.FacturacionElectronica.FEFSE
{
    public class IdentificacionConfigDAL : IIdentificacionConfigBL
    {
        readonly ASCOBRADbContext dbContext;
        public IdentificacionConfigDAL(ASCOBRADbContext context) => dbContext = context;

        public async Task<IdentificacionConfigDTO> ObtenerPorIdAsync(IdentificacionConfigDTO pIdentificacionConfigDTO)
        {
            var identificacion = await dbContext.IdentificacionConfig.FirstOrDefaultAsync(s => s.Id == pIdentificacionConfigDTO.Id);
            if (identificacion != null && identificacion.Id != null)
            {

                return new IdentificacionConfigDTO
                {
                    Id = identificacion.Id,
                    Ambiente = identificacion.Ambiente,
                    TipoDte = identificacion.TipoDte,
                    TipoModelo = identificacion.TipoModelo,
                    TipoOperacion = identificacion.TipoOperacion,
                    TipoMoneda = identificacion.TipoMoneda
                };
            }
            else
                return new IdentificacionConfigDTO();
        }
    }
}
