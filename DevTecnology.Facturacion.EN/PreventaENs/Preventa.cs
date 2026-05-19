using DevTecnology.Facturacion.EN.VentaENs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DevTecnology.Facturacion.EN.PreventaENs
{
    [Table("Preventas")]
    public class Preventa
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Codigo { get; set; } // PV-000123

        public int? IdCliente { get; set; }
        
        public DateTime FechaCreacion { get; set; }

        public byte Estado { get; set; } // 0=Borrador, 1=Confirmada, 2=Cancelada, 3=Convertida

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public int IdUsuario { get; set; }

        public string? Observaciones { get; set; }

        public int IdSucursal { get; set; }
        
        // Relationships
        [ForeignKey("IdCliente")]
        public virtual Cliente? Cliente { get; set; }

        [ForeignKey("IdUsuario")]
        public virtual Usuario? Usuario { get; set; }

        [ForeignKey("IdSucursal")]
        public virtual Sucursal? Sucursal { get; set; }

        public virtual ICollection<PreventaDetalle> Detalles { get; set; }
    }
}
