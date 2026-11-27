using Application.Interfaces;
using Application.Services;
using Application.Strategies;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IReglasNegocioStrategy, ReglasBaseStrategy>();
        services.AddSingleton<IReglasNegocioStrategy, ReglasGanaMaxStrategy>();
        services.AddSingleton<IEstrategiaNegocioManager, EstrategiaNegocioManager>();
        services.AddSingleton<ICodigoUnicoGenerator, CodigoUnicoGenerator>();

        services.AddScoped<IProductoService, ProductoService>();
        services.AddScoped<ICodigoBarraService, CodigoBarraService>();
        services.AddScoped<ICategoriaProductoService, CategoriaProductoService>();
        services.AddScoped<IVentaService, VentaService>();
        services.AddScoped<IConsultaService, ConsultaService>();

        return services;
    }
}
