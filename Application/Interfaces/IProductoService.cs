using Application.DTOs;

namespace Application.Interfaces;

public interface IProductoService
{
    Task<ProductoErpResult> RegistrarProductoErpAsync(
        RegistrarProductoErpRequest request,
        CancellationToken cancellationToken = default);
}
