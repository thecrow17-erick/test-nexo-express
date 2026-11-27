using Application.DTOs;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.Services;

public class ConsultaService : IConsultaService
{
    private readonly IUnitOfWork _unitOfWork;

    public ConsultaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<TipoProductoItemDto>> ListarTiposProductoAsync(
        CancellationToken cancellationToken = default)
    {
        var tipos = await _unitOfWork.TiposProducto.GetAllAsync(cancellationToken);

        return tipos
            .OrderBy(t => t.IdTipoProducto)
            .Select(t => new TipoProductoItemDto(t.IdTipoProducto, t.Descripcion))
            .ToList();
    }

    public async Task<IReadOnlyList<CategoriaItemDto>> ListarCategoriasActivasAsync(
        CancellationToken cancellationToken = default)
    {
        var todas = await _unitOfWork.Categorias.GetAllAsync(cancellationToken);
        var nombresPorId = todas.ToDictionary(c => c.IdCategoria, c => c.Descripcion);

        return todas
            .Where(c => c.Activo)
            .OrderBy(c => c.IdCategoria)
            .Select(c => new CategoriaItemDto(
                c.IdCategoria,
                c.Descripcion,
                c.Activo,
                c.IdCategoriaPadre.HasValue && nombresPorId.TryGetValue(c.IdCategoriaPadre.Value, out var padre)
                    ? padre
                    : null))
            .ToList();
    }

    public async Task<IReadOnlyList<ProductoInventarioDto>> ListarInventarioAsync(
        bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var productos = await _unitOfWork.Productos.GetCatalogoCompletoAsync(cancellationToken);

        var query = soloActivos
            ? productos.Where(p => p.Activo)
            : productos;

        return query
            .Select(p => new ProductoInventarioDto(
                p.IdProducto,
                p.Nombre,
                p.TipoProducto.Descripcion,
                p.ErpProducto?.Costo,
                p.Precio,
                p.ErpProducto?.Stock,
                p.ErpProducto?.UniqueCodigo,
                p.Activo,
                p.ProductosCategorias.Count,
                p.CodigosBarras.Count))
            .ToList();
    }

    public async Task<IReadOnlyList<VentaHistorialDto>> ListarHistorialVentasAsync(
        CancellationToken cancellationToken = default)
    {
        var ventas = await _unitOfWork.VentasExpress.GetAllAsync(cancellationToken);

        return ventas
            .OrderByDescending(v => v.Fecha)
            .ThenByDescending(v => v.Id)
            .Select(v => new VentaHistorialDto(
                v.Id,
                v.Fecha,
                v.Cliente,
                v.Producto,
                v.UniqueProducto,
                v.Cantidad,
                v.Precio,
                v.Descuento,
                v.Total))
            .ToList();
    }
}
