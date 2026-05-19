using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN.InventarioENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.DAL
{
    public class ProductoUnidadesDAL : IProductoUnidadesBL
    {
        private readonly ASCOBRADbContext dbContext;
        public ProductoUnidadesDAL(ASCOBRADbContext context) => dbContext = context;

        public async Task<int> GuardarUnidadesProductoAsync(ProductoUnidadesMantDTO pUnidades)
        {
          
            var unidades = new ProductoUnidades
            {
                IdProducto = pUnidades.IdProducto,
                IdUniMedida = pUnidades.IdUniMedida,
                Numerador = pUnidades.Numerador,
                Denominador = pUnidades.Denominador,
                PrecioUni = pUnidades.PrecioUni
            };
            dbContext.ProductoUnidades.Add(unidades);

            return await dbContext.SaveChangesAsync();
        }
    }
}
