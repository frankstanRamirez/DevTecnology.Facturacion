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
    public class TipoItemDAL : ITipoItemBL
    {
        readonly ASCOBRADbContext dbContext;

        public TipoItemDAL(ASCOBRADbContext context) => dbContext = context;

        public async Task<List<TipoItemMantDTO>> ObtenerTodosAsync()
        {
            var tipoItems = await dbContext.TipoItems.ToListAsync();

            if (tipoItems != null && tipoItems.Count > 0)
            {
                var list = new List<TipoItemMantDTO>();
                tipoItems.ForEach(t => list.Add(new TipoItemMantDTO
                {
                    Id = t.Id,
                    Value = t.Value,
                }));
                return list;
            }
            else
                return new List<TipoItemMantDTO>();
        }
    }
}
