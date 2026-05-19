using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.PedidoDTOs
{
    public class PedidoBuscarDTO : PaginacionInputDTO
    {
        public int? IdSucursal { get; set; }
        public byte Estado { get; set; }
        public int IdMesa { get; set; }
        public DateTime Fecha { get; set; }
    }
}
