using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.InventarioENs
{
    public class Inventario
    {
        public int Id { get; set; }
        public int IdProducto { get; set; }
        public int IdBodega { get; set; }
        public decimal Cantidad { get; set; }
        public Producto Producto { get; set; }
        public Bodega Bodega { get; set; }
    }
}
