using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.PedidoDTOs
{
    public class DetallePedidoMantDTO
    {
     
            public int Id { get; set; }

            public int IdPedido { get; set; }
            public PedidoMantDTO Pedido { get; set; }

            public int IdProducto { get; set; }
            public byte IdUni { get; set; }
            public byte IdUnidadMedida { get; set; }

            public decimal PrecioConDescuento { get; set; } 
            public decimal? PorcentajeDescuento { get; set; } 
            public ProductoMantDTO Producto { get; set; }

            public decimal Cantidad { get; set; }

            public decimal PrecioUnitario { get; set; }

            public string Comentario { get; set; }

            public EstadoDetallePedido Estado { get; set; } = EstadoDetallePedido.Pendiente;
            public byte UnidaMedida { get; set; }

        public enum EstadoDetallePedido
            {
                Pendiente = 0,
                EnCocina = 1,
                Preparado = 2,
                Cancelado = 3
            }
        }
    }
