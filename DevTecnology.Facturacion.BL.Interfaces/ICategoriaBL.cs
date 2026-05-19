using DevTecnology.Facturacion.BL.DTOs.CategoriaDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface ICategoriaBL
    {

        Task<IEnumerable<CategoriaMantDTO>> ObtenerCategoriasAsync();
        Task<CategoriaMantDTO> ObtenerPorIdAsync(int id);
        Task<int> CrearAsync(CategoriaMantDTO categoria);
        Task<bool> ActualizarAsync(CategoriaMantDTO categoria);
        Task<bool> EliminarAsync(int id);
    }
}
