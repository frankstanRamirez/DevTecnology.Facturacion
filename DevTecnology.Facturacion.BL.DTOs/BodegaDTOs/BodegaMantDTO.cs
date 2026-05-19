using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.BodegaDTOs
{
    public class BodegaMantDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Ubicacion { get; set; }
        public int IdSucursal { get; set; }
        public SucursalMantDTO Sucursal { get; set; }
    }
}
