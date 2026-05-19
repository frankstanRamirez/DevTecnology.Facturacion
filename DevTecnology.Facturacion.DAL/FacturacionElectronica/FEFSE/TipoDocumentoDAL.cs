using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.DAL.FacturacionElectronica.FEFSE
{
    public class TipoDocumentoDAL : ITipoDocumento
    {
        private readonly ASCOBRADbContext _dbContext;

        public TipoDocumentoDAL(ASCOBRADbContext context) => _dbContext = context;
        public async Task<List<TipoDocumentoMantDTO>> ObtenerTiposDocumentoAsync()
        {
            var tipodocumentos = await _dbContext.TipoDocumentos.ToListAsync();
            if (tipodocumentos != null && tipodocumentos.Count > 0)
            {
                var list = new List<TipoDocumentoMantDTO>();
                tipodocumentos.ForEach(s => list.Add(new TipoDocumentoMantDTO
                {
                    Id = s.Id,
                    Value = s.Value,

                }));
                return list;
            }
            else
                return new List<TipoDocumentoMantDTO>();
        }
    }
}
