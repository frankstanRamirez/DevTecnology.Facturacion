using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.InventarioENs
{
    public class Bodega
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Ubicacion { get; set; }
        public int IdSucursal { get; set; }
        public Sucursal Sucursal { get; set; }
    }
}
