using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class InventarioReporteViewModel
    {
        public List<InventarioVendidoDTO> Detalles { get; set; }

        public List<TotalProductoDTO> Totales { get; set; }
    }

    public class TotalProductoDTO
    {
        public string Producto { get; set; }
        public decimal TotalCantidad { get; set; }
    }
}
