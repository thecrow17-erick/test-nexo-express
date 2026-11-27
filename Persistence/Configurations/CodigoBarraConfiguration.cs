using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Constants;

namespace Persistence.Configurations;

public class CodigoBarraConfiguration : IEntityTypeConfiguration<CodigoBarra>
{
    public void Configure(EntityTypeBuilder<CodigoBarra> builder)
    {
        builder.ToTable("CodigosBarras", DbSchemas.Erp);

        builder.HasKey(c => c.IdCodigoBarra);

        builder.Property(c => c.UniqueCodigo).IsRequired().HasMaxLength(50);
        builder.Property(c => c.Activo).IsRequired();

        builder.HasIndex(c => c.UniqueCodigo).IsUnique();

        builder.HasOne(c => c.Producto)
               .WithMany(p => p.CodigosBarras)
               .HasForeignKey(c => c.IdProducto)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
