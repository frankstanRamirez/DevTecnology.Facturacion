
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DevTecnology.Facturacion.BL.DTOs.FEDTOs
{
    public class DocumentoRelacionadoFEDTO
    {
        [JsonIgnore]
        public int Id { get; set; }
        [JsonIgnore]
        public int IdFE { get; set; }

        [Required(ErrorMessage = "La fecha de emisión es obligatoria.")]
        [DataType(DataType.Date, ErrorMessage = "El formato de la fecha debe ser una fecha válida.")]
        public string FechaEmision { get; set; }

        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [StringLength(36, MinimumLength = 1, ErrorMessage = "El número de documento debe tener entre 1 y 36 caracteres.")]
        public string NumeroDocumento { get; set; }

       // [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
       // [RegularExpression("^(04|09)$", ErrorMessage = "El tipo de documento debe ser '04' o '09'.")]
       // public TipoDocumento TipoDocumento { get; set; }

        [Required(ErrorMessage = "El tipo de generación es obligatorio.")]
        [Range(1, 2, ErrorMessage = "El tipo de generación debe ser 1 o 2.")]
        public int TipoGeneracion { get; set; }
    }
}
