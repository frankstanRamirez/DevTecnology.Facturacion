using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.PedidoENs
{
    public class Pedido
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int? IdMesa { get; set; }
        public Mesa Mesa { get; set; }

        public int? IdCliente { get; set; }
        public Cliente Cliente { get; set; }

        public int IdUsuario { get; set; }
        public Usuario Usuario { get; set; }
        public int? IdSucursal{ get; set; }
        public Sucursal Sucursal { get; set; }


        public byte Estado { get; set; }

        public byte Origen { get; set; }

        public string Observaciones { get; set; }

        public ICollection<DetallePedido> Detalles { get; set; }

        public PedidoVenta PedidoVenta { get; set; }


     
    }

}
