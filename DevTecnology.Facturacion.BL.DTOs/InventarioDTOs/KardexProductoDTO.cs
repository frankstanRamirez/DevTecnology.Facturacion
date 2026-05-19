using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class KardexProductoDTO : PaginacionInputDTO
    {
        public DateTime Fecha { get; set; }
        public string Referencia { get; set; }
        public string TipoMovimiento { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Total { get; set; }  // antes era solo lectura
        public decimal SaldoCantidad { get; set; }
        public decimal SaldoValor { get; set; }
        public string Bodega { get; set; }
    }
}
