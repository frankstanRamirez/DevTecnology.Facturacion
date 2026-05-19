namespace DevTecnology.Facturacion.AppWebMVC.Models.Helper
{

    public static class UrlConsultaFE
    {
        public static string ConstruirUrlConsulta(this IConfiguration configuration, string codigoGeneracion, DateTime fechaEmision)
        {
            string urlBase = configuration.GetValue<string>("FE:GOSV:Consulta"); 
            string ambiente = configuration.GetValue<string>("FE:GOSV:ambiente", "00");

            return $"{urlBase}ambiente={ambiente}&codGen={codigoGeneracion}&fechaEmi={fechaEmision:yyyy-MM-dd}";
        }
    }
}
