using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.FacturacionElectronica
{
    public class FEGOSVDataInvalidacion
    {
        public long Id { get; set; }
        public long IdFEGOSV { get; set; }
        public string? CodigoGeneracion { get; set; }
        public string? SelloRecibido { get; set; }
        public string? FhProcesamiento { get; set; }
        public DateTime FechaEmision { get; set; }
        public string? Estado { get; set; }
        public string? DocumentoFirmado { get; set; }
        public string? DocumentoJSON { get; set; }
        public string? RespuestaAPIGobJSON { get; set; }
        public FEGOSVData? FEGOSVData { get; set; }
    }
}
