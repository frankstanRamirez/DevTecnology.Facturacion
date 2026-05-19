using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.FEENs
{
    public class OtrosDocumentosFE
    {
        public int Id { get; set; }
        public int IdFE { get; set; }
        public int CodDocAsociado { get; set; }
        public string? DescDocumento { get; set; }
        public string? DetalleDocumento { get; set; }
        public FE FE { get; set; }
    }
}
