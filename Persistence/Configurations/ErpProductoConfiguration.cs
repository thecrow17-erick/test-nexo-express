using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Constants;

namespace Persistence.Configurations;

public class ErpProductoConfiguration : IEntityTypeConfiguration<ErpProducto>
{
    public void Configure(EntityTypeBuilder<ErpProducto> builder)
    {
        builder.ToTable("ErpProductos", DbSchemas.Erp, t =>
        {
            t.HasCheckConstraint("CK_ErpProductos_Costo", "[Costo] >= 0");
            t.HasCheckConstraint("CK_ErpProductos_Stock", "[Stock] >= 0");
        });

        builder.HasKey(e => e.IdProducto);

        builder.Property(e => e.IdProducto).ValueGeneratedNever();
        builder.Property(e => e.Costo).IsRequired().HasPrecision(18, 2);
        builder.Property(e => e.UniqueCodigo).IsRequired().HasMaxLength(50);
        builder.Property(e => e.FechaRegistro).IsRequired();
        builder.Property(e => e.Stock).IsRequired();
        builder.Property(e => e.RowVersion).IsRowVersion();

        builder.HasIndex(e => e.UniqueCodigo).IsUnique();

        builder.HasOne(e => e.ExpProducto)
               .WithOne(p => p.ErpProducto)
               .HasForeignKey<ErpProducto>(e => e.IdProducto)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
