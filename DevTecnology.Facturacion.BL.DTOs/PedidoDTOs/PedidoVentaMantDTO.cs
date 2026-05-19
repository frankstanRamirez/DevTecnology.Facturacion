using DevTecnology.Facturacion.BL.DTOs.VentaDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.PedidoDTOs
{
    public class PedidoVentaMantDTO
    {
        
        public int Id { get; set; }

        public int IdPedido { get; set; }
        public PedidoMantDTO Pedido { get; set; }

        public int IdVenta { get; set; }
        public VentaMantDTO Venta { get; set; }
        
    }
}
