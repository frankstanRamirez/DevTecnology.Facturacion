
using DevTecnology.Facturacion.EN.VentaENs;

namespace DevTecnology.Facturacion.EN
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Correlativo { get; set; }

        public string? DUI { get; set; }
        public string? Nombre { get; set; } // Razón Social o nombre natural
        public string? Apellido { get; set; }

        public string? Email { get; set; }
        public string? Domicilio { get; set; }
        public string? Departamento { get; set; }

        public string? NIT { get; set; }
        public string? NRC { get; set; }

        public int? IdCodActividad { get; set; }
        public string? DescActividad { get; set; }
        public string? NombreComercial { get; set; }
        public string? Municipio { get; set; }
        public string? Complemento { get; set; }
        public int Estado { get; set; } = 1;
        public byte TipoCliente { get; set; } 

        public List<ClienteDireccion> ClienteDireccion { get; set; } = new();
        public List<ClienteTelefono> ClienteTelefono { get; set; } = new();
        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
        public enum enumTipoCliente
        {
            NATURAL = 0,
            JURIDICO = 1
        }

    }
}
