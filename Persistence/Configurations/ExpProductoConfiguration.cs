using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Constants;

namespace Persistence.Configurations;

public class ExpProductoConfiguration : IEntityTypeConfiguration<ExpProducto>
{
    public void Configure(EntityTypeBuilder<ExpProducto> builder)
    {
        builder.ToTable("ExpProductos", DbSchemas.Express,
            t => t.HasCheckConstraint("CK_ExpProductos_Precio", "[Precio] >= 0"));

        builder.HasKey(p => p.IdProducto);

        builder.Property(p => p.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(p => p.Precio).IsRequired().HasPrecision(18, 2);
        builder.Property(p => p.Activo).IsRequired();
        builder.Property(p => p.FechaVencimiento).IsRequired();
        builder.Property(p => p.Observaciones).HasMaxLength(500);

        builder.HasOne(p => p.TipoProducto)
               .WithMany(t => t.Productos)
               .HasForeignKey(p => p.IdTipoProducto)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
