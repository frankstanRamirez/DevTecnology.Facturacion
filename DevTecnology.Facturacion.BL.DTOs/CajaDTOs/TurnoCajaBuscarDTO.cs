using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DevTecnology.Facturacion.BL.DTOs.CajaDTOs.TurnoCajaMantDTO;

namespace DevTecnology.Facturacion.BL.DTOs.CajaDTOs
{
    public class TurnoCajaBuscarDTO : PaginacionInputDTO
    {
        public string Usuario_Like { get; set; }
        public ENUMEstado? Estado_Like { get; set; }

        public DateTime? Fecha_AperturaDesde_Like { get; set; }
        public DateTime? Fecha_AperturaHasta_Like { get; set; }
        public DateTime? FechaCierreDesde { get; set; }
        public DateTime? FechaCierreHasta { get; set; }

        public int? IdUsuario { get; set; }
        public int? IdSucursal { get; set; }
    }
}
