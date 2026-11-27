using Domain.Entities;

namespace Domain.Interfaces;

public interface IUnitOfWork : IAsyncDisposable
{
    IProductoRepository Productos { get; }
    ICodigoBarraRepository CodigosBarras { get; }
    IProductoCategoriaRepository ProductosCategorias { get; }
    IGenericRepository<TipoProducto> TiposProducto { get; }
    IGenericRepository<Categoria> Categorias { get; }
    IGenericRepository<VentaExpress> VentasExpress { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
