using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repositories;

public class CodigoBarraRepository : GenericRepository<CodigoBarra>, ICodigoBarraRepository
{
    public CodigoBarraRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsUniqueCodigoAsync(
        string uniqueCodigo,
        CancellationToken cancellationToken = default)
    {
        return await Context.CodigosBarras
            .AnyAsync(c => c.UniqueCodigo == uniqueCodigo, cancellationToken);
    }

    public async Task<IReadOnlyList<CodigoBarra>> GetByProductoIdAsync(
        int idProducto,
        CancellationToken cancellationToken = default)
    {
        return await Context.CodigosBarras
            .AsNoTracking()
            .Where(c => c.IdProducto == idProducto)
            .OrderBy(c => c.IdCodigoBarra)
            .ToListAsync(cancellationToken);
    }
}
