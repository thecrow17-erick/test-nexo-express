using Application.Interfaces;
using PosExpress.UI;
using Spectre.Console;

namespace PosExpress.Handlers;

public class ConsultaHandler
{
    private readonly IConsultaService _consultaService;

    public ConsultaHandler(IConsultaService consultaService)
    {
        _consultaService = consultaService;
    }

    public async Task MostrarInventarioAsync(CancellationToken cancellationToken = default)
    {
        ConsoleHelper.EscribirTitulo("Catálogo e Inventario (Esquemas express + erp)");

        var inventario = await _consultaService.ListarInventarioAsync(soloActivos: false, cancellationToken);
        if (inventario.Count == 0)
        {
            ConsoleHelper.EscribirAdvertencia("No hay productos registrados todavía.");
            return;
        }

        var tabla = ConsoleHelper.CrearTabla(
            "Id",
            "Producto",
            "Tipo",
            "Costo",
            "Precio",
            "Stock",
            "UniqueCodigo ERP",
            "Cats",
            "C.Barra",
            "Estado");

        foreach (var p in inventario)
        {
            var costoTexto = p.Costo.HasValue ? $"${p.Costo.Value:N2}" : "[grey]-[/]";
            var stockTexto = p.Stock.HasValue
                ? (p.Stock.Value > 10 ? $"[green]{p.Stock.Value}[/]" : p.Stock.Value > 0 ? $"[yellow]{p.Stock.Value}[/]" : "[red]0[/]")
                : "[red]Sin ERP[/]";
            var estadoTexto = p.Activo ? "[green]Activo[/]" : "[red]Inactivo[/]";

            tabla.AddRow(
                p.IdProducto.ToString(),
                Markup.Escape(p.Nombre),
                Markup.Escape(p.TipoProducto),
                costoTexto,
                $"[bold]${p.Precio:N2}[/]",
                stockTexto,
                $"[cyan1]{Markup.Escape(p.UniqueCodigoErp ?? "-")}[/]",
                p.CantidadCategorias == 1 ? "[green]1[/]" : p.CantidadCategorias.ToString(),
                p.CantidadCodigosBarra.ToString(),
                estadoTexto);
        }

        AnsiConsole.Write(tabla);
        ConsoleHelper.EscribirInfo($"Total de productos en catálogo: {inventario.Count}.");
    }

    public async Task MostrarHistorialVentasAsync(CancellationToken cancellationToken = default)
    {
        ConsoleHelper.EscribirTitulo("Historial de Ventas Express");

        var ventas = await _consultaService.ListarHistorialVentasAsync(cancellationToken);
        if (ventas.Count == 0)
        {
            ConsoleHelper.EscribirAdvertencia("No hay ventas registradas todavía.");
            return;
        }

        var tabla = ConsoleHelper.CrearTabla(
            "Id",
            "Fecha",
            "Cliente",
            "Producto",
            "UniqueProducto",
            "Cant.",
            "Precio",
            "Descuento",
            "Total");

        foreach (var v in ventas)
        {
            var descuentoTexto = v.Descuento.HasValue
                ? $"[green]-${v.Descuento.Value:N2}[/]"
                : "[grey]Sin desc.[/]";

            tabla.AddRow(
                v.Id.ToString(),
                v.Fecha.ToString("yyyy-MM-dd HH:mm"),
                Markup.Escape(v.Cliente ?? "Consumidor final"),
                Markup.Escape(v.Producto),
                $"[cyan1]{Markup.Escape(v.UniqueProducto ?? "-")}[/]",
                v.Cantidad.ToString(),
                $"${v.Precio:N2}",
                descuentoTexto,
                $"[bold green]${v.Total:N2}[/]");
        }

        AnsiConsole.Write(tabla);
        ConsoleHelper.EscribirInfo($"Total de ventas registradas: {ventas.Count} | Acumulado: ${ventas.Sum(v => v.Total):N2}.");
    }
}
