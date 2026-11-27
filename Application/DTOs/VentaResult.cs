using Application.Strategies;

namespace Application.DTOs;

public sealed record VentaResult(
    int IdVenta,
    DateTime Fecha,
    string? Cliente,
    string Producto,
    string? UniqueProducto,
    int Cantidad,
    decimal PrecioUnitario,
    decimal PorcentajeDescuento,
    decimal? MontoDescuento,
    decimal Total,
    int StockRestante,
    TipoEstrategia EstrategiaAplicada);
