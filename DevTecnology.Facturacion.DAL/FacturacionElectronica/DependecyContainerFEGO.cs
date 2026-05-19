using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.DAL.FacturacionElectronica;
using DevTecnology.Facturacion.DAL.FacturacionElectronica.FEFSE;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace DevTecnology.Facturacion.DAL
{
    public static partial class DependecyContainer
    {
        private static void AddFacturacionElectronicaDependecies(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IFEBL, FEDAL>();
            services.AddScoped<IFEGOSVDataBL, FEGOSVDataDAL>();
            services.AddScoped<IIdentificacionConfigBL, IdentificacionConfigDAL>();
            services.AddScoped<IEmisorConfigBL, EmisorConfigDAL>();
            services.AddScoped<IProductoBL, ProductoDAL>();
            services.AddScoped<ITipoItemBL, TipoItemDAL>();
            services.AddScoped<IUnidadMedidaBL, UnidadMedidaDAL>();
            services.AddScoped<ISujetoExcluidoBL, SujetoExcluidoDAL>();
            services.AddScoped<ITipoDocumento, TipoDocumentoDAL>();
            services.AddScoped<ICodigoActividadBL, CodigoActividadDAL>();


        }
    }
}
