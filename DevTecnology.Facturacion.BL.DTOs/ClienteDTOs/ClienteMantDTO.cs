using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace DevTecnology.Facturacion.BL.DTOs.ClienteDTOs
{
    public class ClienteMantDTO
    {
        public int Id { get; set; }
        public string Correlativo { get; set; }

        public int Estado { get; set; } = 1;

        [Display(Name = "DUI")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Formato Incorrecto")]
        [StringLength(9)]
        public string? DUI { get; set; }

        [Display(Name = "Nombre o Razón Social")]
        [Required(ErrorMessage = "Nombre es obligatorio")]
        [RegularExpression("^[a-zA-ZáéíóúÁÉÍÓÚñÑ 0-9.]+$", ErrorMessage = "El Nombre/Razón Social debe contener solo letras, números y espacios")]
        public string Nombre { get; set; }

        [Display(Name = "Apellido")]
        [RegularExpression("^[a-zA-ZáéíóúÁÉÍÓÚñÑ ]+$", ErrorMessage = "El Apellido debe contener solo letras")]
        public string? Apellido { get; set; }

        [Display(Name = "Domicilio")]
        [Required(ErrorMessage = "Domicilio es obligatorio")]
        public string? Domicilio { get; set; }

        [Display(Name = "Departamento")]
        [Required(ErrorMessage = "Departamento es obligatorio")]
        public string? Departamento { get; set; }

        [Required(ErrorMessage = "Correo electrónico es obligatorio")]
        [Display(Name = "Correo electrónico")]
        [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido.")]
        public string? Email { get; set; }

        [Display(Name = "NIT")]
        [RegularExpression("^[0-9\\-]+$", ErrorMessage = "Formato NIT inválido")]
        [StringLength(17)]
        public string? NIT { get; set; }

        [Display(Name = "NRC")]
        [StringLength(20)]
        public string? NRC { get; set; }

        [Display(Name = "Código Actividad")]
        public int? IdCodActividad { get; set; }

        [Display(Name = "Descripción Actividad")]
        public string? DescActividad { get; set; }

        [Display(Name = "Nombre Comercial")]
        public string? NombreComercial { get; set; }

        [Display(Name = "Municipio")]
        public string? Municipio { get; set; }

        [Display(Name = "Complemento Dirección")]
        public string? Complemento { get; set; }

        [Display(Name = "Tipo de Cliente")]
        [Required(ErrorMessage = "Tipo de Cliente es obligatorio")]
        [Range(0, 1, ErrorMessage = "Tipo de Cliente inválido")]
        public byte TipoCliente { get; set; } = 0; 
        public List<ClienteTelefonoMantDTO>? Telefono { get; set; }
        public List<ClienteDireccionMantDTO>? ClienteDireccion { get; set; }
      
        public string NombreCompleto => $"{Nombre} {Apellido}".Trim();

      
    }
}

