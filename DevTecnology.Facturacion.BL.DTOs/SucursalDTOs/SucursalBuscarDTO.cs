using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.SucursalDTOs
{
    public class SucursalBuscarDTO : PaginacionInputDTO
    {
        public string Codigo_Sucursal_Like { get; set; }
        public string Nombre_Sucursal_Like { get; set; }
    }
}
