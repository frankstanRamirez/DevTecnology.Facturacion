using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.PedidoENs
{
    public class Mesa
    {
        public int Id { get; set; }

        public string Codigo { get; set; }
        public string Ubicacion { get; set; }

        public byte Estado { get; set; }
        public Pedido Pedido { get; set; }


        public ICollection<Pedido> Pedidos { get; set; }
       
    }

}
