namespace Application.DTOs;

public sealed record CategoriaItemDto(
    int IdCategoria,
    string Descripcion,
    bool Activo,
    string? CategoriaPadre);
