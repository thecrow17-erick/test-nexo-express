using Application.DTOs;

namespace Application.Interfaces;

public interface ICategoriaProductoService
{
    Task<AsignarCategoriaResult> AsignarCategoriaAsync(
        int idProducto,
        int idCategoria,
        CancellationToken cancellationToken = default);
}
