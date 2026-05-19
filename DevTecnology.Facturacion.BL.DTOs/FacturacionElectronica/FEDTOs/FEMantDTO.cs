
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FEDTOs
{
    public class FEMantDTO
    {
        [JsonIgnore]
        public int Id { get; set; }
        public EmisorFEDTO Emisor { get; set; }
        public OtrosDocumentosFEDTO OtrosDocumentos { get; set; }
        public ApendiceFEDTO Apendice { get; set; }
        public CuerpoDocumentoFEDTO CuerpoDocumento { get; set; }
        public DocumentoRelacionadoFEDTO DocumentoRelacionado { get; set; }
        public ResumenFEDTO Resumen{ get; set; }
        public ExtensionFEDTO Extension { get; set; }
        public ReceptorFEDTO Receptor { get; set; }
        public EmisorConfigDTO EmisorConfig { get; set; }
        public IdentificacionConfigDTO IdentificacionConfig { get; set; }
        public IdentificacionFEDTO Identificacion { get; set; }
    }
    public enum TableFE { 
       ABONO=1,
       ResolucionCredito = 2
    }
}
