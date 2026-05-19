using DevTecnology.Facturacion.EN.CompraENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.ProveedorENs
{
    public class Proveedor
    {
        public int Id { get; set; }
        public string? NIT { get; set; }
        public string Nombre { get; set; }
        public string? TipoEstablecimiento { get; set; }
        public string? CodEstable { get; set; }
        public string? CodPuntoVenta { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get;  set; }
        public string? NRC { get; set; }
        public int? IdCodActividad { get; set; }
        public string? DescActividad { get; set; }
        public string? NombreComercial { get;set; }
        public string? CodEstableMH{ get; set; }
        public string? CodPuntoVentaMH { get; set; }
        public string? Departamento { get;set; }
        public string? Municipio { get; set; }
        public string? Complemento { get; set; }
        public byte Estado { get; set; }
        public List<Compra> Compras { get; set; }

    }
}
