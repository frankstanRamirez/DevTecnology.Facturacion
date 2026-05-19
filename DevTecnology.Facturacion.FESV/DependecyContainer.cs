using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using DevTecnology.Facturacion.BL.Interfaces;
namespace DevTecnology.Facturacion.FESV
{
    public static class DependecyContainer
    {
        public static IServiceCollection AddFESVDependecies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient("APIFirmador", c =>
             {
                 c.BaseAddress = new Uri(configuration["FE:Firmador:API"]);
             });

            services.AddHttpClient("APIGobSV", c =>
            {
                c.BaseAddress = new Uri(configuration["FE:GOSV:API"]);
            });
            services.AddScoped<IFirmadorFESV, FirmadorFESV>();
            services.AddScoped<IGOFESV, GOFESV>();
            return services;
        }
    }
}
