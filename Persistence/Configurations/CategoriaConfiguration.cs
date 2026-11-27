using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Constants;

namespace Persistence.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias", DbSchemas.Express);

        builder.HasKey(c => c.IdCategoria);

        builder.Property(c => c.Descripcion).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Activo).IsRequired();

        // Autorreferencia: categoría padre -> categorías hijas
        builder.HasOne(c => c.CategoriaPadre)
               .WithMany(c => c.Hijas)
               .HasForeignKey(c => c.IdCategoriaPadre)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Categoria { IdCategoria = 1, Descripcion = "Medicamentos", Activo = true },
            new Categoria { IdCategoria = 2, Descripcion = "Cuidado personal", Activo = true },
            new Categoria { IdCategoria = 3, Descripcion = "Analgésicos", Activo = true, IdCategoriaPadre = 1 },
            new Categoria { IdCategoria = 4, Descripcion = "Vitaminas", Activo = true, IdCategoriaPadre = 1 },
            new Categoria { IdCategoria = 5, Descripcion = "Higiene", Activo = true, IdCategoriaPadre = 2 });
    }
}
