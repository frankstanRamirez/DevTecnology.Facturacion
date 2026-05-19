using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevTecnology.Facturacion.EN.FEENs;

namespace DevTecnology.Facturacion.EN.FacturacionElectronica
{
    public class IdentificacionConfig
    {
        public int Id { get; set; }

        public int Version { get; set; }
        public string Ambiente { get; set; }
        public string TipoDte { get; set; }       
        public int TipoModelo { get; set; }
        public int TipoOperacion { get; set; }              
        public string TipoMoneda { get; set; }
    }
}
