using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica
{
    public class FEGOSVDataInvalidacionMantDTO
    {
        public long Id { get; set; }
        public long IdFEGOSV { get; set; }
        public string CodigoGeneracion { get; set; }
        public string SelloRecibido { get; set; }
        public String FhProcesamiento { get; set; }
        public DateTime FechaEmision { get; set; }
        public string Estado { get; set; }
        public string DocumentoFirmado { get; set; }
        public string DocumentoJSON { get; set; }
        public string RespuestaAPIGobJSON { get; set; }
    }
}
