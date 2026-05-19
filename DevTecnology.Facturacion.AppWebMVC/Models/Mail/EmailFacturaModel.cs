namespace DevTecnology.Facturacion.AppWebMVC.Models.Mail
{
    public class EmailFacturaModel
    {
        public string ReceptorNombre { get; set; }
        public string DocumentoCodigo { get; set; }
        public string SucursalNombre { get; set; } = "SUCURSAL ";
        public string LogoUrl { get; set; }
        public string SucursalTelefono { get; set; }
        public string MensajePersonalizado { get; set; }
        public string BotonUrl { get; set; }
        public string BotonTexto { get; set; }
        public byte[]? img { get; set; }
        public string? LogoBase64 { get; set; }

    }
}
