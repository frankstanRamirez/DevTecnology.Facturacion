using DevTecnology.Facturacion.EN.VentaENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.PedidoENs
{
    public class PedidoVenta
    {
        public int Id { get; set; }

        public int IdPedido { get; set; }
        public Pedido Pedido { get; set; }

        public long IdVenta { get; set; }
        public Venta Venta { get; set; }
    }

}
