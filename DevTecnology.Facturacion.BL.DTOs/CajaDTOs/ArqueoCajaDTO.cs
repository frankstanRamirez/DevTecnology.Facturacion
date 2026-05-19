using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.CajaDTOs
{
    public class ArqueoCajaDTO
    {
        public long Id { get; set; }
        [DisplayName("Turno")]
        public long IdTurno { get; set; }

        [DisplayName("Fecha del Arqueo")]
        public DateTime FechaHora { get; set; }

        [DisplayName("Creado por")]
        public int IdUsuario { get; set; }

        [DisplayName("Supervisado por")]
        public int? IdSupervisor { get; set; }

        [DisplayName("Monto Esperado")]
        [DataType(DataType.Currency)]
        [Range(0, 9999999.99, ErrorMessage = "El monto debe estar entre 0 y 9,999,999.99")]
        public decimal MontoEsperado { get; set; }

        [DisplayName("Monto Contado")]
        [DataType(DataType.Currency)]
        [Range(0, 9999999.99, ErrorMessage = "El monto contado debe estar entre 0 y 9,999,999.99")]
        public decimal MontoContado { get; set; }
        public decimal TotalVenta { get; set; }

        [DisplayName("Diferencia")]
        public decimal Diferencia { get; set; }

        public ENUMArqueo Tipo { get; set; }
        [DisplayName("Observación")]
        public string Observacion { get; set; }

        public enum ENUMArqueo
        {
            INICIAL = 1,
            PARCIAL = 2,
            FINAL = 3,
            EXTRAORDINARIO = 4
        }

        public TurnoCajaMantDTO TurnoCaja { get; set; }  
        public UsuarioMantDTO Usuario { get; set; }  
    }
}
