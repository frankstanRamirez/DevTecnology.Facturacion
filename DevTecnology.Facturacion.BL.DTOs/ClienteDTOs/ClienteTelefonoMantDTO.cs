using System.ComponentModel.DataAnnotations;

namespace DevTecnology.Facturacion.BL.DTOs.ClienteDTOs
{
    public class ClienteTelefonoMantDTO : ActionsDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Telefono es obligatorio")]
        [Display(Name ="Telefono")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Formato Incorrecto")]
        [StringLength(8)]
        public string? Telefono { get; set; }
        public int IdCliente { get; set; }
        public ClienteMantDTO? Cliente { get; set; }
    }
}
