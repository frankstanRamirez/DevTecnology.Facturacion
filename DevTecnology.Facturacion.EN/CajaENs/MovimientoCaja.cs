using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.CajaENs
{
    public class MovimientoCaja
    {
        public int Id { get; set; }
        public long IdTurno { get; set; }
        public ENUMMovimiento Tipo { get; set; }
        public string Concepto { get; set; }
        public string? Referencia { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public int IdUsuario { get; set; }

        public TurnoCaja TurnoCaja { get; set; }
        public Usuario Usuario { get; set; }
    }

}
