using Application.DTOs;
using Application.Interfaces;
using Application.Strategies;
using Domain.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using PosExpress.UI;
using Spectre.Console;

namespace PosExpress.Handlers;

public class DemoHandler
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IEstrategiaNegocioManager _estrategiaManager;

    public DemoHandler(
        IServiceScopeFactory scopeFactory,
        IEstrategiaNegocioManager estrategiaManager)
    {
        _scopeFactory = scopeFactory;
        _estrategiaManager = estrategiaManager;
    }

    public async Task EjecutarAsync(CancellationToken cancellationToken = default)
    {
        ConsoleHelper.EscribirTitulo("Demostración Guiada: Reglas Base vs. Estrategia GanaMax");

        var (idTipo, idCat1, idCat2) = await ObtenerCatalogoBaseAsync(cancellationToken);
        var sufijo = DateTime.Now.ToString("HHmmss");

        try
        {
            // =================================================================
            // FASE 1: ESTRATEGIA BASE
            // =================================================================
            _estrategiaManager.CambiarEstrategia(TipoEstrategia.Base);
            AnsiConsole.Write(new Rule("[bold cyan1]FASE 1: ESTRATEGIA BASE[/]").LeftJustified());

            // 1.1 Nuevo Producto ERP (Costo = 100 -> Precio = 150.00)
            ProductoErpResult prodBase;
            await using (var scope = _scopeFactory.CreateAsyncScope())
            {
                var productoService = scope.ServiceProvider.GetRequiredService<IProductoService>();
                prodBase = await productoService.RegistrarProductoErpAsync(
                    new RegistrarProductoErpRequest(
                        $"Demo Base {sufijo}",
                        DateTime.Today.AddMonths(12),
                        "Producto generado por DemoHandler en estrategia Base",
                        idTipo,
                        Costo: 100.00m,
                        StockInicial: 20),
                    cancellationToken);
            }

            ConsoleHelper.EscribirExito(
                $"[Paso 1.1] Producto ERP creado (#{prodBase.IdProducto}): Costo=${prodBase.Costo:N2} -> " +
                $"Precio=${prodBase.PrecioCalculado:N2} (Margen 50% R1) | UniqueCodigo={prodBase.UniqueCodigo} | Stock={prodBase.Stock}");

            // 1.2 Asignar Código de Barras
            AsignarCodigoBarraResult cbBase;
            await using (var scope = _scopeFactory.CreateAsyncScope())
            {
                var cbService = scope.ServiceProvider.GetRequiredService<ICodigoBarraService>();
                cbBase = await cbService.AsignarCodigoBarraAsync(prodBase.IdProducto, cancellationToken);
            }

            ConsoleHelper.EscribirExito(
                $"[Paso 1.2] Código de barras asignado (#{cbBase.IdCodigoBarra}): UniqueCodigo={cbBase.UniqueCodigo} | Activo={cbBase.Activo}");

            // 1.3 Venta con 0 categorías -> 0% descuento (NULL)
            VentaResult venta0Cat;
            await using (var scope = _scopeFactory.CreateAsyncScope())
            {
                var ventaService = scope.ServiceProvider.GetRequiredService<IVentaService>();
                venta0Cat = await ventaService.RegistrarVentaAsync(
                    new RegistrarVentaRequest(prodBase.IdProducto, 2, "Cliente Demo 0 Cat"),
                    cancellationToken);
            }

            ConsoleHelper.EscribirExito(
                $"[Paso 1.3] Venta con 0 categorías (#{venta0Cat.IdVenta}): UniqueProducto={venta0Cat.UniqueProducto} (R2) | " +
                $"Descuento={(venta0Cat.MontoDescuento.HasValue ? $"${venta0Cat.MontoDescuento:N2}" : "NULL (0%)")} | " +
                $"Total=${venta0Cat.Total:N2} | Stock restante={venta0Cat.StockRestante}");

            // 1.4 Asignar 1.ª categoría y vender -> 30% descuento
            await using (var scope = _scopeFactory.CreateAsyncScope())
            {
                var catService = scope.ServiceProvider.GetRequiredService<ICategoriaProductoService>();
                var asign1 = await catService.AsignarCategoriaAsync(prodBase.IdProducto, idCat1, cancellationToken);
                ConsoleHelper.EscribirInfo(
                    $"[Paso 1.4a] 1.ª categoría asignada (Detalle #{asign1.IdDetalle}): {asign1.NombreCategoria} (Total categorías: {asign1.TotalCategoriasProducto})");
            }

            VentaResult venta1Cat;
            await using (var scope = _scopeFactory.CreateAsyncScope())
            {
                var ventaService = scope.ServiceProvider.GetRequiredService<IVentaService>();
                venta1Cat = await ventaService.RegistrarVentaAsync(
                    new RegistrarVentaRequest(prodBase.IdProducto, 2, "Cliente Demo 1 Cat"),
                    cancellationToken);
            }

            ConsoleHelper.EscribirExito(
                $"[Paso 1.4b] Venta con 1 categoría (#{venta1Cat.IdVenta}): Descuento={venta1Cat.PorcentajeDescuento:P0} (-${venta1Cat.MontoDescuento:N2}) (R3) | " +
                $"Total=${venta1Cat.Total:N2} | Stock restante={venta1Cat.StockRestante} (R5)");

            // 1.5 Asignar 2.ª categoría y vender -> vuelve a 0% (NULL)
            await using (var scope = _scopeFactory.CreateAsyncScope())
            {
                var catService = scope.ServiceProvider.GetRequiredService<ICategoriaProductoService>();
                var asign2 = await catService.AsignarCategoriaAsync(prodBase.IdProducto, idCat2, cancellationToken);
                ConsoleHelper.EscribirInfo(
                    $"[Paso 1.5a] 2.ª categoría asignada (Detalle #{asign2.IdDetalle}): {asign2.NombreCategoria} (Total categorías: {asign2.TotalCategoriasProducto})");
            }

            VentaResult venta2Cat;
            await using (var scope = _scopeFactory.CreateAsyncScope())
            {
                var ventaService = scope.ServiceProvider.GetRequiredService<IVentaService>();
                venta2Cat = await ventaService.RegistrarVentaAsync(
                    new RegistrarVentaRequest(prodBase.IdProducto, 1, "Cliente Demo 2 Cat"),
                    cancellationToken);
            }

            ConsoleHelper.EscribirExito(
                $"[Paso 1.5b] Venta con 2 categorías (#{venta2Cat.IdVenta}): Descuento={(venta2Cat.MontoDescuento.HasValue ? $"${venta2Cat.MontoDescuento:N2}" : "NULL (0%)")} (R3) | " +
                $"Total=${venta2Cat.Total:N2} | Stock restante={venta2Cat.StockRestante}");

            // =================================================================
            // FASE 2: ESTRATEGIA GANAMAX
            // =================================================================
            AnsiConsole.WriteLine();
            _estrategiaManager.CambiarEstrategia(TipoEstrategia.GanaMax);
            AnsiConsole.Write(new Rule("[bold magenta1]FASE 2: ESTRATEGIA GANAMAX[/]").LeftJustified());

            // 2.1 Nuevo Producto ERP (Costo = 100 -> Precio = 180.00, Stock = 15)
            ProductoErpResult prodGanaMax;
            await using (var scope = _scopeFactory.CreateAsyncScope())
            {
                var productoService = scope.ServiceProvider.GetRequiredService<IProductoService>();
                prodGanaMax = await productoService.RegistrarProductoErpAsync(
                    new RegistrarProductoErpRequest(
                        $"Demo GanaMax {sufijo}",
                        DateTime.Today.AddMonths(12),
                        "Producto generado por DemoHandler en estrategia GanaMax",
                        idTipo,
                        Costo: 100.00m,
                        StockInicial: 15),
                    cancellationToken);
            }

            ConsoleHelper.EscribirExito(
                $"[Paso 2.1] Producto ERP creado (#{prodGanaMax.IdProducto}): Costo=${prodGanaMax.Costo:N2} -> " +
                $"Precio=${prodGanaMax.PrecioCalculado:N2} (Margen 80% R1) | UniqueCodigo={prodGanaMax.UniqueCodigo} | Stock={prodGanaMax.Stock}");

            // 2.2 Asignar 1 categoría y registrar venta válida (15 - 4 = 11 > 10) -> 10% descuento
            await using (var scope = _scopeFactory.CreateAsyncScope())
            {
                var catService = scope.ServiceProvider.GetRequiredService<ICategoriaProductoService>();
                await catService.AsignarCategoriaAsync(prodGanaMax.IdProducto, idCat1, cancellationToken);
            }

            VentaResult ventaGanaMax;
            await using (var scope = _scopeFactory.CreateAsyncScope())
            {
                var ventaService = scope.ServiceProvider.GetRequiredService<IVentaService>();
                ventaGanaMax = await ventaService.RegistrarVentaAsync(
                    new RegistrarVentaRequest(prodGanaMax.IdProducto, 4, "Cliente GanaMax"),
                    cancellationToken);
            }

            ConsoleHelper.EscribirExito(
                $"[Paso 2.2] Venta GanaMax con 1 categoría (#{ventaGanaMax.IdVenta}): Descuento={ventaGanaMax.PorcentajeDescuento:P0} (-${ventaGanaMax.MontoDescuento:N2}) (R3) | " +
                $"Total=${ventaGanaMax.Total:N2} | Stock restante={ventaGanaMax.StockRestante} (> 10 válido)");

            // 2.3 Intentar venta que deja remanente = 10 (11 - 1 = 10 <= 10) -> debe bloquearse
            await using (var scope = _scopeFactory.CreateAsyncScope())
            {
                var ventaService = scope.ServiceProvider.GetRequiredService<IVentaService>();
                try
                {
                    await ventaService.RegistrarVentaAsync(
                        new RegistrarVentaRequest(prodGanaMax.IdProducto, 1, "Cliente Bloqueado"),
                        cancellationToken);

                    ConsoleHelper.EscribirError("[Paso 2.3] ERROR: la venta debía haberse bloqueado por regla GanaMax.");
                }
                catch (BusinessRuleException ex)
                {
                    ConsoleHelper.EscribirAdvertencia($"[Paso 2.3] Bloqueo esperado (Regla 4 GanaMax): {ex.Message}");
                }
            }

            // Verificar que el stock quedó intacto en 11
            await using (var scope = _scopeFactory.CreateAsyncScope())
            {
                var consultaService = scope.ServiceProvider.GetRequiredService<IConsultaService>();
                var inventario = await consultaService.ListarInventarioAsync(false, cancellationToken);
                var verificado = inventario.First(p => p.IdProducto == prodGanaMax.IdProducto);
                ConsoleHelper.EscribirExito(
                    $"[Paso 2.4] Stock verificado en BD tras bloqueo: {verificado.Stock} unidades (protegido sin cambios).");
            }
        }
        finally
        {
            // =================================================================
            // FASE 3: RETORNO A BASE
            // =================================================================
            AnsiConsole.WriteLine();
            _estrategiaManager.CambiarEstrategia(TipoEstrategia.Base);
            AnsiConsole.Write(new Rule("[bold green]FASE 3: RETORNO A ESTRATEGIA BASE[/]").LeftJustified());
            ConsoleHelper.EscribirExito("Estrategia restaurada automáticamente a Base.");
        }
    }

    private async Task<(int IdTipo, int IdCat1, int IdCat2)> ObtenerCatalogoBaseAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var consultaService = scope.ServiceProvider.GetRequiredService<IConsultaService>();

        var tipos = await consultaService.ListarTiposProductoAsync(cancellationToken);
        var categorias = await consultaService.ListarCategoriasActivasAsync(cancellationToken);

        if (tipos.Count == 0 || categorias.Count < 2)
        {
            throw new BusinessRuleException(
                "Para ejecutar la demostración se requiere al menos 1 tipo de producto y 2 categorías activas en la base de datos.");
        }

        return (tipos[0].IdTipoProducto, categorias[0].IdCategoria, categorias[1].IdCategoria);
    }
}
