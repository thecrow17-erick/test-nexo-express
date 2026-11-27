using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Constants;

namespace Persistence.Configurations;

public class VentaExpressConfiguration : IEntityTypeConfiguration<VentaExpress>
{
    public void Configure(EntityTypeBuilder<VentaExpress> builder)
    {
        builder.ToTable("VentaExpress", DbSchemas.Express,
            t => t.HasCheckConstraint("CK_VentaExpress_Cantidad", "[Cantidad] > 0"));

        builder.HasKey(v => v.Id);

        builder.Property(v => v.Fecha).IsRequired();
        builder.Property(v => v.Cliente).HasMaxLength(150);
        builder.Property(v => v.Producto).IsRequired().HasMaxLength(150);
        builder.Property(v => v.UniqueProducto).HasMaxLength(50);
        builder.Property(v => v.Cantidad).IsRequired();
        builder.Property(v => v.Precio).IsRequired().HasPrecision(18, 2);
        builder.Property(v => v.Descuento).HasPrecision(18, 2);
        builder.Property(v => v.Total).IsRequired().HasPrecision(18, 2);

        builder.HasOne(v => v.ProductoNavegacion)
               .WithMany(p => p.Ventas)
               .HasForeignKey(v => v.IdProducto)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
