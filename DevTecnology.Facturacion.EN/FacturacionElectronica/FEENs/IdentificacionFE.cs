using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.FEENs
{
    public class IdentificacionFE
    {
        public int Id { get; set; }
        public int IdFE { get; set; }

        public int Version { get; set; }
        public Ambiente Ambiente { get; set; }
        public string TipoDte { get; set; }
        public string NumeroControl { get; set; }
        public string CodigoGeneracion { get; set; }
        public TipoModelo TipoModelo { get; set; }
        public TipoOperacion TipoOperacion { get; set; }
        public int? TipoContingencia { get; set; }
        public string? MotivoContin { get; set; }
        public DateTime FecEmi { get; set; }
        public string HorEmi { get; set; }
        public TipoMoneda TipoMoneda { get; set; }
        public FE FE { get; set; }
    }


    public enum Ambiente
    {
        Produccion = 00,
        Desarrollo = 01
    }


    public enum TipoModelo
    {
        Manual = 1,
        Automatizado = 2
    }


    public enum TipoOperacion
    {
        TransmisionDirecta = 1,
        TransmisionIndirecta = 2
    }


    public enum TipoMoneda
    {
        USD = 1
    }
}
