using Application.DTOs;
using Application.Interfaces;
using Application.Strategies;
using PosExpress.UI;
using Spectre.Console;

namespace PosExpress.Handlers;

public class ProductoHandler
{
    private readonly IProductoService _productoService;
    private readonly IConsultaService _consultaService;

    public ProductoHandler(
        IProductoService productoService,
        IConsultaService consultaService)
    {
        _productoService = productoService;
        _consultaService = consultaService;
    }

    public async Task EjecutarAsync(CancellationToken cancellationToken = default)
    {
        ConsoleHelper.EscribirTitulo("Transacción 1: Registrar Nuevo Producto ERP");

        var tipos = await _consultaService.ListarTiposProductoAsync(cancellationToken);
        if (tipos.Count == 0)
        {
            ConsoleHelper.EscribirAdvertencia("No hay tipos de producto registrados en la base de datos.");
            return;
        }

        var tablaTipos = ConsoleHelper.CrearTabla("Id", "Tipo de Producto");
        foreach (var tipo in tipos)
        {
            tablaTipos.AddRow(tipo.IdTipoProducto.ToString(), Markup.Escape(tipo.Descripcion));
        }

        AnsiConsole.Write(tablaTipos);
        AnsiConsole.WriteLine();

        var tipoSeleccionado = ConsoleHelper.SeleccionarOpcion(
            "Selecciona el tipo de producto:",
            tipos,
            t => $"[{t.IdTipoProducto}] {t.Descripcion}");

        var nombre = ConsoleHelper.LeerTextoObligatorio("Nombre del producto", 150);
        var fechaVencimiento = ConsoleHelper.LeerFecha("Fecha de vencimiento");
        var observaciones = ConsoleHelper.LeerTextoOpcional("Observaciones", 500);
        var costo = ConsoleHelper.LeerDecimal("Costo unitario", 0m);
        var stockInicial = ConsoleHelper.LeerEntero("Stock inicial", 0);

        var request = new RegistrarProductoErpRequest(
            nombre,
            fechaVencimiento,
            observaciones,
            tipoSeleccionado.IdTipoProducto,
            costo,
            stockInicial);

        var result = await _productoService.RegistrarProductoErpAsync(request, cancellationToken);

        AnsiConsole.WriteLine();
        ConsoleHelper.EscribirExito("Producto ERP registrado correctamente.");
        MostrarComprobante(result, tipoSeleccionado.Descripcion);
    }

    private static void MostrarComprobante(ProductoErpResult result, string tipoDescripcion)
    {
        var margenTexto = result.EstrategiaAplicada == TipoEstrategia.GanaMax ? "80% (x1.80)" : "50% (x1.50)";

        var grid = new Grid();
        grid.AddColumn(new GridColumn().Width(24));
        grid.AddColumn();

        grid.AddRow("[grey]ID Producto:[/]", $"[bold white]{result.IdProducto}[/]");
        grid.AddRow("[grey]Nombre:[/]", $"[white]{Markup.Escape(result.Nombre)}[/]");
        grid.AddRow("[grey]Tipo:[/]", $"[white]{Markup.Escape(tipoDescripcion)}[/]");
        grid.AddRow("[grey]UniqueCodigo ERP:[/]", $"[bold cyan1]{Markup.Escape(result.UniqueCodigo)}[/]");
        grid.AddRow("[grey]Costo registrado:[/]", $"[white]${result.Costo:N2}[/]");
        grid.AddRow("[grey]Estrategia aplicada:[/]", $"[bold magenta1]{result.EstrategiaAplicada}[/] ({margenTexto})");
        grid.AddRow("[grey]Precio calculado (R1):[/]", $"[bold green]${result.PrecioCalculado:N2}[/]");
        grid.AddRow("[grey]Stock inicial:[/]", $"[bold white]{result.Stock}[/]");

        var panel = new Panel(grid)
            .Header("[bold green] Comprobante — Nuevo Producto ERP [/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Green);

        AnsiConsole.Write(panel);
    }
}
