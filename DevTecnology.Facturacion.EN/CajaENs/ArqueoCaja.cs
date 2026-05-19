using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DevTecnology.Facturacion.BL.DTOs.CajaDTOs.ArqueoCajaDTO;

namespace DevTecnology.Facturacion.EN.CajaENs
{
    public class ArqueoCaja
    {
        public long Id { get; set; }
        public long IdTurno { get; set; }
        public DateTime FechaHora { get; set; }
        public int IdUsuario { get; set; }
        public int? IdSupervisor { get; set; }
        public decimal MontoEsperado { get; set; }
        public decimal MontoContado { get; set; }
        public decimal TotalVenta { get; set; }
        public decimal Diferencia { get; set; }
        public ENUMArqueo Tipo { get; set; }
        public string Observacion { get; set; }

        public Usuario Usuario { get; set; }
        public TurnoCaja TurnoCaja { get; set; }

    }

}
