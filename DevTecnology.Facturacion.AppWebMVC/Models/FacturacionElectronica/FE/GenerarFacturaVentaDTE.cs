namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FE
{
    public class GenerarFacturaVentaDTE
    {
        public long IdVenta { get; set; }
        public DateTime? FechaEmisionAlternativa { get; set; }
        public bool IsContigencia { get; set; }
        public string? ClienteAnonimoNombre { get; set; }
        public string? ClienteAnonimoCorreo { get; set; }
        public int? IdSucursal { get; set; }
    }
}
