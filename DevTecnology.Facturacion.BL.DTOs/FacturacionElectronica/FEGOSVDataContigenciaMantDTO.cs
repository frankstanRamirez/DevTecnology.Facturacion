using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica
{
    public class FEGOSVDataContigenciaMantDTO
    {
        public long Id { get; set; }       
        public string SelloRecibido { get; set; }
        public String FhProcesamiento { get; set; }
        public DateTime FechaEmision { get; set; }
        public string Estado { get; set; }
        public string DocumentoFirmado { get; set; }
        public string DocumentoJSON { get; set; }
        public string RespuestaAPIGobJSON { get; set; }
        public List<FEGOSVDataMantDTO> Facturas { get; set; }
    }
}
