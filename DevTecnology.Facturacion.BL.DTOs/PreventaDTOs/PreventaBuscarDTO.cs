using System;

namespace DevTecnology.Facturacion.BL.DTOs.PreventaDTOs
{
    public class PreventaBuscarDTO
    {
        public string? CodigoLike { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public byte? Estado { get; set; }
        public int? IdCliente { get; set; }
        public int IdSucursal { get; set; }
        
        // Paginación
        public int Skip { get; set; } = 0;
        public int Take { get; set; } = 20;
        public bool IsCount { get; set; } = false;
    }
}
