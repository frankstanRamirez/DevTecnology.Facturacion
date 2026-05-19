using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs
{
    public class TipoDocumentoMantDTO
    {
        [Key]
        public int Id { get; set; }  // Identificador único

        [Required]
        [StringLength(255)]
        public string Value { get; set; }  // Valor único
    }
}
