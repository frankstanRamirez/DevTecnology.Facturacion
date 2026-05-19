
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FEDTOs
{
    public class IdentificacionConfigDTO
    {

        [JsonIgnore]
        public int Id { get; set; }

        [JsonIgnore]
        public int IdFE { get; set; }

        [JsonPropertyName("version")]
        [Required]
        [Range(1, 1)]
        public int Version { get; set; } = 1;

        //[JsonPropertyName("ambiente")]
        //[Required]
        //[RegularExpression("^(00|01)$", ErrorMessage = "Ambiente debe ser '00' o '01'.")]
       // public Ambiente Ambiente { get; set; }

        [JsonPropertyName("tipoDte")]
        [Required]
        [RegularExpression("^01$", ErrorMessage = "TipoDte debe ser '01'.")]
        public string TipoDte { get; set; } = "01";
        public string Ambiente { get; set; }


        [JsonPropertyName("numeroControl")]
        [Required]
        [StringLength(31, MinimumLength = 31, ErrorMessage = "Número de Control debe tener 31 caracteres.")]
        [RegularExpression("^DTE-01-[A-Z0-9]{8}-[0-9]{15}$", ErrorMessage = "Número de Control no cumple con el patrón.")]
        public string NumeroControl { get; set; }

        [JsonPropertyName("codigoGeneracion")]
        [Required]
        [StringLength(36, MinimumLength = 36, ErrorMessage = "Código de Generación debe tener 36 caracteres.")]
        [RegularExpression("^[A-F0-9]{8}-[A-F0-9]{4}-[A-F0-9]{4}-[A-F0-9]{4}-[A-F0-9]{12}$", ErrorMessage = "Código de Generación no cumple con el patrón.")]
        public string CodigoGeneracion { get; set; }

        [JsonPropertyName("tipoModelo")]
        [Required]
        [Range(1, 2, ErrorMessage = "TipoModelo debe ser 1 o 2.")]
        public int TipoModelo { get; set; }

        [JsonPropertyName("tipoOperacion")]
        [Required]
        [Range(1, 2, ErrorMessage = "TipoOperacion debe ser 1 o 2.")]
        public int TipoOperacion { get; set; }

        [JsonPropertyName("fecEmi")]
        [Required]
        public string FecEmi { get; set; }

        [JsonPropertyName("horEmi")]
        [Required]
        [RegularExpression("^(0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]:[0-5][0-9]?$", ErrorMessage = "Hora de Generación no cumple con el patrón.")]
        public string HorEmi { get; set; }

        //[JsonPropertyName("tipoMoneda")]
        //[Required]
        //[RegularExpression("^USD$", ErrorMessage = "TipoMoneda debe ser 'USD'.")]
        //public TipoMoneda TipoMoneda { get; set; } 
        public String TipoMoneda { get; set; } 

        [JsonPropertyName("motivoContin")]
        [StringLength(150, MinimumLength = 5, ErrorMessage = "Motivo de Contingencia debe tener entre 5 y 150 caracteres.")]
        public string? MotivoContin { get; set; }

        [JsonPropertyName("tipoContingencia")]
        public int? TipoContingencia { get; set; }
    }
}
