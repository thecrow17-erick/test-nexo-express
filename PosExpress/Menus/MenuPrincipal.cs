using Application.Strategies;
using Domain.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using PosExpress.Handlers;
using PosExpress.UI;
using Spectre.Console;

namespace PosExpress.Menus;

public class MenuPrincipal
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IEstrategiaNegocioManager _estrategiaManager;

    public MenuPrincipal(
        IServiceScopeFactory scopeFactory,
        IEstrategiaNegocioManager estrategiaManager)
    {
        _scopeFactory = scopeFactory;
        _estrategiaManager = estrategiaManager;
    }

    public async Task EjecutarAsync(CancellationToken cancellationToken = default)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            ConsoleHelper.EscribirCabeceraFija(_estrategiaManager.EstrategiaActual.Tipo);

            var seleccion = AnsiConsole.Prompt(
                new SelectionPrompt<MenuOpcion>()
                    .Title("[bold white]Selecciona una operación[/] [grey](usa ↑ ↓ y Enter)[/]:")
                    .PageSize(18)
                    .HighlightStyle(new Style(Color.Black, Color.Cyan1, Decoration.Bold))
                    .UseConverter(o => o.Etiqueta)
                    .AddChoiceGroup(
                        new MenuOpcion(MenuAccion.Grupo, "[bold cyan1]── Transacciones ──[/]"),
                        [
                            new MenuOpcion(MenuAccion.NuevoProductoErp, "1. Registrar Nuevo Producto ERP"),
                            new MenuOpcion(MenuAccion.AsignarCodigoBarra, "2. Asignar Código de Barras a Producto"),
                            new MenuOpcion(MenuAccion.AsignarCategoria, "3. Asignar Categoría a Producto"),
                            new MenuOpcion(MenuAccion.RegistrarVenta, "4. Registrar Venta Express")
                        ])
                    .AddChoiceGroup(
                        new MenuOpcion(MenuAccion.Grupo, "[bold magenta1]── Estrategia de Negocio ──[/]"),
                        [
                            new MenuOpcion(MenuAccion.CambiarEstrategia, "5. Cambiar estrategia activa (Base <-> GanaMax)")
                        ])
                    .AddChoiceGroup(
                        new MenuOpcion(MenuAccion.Grupo, "[bold green]── Consultas de Verificación ──[/]"),
                        [
                            new MenuOpcion(MenuAccion.VerInventario, "6. Ver Catálogo e Inventario (Express + ERP)"),
                            new MenuOpcion(MenuAccion.VerHistorialVentas, "7. Ver Historial de Ventas")
                        ])
                    .AddChoiceGroup(
                        new MenuOpcion(MenuAccion.Grupo, "[bold yellow]── Demostración ──[/]"),
                        [
                            new MenuOpcion(MenuAccion.EjecutarDemo, "8. Ejecutar Escenarios de Demostración (Base + GanaMax)")
                        ])
                    .AddChoiceGroup(
                        new MenuOpcion(MenuAccion.Grupo, "[bold grey]── Sistema ──[/]"),
                        [
                            new MenuOpcion(MenuAccion.Salir, "0. Salir")
                        ]));

            if (seleccion.Accion == MenuAccion.Salir)
            {
                ConsoleHelper.EscribirInfo("Saliendo de PosExpress. ¡Hasta luego!");
                return;
            }

            try
            {
                await EjecutarAccionAsync(seleccion.Accion, cancellationToken);
            }
            catch (OperacionCanceladaException)
            {
                AnsiConsole.WriteLine();
                ConsoleHelper.EscribirInfo("Operación cancelada. Volviendo al menú principal.");
            }
            catch (BusinessRuleException ex)
            {
                AnsiConsole.WriteLine();
                ConsoleHelper.EscribirAdvertencia($"Regla de negocio: {ex.Message}");
            }
            catch (Exception ex)
            {
                AnsiConsole.WriteLine();
                ConsoleHelper.EscribirError($"Error técnico inesperado: {ex.Message}");
            }

            ConsoleHelper.Pausar();
        }
    }

    private async Task EjecutarAccionAsync(MenuAccion accion, CancellationToken cancellationToken)
    {
        if (accion == MenuAccion.CambiarEstrategia)
        {
            CambiarEstrategia();
            return;
        }

        if (accion == MenuAccion.EjecutarDemo)
        {
            await using var demoScope = _scopeFactory.CreateAsyncScope();
            var demoHandler = demoScope.ServiceProvider.GetRequiredService<DemoHandler>();
            await demoHandler.EjecutarAsync(cancellationToken);
            return;
        }

        // Cada operación corre en su propio AsyncServiceScope (DbContext + UnitOfWork frescos)
        await using var scope = _scopeFactory.CreateAsyncScope();
        var sp = scope.ServiceProvider;

        switch (accion)
        {
            case MenuAccion.NuevoProductoErp:
                await sp.GetRequiredService<ProductoHandler>().EjecutarAsync(cancellationToken);
                break;

            case MenuAccion.AsignarCodigoBarra:
                await sp.GetRequiredService<CodigoBarraHandler>().EjecutarAsync(cancellationToken);
                break;

            case MenuAccion.AsignarCategoria:
                await sp.GetRequiredService<CategoriaProductoHandler>().EjecutarAsync(cancellationToken);
                break;

            case MenuAccion.RegistrarVenta:
                await sp.GetRequiredService<VentaHandler>().EjecutarAsync(cancellationToken);
                break;

            case MenuAccion.VerInventario:
                await sp.GetRequiredService<ConsultaHandler>().MostrarInventarioAsync(cancellationToken);
                break;

            case MenuAccion.VerHistorialVentas:
                await sp.GetRequiredService<ConsultaHandler>().MostrarHistorialVentasAsync(cancellationToken);
                break;
        }
    }

    private void CambiarEstrategia()
    {
        var actual = _estrategiaManager.EstrategiaActual.Tipo;
        var nueva = actual == TipoEstrategia.Base
            ? TipoEstrategia.GanaMax
            : TipoEstrategia.Base;

        _estrategiaManager.CambiarEstrategia(nueva);

        AnsiConsole.WriteLine();
        ConsoleHelper.EscribirExito($"Estrategia cambiada de {actual} a {nueva}.");

        if (nueva == TipoEstrategia.GanaMax)
        {
            ConsoleHelper.EscribirInfo("Reglas vigentes GanaMax: Margen 80% | Descuento 10% (1 cat.) | Stock remanente > 10.");
        }
        else
        {
            ConsoleHelper.EscribirInfo("Reglas vigentes Base: Margen 50% | Descuento 30% (1 cat.) | Stock disponible >= Cantidad.");
        }
    }

    private enum MenuAccion
    {
        Grupo,
        NuevoProductoErp,
        AsignarCodigoBarra,
        AsignarCategoria,
        RegistrarVenta,
        CambiarEstrategia,
        VerInventario,
        VerHistorialVentas,
        EjecutarDemo,
        Salir
    }

    private sealed record MenuOpcion(MenuAccion Accion, string Etiqueta);
}
