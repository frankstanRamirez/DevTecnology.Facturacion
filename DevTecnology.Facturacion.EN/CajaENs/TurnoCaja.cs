using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using DevTecnology.Facturacion.EN.VentaENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DevTecnology.Facturacion.BL.DTOs.CajaDTOs.TurnoCajaMantDTO;

namespace DevTecnology.Facturacion.EN.CajaENs
{
    public class TurnoCaja
    {
        public long Id { get; set; }
        public int IdCaja { get; set; }
        public int IdUsuario { get; set; }
        public DateTime FechaApertura { get; set; }
        public decimal MontoApertura { get; set; }
        public DateTime? FechaCierre { get; set; }
        public decimal? MontoContado { get; set; }
        public decimal? MontoEsperado { get; set; }
        public decimal? Diferencia { get; set; }
        public ENUMEstado Estado { get; set; }
        public int? IdResponsableCierre { get; set; }
        public DateTime? FechaRevision { get; set; }
        public string? Observacion { get; set; }

        public ICollection<MovimientoCaja> MovimientoCajas { get; set; }
        public ICollection<Venta> Ventas { get; set; }

        public Caja Caja { get; set; }
        public Usuario Usuario { get; set; }
        public Usuario SupervisorCierre { get; set; }
        public ICollection<ArqueoCaja> Arqueos { get; set; }
    }
}
