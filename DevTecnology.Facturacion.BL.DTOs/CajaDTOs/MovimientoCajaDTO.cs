using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DevTecnology.Facturacion.BL.DTOs.CajaDTOs
{
    public class MovimientoCajaDTO
    {
        public int Id { get; set; }

        [DisplayName("Turno")]
        public long IdTurno { get; set; }

        [DisplayName("Tipo de Movimiento")]
        [Required]
        public ENUMMovimiento Tipo { get; set; }

        [DisplayName("Concepto")]
        [Required(ErrorMessage = "El concepto es obligatorio")]
        [StringLength(200, ErrorMessage = "El concepto no puede superar los 200 caracteres")]
        public string Concepto { get; set; }

        [DisplayName("Referencia")]
        public string? Referencia { get; set; }

        [DisplayName("Monto")]
        [DataType(DataType.Currency)]
        [Range(0, 9999999.99, ErrorMessage = "El monto debe estar entre 0 y 9,999,999.99")]
        public decimal Monto { get; set; }

        [DisplayName("Fecha del Movimiento")]
        public DateTime Fecha { get; set; }

        [DisplayName("Creado por")]
        public int IdUsuario { get; set; }

        public TurnoCajaMantDTO TurnoCaja { get; set; }
        public UsuarioMantDTO Usuario { get; set; }

    }

    public enum ENUMMovimiento
    {
        INGRESO = 1,
        EGRESO = 2,
        FALTANTE = 3,
        SOBRANTE = 4,
        AJUSTE = 5
    }
}