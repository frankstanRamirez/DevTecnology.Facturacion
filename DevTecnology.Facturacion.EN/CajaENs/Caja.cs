using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.CajaENs
{
    public class Caja
    {
        public int Id { get; set; }
        public int IdSucursal { get; set; }
        public string Descripcion { get; set; }
        public string Ubicacion { get; set; }
        public bool Activa { get; set; }

        public Sucursal Sucursal { get; set; }
    }
}
