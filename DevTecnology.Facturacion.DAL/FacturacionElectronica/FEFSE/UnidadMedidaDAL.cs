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
    public class UnidadMedidaDAL : IUnidadMedidaBL
    {
        readonly ASCOBRADbContext dbContext;

        public UnidadMedidaDAL(ASCOBRADbContext context) => dbContext = context;

        public async Task<List<UnidadMedidaMantDTO>> ObtenerTodosAsync()
        {
            var unidadMedidas = await dbContext.UnidadMedidas.ToListAsync();

            if (unidadMedidas != null && unidadMedidas.Count > 0)
            {
                var list = new List<UnidadMedidaMantDTO>();
                unidadMedidas.ForEach(t => list.Add(new UnidadMedidaMantDTO
                {
                    Id = t.Id,
                    Value = t.Value,
                }));
                return list;
            }
            else
                return new List<UnidadMedidaMantDTO>();
        }
    }
}
