using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FEDTOs
{
    public class ReceptorFEDTO
    {

        [JsonIgnore]
        public int Id { get; set; }
        [JsonIgnore]
        public int IdFE { get; set; }

        [JsonPropertyName("tipoDocumento")]
        [RegularExpression("36|13|02|03|37", ErrorMessage = "Tipo de documento inválido.")]
        public string? TipoDocumento { get; set; }

        [JsonPropertyName("numDocumento")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "El número de documento debe tener entre 3 y 20 caracteres.")]
        [RegularExpression("([0-9]{14}|[0-9]{9})|^[0-9]{8}-[0-9]{1}$", ErrorMessage = "Formato de número de documento inválido.")]
        public string? NumDocumento { get; set; }

        [JsonPropertyName("nrc")]
        [RegularExpression("^[0-9]{1,8}$", ErrorMessage = "El NRC debe contener de 1 a 8 dígitos.")]
        [StringLength(8, MinimumLength = 2, ErrorMessage = "El NRC debe tener entre 2 y 8 caracteres.")]
        public string? NRC { get; set; }

        [JsonPropertyName("nombre")]
        [StringLength(250, MinimumLength = 1, ErrorMessage = "El nombre debe tener entre 1 y 250 caracteres.")]
        public string? Nombre { get; set; }

        [JsonPropertyName("codActividad")]
        [StringLength(6, MinimumLength = 5, ErrorMessage = "El código de actividad debe tener entre 5 y 6 caracteres.")]
        [RegularExpression("^[0-9]{2,6}$", ErrorMessage = "Formato de código de actividad inválido.")]
        public string? CodActividad { get; set; }

        [JsonPropertyName("descActividad")]
        [StringLength(150, MinimumLength = 5, ErrorMessage = "La descripción de la actividad debe tener entre 5 y 150 caracteres.")]
        public string? DescActividad { get; set; }

        [JsonPropertyName("direccion")]
        [Display(Name = "Dirección")]
        public string? Direccion { get; set; }

        [StringLength(30, MinimumLength = 8, ErrorMessage = "El teléfono debe tener entre 8 y 30 caracteres.")]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [JsonPropertyName("correo")]
        [StringLength(100, ErrorMessage = "El correo debe tener un máximo de 100 caracteres.")]
        public string? Correo { get; set; }
    }
}
