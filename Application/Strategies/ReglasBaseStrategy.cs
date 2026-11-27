using Domain.Exceptions;

namespace Application.Strategies;

public class ReglasBaseStrategy : IReglasNegocioStrategy
{
    private const decimal MultiplicadorPrecio = 1.50m;
    private const decimal PorcentajeDescuentoCategoriaUnica = 0.30m;

    public TipoEstrategia Tipo => TipoEstrategia.Base;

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

        if (stockActual < cantidadSolicitada)
        {
            throw new BusinessRuleException(
                $"Stock insuficiente para la venta. Disponible: {stockActual}, solicitado: {cantidadSolicitada}.");
        }
    }
}
