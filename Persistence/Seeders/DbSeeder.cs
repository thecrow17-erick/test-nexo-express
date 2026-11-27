using System.Text;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Constants;
using Persistence.Context;

namespace Persistence.Seeders;

public static class DbSeeder
{
    public static async Task<bool> SeedAsync(
        AppDbContext context,
        CancellationToken cancellationToken = default)
    {
        await context.Database.MigrateAsync(cancellationToken);

        if (await context.ExpProductos.AnyAsync(cancellationToken))
        {
            return false;
        }

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var now = DateTime.UtcNow;

        var paracetamol = new ExpProducto
        {
            Nombre = "Paracetamol 500mg Caja x20",
            Precio = 45.50m,
            Activo = true,
            FechaVencimiento = now.AddMonths(18),
            Observaciones = "Venta libre - analgésico y antipirético",
            IdTipoProducto = 1
        };

        var jabonNeutro = new ExpProducto
        {
            Nombre = "Jabón Neutro 90g",
            Precio = 28.00m,
            Activo = true,
            FechaVencimiento = now.AddMonths(24),
            Observaciones = "Uso diario dermatológico",
            IdTipoProducto = 2
        };

        var barraCereal = new ExpProducto
        {
            Nombre = "Barra de Cereal Avena y Miel",
            Precio = 15.00m,
            Activo = false, 
            FechaVencimiento = now.AddMonths(6),
            Observaciones = null,
            IdTipoProducto = 3
        };

        context.ExpProductos.AddRange(paracetamol, jabonNeutro, barraCereal);
        await context.SaveChangesAsync(cancellationToken);

        var erpProductos = new[]
        {
            new ErpProducto
            {
                IdProducto = paracetamol.IdProducto,
                Costo = 22.00m,
                UniqueCodigo = "ERP-MED-001",
                FechaRegistro = now,
                Stock = 120
            },
            new ErpProducto
            {
                IdProducto = jabonNeutro.IdProducto,
                Costo = 12.50m,
                UniqueCodigo = "ERP-CP-002",
                FechaRegistro = now,
                Stock = 80
            },
            new ErpProducto
            {
                IdProducto = barraCereal.IdProducto,
                Costo = 7.25m,
                UniqueCodigo = "ERP-ALI-003",
                FechaRegistro = now,
                Stock = 0
            }
        };

        context.ErpProductos.AddRange(erpProductos);

        var codigosBarras = new[]
        {
            new CodigoBarra
            {
                UniqueCodigo = "7701234567891",
                Activo = true,
                IdProducto = paracetamol.IdProducto
            },
            new CodigoBarra
            {
                UniqueCodigo = "7701234567892",
                Activo = false,
                IdProducto = paracetamol.IdProducto
            },
            new CodigoBarra
            {
                UniqueCodigo = "7709876543210",
                Activo = true,
                IdProducto = jabonNeutro.IdProducto
            },
            new CodigoBarra
            {
                UniqueCodigo = "7705555555551",
                Activo = true,
                IdProducto = barraCereal.IdProducto
            }
        };

        context.CodigosBarras.AddRange(codigosBarras);

        var productosCategorias = new[]
        {
            new ProductoCategoria
            {
                IdProducto = paracetamol.IdProducto,
                IdCategoria = 1, 
                FechaCreacion = now
            },
            new ProductoCategoria
            {
                IdProducto = paracetamol.IdProducto,
                IdCategoria = 3, 
                FechaCreacion = now
            },
            new ProductoCategoria
            {
                IdProducto = jabonNeutro.IdProducto,
                IdCategoria = 2, 
                FechaCreacion = now
            },
            new ProductoCategoria
            {
                IdProducto = jabonNeutro.IdProducto,
                IdCategoria = 5, 
                FechaCreacion = now
            }
        };

        context.ProductosCategorias.AddRange(productosCategorias);

        var ventas = new[]
        {
            new VentaExpress
            {
                Fecha = now,
                Cliente = "Juan Pérez",
                Producto = paracetamol.Nombre,
                UniqueProducto = "ERP-MED-001",
                Cantidad = 2,
                Precio = paracetamol.Precio,
                Descuento = 5.00m,
                Total = (paracetamol.Precio * 2) - 5.00m,
                IdProducto = paracetamol.IdProducto
            },
            new VentaExpress
            {
                Fecha = now,
                Cliente = null,
                Producto = jabonNeutro.Nombre,
                UniqueProducto = "ERP-CP-002",
                Cantidad = 1,
                Precio = jabonNeutro.Precio,
                Descuento = null,
                Total = jabonNeutro.Precio,
                IdProducto = jabonNeutro.IdProducto
            }
        };

        context.VentasExpress.AddRange(ventas);

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return true;
    }

}
