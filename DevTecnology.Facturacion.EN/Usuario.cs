using DevTecnology.Facturacion.EN.PermisosENs;
using DevTecnology.Facturacion.EN.Seguridad;
using System.ComponentModel.DataAnnotations.Schema;

namespace DevTecnology.Facturacion.EN
{
    public class Usuario
    {
        public int Id { get; set; }
        public string DUI { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime FechRegistro { get; set; }
        public DateTime FechaValidez { get; set; }
        public string? CargoDirectiva { get; set; }
        public byte Estado { get; set; }

        public int? IdSucursal { get; set; }

        [ForeignKey("IdSucursal")]
        public Sucursal Sucursal { get; set; }

        public List<UsuarioPermiso> UsuarioPermisos { get; set; }

    }
}
