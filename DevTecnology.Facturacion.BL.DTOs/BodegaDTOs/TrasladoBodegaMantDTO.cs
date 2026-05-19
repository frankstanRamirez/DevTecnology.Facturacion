using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.BodegaDTOs
{
    public class TrasladoBodegaMantDTO : PaginacionInputDTO
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "La bodega de origen es obligatoria.")]
        public int IdBodegaOrigen { get; set; }

        [Required(ErrorMessage = "La bodega de destino es obligatoria.")]
        public int IdBodegaDestino { get; set; }

        [MaxLength(255, ErrorMessage = "La referencia no puede exceder los 255 caracteres.")]
        public string Referencia { get; set; }

        public string Observaciones { get; set; }

        [Required(ErrorMessage = "El motivo del traslado es obligatorio.")]
        [MaxLength(255, ErrorMessage = "El motivo no puede exceder los 255 caracteres.")]
        public string Motivo { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio.")]
        public int IdUsuario { get; set; }
        public UsuarioMantDTO Usuario { get; set; }

        public DateTime FechaTraslado { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Debe incluir al menos un producto en el traslado.")]
        public List<TrasladoBodegaDetalleDTO> Detalles { get; set; }
        

        public BodegaMantDTO BodegaOrigen { get; set; }
        public BodegaMantDTO BodegaDestino { get; set; }


    }
}
