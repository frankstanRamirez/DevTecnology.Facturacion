using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DevTecnology.Facturacion.BL.DTOs.CajaDTOs.ArqueoCajaDTO;

namespace DevTecnology.Facturacion.BL.DTOs.CajaDTOs
{
    public class ArqueoCajaBuscarDTO : PaginacionInputDTO
    {
        public string Usuario_Like { get; set; }
        public ENUMArqueo? Estado_Like { get; set; }

        public DateTime? FechaDesde_Like { get; set; }
        public DateTime? FechaHasta_Like { get; set; }

        public int? IdUsuario { get; set; }
        public int? IdSucursal { get; set; }
    }
}
