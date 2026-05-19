using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.VentaDTOs
{
    public class VentaBuscarDTO : PaginacionInputDTO
    {
        public string Venta_Corrlativo_Like { get; set; }
        public byte Venta_Tipo_Like { get; set; }
        public string FechaInicio { get; set; }
        public string FechaFinal { get; set; }
        public int? IdSucursal { get; set; }
        public byte? Estado { get; set; }
    }
}
