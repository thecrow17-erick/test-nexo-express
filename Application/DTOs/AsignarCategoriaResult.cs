namespace Application.DTOs;

public sealed record AsignarCategoriaResult(
    int IdDetalle,
    int IdProducto,
    string NombreProducto,
    int IdCategoria,
    string NombreCategoria,
    DateTime FechaCreacion,
    int TotalCategoriasProducto);
