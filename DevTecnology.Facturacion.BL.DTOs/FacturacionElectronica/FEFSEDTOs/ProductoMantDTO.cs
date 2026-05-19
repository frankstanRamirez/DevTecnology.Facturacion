using DevTecnology.Facturacion.BL.DTOs.Attributes;
using DevTecnology.Facturacion.BL.DTOs.CategoriaDTOs;
using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs
{
    public class ProductoMantDTO
    {
        [JsonIgnore]
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es requerido.")]
        [StringLength(25, MinimumLength = 1, ErrorMessage = "El código debe tener entre 1 y 25 caracteres.")]
        public string? Codigo { get; set; }

        [Required]
        [Display(Name = "Tipo Item")]
        [Range(1, 4, ErrorMessage = "El tipo de ítem debe ser 1, 2, 3 o 4.")]
        public int IdTipoItem { get; set; }

        [Required(ErrorMessage = "La unidad de medida es requerida.")]
        [Display(Name = "Unidad de Medida")]
        [Range(1, 99, ErrorMessage = "La unidad de medida debe ser un valor permitido.")]
        public int IdUniMedida { get; set; }

        [Required(ErrorMessage = "La descripción es requerida.")]
        [Display(Name = "Descripción")]
        [MaxLength(1000, ErrorMessage = "La descripción no debe exceder los 1000 caracteres.")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El precio unitario es requerido.")]
        [Range(0, 99999999999.99999999, ErrorMessage = "El precio unitario debe estar entre 0 y menos de 100,000,000,000.")]
        [Display(Name = "Precio Unitario")]
        [Column(TypeName = "decimal(27,8)")]
        public decimal PrecioUni { get; set; }

        public int CantidadDisponible { get; set; }

        [Required(ErrorMessage = "El tipo de impuesto es requerido.")]
        [Display(Name = "Tipo Impuesto")]
        public byte TipoImpuesto { get; set; } // 1 = Gravado, 2 = Exento, 3 = No Sujeto

        [Required(ErrorMessage = "El tipo de composición es requerido.")]
        [Display(Name = "Tipo Composición")]
        public byte EsCompuesto { get; set; } // 0 = Simple, 1 = Compuesto

        [Display(Name = "Estado")]
        [Range(0, 1, ErrorMessage = "El estado debe ser 0 (inactivo) o 1 (activo).")]
        public int Estado { get; set; } = 1;

        public bool EsGravado { get; set; }

        public int IdCategoria { get; set; }
        public byte VisibleEnVentas { get; set; }
        public string? UrlImagen { get; set; }


        public decimal Descuento { get; set; }

        // Relaciones
        public TipoItemMantDTO TipoItems { get; set; }
        public UnidadMedidaMantDTO UniMedidas { get; set; }
        public CategoriaMantDTO Categoria { get; set; }

        [AtLeastOneItem(ErrorMessage = "Debe agregar al menos una bodega.")]
        public List<BodegaInventarioDTO> InventarioPorBodega { get; set; } = new();
        public List<ProductoUnidadesMantDTO> UnidadesAlternativas { get; set; } = new();
        public List<ProductoComponenteDTO> Subproductos { get; set; } = new();

        public enum EnumTipoImpuesto
        {
            Gravado = 1,
            Exento = 2,
            NoSujeto = 3,
        }

        public enum EnumEsCompuesto
        {
            Simple = 0,
            Compuesto = 1,
        }
    }

}
