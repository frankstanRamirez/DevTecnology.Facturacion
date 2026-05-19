using DevTecnology.Facturacion.BL.DTOs.PedidoDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.PedidoMantDTO;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IPedidoBL
    {
        public Task<long> GuardarPedidoAsync(PedidoMantDTO dto);
        public Task<PedidoMantDTO> ObtenerPedidoPorIdAsync(long id);
        public Task<List<PedidoMantDTO>> BuscarAsync(PedidoBuscarDTO filtro);
        public Task CambiarEstadoPedidoAsync(long id, int nuevoEstado);
        public Task<bool> EliminarPedidoAsync(long id);
        public Task<(bool exito, long idVenta, string mensaje)> TransferirPedidoAVentaAsync(int idPedido);
        public Task<List<PedidoMantDTO>> ObtenerPedidosPorEstadoAsync(int? idSucursal, EstadoPedido estado);


    }
}
