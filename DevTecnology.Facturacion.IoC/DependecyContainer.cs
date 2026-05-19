
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using DevTecnology.Facturacion.DAL;
using DevTecnology.Facturacion.FESV;
namespace DevTecnology.Facturacion.IoC
{
    public static class DependecyContainer
    {
        public static IServiceCollection AddIoCDependecies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDALDependecies(configuration);
            services.AddFESVDependecies(configuration);
            //services.AddMockDependecies();
            return services;
        }
    }
}
