using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class InventarioReporteDTO
    {
        public string CodigoProducto { get; set; }
        public string Descripcion { get; set; }
        public string UnidadMedida { get; set; }
        public string Bodega { get; set; }
        public string Sucursal { get; set; }
        public string Img { get; set; }
        public decimal Cantidad { get; set; }
    }
}
