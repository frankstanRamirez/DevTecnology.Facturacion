using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.CajaENs
{
    public class AjusteCaja
    {
        public int Id { get; set; }
        public long IdTurno { get; set; }
        public ENUMMovimiento Tipo { get; set; }
        public string Justificacion { get; set; }
        public string? Referencia { get; set; }
        public int CreadoPor { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }

        public TurnoCaja TurnoCaja { get; set; }
    }
}
