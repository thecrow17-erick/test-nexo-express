using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TipoProducto> TiposProducto => Set<TipoProducto>();
    public DbSet<ExpProducto> ExpProductos => Set<ExpProducto>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<ProductoCategoria> ProductosCategorias => Set<ProductoCategoria>();
    public DbSet<VentaExpress> VentasExpress => Set<VentaExpress>();

    public DbSet<ErpProducto> ErpProductos => Set<ErpProducto>();
    public DbSet<CodigoBarra> CodigosBarras => Set<CodigoBarra>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
