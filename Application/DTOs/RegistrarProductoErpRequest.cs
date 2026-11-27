namespace Application.DTOs;

public sealed record RegistrarProductoErpRequest(
    string Nombre,
    DateTime FechaVencimiento,
    string? Observaciones,
    int IdTipoProducto,
    decimal Costo,
    int StockInicial);
