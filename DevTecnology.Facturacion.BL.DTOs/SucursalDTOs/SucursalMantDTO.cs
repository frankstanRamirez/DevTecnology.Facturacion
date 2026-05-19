using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.SucursalDTOs
{
    public class SucursalMantDTO
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public int IdSucursal { get; set; }
        public string Telefono { get; set; }
        public string ImagenBase64 { get; set; }
        public byte[] LogoBytes { get; set; }
        public List<SucursalMantDTO> SucursalMants { get; set; }
    }
}
