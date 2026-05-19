using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.InventarioENs
{
    public class ProductoUnidades
    {
        public int Id { get; set; }
        public int IdProducto { get; set; }
        public int IdUniMedida { get; set; }
        public int Numerador { get; set; }
        public int Denominador { get; set; }
        public decimal PrecioUni { get; set; }
        public Producto Producto { get; set; }
        public UnidadMedida UnidadMedida { get; set; }

    }
}
