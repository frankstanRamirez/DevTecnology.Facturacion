using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.InventarioENs
{
    public class MovimientosInventario
    {
        public int Id { get; set; }

        public int IdProducto { get; set; }
        public int IdBodega { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Cantidad { get; set; }
        public string Referencia { get; set; }
        public byte TipoMovimiento { get; set; } 
        public string Observaciones { get; set; } 
        public long IdVenta { get; set; }
        public long IdCompra { get; set; }
       public Producto Producto { get; set; }
        public Bodega Bodega { get; set; }

    }
}
