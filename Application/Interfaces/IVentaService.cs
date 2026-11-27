using Application.DTOs;

namespace Application.Interfaces;

public interface IVentaService
{
    Task<VentaResult> RegistrarVentaAsync(
        RegistrarVentaRequest request,
        CancellationToken cancellationToken = default);
}
