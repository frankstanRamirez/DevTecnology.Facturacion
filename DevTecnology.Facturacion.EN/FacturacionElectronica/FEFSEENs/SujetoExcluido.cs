using DevTecnology.Facturacion.EN.FEENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs
{
    public class SujetoExcluido
    {
        public int Id { get; set; }
        public int IdTipoDocumento { get; set; }  // Clave foránea a TipoDocumento
        public TipoDocumentos TipoDocumento { get; set; }  // Propiedad de navegación a TipoDocumento

        public string NumDocumento { get; set; }
        public string Nombre { get; set; }
        public int IdCodActividad { get; set; }  // Clave foránea a CodActividad
        public CodActividad CodActividad { get; set; }  // Propiedad de navegación a CodActividad

        public string? DescActividad { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string Departamento { get; set; }
        public string Municipio { get; set; }
        public string? Complemento { get; set; }
    }

}
