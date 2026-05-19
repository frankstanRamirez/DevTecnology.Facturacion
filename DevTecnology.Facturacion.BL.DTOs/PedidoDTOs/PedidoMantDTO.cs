using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.MesaDTOs;
using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.PedidoDTOs
{
    public class PedidoMantDTO
    {
        public long Id { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int? IdMesa { get; set; }
        public MesaMantDTO Mesa { get; set; }

        public int? IdCliente { get; set; }
        public ClienteMantDTO Cliente { get; set; }

        public int IdUsuario { get; set; }
        public UsuarioMantDTO Usuario { get; set; }

        public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;

        public OrigenPedido Origen { get; set; }

        public string Observaciones { get; set; }

        public ICollection<DetallePedidoMantDTO> Detalles { get; set; }

        public PedidoVentaMantDTO PedidoVenta { get; set; }

        public int? IdSucursal { get; set; }
        public decimal MontoEntregado { get; set; }

        public enum EstadoPedido : byte
        {
            Pendiente = 0,
            EnCocina = 1,
            Servido = 2,
            Cancelado = 3,
            Facturado = 4
        }

        public enum OrigenPedido : byte
        {
            Mesero = 0,
            Cliente = 1
        }
    }
}