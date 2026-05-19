namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.CCFE
{
    public class PagoDTO
    {
        public int Codigo { get; set; }
        public decimal MontoPago { get; set; }
        public string Referencia { get; set; }
        public int Plazo { get; set; }
        public int Periodo { get; set; }
    }
}
