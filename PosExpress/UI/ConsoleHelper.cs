using System.Globalization;
using Application.Strategies;
using Spectre.Console;

namespace PosExpress.UI;

public sealed class OperacionCanceladaException : Exception
{
    public OperacionCanceladaException() : base("Operación cancelada por el usuario.")
    {
    }
}

public static class ConsoleHelper
{
    private const string ComandoCancelar = "cancelar";

    public static void EscribirCabeceraFija(TipoEstrategia estrategia)
    {
        if (!Console.IsOutputRedirected)
        {
            AnsiConsole.Clear();
        }

        var esGanaMax = estrategia == TipoEstrategia.GanaMax;
        var borderColor = esGanaMax ? Color.Magenta1 : Color.Cyan1;
        var badge = esGanaMax
            ? "[bold white on magenta1] ESTRATEGIA ACTIVA: GANAMAX [/]"
            : "[bold black on cyan1] ESTRATEGIA ACTIVA: BASE [/]";

        var reglas = esGanaMax
            ? "[magenta1]Margen:[/] [bold]80%[/] (Costo x 1.80)  │  [magenta1]Desc. (1 cat.):[/] [bold]10%[/]  │  [magenta1]Stock:[/] [bold]Remanente > 10[/]"
            : "[cyan1]Margen:[/] [bold]50%[/] (Costo x 1.50)  │  [cyan1]Desc. (1 cat.):[/] [bold]30%[/]  │  [cyan1]Stock:[/] [bold]Disponible >= Cantidad (> 0)[/]";

        var contenido = new Markup(
            $"[bold white]PosExpress[/] [grey]— Sistema POS Express + ERP[/]\n" +
            $"{badge}\n" +
            $"{reglas}");

        var panel = new Panel(contenido)
            .Border(BoxBorder.Rounded)
            .BorderColor(borderColor)
            .Expand()
            .Padding(1, 0, 1, 0);

        AnsiConsole.Write(panel);
        AnsiConsole.WriteLine();
    }

    public static void EscribirTitulo(string titulo)
    {
        AnsiConsole.Write(
            new Rule($"[bold cyan1]{Markup.Escape(titulo)}[/]")
                .LeftJustified()
                .RuleStyle("grey"));
        AnsiConsole.WriteLine();
    }

    public static void EscribirExito(string mensaje)
    {
        AnsiConsole.MarkupLine($"[bold green]✔ {Markup.Escape(mensaje)}[/]");
    }

    public static void EscribirAdvertencia(string mensaje)
    {
        AnsiConsole.MarkupLine($"[bold yellow]⚠ {Markup.Escape(mensaje)}[/]");
    }

    public static void EscribirError(string mensaje)
    {
        AnsiConsole.MarkupLine($"[bold red]✖ {Markup.Escape(mensaje)}[/]");
    }

    public static void EscribirInfo(string mensaje)
    {
        AnsiConsole.MarkupLine($"[cyan1]ℹ {Markup.Escape(mensaje)}[/]");
    }

    public static Table CrearTabla(params string[] columnas)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Grey);

        foreach (var columna in columnas)
        {
            table.AddColumn(new TableColumn($"[bold cyan1]{Markup.Escape(columna)}[/]"));
        }

        return table;
    }

    public static string LeerTextoObligatorio(string etiqueta, int maxLength = 150)
    {
        while (true)
        {
            var valor = AnsiConsole.Prompt(
                new TextPrompt<string>($"[white]{Markup.Escape(etiqueta)}[/] [grey](o 'cancelar')[/]:")
                    .AllowEmpty());

            var limpio = valor.Trim();
            if (EsCancelacion(limpio))
            {
                throw new OperacionCanceladaException();
            }

            if (string.IsNullOrWhiteSpace(limpio))
            {
                EscribirAdvertencia("Este campo es obligatorio.");
                continue;
            }

            if (limpio.Length > maxLength)
            {
                EscribirAdvertencia($"No puede superar los {maxLength} caracteres.");
                continue;
            }

            return limpio;
        }
    }

    public static string? LeerTextoOpcional(string etiqueta, int maxLength = 500)
    {
        while (true)
        {
            var valor = AnsiConsole.Prompt(
                new TextPrompt<string>($"[white]{Markup.Escape(etiqueta)}[/] [grey](opcional, Enter para omitir o 'cancelar')[/]:")
                    .AllowEmpty());

            var limpio = valor.Trim();
            if (EsCancelacion(limpio))
            {
                throw new OperacionCanceladaException();
            }

            if (string.IsNullOrWhiteSpace(limpio))
            {
                return null;
            }

            if (limpio.Length > maxLength)
            {
                EscribirAdvertencia($"No puede superar los {maxLength} caracteres.");
                continue;
            }

            return limpio;
        }
    }

    public static int LeerEntero(string etiqueta, int minimo = 0)
    {
        while (true)
        {
            var valor = AnsiConsole.Prompt(
                new TextPrompt<string>($"[white]{Markup.Escape(etiqueta)}[/] [grey](>= {minimo}, o 'cancelar')[/]:")
                    .AllowEmpty());

            var limpio = valor.Trim();
            if (EsCancelacion(limpio))
            {
                throw new OperacionCanceladaException();
            }

            if (!int.TryParse(limpio, NumberStyles.Integer, CultureInfo.InvariantCulture, out var numero))
            {
                EscribirAdvertencia("Ingresa un número entero válido.");
                continue;
            }

            if (numero < minimo)
            {
                EscribirAdvertencia($"El valor debe ser mayor o igual a {minimo}.");
                continue;
            }

            return numero;
        }
    }

    public static decimal LeerDecimal(string etiqueta, decimal minimo = 0m)
    {
        while (true)
        {
            var valor = AnsiConsole.Prompt(
                new TextPrompt<string>($"[white]{Markup.Escape(etiqueta)}[/] [grey](>= {minimo:0.##}, o 'cancelar')[/]:")
                    .AllowEmpty());

            var limpio = valor.Trim();
            if (EsCancelacion(limpio))
            {
                throw new OperacionCanceladaException();
            }

            var normalizado = limpio.Replace(',', '.');
            if (!decimal.TryParse(normalizado, NumberStyles.Number, CultureInfo.InvariantCulture, out var numero))
            {
                EscribirAdvertencia("Ingresa un valor numérico válido (ejemplo: 45.50).");
                continue;
            }

            if (numero < minimo)
            {
                EscribirAdvertencia($"El valor debe ser mayor o igual a {minimo:0.##}.");
                continue;
            }

            return numero;
        }
    }

    public static DateTime LeerFecha(string etiqueta)
    {
        while (true)
        {
            var valor = AnsiConsole.Prompt(
                new TextPrompt<string>($"[white]{Markup.Escape(etiqueta)}[/] [grey](formato yyyy-MM-dd, o 'cancelar')[/]:")
                    .AllowEmpty());

            var limpio = valor.Trim();
            if (EsCancelacion(limpio))
            {
                throw new OperacionCanceladaException();
            }

            if (!DateTime.TryParseExact(
                    limpio,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var fecha))
            {
                EscribirAdvertencia("Formato de fecha inválido. Usa yyyy-MM-dd (ejemplo: 2027-06-30).");
                continue;
            }

            return fecha;
        }
    }

    public static T SeleccionarOpcion<T>(
        string titulo,
        IEnumerable<T> opciones,
        Func<T, string> formateador)
    {
        var items = opciones
            .Select(o => new OpcionSeleccion<T>(o, formateador(o), false))
            .Append(new OpcionSeleccion<T>(default, "← Cancelar y volver al menú", true))
            .ToList();

        var seleccion = AnsiConsole.Prompt(
            new SelectionPrompt<OpcionSeleccion<T>>()
                .Title($"[bold white]{Markup.Escape(titulo)}[/]")
                .PageSize(12)
                .HighlightStyle(new Style(Color.Black, Color.Cyan1, Decoration.Bold))
                .UseConverter(item => item.EsCancelacion
                    ? $"[yellow]{Markup.Escape(item.Texto)}[/]"
                    : Markup.Escape(item.Texto))
                .AddChoices(items));

        if (seleccion.EsCancelacion || seleccion.Valor is null)
        {
            throw new OperacionCanceladaException();
        }

        return seleccion.Valor;
    }

    public static void Pausar()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[grey]Presiona cualquier tecla para continuar...[/]");

        if (Console.IsInputRedirected)
        {
            Console.ReadLine();
        }
        else
        {
            Console.ReadKey(intercept: true);
        }
    }

    private static bool EsCancelacion(string valor)
    {
        return string.Equals(valor, ComandoCancelar, StringComparison.OrdinalIgnoreCase);
    }

    private sealed record OpcionSeleccion<T>(T? Valor, string Texto, bool EsCancelacion);
}
