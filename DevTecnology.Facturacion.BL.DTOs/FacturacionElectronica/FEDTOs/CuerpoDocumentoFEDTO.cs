using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FEDTOs
{
    public class CuerpoDocumentoFEDTO
    {
        [JsonIgnore]
        public int Id { get; set; }
        [JsonIgnore]
        public int IdFE { get; set; }

        [Required]
        [JsonPropertyName("numItem")]
        [Range(1, 2000, ErrorMessage = "El número de ítem debe estar entre 1 y 2000.")]
        public int NumItem { get; set; }

        [Required]
        [JsonPropertyName("tipoItem")]
        [Range(1, 4, ErrorMessage = "El tipo de ítem debe ser un valor entre 1 y 4.")]
        public int TipoItem { get; set; }

        [JsonPropertyName("numeroDocumento")]
        [StringLength(36, MinimumLength = 1, ErrorMessage = "El número de documento debe tener entre 1 y 36 caracteres.")]
        public string? NumeroDocumento { get; set; }

        [Required]
        [JsonPropertyName("cantidad")]
        [Range(0.00000001, 99999999999.99999999, ErrorMessage = "La cantidad debe ser mayor que 0 y menor que 100,000,000,000.")]
        public decimal Cantidad { get; set; }

        [Required]
        [JsonPropertyName("codigo")]
        [StringLength(25, MinimumLength = 1, ErrorMessage = "El código debe tener entre 1 y 25 caracteres.")]
        public string Codigo { get; set; }

        [JsonPropertyName("codTributo")]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "El código de tributo debe tener exactamente 2 caracteres.")]
        public string? CodTributo { get; set; }

        [JsonPropertyName("uniMedida")]
        [Required]
        [Range(1, 99, ErrorMessage = "La unidad de medida debe estar entre 1 y 99.")]
        public int UniMedida { get; set; }

        [Required]
        [JsonPropertyName("descripcion")]
        [StringLength(1000, ErrorMessage = "La descripción no debe exceder los 1000 caracteres.")]
        public string Descripcion { get; set; }

        [JsonPropertyName("precioUni")]
        [Required]
        [Range(0.00000001, 99999999999.99999999, ErrorMessage = "El precio unitario debe ser mayor que 0 y menor que 100,000,000,000.")]
        public decimal PrecioUni { get; set; }

        [Required]
        [JsonPropertyName("montoDescu")]
        [Range(0.00000001, 99999999999.99999999, ErrorMessage = "El monto del descuento debe ser mayor que 0 y menor que 100,000,000,000.")]
        public decimal MontoDescu { get; set; }

        [JsonPropertyName("ventaNoSuj")]
        [Required]
        [Range(0.00000001, 99999999999.99999999, ErrorMessage = "La venta no sujeta debe ser mayor que 0 y menor que 100,000,000,000.")]
        public decimal VentaNoSuj { get; set; }

        [Required]
        [JsonPropertyName("ventaExenta")]
        [Range(0.00000001, 99999999999.99999999, ErrorMessage = "La venta exenta debe ser mayor que 0 y menor que 100,000,000,000.")]
        public decimal VentaExenta { get; set; }

        [JsonPropertyName("ventaGravada")]
        [Required]
        [Range(0.00000001, 99999999999.99999999, ErrorMessage = "La venta gravada debe ser mayor que 0 y menor que 100,000,000,000.")]
        public decimal VentaGravada { get; set; }

        [JsonPropertyName("tributos")]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "El tributo debe tener exactamente 2 caracteres.")]
        public string? Tributo { get; set; }

        [Required]
        [JsonPropertyName("psv")]
        [Range(0.00000001, 99999999999.99999999, ErrorMessage = "El precio sugerido de venta debe ser mayor que 0 y menor que 100,000,000,000.")]
        public decimal PSV { get; set; }

        [Required]
        [JsonPropertyName("noGravado")]
        [Range(-99999999999.99999999, 99999999999.99999999, ErrorMessage = "El valor no gravado debe estar entre -100,000,000,000 y 100,000,000,000.")]
        public decimal NoGravado { get; set; }

        [Required]
        [JsonPropertyName("ivaItem")]
        [Range(0.00000001, 99999999999.99999999, ErrorMessage = "El IVA por ítem debe ser mayor que 0 y menor que 100,000,000,000.")]
        public decimal IvaItem { get; set; }
    }
}
