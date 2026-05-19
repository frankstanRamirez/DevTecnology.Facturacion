using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.FEENs
{
    public class ExtensionFE
    {
        public int Id { get; set; }
        public int IdFE { get; set; }
        public string? NombEntrega { get; set; }
        public string? DocuEntrega { get; set; }
        public string? NombRecibe { get; set; }
        public string? DocuRecibe { get; set; }
        public string? Observaciones { get; set; }
        public string? PlacaVehiculo { get; set; }

        public FE FE { get; set; }
    }
}
