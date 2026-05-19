using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DevTecnology.Facturacion.BL.DTOs.PreventaDTOs
{
    public class PreventaMantDTO
    {
        public long Id { get; set; }
        public string Codigo { get; set; }
        public int? IdCliente { get; set; }
        public DateTime FechaCreacion { get; set; }
        public byte Estado { get; set; } // 0=Borrador, 1=Confirmada, 2=Cancelada, 3=Convertida
        public decimal Total { get; set; }
        public int IdUsuario { get; set; }
        public string? Observaciones { get; set; }
        public int IdSucursal { get; set; }
        
        public ClienteMantDTO? Cliente { get; set; }
        public string? NombreCliente { get; set; } // Para visualización rápida
        public string? NombreUsuario { get; set; }

        public List<PreventaDetalleMantDTO> Detalles { get; set; } = new List<PreventaDetalleMantDTO>();
    }

    public class PreventaDetalleMantDTO
    {
        public long Id { get; set; }
        public long IdPreventa { get; set; }
        public int IdProducto { get; set; }
        public string? NombreProducto { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Total { get; set; }
        public int IdBodega { get; set; }
        public string? NombreBodega { get; set; }
        public int IdUnidadMedida { get; set; }
        public string? NombreUnidadMedida { get; set; }
        public decimal DescuentoPorcentaje { get; set; }
        public decimal MontoDescuento { get; set; }
    }
}
