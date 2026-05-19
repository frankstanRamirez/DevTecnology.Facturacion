using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.BodegaDTOs
{
    public class BodegaBuscarDTO : PaginacionInputDTO
    {
        public string Nombre_Bodega_Like { get; set; }
        public string Ubicacion_Bodega_Like { get; set; }
        public int? IdSucursal { get; set; }
    }
}
