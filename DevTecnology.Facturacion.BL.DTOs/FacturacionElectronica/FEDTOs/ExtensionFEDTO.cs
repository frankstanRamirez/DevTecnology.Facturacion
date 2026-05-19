using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FEDTOs
{
    public class ExtensionFEDTO
    {
        [JsonIgnore]
        public int Id { get; set; }
        [JsonIgnore]
        public int IdFE { get; set; }

        [JsonPropertyName("nombEntrega")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "El nombre debe tener entre 5 y 100 caracteres.")]
        public string? NombEntrega { get; set; }

        [JsonPropertyName("docuEntrega")]
        [StringLength(25, MinimumLength = 5, ErrorMessage = "El documento debe tener entre 5 y 25 caracteres.")]
        public string? DocuEntrega { get; set; }

        [JsonPropertyName("nombRecibe")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "El nombre debe tener entre 5 y 100 caracteres.")]
        public string? NombRecibe { get; set; }

        [JsonPropertyName("docuRecibe")]
        [StringLength(25, MinimumLength = 5, ErrorMessage = "El documento debe tener entre 5 y 25 caracteres.")]
        public string? DocuRecibe { get; set; }

        [JsonPropertyName("observaciones")]
        [StringLength(3000, ErrorMessage = "Las observaciones no deben exceder los 3000 caracteres.")]
        public string? Observaciones { get; set; }

        [JsonPropertyName("placaVehiculo")]
        [StringLength(10, ErrorMessage = "La placa no debe exceder los 10 caracteres.")]
        public string? PlacaVehiculo { get; set; }
    }
}
