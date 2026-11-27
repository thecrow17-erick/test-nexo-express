using Domain.Entities;

namespace Domain.Interfaces;

public interface IProductoCategoriaRepository : IGenericRepository<ProductoCategoria>
{
    Task<bool> ExistsAsignacionAsync(int idProducto, int idCategoria, CancellationToken cancellationToken = default);
    Task<int> CountByProductoIdAsync(int idProducto, CancellationToken cancellationToken = default);
}
