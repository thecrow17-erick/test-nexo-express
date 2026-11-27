using Application.Strategies;

namespace Application.DTOs;

public sealed record ProductoErpResult(
    int IdProducto,
    string Nombre,
    decimal Costo,
    decimal PrecioCalculado,
    string UniqueCodigo,
    int Stock,
    TipoEstrategia EstrategiaAplicada);
