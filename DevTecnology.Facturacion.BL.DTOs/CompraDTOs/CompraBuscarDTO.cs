using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.CompraDTOs
{
    public class CompraBuscarDTO : PaginacionInputDTO
    {
        public string? Correlativo_Like { get; set; }
        public int? IdProveedor { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public byte? Estado { get; set; }  // 1 = Activa, 0 = Anulada

        public byte? TipoDocumentoDTE { get; set; }
        public int? IdSucursal { get; set; }
    }
}
