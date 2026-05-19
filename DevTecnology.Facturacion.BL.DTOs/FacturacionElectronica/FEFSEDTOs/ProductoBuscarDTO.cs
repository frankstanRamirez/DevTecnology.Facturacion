using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs
{
    public class ProductoBuscarDTO : PaginacionInputDTO
    {
        public string Codigo_Like { get; set; }
        public string Descripcion_Like { get; set; }
        public int? IdSucursal { get; set; }
        public string Estado_Like { get; set; }

    }
}
