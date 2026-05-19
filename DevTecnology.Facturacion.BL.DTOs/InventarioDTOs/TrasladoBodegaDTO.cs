using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class TrasladoBodegaDTO
    {
        public int IdProducto { get; set; }
        public int IdBodegaOrigen { get; set; }
        public int IdBodegaDestino { get; set; }
        public decimal Cantidad { get; set; }
        public string Referencia { get; set; }
        public string Observaciones { get; set; }
        public List<TrasladoProductoDTO> Productos { get; set; }

    }

}
