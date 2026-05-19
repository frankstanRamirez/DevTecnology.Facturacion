using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IProductoUnidadesBL
    {
        public Task<int> GuardarUnidadesProductoAsync(ProductoUnidadesMantDTO pUnidades);

    }
}
