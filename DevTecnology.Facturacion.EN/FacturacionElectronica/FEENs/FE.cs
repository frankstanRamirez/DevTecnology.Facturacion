using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevTecnology.Facturacion.EN.FacturacionElectronica;

namespace DevTecnology.Facturacion.EN.FEENs
{
    public class FE
    {
        public int Id { get; set; }
        //public byte Table { get; set; }
        //public long IdRow { get; set; }


        public OtrosDocumentosFE OtrosDocumentosFE { get; set; }
        public ApendiceFE ApendiceFE { get; set; }
        public CuerpoDocumentoFE CuerpoDocumentoFE { get; set; }
        public EmisorFE EmisorFE { get; set; }
        public DocumentoRelacionadoFE DocumentoRelacionadoFE { get; set; }
        public ResumenFE ResumenFE { get; set; }
        public ExtensionFE ExtensionFE { get; set; }
        public ReceptorFE ReceptorFE { get; set; }
        public EmisorConfig EmisorConfig { get; set; }
        public IdentificacionConfig IdentificacionConfig { get; set; }
        public IdentificacionFE IdentificacionFE { get; set; }

    }
}
