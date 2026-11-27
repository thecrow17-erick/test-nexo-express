using Domain.Entities;

namespace Domain.Interfaces;

public interface IProductoRepository : IGenericRepository<ExpProducto>
{
    Task<ExpProducto?> GetWithErpAndCategoriasAsync(int idProducto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExpProducto>> GetCatalogoCompletoAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsErpUniqueCodigoAsync(string uniqueCodigo, CancellationToken cancellationToken = default);
}
