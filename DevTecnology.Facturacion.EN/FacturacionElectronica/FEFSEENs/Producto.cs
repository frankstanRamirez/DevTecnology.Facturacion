using DevTecnology.Facturacion.EN.CompraENs;
using DevTecnology.Facturacion.EN.InventarioENs;
using DevTecnology.Facturacion.EN.PedidoENs;
using DevTecnology.Facturacion.EN.VentaENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs
{
    public class Producto
    {
        public int Id { get; set; }
        public string? Codigo { get; set; }
        public int IdTipoItem { get; set; }
        public int IdUniMedida { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioUni { get; set; }
        public byte Estado { get; set; } = 1;
        public TipoItem TipoItem { get; set; }
        public byte TipoImpuesto { get; set; } // 1 = Gravado, 2 = Exento, 3 = No Sujeto
        public UnidadMedida UniMedida { get; set; }
        public Categoria Categoria { get; set; }

        public List<ProductoUnidades> ProductoUnidades { get; set; }
        public byte EsCompuesto { get; set; } // 0 = Simple, 1 = Compuesto
        public int IdCategoria { get; set; }
        public byte VisibleEnVentas { get; set; }
        public string? UrlImagen { get; set; }

        public virtual IEnumerable<DetalleVenta> DetalleVentas { get; set; } = new List<DetalleVenta>();
        public virtual IEnumerable<DetalleCompra> DetalleCompras { get; set; } = new List<DetalleCompra>();
        public virtual IEnumerable<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

    }
}
