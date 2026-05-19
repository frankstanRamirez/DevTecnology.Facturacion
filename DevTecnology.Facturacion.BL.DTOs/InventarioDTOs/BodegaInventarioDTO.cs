using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class BodegaInventarioDTO
    {
        [Required(ErrorMessage = "La bodega es obligatoria.")]
        public int Id { get; set; }

        public string Nombre { get; set; }

        [Required(ErrorMessage = "La cantidad inicial es obligatoria.")]
        [Range(0.00000001, 99999999999.99999999, ErrorMessage = "La cantidad inicial debe ser mayor a cero.")]
        public decimal CantidadInicial { get; set; }
    }
}
