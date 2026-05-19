using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.PedidoENs
{
    public class MesaToken
    {
        public int Id { get; set; }
        public int IdMesa { get; set; }
        public string Token { get; set; } = null!;
        public bool Activo { get; set; }

        public virtual Mesa? Mesa { get; set; } 
    }

}
