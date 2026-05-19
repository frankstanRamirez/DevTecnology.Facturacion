using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class InventarioMovimientoMantDTO
    {
        public int Id { get; set; }

        public int IdProducto { get; set; }
        public int IdBodega { get; set; }
        public DateTime Fecha { get; set; }
        public decimal CantidadInicial { get; set; }
        public string Referencia { get; set; } = "Ajuste Inicial";
        public EnumTipoMovimiento TipoMovimiento { get; set; } = EnumTipoMovimiento.AJUSTE;
        public string Observaciones { get; set; } = "Creacion Inicial";

        public enum EnumTipoMovimiento
        {
            VENTA = 1,
            COMPRA = 2,
            AJUSTE = 3,
            TRASLADO = 4,
            ANULACION_VENTA = 5,
            ANULACION_COMPRA = 6

        }
    }
}
