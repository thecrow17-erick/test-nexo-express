using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repositories;

public class ProductoRepository : GenericRepository<ExpProducto>, IProductoRepository
{
    public ProductoRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<ExpProducto?> GetWithErpAndCategoriasAsync(
        int idProducto,
        CancellationToken cancellationToken = default)
    {
        return await Context.ExpProductos
            .Include(p => p.ErpProducto)
            .Include(p => p.ProductosCategorias)
            .FirstOrDefaultAsync(p => p.IdProducto == idProducto, cancellationToken);
    }

    public async Task<bool> ExistsErpUniqueCodigoAsync(
        string uniqueCodigo,
        CancellationToken cancellationToken = default)
    {
        return await Context.ErpProductos
            .AnyAsync(e => e.UniqueCodigo == uniqueCodigo, cancellationToken);
    }
}
