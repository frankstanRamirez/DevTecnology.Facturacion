using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.MesaDTOs
{
    public class MesaMantDTO
    {
        public int Id { get; set; }

        [Required, MaxLength(10)]
        public string Codigo { get; set; }
        public string Ubicacion { get; set; }


        public EstadoMesa Estado { get; set; } = EstadoMesa.Disponible;

        public ICollection<PedidoMantDTO> Pedidos { get; set; }
        public enum EstadoMesa : byte
        {
            Disponible = 0,
            Ocupada = 1,
            Reservada = 2
        }
    }
}
