using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Constants;

namespace Persistence.Configurations;

public class TipoProductoConfiguration : IEntityTypeConfiguration<TipoProducto>
{
    public void Configure(EntityTypeBuilder<TipoProducto> builder)
    {
        builder.ToTable("TiposProducto", DbSchemas.Express);

        builder.HasKey(t => t.IdTipoProducto);

        builder.Property(t => t.Descripcion)
               .IsRequired()
               .HasMaxLength(100);

        builder.HasData(
            new TipoProducto { IdTipoProducto = 1, Descripcion = "Medicamento" },
            new TipoProducto { IdTipoProducto = 2, Descripcion = "Cuidado personal" },
            new TipoProducto { IdTipoProducto = 3, Descripcion = "Alimento" });
    }
}
