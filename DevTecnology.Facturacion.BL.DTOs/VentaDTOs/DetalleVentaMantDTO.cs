using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.VentaDTOs
{
    /// <summary>
    /// DTO for creating or updating a Sale Detail (DetalleVenta) record within a Venta.
    /// </summary>
    public class DetalleVentaMantDTO : ActionsDTO
    {
        public Int64 Id { get; set; } // Use Int64 for consistency

        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
        public int IdProducto { get; set; }
        public int IdBodega { get; set; }


        [Display(Name = "Cantidad")]
        public decimal Cantidad { get; set; }

        [Display(Name = "Precio Unitario")]
        public decimal PrecioUnitario { get; set; }
        public decimal SubTotal { get; set; }

        public bool EsGravado { get; set; }
        [Display(Name = "Venta Exenta")]
        public decimal VentaExenta { get; set; }
        public decimal IvaItem { get; set; }
        public decimal VentaGravada { get; set; }
        public decimal VentaNoSujeta { get; set; }

        public byte TipoItem { get; set; }

        public byte IdUniMedida { get; set; }

        [Display(Name = "Monto Descuento")]
        public decimal MontoDescuento { get; set; }
        public byte TipoImpuesto { get; set; }
        public decimal DescuentoPorcentaje { get; set; } = 0.0M;


    }
}
