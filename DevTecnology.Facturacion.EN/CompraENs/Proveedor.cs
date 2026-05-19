using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.CompraENs
{
    public class Direccion
    {
        public string Departamento { get; set; }
        public string Municipio { get; set; }
        public string Complemento { get; set; }
    }

    public class Emisor
    {
        public string Nit { get; set; }
        public string Nombre { get; set; }
        public string TipoEstablecimiento { get; set; }
        public string CodEstable { get; set; }
        public string CodPuntoVenta { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Nrc { get; set; }
        public string CodActividad { get; set; }
        public string DescActividad { get; set; }
        public string NombreComercial { get; set; }
        public string CodEstableMH { get; set; }
        public string CodPuntoVentaMH { get; set; }
        public Direccion Direccion { get; set; }
    }

    public class JsonContainer
    {
        public Emisor Emisor { get; set; }
    }

}
