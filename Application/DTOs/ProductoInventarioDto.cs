namespace Application.DTOs;

public sealed record ProductoInventarioDto(
    int IdProducto,
    string Nombre,
    string TipoProducto,
    decimal? Costo,
    decimal Precio,
    int? Stock,
    string? UniqueCodigoErp,
    bool Activo,
    int CantidadCategorias,
    int CantidadCodigosBarra);
