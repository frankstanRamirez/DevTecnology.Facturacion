using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.InventarioENs
{
    public class AjusteInventario
    {
        public int Id { get; set; }
        public int IdSucursal { get; set; }
        public int IdUsuario { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;

        public virtual Sucursal? Sucursal { get; set; }
        public virtual Usuario? Usuario { get; set; }
        public virtual List<AjusteDetalle> AjusteDetalles { get; set; }
    }
}
