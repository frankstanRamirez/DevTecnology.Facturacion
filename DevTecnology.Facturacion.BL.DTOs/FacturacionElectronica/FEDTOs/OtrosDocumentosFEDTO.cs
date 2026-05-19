using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FEDTOs
{
    public class OtrosDocumentosFEDTO
    {
        [JsonIgnore]
        public int Id { get; set; }
        [JsonIgnore]
        public int IdFE { get; set; }

        [JsonPropertyName("codDocAsociado")]
        [Range(1, 4, ErrorMessage = "El valor del documento asociado debe estar entre 1 y 4.")]
        public int CodDocAsociado { get; set; }

        [JsonPropertyName("descDocumento")]
        [MaxLength(100, ErrorMessage = "La identificación del documento no puede exceder los 100 caracteres.")]
        public string? DescDocumento { get; set; }

        [JsonPropertyName("detalleDocumento")]
        [MaxLength(300, ErrorMessage = "La descripción del documento no puede exceder los 300 caracteres.")]
        public string? DetalleDocumento { get; set; }
    }
}
