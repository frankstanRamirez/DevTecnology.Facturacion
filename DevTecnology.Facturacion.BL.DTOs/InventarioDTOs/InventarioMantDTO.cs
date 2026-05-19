using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class InventarioMantDTO
    {
        public int Id { get; set; }
        public int IdProducto { get; set; }
        public int IdBodega { get; set; }
        public int IdUniMedida { get; set; }

        public decimal Cantidad { get; set; }
        public long IdVenta { get; set; }
        public long IdCompra { get; set; }
        public InventarioMovimientoMantDTO InventarioMovimientoMantDTO { get; set; }
    }
}
