using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs
{
    public class SujetoExcluidoMantDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El tipo de documento es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe especificar un tipo de documento válido.")]
        public int IdTipoDocumento { get; set; }

        [Required(ErrorMessage = "El numero de documento es obligatorio")]
        [StringLength(20, MinimumLength = 1, ErrorMessage = "El número de documento debe tener entre 1 y 20 caracteres.")]
        public string NumDocumento { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(250, MinimumLength = 1, ErrorMessage = "El nombre debe tener entre 1 y 250 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El Codigo de actividad es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe especificar un código de actividad válido.")]
        public int IdCodActividad { get; set; }


        [Required(ErrorMessage = "La descripcion de la actividad es obligatoria")]
        [StringLength(150, MinimumLength = 1, ErrorMessage = "La descripción de la actividad debe tener entre 1 y 150 caracteres.")]
        public string DescActividad { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(30, MinimumLength = 8, ErrorMessage = "El teléfono debe tener entre 8 y 30 caracteres.")]
        [RegularExpression(@"^[0-9\-\+\*]*$", ErrorMessage = "El teléfono solo puede contener números, guiones (-), más (+) y asteriscos (*).")]
        public string Telefono { get; set; }


        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "El correo debe tener un formato válido.")]
        [StringLength(100, ErrorMessage = "El correo no debe superar los 100 caracteres.")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "El departamento es obligatorio")]
        //[RegularExpression("^(1[0-4]|[1-9])$", ErrorMessage = "El departamento debe ser un valor válido entre 1 y 14.")]
        public string Departamento { get; set; }

        [Required(ErrorMessage = "El municipio es obligatorio")]
        //[RegularExpression("^[0-9]{2}$", ErrorMessage = "El municipio debe contener exactamente 2 dígitos.")]
        public string Municipio { get; set; }

        [Required(ErrorMessage = "El complemento es obligatorio")]
        public string? Complemento { get; set; }
    }
}
