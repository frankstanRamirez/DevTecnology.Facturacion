using DevTecnology.Facturacion.BL.DTOs.BodegaDTOs;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class AjusteDetalleDTO
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdProducto { get; set; }

        [Required]
        public int IdBodega { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,3)")]
        public decimal Cantidad { get; set; }

        [StringLength(100)]
        public string? Motivo { get; set; }
        [Required]
        [Display(Name = "Tipo de Ajuste")]
        public EnumTipoAjuste TipoAjuste { get; set; } // Entrada o Salida
        public enum EnumTipoAjuste
        {
            Entrada = 1,
            Salida = 2
        }

        public virtual ProductoMantDTO? Producto { get; set; }
        public virtual BodegaMantDTO? Bodega { get; set; }
    }
}
