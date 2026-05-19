using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class InventarioVendidoDTO
    {
        public DateTime Fecha { get; set; }
        public string Producto { get; set; }
        public decimal Cantidad { get; set; }
        public string Bodega { get; set; }
        public string Observaciones { get; set; }
        public string TipoMovimiento { get; set; }
    }

}
