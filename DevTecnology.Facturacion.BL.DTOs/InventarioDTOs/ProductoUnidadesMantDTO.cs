using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class ProductoUnidadesMantDTO
    {
        public int Id { get; set; }
        public int IdProducto { get; set; }
        public int IdUniMedida { get; set; }

        public int Numerador { get; set; }
        public int Denominador { get; set; }
        public decimal PrecioUni { get; set; }
        public string Nombre { get; set; }

    }
}
