using Application.DTOs;

namespace Application.Interfaces;

public interface ICodigoBarraService
{
    Task<AsignarCodigoBarraResult> AsignarCodigoBarraAsync(
        int idProducto,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AsignarCodigoBarraResult>> ListarPorProductoAsync(
        int idProducto,
        CancellationToken cancellationToken = default);
}
