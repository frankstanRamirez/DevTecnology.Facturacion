using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.CompraDTOs
{
    public class LibroCompraDTO : PaginacionInputDTO
    {
        public DateTime FechaCompra { get; set; }
        public string NumeroControlDTE { get; set; }
        public string CorrelativoInterno { get; set; }
        public byte TipoDTE { get; set; }
        public string NITProveedor { get; set; }
        public string NombreProveedor { get; set; }
        public decimal TotalGravado { get; set; }
        public decimal TotalExento { get; set; }
        public decimal TotalNoSujeto { get; set; }
        public decimal IVA { get; set; }
        public decimal MontoTotalOperacion { get; set; }
        public string Comentarios { get; set; }
    }
}
