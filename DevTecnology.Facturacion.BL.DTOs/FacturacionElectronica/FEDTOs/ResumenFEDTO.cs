using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FEDTOs
{
    public class ResumenFEDTO
    {
        [JsonIgnore]
        public int Id { get; set; }
        [JsonIgnore]
        public int IdFE { get; set; }

        [Required(ErrorMessage = "El total de operaciones no sujetas es requerido.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        public decimal TotalNoSuj { get; set; }

        [Required(ErrorMessage = "El total de operaciones exentas es requerido.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("totalExenta")]
        [Display(Name = "Total de Operaciones Exentas", Description = "Monto total para operaciones exentas.")]
        [DefaultValue(0)]
        public decimal TotalExenta { get; set; }

        [Required(ErrorMessage = "El total de operaciones gravadas es requerido.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("totalGravada")]
        [Display(Name = "Total de Operaciones Gravadas", Description = "Monto total para operaciones gravadas.")]
        [DefaultValue(0)]
        public decimal TotalGravada { get; set; }

        [Required(ErrorMessage = "El subtotal de ventas es requerido.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("subTotalVentas")]
        [Display(Name = "Subtotal de Ventas", Description = "Suma de operaciones sin impuestos.")]
        [DefaultValue(0)]
        public decimal SubTotalVentas { get; set; }

        [Required(ErrorMessage = "El monto global de descuento a ventas no sujetas es requerido.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("descuNoSuj")]
        [Display(Name = "Descuento No Sujeto", Description = "Monto global de Descuento, Bonificación, Rebajas y otros a ventas no sujetas.")]
        [DefaultValue(0)]
        public decimal DescuNoSuj { get; set; }

        [Required(ErrorMessage = "El monto global de descuento a ventas exentas es requerido.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("descuExenta")]
        [Display(Name = "Descuento Exento", Description = "Monto global de Descuento, Bonificación, Rebajas y otros a ventas exentas.")]
        [DefaultValue(0)]
        public decimal DescuExenta { get; set; }

        [Required(ErrorMessage = "El monto global de descuento a ventas gravadas es requerido.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("descuGravada")]
        [Display(Name = "Descuento Gravado", Description = "Monto global de Descuento, Bonificación, Rebajas y otros a ventas gravadas.")]
        [DefaultValue(0)]
        public decimal DescuGravada { get; set; }

        [Required(ErrorMessage = "El porcentaje de descuento es requerido.")]
        [Range(0, 100, ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El porcentaje debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("porcentajeDescuento")]
        [Display(Name = "Porcentaje de Descuento", Description = "Porcentaje del monto global de Descuento, Bonificación, Rebajas y otros.")]
        [DefaultValue(0)]
        public decimal PorcentajeDescuento { get; set; }

        [Required(ErrorMessage = "El monto total de descuento es requerido.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("totalDescu")]
        [Display(Name = "Total Descuento", Description = "Total del monto de Descuento, Bonificación, Rebajas.")]
        [DefaultValue(0)]
        public decimal TotalDescu { get; set; }
        public string Tributos { get; set; }

        [Required(ErrorMessage = "El Sub-Total es requerido.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("subTotal")]
        [Display(Name = "Sub-Total", Description = "Sub-Total.")]
        [DefaultValue(0)]
        public decimal SubTotal { get; set; }

        [Required(ErrorMessage = "El IVA retenido es requerido.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("ivaRete1")]
        [Display(Name = "IVA Retenido", Description = "IVA retenido por la operación.")]
        [DefaultValue(0)]
        public decimal IvaRete1 { get; set; }

        [Required(ErrorMessage = "La retención de renta es requerida.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("reteRenta")]
        [Display(Name = "Retención Renta", Description = "Monto retenido por concepto de renta.")]
        [DefaultValue(0)]
        public decimal ReteRenta { get; set; }

        [Required(ErrorMessage = "El monto total de la operación es requerido.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("montoTotalOperacion")]
        [Display(Name = "Monto Total de la Operación", Description = "Monto total de la operación con todos los cálculos aplicados.")]
        [DefaultValue(0)]
        public decimal MontoTotalOperacion { get; set; }

        [Required(ErrorMessage = "El total no gravado es requerido.")]
        [Range(-99999999999.99, 99999999999.99, ErrorMessage = "El valor debe estar entre -100,000,000,000 y 100,000,000,000.")]
        [RegularExpression(@"^\-?\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("totalNoGravado")]
        [Display(Name = "Total No Gravado", Description = "Total de cargos/abonos que no afectan la base imponible.")]
        [DefaultValue(0)]
        public decimal TotalNoGravado { get; set; }

        [Required(ErrorMessage = "El total a pagar es requerido.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("totalPagar")]
        [Display(Name = "Total a Pagar", Description = "Total que el cliente debe pagar por la operación.")]
        [DefaultValue(0)]
        public decimal TotalPagar { get; set; }

        [Required(ErrorMessage = "El valor en letras es requerido.")]
        [StringLength(200, ErrorMessage = "El valor en letras no puede tener más de 200 caracteres.")]
        [JsonPropertyName("totalLetras")]
        [Display(Name = "Valor en Letras", Description = "Valor total expresado en letras.")]
        public string TotalLetras { get; set; }

        [Required(ErrorMessage = "El total de IVA es requerido.")]
        [Range(0, 99999999999.99, ErrorMessage = "El valor debe estar entre 0 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("totalIva")]
        [Display(Name = "IVA 13%", Description = "Valor del IVA al 13% aplicado.")]
        [DefaultValue(0)]
        public decimal TotalIva { get; set; }

        [Required(ErrorMessage = "El saldo a favor es requerido.")]
        [Range(-100000000000, 99999999999.99, ErrorMessage = "El valor debe estar entre -100,000,000,000 y 100,000,000,000.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El valor debe ser un múltiplo de 0.01.")]
        [JsonPropertyName("saldoFavor")]
        [Display(Name = "Saldo a Favor", Description = "Saldo disponible a favor del cliente.")]
        [DefaultValue(0)]
        public decimal SaldoFavor { get; set; }

        [Required(ErrorMessage = "La condición de la operación es requerida.")]
        [Range(1, 3, ErrorMessage = "La condición de la operación debe ser 1, 2 o 3.")]
        [JsonPropertyName("condicionOperacion")]
        [Display(Name = "Condición de la Operación", Description = "Condición que describe la operación.")]
        [DefaultValue(1)]
        public CondicionOperacionEnum CondicionOperacion { get; set; }


        public string? Pagos { get; set; }

        [JsonPropertyName("numPagoElectronico")]
        [MaxLength(100, ErrorMessage = "El número de pago electrónico no puede exceder los 100 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "El número de pago electrónico solo puede contener caracteres alfanuméricos.")]
        public string? NumPagoElectronico { get; set; }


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
}
