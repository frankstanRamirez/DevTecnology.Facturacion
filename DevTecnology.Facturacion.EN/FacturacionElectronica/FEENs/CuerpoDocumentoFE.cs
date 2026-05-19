using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.FEENs
{
    public class CuerpoDocumentoFE
    {
        public int Id { get; set; }
        public int IdFE { get; set; }
        public int NumItem { get; set; }
        public int TipoItem { get; set; }
        public string? NumeroDocumento { get; set; }
        public decimal Cantidad { get; set; }
        public string Codigo { get; set; }
        public string? CodTributo { get; set; }
        public int UniMedida { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioUni { get; set; }
        public decimal MontoDescu { get; set; }
        public decimal VentaNoSuj { get; set; }
        public decimal VentaExenta { get; set; }
        public decimal VentaGravada { get; set; }
        public string? Tributo { get; set; }
        public decimal PSV { get; set; }
        public decimal NoGravado { get; set; }
        public decimal IvaItem { get; set; }

        public FE FE { get; set; }
    }
}
