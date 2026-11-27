using Application.DTOs;
using Application.Interfaces;
using PosExpress.UI;
using Spectre.Console;

namespace PosExpress.Handlers;

public class CodigoBarraHandler
{
    private readonly ICodigoBarraService _codigoBarraService;
    private readonly IConsultaService _consultaService;

    public CodigoBarraHandler(
        ICodigoBarraService codigoBarraService,
        IConsultaService consultaService)
    {
        _codigoBarraService = codigoBarraService;
        _consultaService = consultaService;
    }

    public async Task EjecutarAsync(CancellationToken cancellationToken = default)
    {
        ConsoleHelper.EscribirTitulo("Transacción 2: Asignar Código de Barras a Producto");

        var productos = await _consultaService.ListarInventarioAsync(soloActivos: true, cancellationToken);
        if (productos.Count == 0)
        {
            ConsoleHelper.EscribirAdvertencia("No hay productos activos disponibles.");
            return;
        }

        var tabla = ConsoleHelper.CrearTabla("Id", "Producto", "UniqueCodigo ERP", "Códigos actuales");
        foreach (var p in productos)
        {
            tabla.AddRow(
                p.IdProducto.ToString(),
                Markup.Escape(p.Nombre),
                Markup.Escape(p.UniqueCodigoErp ?? "-"),
                p.CantidadCodigosBarra.ToString());
        }

        AnsiConsole.Write(tabla);
        AnsiConsole.WriteLine();

        var producto = ConsoleHelper.SeleccionarOpcion(
            "Selecciona el producto al que deseas asignar un nuevo código de barras:",
            productos,
            p => $"[{p.IdProducto}] {p.Nombre} (ERP: {p.UniqueCodigoErp ?? "N/A"})");

        var result = await _codigoBarraService.AsignarCodigoBarraAsync(producto.IdProducto, cancellationToken);

        AnsiConsole.WriteLine();
        ConsoleHelper.EscribirExito("Código de barras asignado correctamente.");
        MostrarComprobante(result, producto.Nombre);
    }

    private static void MostrarComprobante(AsignarCodigoBarraResult result, string nombreProducto)
    {
        var grid = new Grid();
        grid.AddColumn(new GridColumn().Width(24));
        grid.AddColumn();

        grid.AddRow("[grey]ID Código de Barra:[/]", $"[bold white]{result.IdCodigoBarra}[/]");
        grid.AddRow("[grey]Producto:[/]", $"[white]#{result.IdProducto} — {Markup.Escape(nombreProducto)}[/]");
        grid.AddRow("[grey]UniqueCodigo generado:[/]", $"[bold cyan1]{Markup.Escape(result.UniqueCodigo)}[/]");
        grid.AddRow("[grey]Estado:[/]", result.Activo ? "[bold green]Activo[/]" : "[red]Inactivo[/]");

        var panel = new Panel(grid)
            .Header("[bold green] Comprobante — Asignación de Código de Barras [/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Green);

        AnsiConsole.Write(panel);
    }
}
