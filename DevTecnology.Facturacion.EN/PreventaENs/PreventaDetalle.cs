using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using DevTecnology.Facturacion.EN.InventarioENs;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DevTecnology.Facturacion.EN.PreventaENs
{
    [Table("PreventaDetalles")]
    public class PreventaDetalle
    {
        [Key]
        public long Id { get; set; }

        public long IdPreventa { get; set; }

        public int IdProducto { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Cantidad { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }
        
        public int IdBodega { get; set; }
        public int IdUnidadMedida { get; set; }
        public decimal DescuentoPorcentaje { get; set; }
        public decimal MontoDescuento { get; set; }


        // Relationships
        [ForeignKey("IdPreventa")]
        public virtual Preventa Preventa { get; set; }

        [ForeignKey("IdProducto")]
        public virtual Producto Producto { get; set; }
        
        [ForeignKey("IdBodega")]
        public virtual Bodega Bodega { get; set; }
    }
}
