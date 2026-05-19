using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.FEENs
{
    public class ReceptorFE
    {
        public int Id { get; set; }
        public int IdFE { get; set; }
        public string? TipoDocumento { get; set; }
        public string? NumDocumento { get; set; }
        public string? NRC { get; set; }
        public string? Nombre { get; set; }
        public string? CodActividad { get; set; }
        public string? DescActividad { get; set; }
        //public DireccionRE? Direccion { get; set; } 
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public FE FE { get; set; }


    }



    public class DireccionRE
    {
        public int Id { get; set; }
        public string Departamento { get; set; }
        public string Municipio { get; set; }
        public string Complemento { get; set; }
    }
}
