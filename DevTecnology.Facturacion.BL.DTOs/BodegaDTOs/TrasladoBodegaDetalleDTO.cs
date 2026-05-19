using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.BodegaDTOs
{
    public class TrasladoBodegaDetalleDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El ID de traslado es obligatorio.")]
        public int IdTraslado { get; set; }

        [Required(ErrorMessage = "El producto es obligatorio.")]
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0.")]
        public decimal Cantidad { get; set; }
    }
}
