using Domain.Exceptions;

namespace Application.Strategies;

public class ReglasGanaMaxStrategy : IReglasNegocioStrategy
{
    private const decimal MultiplicadorPrecio = 1.80m;
    private const decimal PorcentajeDescuentoCategoriaUnica = 0.10m;
    private const int StockMinimoRemanenteExclusivo = 10;

    public TipoEstrategia Tipo => TipoEstrategia.GanaMax;

    public decimal CalcularPrecio(decimal costo)
    {
        if (costo < 0)
        {
            throw new BusinessRuleException("El costo del producto no puede ser negativo.");
        }

        return Math.Round(costo * MultiplicadorPrecio, 2, MidpointRounding.AwayFromZero);
    }

    public decimal CalcularPorcentajeDescuento(int cantidadCategorias)
    {
        return cantidadCategorias == 1 ? PorcentajeDescuentoCategoriaUnica : 0m;
    }

    public void ValidarStockParaVenta(int stockActual, int cantidadSolicitada)
    {
        if (stockActual <= 0)
        {
            throw new BusinessRuleException("No hay stock disponible para realizar la venta.");
        }

        var stockRemanente = stockActual - cantidadSolicitada;
        if (stockRemanente <= StockMinimoRemanenteExclusivo)
        {
            throw new BusinessRuleException(
                $"Stock insuficiente bajo la estrategia GanaMax: el stock remanente debe ser estrictamente mayor a {StockMinimoRemanenteExclusivo}. " +
                $"Stock actual: {stockActual}, solicitado: {cantidadSolicitada}, remanente: {stockRemanente}.");
        }
    }
}
