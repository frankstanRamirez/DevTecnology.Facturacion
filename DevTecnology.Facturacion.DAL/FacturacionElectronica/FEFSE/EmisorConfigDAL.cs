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
    public class EmisorConfigDAL:IEmisorConfigBL
    {
        readonly ASCOBRADbContext dbContext;
        public EmisorConfigDAL(ASCOBRADbContext context) => dbContext = context;

        public async Task<EmisorConfigDTO> ObtenerPorNITAsync(EmisorConfigDTO pEmisorConfigDTO)
        {
            var emisor = await dbContext.EmisorConfig.FirstOrDefaultAsync(s => s.Nit == pEmisorConfigDTO.NIT);
            if (emisor != null && emisor.Nit != null)
            {

                return new EmisorConfigDTO
                {
                    Id = emisor.Id,
                    NIT = emisor.Nit,
                    NRC = emisor.Nrc,
                    CodActividad = emisor.CodActividad,
                    DescActividad = emisor.DescActividad,
                    TipoEstablecimiento = emisor.TipoEstablecimiento,
                    NombreComercial = emisor.NombreComercial,
                    CodEstable = emisor.CodEstableMH,
                    CodEstableMH = emisor.CodEstableMH,
                    Departamento = emisor.Departamento,
                    Municipio = emisor.Municipio,
                    Complemento = emisor.Complemento,
                    Telefono = emisor.Telefono,
                    Correo = emisor.Correo,
                    Nombre = emisor.Nombre,
                    CodPuntoVenta = emisor.CodPuntoVenta,
                    CodPuntoVentaMH = emisor.CodPuntoVentaMH
                };
            }
            else
                return new EmisorConfigDTO();
        }

    }
}
