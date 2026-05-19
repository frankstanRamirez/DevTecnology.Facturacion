
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace DevTecnology.Facturacion.BL.DTOs.ClienteDTOs
{
    public class ClienteDireccionMantDTO : ActionsDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Direccion es obligatorio")]
        [Display(Name = "Direccion")]
        public string? Direccion { get; set; }
        public int IdCliente { get; set; }
        public ClienteMantDTO? Cliente { get; set; }
    }
}
