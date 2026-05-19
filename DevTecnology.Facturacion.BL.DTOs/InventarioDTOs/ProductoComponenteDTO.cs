using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class ProductoComponenteDTO
    {
        public int IdProductoHijo { get; set; }
        public string Descripcion { get; set; }
        public decimal Cantidad { get; set; }
        public int IdUniMedida { get; set; }
        public string NombreUniMedida { get; set; }
        public int IdBodega { get; set; }  // Nullable, si puede no tener

        public List<InventarioPorBodegaDTO> InventarioPorBodega { get; set; } = new();
        public List<ProductoUnidadesMantDTO> UnidadesAlternativas { get; set; } = new();
    }
    public class InventarioPorBodegaDTO
    {
        public int Id { get; set; }               
        public string Nombre { get; set; }       
        public decimal CantidadDisponible { get; set; }
    }

}
