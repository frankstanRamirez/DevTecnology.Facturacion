using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.FEENs
{
    public class EmisorFE
    {
        public int Id { get; set; }
        public int IdFE { get; set; }

        public string NIT { get; set; }

        public string NRC { get; set; }

        public string Nombre { get; set; }

        public string CodActividad { get; set; }

        public string DescActividad { get; set; }

        public string? NombreComercial { get; set; }

        public TipoEstablecimiento TipoEstablecimiento { get; set; }

        //public Direccion Direccion { get; set; }
        public string Telefono { get; set; }

        public string Correo { get; set; }

        public string CodEstableMH { get; set; }
        public string? CodPuntoVentaMH { get; set; }
        public string CodEstable { get; set; }

        public string CodPuntoVenta { get; set; }

        public FE FE { get; set; }
    }

    public class Direccion
    {
        public int Id { get; set; }
        public string Departamento { get; set; }
        public string Municipio { get; set; }
        public string Complemento { get; set; }
    }

    public enum TipoEstablecimiento
    {
        Oficina = 01,
        Sucursal = 02,
        Agencia = 04,
        Kiosco = 07,
        Tienda = 20
    }
}
