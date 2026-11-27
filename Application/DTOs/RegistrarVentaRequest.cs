namespace Application.DTOs;

public sealed record RegistrarVentaRequest(
    int IdProducto,
    int Cantidad,
    string? Cliente);
