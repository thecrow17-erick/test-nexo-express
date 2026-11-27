namespace Application.DTOs;

public sealed record VentaHistorialDto(
    int Id,
    DateTime Fecha,
    string? Cliente,
    string Producto,
    string? UniqueProducto,
    int Cantidad,
    decimal Precio,
    decimal? Descuento,
    decimal Total);
