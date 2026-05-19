using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.InventarioENs
{
    [Table("traslado_bodega_detalle")]
    public class TrasladoBodegaDetalle
    {
        public int Id { get; set; }
        public int IdTraslado { get; set; }
        public int IdProducto { get; set; }
        public decimal Cantidad { get; set; }

        // Relaciones
        public virtual TrasladoBodega Traslado { get; set; }
        public virtual Producto Producto { get; set; }
    }
}
