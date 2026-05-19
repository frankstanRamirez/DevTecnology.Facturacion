using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using DevTecnology.Facturacion.BL.DTOs.VentaDTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.CajaDTOs
{
    public class TurnoCajaMantDTO
    {
        public long Id { get; set; }

        [DisplayName("Caja")]
        [Required(ErrorMessage = "Debe de selecionar una caja")]
        public int IdCaja { get; set; }

        [DisplayName("Encargado de Turno")]
        public int IdUsuario { get; set; }

        [DisplayName("Fecha de Apertura")]
        public DateTime FechaApertura { get; set; }

        [DisplayName("Fondo Inicial de Caja")]
        [DataType(DataType.Currency)]
        [Range(0, 9999999.99, ErrorMessage = "El monto debe estar entre 0 y 9,999,999.99")]
        public decimal MontoApertura { get; set; }

        [DisplayName("Fecha de Cierre")]
        public DateTime? FechaCierre { get; set; }

        [DisplayName("Efectivo Contado en Cierre")]
        [DataType(DataType.Currency)]
        [Range(0, 9999999.99, ErrorMessage = "El monto debe estar entre 0 y 9,999,999.99")]
        public decimal? MontoContado { get; set; }

        [DisplayName("Efectivo Esperado en Caja")]
        [DataType(DataType.Currency)]
        [Range(0, 9999999.99, ErrorMessage = "El monto debe estar entre 0 y 9,999,999.99")]
        public decimal? MontoEsperado { get; set; }

        public decimal? Diferencia { get; set; }

        public ENUMEstado Estado { get; set; }

        [DisplayName("Encargado")]
        public int? IdResponsableCierre { get; set; }
        [DisplayName("Fecha de Revisión")]
        public DateTime? FechaRevision { get; set; }
        [DisplayName("Observación")]
        public string? Observacion { get; set; }

        public virtual CajaMantDTO Caja { get; set; }
        public virtual UsuarioMantDTO Usuario { get; set; }
        public virtual UsuarioMantDTO SupervisorCierre { get; set; }
        public ICollection<MovimientoCajaDTO> MovimientoCajas { get; set; }
        public ICollection<VentaMantDTO> Ventas { get; set; } // ← esta es la colección

        public enum ENUMEstado
        {
            ABIERTO = 1,
            CERRADO = 2,
            CERRADO_FALTANTE = 3,
            CERRADO_SOBRANTE = 4,
            REVISION = 5,
        }
    }
}
