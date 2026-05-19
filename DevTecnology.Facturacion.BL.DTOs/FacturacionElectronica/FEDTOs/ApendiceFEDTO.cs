
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FEDTOs
{
    public class ApendiceFEDTO
    {
        [JsonIgnore]
        public int Id { get; set; }
        [JsonIgnore]
        public int IdFE { get; set; }

        [JsonPropertyName("campo")]
        [Required(ErrorMessage = "El nombre del campo es obligatorio.")]
        [MaxLength(25, ErrorMessage = "El nombre del campo no puede exceder los 25 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "El nombre del campo solo puede contener letras, números y espacios.")]
        public string Campo { get; set; }

        [JsonPropertyName("etiqueta")]
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [MaxLength(50, ErrorMessage = "La descripción no puede exceder los 50 caracteres.")]
        public string Etiqueta { get; set; }

        [JsonPropertyName("valor")]
        [Required(ErrorMessage = "El valor o dato es obligatorio.")]
        [MaxLength(150, ErrorMessage = "El valor no puede exceder los 150 caracteres.")]
        public string Valor { get; set; }

    }
}
