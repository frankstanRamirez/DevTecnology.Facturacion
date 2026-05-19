using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.CategoriaDTOs
{
    public class CategoriaBuscarDTO : PaginacionInputDTO
    {
        public string Nombre_Like { get; set; }
    }
}
