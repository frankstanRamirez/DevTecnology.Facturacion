using DevTecnology.Facturacion.BL.DTOs.BodegaDTOs;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.CompraDTOs
{
    public class DetalleCompraMantDTO
    {
        public long Id { get; set; }  // BIGINT AUTO_INCREMENT

        public long IdCompra { get; set; }  // BIGINT NOT NULL

        public string? Descripcion { get; set; }  // VARCHAR(255)

        public int IdProducto { get; set; }  // INT NOT NULL

        public decimal Cantidad { get; set; }  // DECIMAL(18,2) NOT NULL

        public decimal PrecioUnitario { get; set; }  // DECIMAL(18,2) NOT NULL

        public decimal SubTotal { get; set; }  // DECIMAL(18,2) NOT NULL

        public bool EsGravado { get; set; }  // TINYINT(1) => bool

        public decimal VentaExenta { get; set; }  // DECIMAL(18,2)

        public decimal IvaItem { get; set; }  // DECIMAL(18,2)

        public decimal VentaGravada { get; set; }  // DECIMAL(18,2)

        public decimal VentaNoSujeta { get; set; }  // DECIMAL(18,2)

        public byte? TipoItem { get; set; }  // TINYINT (nullable)

        public byte UnidadMedida { get; set; }  // TINYINT (nullable)

        public decimal MontoDescuento { get; set; }  // DECIMAL(18,2)

        public byte? TipoImpuesto { get; set; }  // TINYINT (nullable)

        public int IdBodega { get; set; }  // INT (nullable)

        // Relaciones de navegación (opcional para EF Core)
        public CompraMantDTO? Compra { get; set; }

        public ProductoMantDTO? Producto { get; set; }

        public BodegaMantDTO? Bodega { get; set; }
    }
}
