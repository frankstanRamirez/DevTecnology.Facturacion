using DevTecnology.Facturacion.DAL.FacturacionElectronica;

namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica
{
    public class FEConfig
    {
        public FirmadorConfig Firmador { get; set; }
        public GOSVConfig GOSV { get; set; }
        public string FacturacionElectronicaActiva { get; set; }
    }

    public class FirmadorConfig
    {
        public string API { get; set; }
        public string NIT { get; set; }
        public string PasswordPri { get; set; }
    }

    public class GOSVConfig
    {
        public string API { get; set; }
        public string User { get; set; }
        public string Pwd { get; set; }
        public string Ambiente { get; set; }
        public string Consulta { get; set; }
    }

}
