using Application.DTOs;

namespace Application.Interfaces;

public interface IConsultaService
{
    Task<IReadOnlyList<TipoProductoItemDto>> ListarTiposProductoAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategoriaItemDto>> ListarCategoriasActivasAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductoInventarioDto>> ListarInventarioAsync(bool soloActivos = false, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VentaHistorialDto>> ListarHistorialVentasAsync(CancellationToken cancellationToken = default);
}
