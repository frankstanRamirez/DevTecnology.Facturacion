using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.NCDTOs
{
    public class FacturaJson
    {
        public Identificacion identificacion { get; set; }
        public List<CuerpoDocumento> cuerpoDocumento { get; set; }
        public Resumen resumen { get; set; }
    }

    public class Identificacion
    {
        public string numeroControl { get; set; }
        // agrega las demás propiedades que existan en tu JSON
    }

    public class CuerpoDocumento
    {
        public int numItem { get; set; }
        public string descripcion { get; set; }
        public decimal cantidad { get; set; }
        public decimal precioUni { get; set; }
        public decimal ventaGravada { get; set; }
    }

    public class Resumen
    {
        public decimal subTotal { get; set; }
        public List<Tributo> tributos { get; set; }
        public decimal totalPagar { get; set; }
    }

    public class Tributo
    {
        public string codigo { get; set; }
        public decimal valor { get; set; }
    }

}
