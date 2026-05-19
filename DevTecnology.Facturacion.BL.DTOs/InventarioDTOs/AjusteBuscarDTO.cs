using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class AjusteBuscarDTO : PaginacionInputDTO
    {
        public string Nombre_Producto_Like { get; set; }
        public string Tipo_Ajuste_Like { get; set; }
    }
}
