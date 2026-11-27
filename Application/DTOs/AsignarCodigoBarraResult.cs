namespace Application.DTOs;

public sealed record AsignarCodigoBarraResult(
    int IdCodigoBarra,
    int IdProducto,
    string UniqueCodigo,
    bool Activo);
