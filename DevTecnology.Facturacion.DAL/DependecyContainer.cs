using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.DAL.FacturacionElectronica;
using DevTecnology.Facturacion.DAL.FacturacionElectronica.FEFSE;
using DevTecnology.Facturacion.EN.PedidoENs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DevTecnology.Facturacion.DAL
{
    public static partial class DependecyContainer
    {
        public static IServiceCollection AddDALDependecies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ASCOBRADbContext>(options =>
            options.UseMySql(configuration.GetConnectionString("Conn"), ServerVersion.AutoDetect(configuration.GetConnectionString("Conn"))));

            services.AddScoped<IUsuarioBL, UsuarioDAL>();
            services.AddScoped<IClienteBL, ClienteDAL>();
            services.AddScoped<IVentaBL, VentaDAL>();
            services.AddScoped<IBodegaBL, BodegaDAL>();
            services.AddScoped<IInventarioBL, InventarioDAL>();
            services.AddScoped<IProductoUnidadesBL, ProductoUnidadesDAL>();
            services.AddScoped<ISucursalBL, SucursalDAL>();
            services.AddScoped<IProveedorBL, ProveedorDAL>();
            services.AddScoped<ICompraBL, CompraDAL>();
            services.AddScoped<IMesaBL, MesaDAL>();
            services.AddScoped<IPedidoBL, PedidoDAL>();
            services.AddScoped<IMesaTokenBL, MesaTokenDAL>();
            services.AddScoped<ICategoriaBL, CategoriaDAL>();
            services.AddScoped<ITrasladoBodegaBL, BodegaDAL>();
            services.AddScoped<IAjusteBL, AjusteDAL>();
            services.AddScoped<ICajaBL, CajaDAL>();
            services.AddScoped<ITurnosCajaBL, TurnosCajaDAL>();
            services.AddScoped<IArqueoCajaBL, ArqueoCajaDAL>();
            services.AddScoped<IPreventaBL, PreventaDAL>();

            AddFacturacionElectronicaDependecies(services, configuration); 
            return services;
        }
    }
}
