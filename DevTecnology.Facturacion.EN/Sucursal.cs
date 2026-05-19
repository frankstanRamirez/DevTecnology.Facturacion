using DevTecnology.Facturacion.EN.CompraENs;
using DevTecnology.Facturacion.EN.InventarioENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN
{
    public class Sucursal
    {
        public int Id { get; set; }
        public string Codigo { get; set; } 
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public byte[]? LogoBytes { get; set; }
        public string Telefono { get; set; }
        public List<Bodega> Bodegas     { get; set; }
        public List<Compra> Compras { get; set; }
    }
}
