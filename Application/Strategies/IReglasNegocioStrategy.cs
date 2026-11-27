namespace Application.Strategies;

public interface IReglasNegocioStrategy
{
    TipoEstrategia Tipo { get; }
    decimal CalcularPrecio(decimal costo);
    decimal CalcularPorcentajeDescuento(int cantidadCategorias);
    void ValidarStockParaVenta(int stockActual, int cantidadSolicitada);
}
