using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Persistence.Context;
using Persistence.Repositories;

namespace Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _currentTransaction;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Productos = new ProductoRepository(context);
        CodigosBarras = new CodigoBarraRepository(context);
        ProductosCategorias = new ProductoCategoriaRepository(context);
        TiposProducto = new GenericRepository<TipoProducto>(context);
        Categorias = new GenericRepository<Categoria>(context);
        VentasExpress = new GenericRepository<VentaExpress>(context);
    }

    public IProductoRepository Productos { get; }
    public ICodigoBarraRepository CodigosBarras { get; }
    public IProductoCategoriaRepository ProductosCategorias { get; }
    public IGenericRepository<TipoProducto> TiposProducto { get; }
    public IGenericRepository<Categoria> Categorias { get; }
    public IGenericRepository<VentaExpress> VentasExpress { get; }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new BusinessRuleException(
                "El stock o registro del producto fue modificado por otra operación concurrente. Intente nuevamente.",
                ex);
        }
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is not null)
        {
            throw new InvalidOperationException("Ya existe una transacción activa en la unidad de trabajo.");
        }

        _currentTransaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
        {
            throw new InvalidOperationException("No existe una transacción activa para confirmar.");
        }

        try
        {
            await _currentTransaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
        {
            return;
        }

        try
        {
            await _currentTransaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_currentTransaction is not null)
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }
}
