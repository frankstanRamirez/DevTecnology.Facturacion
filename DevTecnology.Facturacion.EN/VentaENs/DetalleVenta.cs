using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.VentaENs
{
    public class DetalleVenta
    {
        public long Id { get; set; }
        public long IdVenta { get; set; }  // FK hacia Venta
        public string Descripcion { get; set; }
        public int IdProducto { get; set; }
        public int IdBodega { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal SubTotal { get; set; }
        public bool EsGravado { get; set; }
        public decimal VentaExenta { get; set; }
        public decimal IvaItem { get; set; }
        public decimal VentaGravada { get; set; }
        public decimal VentaNoSujeta { get; set; }
        public byte TipoItem { get; set; }
        public byte UnidadMedida { get; set; }
        public decimal MontoDescuento { get; set; }

        public virtual Venta Venta { get; set; }
        public virtual Producto Producto { get; set; } // Navegación FK
        public byte TipoImpuesto { get; set; }
        public decimal DescuentoPorcentaje { get; set; } = 0.0M;


    }
}
