using Application.DTOs;
using Application.Interfaces;
using PosExpress.UI;
using Spectre.Console;

namespace PosExpress.Handlers;

public class CategoriaProductoHandler
{
    private readonly ICategoriaProductoService _categoriaProductoService;
    private readonly IConsultaService _consultaService;

    public CategoriaProductoHandler(
        ICategoriaProductoService categoriaProductoService,
        IConsultaService consultaService)
    {
        _categoriaProductoService = categoriaProductoService;
        _consultaService = consultaService;
    }

    public async Task EjecutarAsync(CancellationToken cancellationToken = default)
    {
        ConsoleHelper.EscribirTitulo("Transacción 3: Asignar Categoría a Producto");

        var productos = await _consultaService.ListarInventarioAsync(soloActivos: true, cancellationToken);
        if (productos.Count == 0)
        {
            ConsoleHelper.EscribirAdvertencia("No hay productos activos disponibles.");
            return;
        }

        var categorias = await _consultaService.ListarCategoriasActivasAsync(cancellationToken);
        if (categorias.Count == 0)
        {
            ConsoleHelper.EscribirAdvertencia("No hay categorías activas disponibles.");
            return;
        }

        var tablaProductos = ConsoleHelper.CrearTabla("Id", "Producto", "UniqueCodigo ERP", "#Categorías");
        foreach (var p in productos)
        {
            tablaProductos.AddRow(
                p.IdProducto.ToString(),
                Markup.Escape(p.Nombre),
                Markup.Escape(p.UniqueCodigoErp ?? "-"),
                p.CantidadCategorias.ToString());
        }

        AnsiConsole.Write(tablaProductos);
        AnsiConsole.WriteLine();

        var producto = ConsoleHelper.SeleccionarOpcion(
            "Selecciona el producto:",
            productos,
            p => $"[{p.IdProducto}] {p.Nombre} (Categorías actuales: {p.CantidadCategorias})");

        AnsiConsole.WriteLine();

        var tablaCategorias = ConsoleHelper.CrearTabla("Id", "Categoría", "Categoría Padre");
        foreach (var c in categorias)
        {
            tablaCategorias.AddRow(
                c.IdCategoria.ToString(),
                Markup.Escape(c.Descripcion),
                Markup.Escape(c.CategoriaPadre ?? "(Raíz)"));
        }

        AnsiConsole.Write(tablaCategorias);
        AnsiConsole.WriteLine();

        var categoria = ConsoleHelper.SeleccionarOpcion(
            "Selecciona la categoría a asignar:",
            categorias,
            c => c.CategoriaPadre is null
                ? $"[{c.IdCategoria}] {c.Descripcion}"
                : $"[{c.IdCategoria}] {c.Descripcion} (Padre: {c.CategoriaPadre})");

        var result = await _categoriaProductoService.AsignarCategoriaAsync(
            producto.IdProducto,
            categoria.IdCategoria,
            cancellationToken);

        AnsiConsole.WriteLine();
        ConsoleHelper.EscribirExito("Categoría asignada correctamente.");
        MostrarComprobante(result);
    }

    private static void MostrarComprobante(AsignarCategoriaResult result)
    {
        var estadoDescuento = result.TotalCategoriasProducto == 1
            ? "[bold green]APLICA DESCUENTO (tiene exactamente 1 categoría: 30% Base / 10% GanaMax)[/]"
            : $"[bold yellow]SIN DESCUENTO (tiene {result.TotalCategoriasProducto} categorías; solo aplica con exactamente 1)[/]";

        var grid = new Grid();
        grid.AddColumn(new GridColumn().Width(24));
        grid.AddColumn();

        grid.AddRow("[grey]ID Detalle:[/]", $"[bold white]{result.IdDetalle}[/]");
        grid.AddRow("[grey]Producto:[/]", $"[white]#{result.IdProducto} — {Markup.Escape(result.NombreProducto)}[/]");
        grid.AddRow("[grey]Categoría asignada:[/]", $"[cyan1]#{result.IdCategoria} — {Markup.Escape(result.NombreCategoria)}[/]");
        grid.AddRow("[grey]Fecha de asignación:[/]", $"[white]{result.FechaCreacion:yyyy-MM-dd HH:mm:ss}[/]");
        grid.AddRow("[grey]Total categorías:[/]", $"[bold white]{result.TotalCategoriasProducto}[/]");
        grid.AddRow("[grey]Regla 3 (Descuento):[/]", estadoDescuento);

        var panel = new Panel(grid)
            .Header("[bold green] Comprobante — Asignación de Categoría [/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Green);

        AnsiConsole.Write(panel);
    }
}
