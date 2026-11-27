using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repositories;

public class ProductoCategoriaRepository : GenericRepository<ProductoCategoria>, IProductoCategoriaRepository
{
    public ProductoCategoriaRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsAsignacionAsync(
        int idProducto,
        int idCategoria,
        CancellationToken cancellationToken = default)
    {
        return await Context.ProductosCategorias
            .AnyAsync(pc => pc.IdProducto == idProducto && pc.IdCategoria == idCategoria, cancellationToken);
    }

    public async Task<int> CountByProductoIdAsync(
        int idProducto,
        CancellationToken cancellationToken = default)
    {
        return await Context.ProductosCategorias
            .CountAsync(pc => pc.IdProducto == idProducto, cancellationToken);
    }
}
