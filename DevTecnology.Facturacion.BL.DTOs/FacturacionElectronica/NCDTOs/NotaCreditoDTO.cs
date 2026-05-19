using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.NCDTOs
{
    public class NotaCreditoDTO
    {
        public long IdDocumentoOriginal { get; set; }
        public string CodigoGeneracionOriginal { get; set; }
        public string NumeroControlOriginal { get; set; }
        public DateTime FechaEmisionOriginal { get; set; }
        public string DocumentoJsonOriginal { get; set; }

        // Datos de la Nota de Crédito
        public string CodigoGeneracionNotaCredito { get; set; }

        [Display(Name = "Motivo de la Nota de Crédito")]
        [Required(ErrorMessage = "El motivo de la nota de crédito es obligatorio.")]
        public string Motivo { get; set; }

        public List<ItemDTO> Items { get; set; } = new List<ItemDTO>();
        public ResumenDTO Resumen { get; set; }
    }

    public class ItemDTO
    {
        public int NumItem { get; set; }
        public string Descripcion { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Monto { get; set; }
    }

    public class ResumenDTO
    {
        public decimal SubTotal { get; set; }
        public decimal Iva { get; set; }
        public decimal Total { get; set; }
    }

}
