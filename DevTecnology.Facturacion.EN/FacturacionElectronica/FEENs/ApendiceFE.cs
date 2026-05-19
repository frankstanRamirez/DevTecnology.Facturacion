using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.FEENs
{
    public class ApendiceFE
    {
        public int Id { get; set; }
        public int IdFE { get; set; }
        public string Campo { get; set; }
        public string Etiqueta { get; set; }
        public string Valor { get; set; }
        public FE FE { get; set; }
    }
}
