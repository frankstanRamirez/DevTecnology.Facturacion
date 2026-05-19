using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.PedidoENs
{
    public class DetallePedido
    {
        public int Id { get; set; }

        public int IdPedido { get; set; }
        public Pedido Pedido { get; set; }

        public int IdProducto { get; set; }
        public Producto Producto { get; set; }

        public decimal Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public string Comentario { get; set; }
        public byte UnidadMedida { get; set; }

        public decimal PrecioConDescuento { get; set; }
        public decimal? PorcentajeDescuento { get; set; }

        public byte Estado { get; set; }



    }

}
