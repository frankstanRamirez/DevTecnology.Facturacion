using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.FEENs
{
    public class ResumenFE
    {
        public int Id { get; set; }
        public int IdFE { get; set; }
        public decimal TotalNoSuj { get; set; }
        public decimal TotalExenta { get; set; }
        public decimal TotalGravada { get; set; }
        public decimal SubTotalVentas { get; set; }
        public decimal DescuNoSuj { get; set; }
        public decimal DescuExenta { get; set; }
        public decimal DescuGravada { get; set; }
        public decimal PorcentajeDescuento { get; set; }
        public decimal TotalDescu { get; set; }
        public List<Tributo> Tributos { get; set; }
        public decimal SubTotal { get; set; }
        public decimal IvaRete1 { get; set; }
        public decimal ReteRenta { get; set; }
        public decimal MontoTotalOperacion { get; set; }
        public decimal TotalNoGravado { get; set; }
        public decimal TotalPagar { get; set; }
        public string TotalLetras { get; set; }
        public decimal TotalIva { get; set; }
        public decimal SaldoFavor { get; set; }
        public CondicionOperacionEnum CondicionOperacion { get; set; }
        public List<Pago> Pagos { get; set; }
        public string? NumPagoElectronico { get; set; }
        public FE FE { get; set; }


        public enum CondicionOperacionEnum
        {
            [Display(Name = "Condición 1")]
            Condicion1 = 1,

            [Display(Name = "Condición 2")]
            Condicion2 = 2,

            [Display(Name = "Condición 3")]
            Condicion3 = 3
        }
    }

    public class Tributo
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public decimal Valor { get; set; }
    }

    public class Pago
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public decimal MontoPago { get; set; }
        public string? Referencia { get; set; }
        public string? Plazo { get; set; }
        public decimal? Periodo { get; set; }
    }

}
