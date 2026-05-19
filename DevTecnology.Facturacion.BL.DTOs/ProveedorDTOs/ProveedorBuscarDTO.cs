using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.ProveedorDTOs
{
    public class ProveedorBuscarDTO : PaginacionInputDTO
    {
        public string NIT_Like { get; set; }
        public string Nombre_Comercial_Like { get; set; }
        public string Nombre_Like { get; set; }
        public string NRC { get; set; }
        public byte Estado { get; set; } = 1;

    }
}
