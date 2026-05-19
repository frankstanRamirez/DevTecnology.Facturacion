using DevTecnology.Facturacion.BL.DTOs.ProveedorDTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.CompraDTOs
{
    public class CompraMantDTO
    {
        public long Id { get; set; }  // BIGINT => long

        public string? Correlativo { get; set; }  // VARCHAR(50)
        public string? NumeroControlDTE { get; set; }

        public DateTime FechaCompra { get; set; }  // DATETIME NOT NULL

        public int IdProveedor { get; set; }  // INT NOT NULL

        public byte TipoDocumentoDTE { get; set; }  // TINYINT NOT NULL

        public byte CondicionOperacion { get; set; }  // TINYINT NOT NULL

        public bool TieneFacturaElectronica { get; set; }  // TINYINT(1) => bool

        public decimal TotalNoSujeto { get; set; }  // DECIMAL(18,2)

        public decimal TotalExenta { get; set; }

        public decimal TotalGravada { get; set; }

        public decimal TotalIVA { get; set; }

        public decimal MontoTotalOperacion { get; set; }

        public string? Comentarios { get; set; }  // VARCHAR

        public int? IdSucursal { get; set; }

        public ProveedorMantDTO? Proveedor { get; set; }

        public SucursalMantDTO? Sucursal { get; set; }
        public byte? Estado { get; set; }  // 1 = Activa, 0 = Anulada

        public List<DetalleCompraMantDTO> DetalleCompras { get; set; }
    }
}
