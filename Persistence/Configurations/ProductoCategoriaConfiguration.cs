using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Constants;

namespace Persistence.Configurations;

public class ProductoCategoriaConfiguration : IEntityTypeConfiguration<ProductoCategoria>
{
    public void Configure(EntityTypeBuilder<ProductoCategoria> builder)
    {
        builder.ToTable("ProductosCategorias", DbSchemas.Express);

        builder.HasKey(pc => pc.IdDetalle);

        builder.Property(pc => pc.FechaCreacion).IsRequired();

        builder.HasOne(pc => pc.Producto)
               .WithMany(p => p.ProductosCategorias)
               .HasForeignKey(pc => pc.IdProducto)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(pc => pc.Categoria)
               .WithMany(c => c.ProductosCategorias)
               .HasForeignKey(pc => pc.IdCategoria)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(pc => new { pc.IdProducto, pc.IdCategoria })
               .IsUnique();
    }
}
