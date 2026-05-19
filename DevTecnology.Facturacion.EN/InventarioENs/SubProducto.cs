using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.InventarioENs
{
    public class SubProducto
    {
        public int Id { get; set; }
        public int IdProductoPadre { get; set; }
        public int IdProductoHijo { get; set; }
        public decimal Cantidad { get; set; }
        public int IdUniMedida { get; set; }
        public int IdBodega { get; set; }

        public Producto ProductoHijo { get; set; }

    }
}
