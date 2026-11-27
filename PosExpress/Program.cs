using System.Text;
using Application;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Persistence;
using Persistence.Context;
using Persistence.Seeders;
using PosExpress.Handlers;
using PosExpress.Menus;
using PosExpress.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var host = Host.CreateDefaultBuilder(args)
    .UseContentRoot(AppContext.BaseDirectory)
    .ConfigureServices((ctx, services) =>
    {
        services.AddPersistence(ctx.Configuration);
        services.AddApplication();

        services.AddSingleton<MenuPrincipal>();
        services.AddScoped<ProductoHandler>();
        services.AddScoped<CodigoBarraHandler>();
        services.AddScoped<CategoriaProductoHandler>();
        services.AddScoped<VentaHandler>();
        services.AddScoped<ConsultaHandler>();
        services.AddScoped<DemoHandler>();
    })
    .Build();

if (args.Contains("--seed", StringComparer.OrdinalIgnoreCase))
{
    await using var seedScope = host.Services.CreateAsyncScope();
    var context = seedScope.ServiceProvider.GetRequiredService<AppDbContext>();

    var seeded = await DbSeeder.SeedAsync(context);
    if (seeded)
    {
        ConsoleHelper.EscribirExito("Seeder ejecutado: datos de prueba insertados correctamente.");
    }
    else
    {
        ConsoleHelper.EscribirInfo("Seeder omitido: la base de datos ya contiene datos de prueba.");
    }

    return;
}

if (!await VerificarConexionBaseDatosAsync(host.Services))
{
    return;
}

if (args.Contains("--demo", StringComparer.OrdinalIgnoreCase))
{
    await using var demoScope = host.Services.CreateAsyncScope();
    var demoHandler = demoScope.ServiceProvider.GetRequiredService<DemoHandler>();
    await demoHandler.EjecutarAsync();
    return;
}

var menu = host.Services.GetRequiredService<MenuPrincipal>();
await menu.EjecutarAsync();

static async Task<bool> VerificarConexionBaseDatosAsync(IServiceProvider services)
{
    try
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (!await context.Database.CanConnectAsync())
        {
            ConsoleHelper.EscribirError(
                "No se pudo conectar a SQL Server (PosExpressDb). Verifica que el contenedor Docker esté activo y que la migración haya sido aplicada (--seed).");
            return false;
        }

        return true;
    }
    catch (Exception ex)
    {
        ConsoleHelper.EscribirError($"Error al conectar con SQL Server: {ex.Message}");
        return false;
    }
}
