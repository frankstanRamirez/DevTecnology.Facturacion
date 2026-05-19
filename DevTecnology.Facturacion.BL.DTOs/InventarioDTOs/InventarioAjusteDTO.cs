using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.InventarioDTOs
{
    public class InventarioAjusteDTO
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Sucursal")]
        public int IdSucursal { get; set; }

        [Required]
        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Usuario")]
        public int IdUsuario { get; set; }

        public List<AjusteDetalleDTO> AjusteDetalles { get; set; }

        public UsuarioMantDTO? Usuario { get; set; }
        public SucursalMantDTO? Sucursal { get; set; }
    }
}
