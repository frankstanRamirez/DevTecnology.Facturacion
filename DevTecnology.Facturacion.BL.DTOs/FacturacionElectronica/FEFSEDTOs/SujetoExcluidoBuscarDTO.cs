using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs
{
    public class SujetoExcluidoBuscarDTO : PaginacionInputDTO
    {
        public string NumeroDocumento_SujetoExcluido_Like { get; set; }
        public string Nombre_SujetoExcluido_Like { get; set; }
        public string Telefono_SujetoExcluido_Like { get; set; }

    }
}
