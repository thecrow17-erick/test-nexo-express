using Application;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Persistence;
using Persistence.Context;
using Persistence.Seeders;

var host = Host.CreateDefaultBuilder(args)
    .UseContentRoot(AppContext.BaseDirectory)
    .ConfigureServices((ctx, services) =>
    {
        services.AddPersistence(ctx.Configuration);
        services.AddApplication();
    })
    .Build();

if (args.Contains("--seed", StringComparer.OrdinalIgnoreCase))
{
    using var scope = host.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    var seeded = await DbSeeder.SeedAsync(context);
    Console.WriteLine(seeded
        ? "Seeder ejecutado: datos de prueba insertados correctamente."
        : "Seeder omitido: la base de datos ya contiene datos de prueba.");

}
Console.WriteLine("PosExpress listo.");
