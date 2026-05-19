using DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.MesaDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IMesaBL
    {
        public Task<List<MesaMantDTO>> ObtenerMesasAsync();
        public Task<MesaMantDTO?> ObtenerPorIdAsync(int id);
        public Task<int> CrearAsync(MesaMantDTO dto);
        public Task<bool> ActualizarAsync(MesaMantDTO dto);
        public  Task<bool> CambiarEstadoAsync(int idMesa, byte nuevoEstado);

        public  Task<bool> EliminarAsync(int id);

    }
}
