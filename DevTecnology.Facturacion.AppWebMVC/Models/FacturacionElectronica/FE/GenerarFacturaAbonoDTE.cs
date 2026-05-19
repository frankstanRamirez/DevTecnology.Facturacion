namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FE
{
    public class GenerarFacturaAbonoDTE
    {
        public long IdAbono { get; set; } = 0;
        public DateTime? FechaEmisionAlternativa { get; set; } = null;
        public bool IsContigencia { get;set; } = false;
        public ContegenciaDTO? Contegencia { get; set; } = null;
        public class ContegenciaDTO
        {

        }
    }
}
