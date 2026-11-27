using Microsoft.Extensions.Hosting;
using Persistence;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((ctx, services) =>
    {
        services.AddPersistence(ctx.Configuration);
    })
    .Build();

Console.WriteLine("PosExpress listo.");
