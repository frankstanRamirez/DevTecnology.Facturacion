using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.FEENs
{
    public class DocumentoRelacionadoFE
    {
        public int Id { get; set; }
        public int IdFE { get; set; }

        public DateTime FechaEmision { get; set; }

        public string NumeroDocumento { get; set; }

        public TipoDocumento TipoDocumento { get; set; }

        public TipoGeneracion TipoGeneracion { get; set; }

        public FE FE { get; set; }
    }

    public enum TipoDocumento
    {
        Documento04 = 04,
        Documento09 = 09
    }

    public enum TipoGeneracion
    {
        Directa = 1,
        Indirecta = 2
    }
}
