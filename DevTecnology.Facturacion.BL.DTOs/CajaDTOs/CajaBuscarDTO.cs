using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.CajaDTOs
{
    public class CajaBuscarDTO : PaginacionInputDTO
    {
        public string Nombre_Caja_Like { get; set; }
        public string Activa_Caja_Like { get; set; }
        public int? IdSucursal { get; set; }
    }
}
