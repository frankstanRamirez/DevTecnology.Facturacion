using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.EN.CajaENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.VentaENs
{
    public class Venta
    {
        public long Id { get; set; }
        public string? Correlativo { get; set; }
        public DateTime FechaVenta { get; set; }
        public int? IdCliente { get; set; }
        public byte TipoDocumentoDTE { get; set; }
        public byte CondicionOperacion { get; set; }
        public byte FormaPago { get; set; }

        public bool TieneFacturaElectronica { get; set; }
        public byte? Invalidacion { get; set; }
        public bool TieneFacturaInvalidada { get; set; }
        public decimal TotalNoSujeto { get; set; }
        public decimal TotalExenta { get; set; }
        public decimal TotalGravada { get; set; }
        public decimal TotalIVA { get; set; }
        public decimal MontoTotalOperacion { get; set; }
        public string? Comentarios { get; set; }
        public byte? Estado { get; set; }
        public decimal? EntregoCliente { get; set; }
        public decimal? Cambio { get; set; }

        public virtual Cliente? Cliente { get; set; }
        public virtual ICollection<DetalleVenta> DetalleVenta { get; set; }

        public string? CorreoCliente { get; set; }
        public string? NombreCliente   { get; set; }
        public int IdSucursal { get; set; }
        public int? PlazoCredito { get; set; }
        public int? UnidadPlazoCredito { get; set; }
        public long? IdTurnoCaja { get; set; }
        public virtual TurnoCaja TurnoCaja { get; set; }
    }

}
