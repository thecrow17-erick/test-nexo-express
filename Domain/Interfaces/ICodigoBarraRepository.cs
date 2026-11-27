using Domain.Entities;

namespace Domain.Interfaces;

public interface ICodigoBarraRepository : IGenericRepository<CodigoBarra>
{
    Task<bool> ExistsUniqueCodigoAsync(string uniqueCodigo, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CodigoBarra>> GetByProductoIdAsync(int idProducto, CancellationToken cancellationToken = default);
}
