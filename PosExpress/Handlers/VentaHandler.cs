using Application.DTOs;
using Application.Interfaces;
using PosExpress.UI;
using Spectre.Console;

namespace PosExpress.Handlers;

public class VentaHandler
{
    private readonly IVentaService _ventaService;
    private readonly IConsultaService _consultaService;

    public VentaHandler(
        IVentaService ventaService,
        IConsultaService consultaService)
    {
        _ventaService = ventaService;
        _consultaService = consultaService;
    }

    public async Task EjecutarAsync(CancellationToken cancellationToken = default)
    {
        ConsoleHelper.EscribirTitulo("Transacción 4: Registrar Venta Express");

        var productos = await _consultaService.ListarInventarioAsync(soloActivos: true, cancellationToken);
        if (productos.Count == 0)
        {
            ConsoleHelper.EscribirAdvertencia("No hay productos activos disponibles para la venta.");
            return;
        }

        var tabla = ConsoleHelper.CrearTabla("Id", "Producto", "Precio", "Stock", "#Categorías", "Desc. (R3)");
        foreach (var p in productos)
        {
            var stockTexto = p.Stock.HasValue
                ? (p.Stock.Value > 10 ? $"[green]{p.Stock.Value}[/]" : p.Stock.Value > 0 ? $"[yellow]{p.Stock.Value}[/]" : "[red]0[/]")
                : "[red]Sin ERP[/]";

            var descBadge = p.CantidadCategorias == 1
                ? "[green]Sí (1 cat.)[/]"
                : "[grey]No[/]";

            tabla.AddRow(
                p.IdProducto.ToString(),
                Markup.Escape(p.Nombre),
                $"${p.Precio:N2}",
                stockTexto,
                p.CantidadCategorias.ToString(),
                descBadge);
        }

        AnsiConsole.Write(tabla);
        AnsiConsole.WriteLine();

        var producto = ConsoleHelper.SeleccionarOpcion(
            "Selecciona el producto a vender:",
            productos,
            p => $"[{p.IdProducto}] {p.Nombre} | Precio: ${p.Precio:N2} | Stock: {p.Stock?.ToString() ?? "N/A"} | Cats: {p.CantidadCategorias}");

        var cantidad = ConsoleHelper.LeerEntero("Cantidad a vender", 1);
        var cliente = ConsoleHelper.LeerTextoOpcional("Nombre del cliente", 150);

        var request = new RegistrarVentaRequest(producto.IdProducto, cantidad, cliente);
        var result = await _ventaService.RegistrarVentaAsync(request, cancellationToken);

        AnsiConsole.WriteLine();
        ConsoleHelper.EscribirExito("Venta registrada exitosamente.");
        MostrarTicketPos(result);
    }

    public static void MostrarTicketPos(VentaResult result)
    {
        var subtotal = result.PrecioUnitario * result.Cantidad;
        var descuentoTexto = result.MontoDescuento.HasValue
            ? $"[bold green]{result.PorcentajeDescuento:P0} (-${result.MontoDescuento.Value:N2})[/]"
            : "[grey]Sin descuento (NULL)[/]";

        var grid = new Grid();
        grid.AddColumn(new GridColumn().Width(24));
        grid.AddColumn();

        grid.AddRow("[grey]Ticket / Venta #:[/]", $"[bold white]{result.IdVenta}[/]");
        grid.AddRow("[grey]Fecha:[/]", $"[white]{result.Fecha:yyyy-MM-dd HH:mm:ss}[/]");
        grid.AddRow("[grey]Cliente:[/]", $"[white]{Markup.Escape(result.Cliente ?? "Consumidor final")}[/]");
        grid.AddRow("[grey]Producto:[/]", $"[bold white]{Markup.Escape(result.Producto)}[/]");
        grid.AddRow("[grey]UniqueProducto (R2):[/]", $"[bold cyan1]{Markup.Escape(result.UniqueProducto ?? "-")}[/]");
        grid.AddRow("[grey]Cantidad x Precio:[/]", $"[white]{result.Cantidad} x ${result.PrecioUnitario:N2} = ${subtotal:N2}[/]");
        grid.AddRow("[grey]Descuento (R3):[/]", descuentoTexto);
        grid.AddRow("[grey]TOTAL A PAGAR:[/]", $"[bold green]${result.Total:N2}[/]");
        grid.AddRow("[grey]Estrategia aplicada:[/]", $"[bold magenta1]{result.EstrategiaAplicada}[/]");
        grid.AddRow("[grey]Stock restante (R5):[/]", $"[bold yellow]{result.StockRestante} unidad(es)[/]");

        var panel = new Panel(grid)
            .Header("[bold green] TICKET DE VENTA — POSEXPRESS [/]")
            .Border(BoxBorder.Double)
            .BorderColor(Color.Green);

        AnsiConsole.Write(panel);
    }
}
