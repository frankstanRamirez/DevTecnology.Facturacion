using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class InventarioFiltroDTO
    {
        public int? IdSucursal { get; set; }
        public int? IdBodega { get; set; }

        public List<SelectListItem> Sucursales { get; set; } = new();
        public List<SelectListItem> Bodegas { get; set; } = new();

        public List<InventarioResultadoDTO> Resultados { get; set; } = new();
    }
    public class InventarioResultadoDTO
    {
        public string Sucursal { get; set; }
        public string Bodega { get; set; }
        public string Producto { get; set; }
        public decimal Cantidad { get; set; }
    }
}
