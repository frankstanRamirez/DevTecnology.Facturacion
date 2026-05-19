using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.CajaDTOs
{
    public class CajaMantDTO
    {
        public int Id { get; set; }

        [DisplayName("Sucursal")]
        public int IdSucursal { get; set; }

        [DisplayName("Nombre")]
        public string Descripcion { get; set; }

        [DisplayName("Ubicación")]
        public string Ubicacion { get; set; }

        [DisplayName("Estado")]
        public bool Activa { get; set; }

        public virtual SucursalMantDTO Sucursal { get; set; }
    }
}
