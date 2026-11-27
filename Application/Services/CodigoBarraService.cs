using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services;

public class CodigoBarraService : ICodigoBarraService
{
    private const int MaxIntentosGeneracionCodigo = 10;

    private readonly IUnitOfWork _unitOfWork;
    private readonly ICodigoUnicoGenerator _codigoUnicoGenerator;

    public CodigoBarraService(
        IUnitOfWork unitOfWork,
        ICodigoUnicoGenerator codigoUnicoGenerator)
    {
        _unitOfWork = unitOfWork;
        _codigoUnicoGenerator = codigoUnicoGenerator;
    }

    public async Task<AsignarCodigoBarraResult> AsignarCodigoBarraAsync(
        int idProducto,
        CancellationToken cancellationToken = default)
    {
        var producto = await _unitOfWork.Productos.GetByIdAsync(idProducto, cancellationToken);
        if (producto is null)
        {
            throw new BusinessRuleException($"No existe un producto con Id {idProducto}.");
        }

        if (!producto.Activo)
        {
            throw new BusinessRuleException(
                $"El producto '{producto.Nombre}' está inactivo y no se le pueden asignar códigos de barras.");
        }

        var uniqueCodigo = await GenerarCodigoBarraUnicoAsync(cancellationToken);

        var codigoBarra = new CodigoBarra
        {
            IdProducto = idProducto,
            UniqueCodigo = uniqueCodigo,
            Activo = true
        };

        await _unitOfWork.CodigosBarras.AddAsync(codigoBarra, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AsignarCodigoBarraResult(
            codigoBarra.IdCodigoBarra,
            codigoBarra.IdProducto,
            codigoBarra.UniqueCodigo,
            codigoBarra.Activo);
    }

    public async Task<IReadOnlyList<AsignarCodigoBarraResult>> ListarPorProductoAsync(
        int idProducto,
        CancellationToken cancellationToken = default)
    {
        var codigos = await _unitOfWork.CodigosBarras.GetByProductoIdAsync(idProducto, cancellationToken);

        return codigos
            .Select(c => new AsignarCodigoBarraResult(
                c.IdCodigoBarra,
                c.IdProducto,
                c.UniqueCodigo,
                c.Activo))
            .ToList();
    }

    private async Task<string> GenerarCodigoBarraUnicoAsync(CancellationToken cancellationToken)
    {
        for (var intento = 0; intento < MaxIntentosGeneracionCodigo; intento++)
        {
            var codigo = _codigoUnicoGenerator.GenerarCodigoBarra();
            var existe = await _unitOfWork.CodigosBarras.ExistsUniqueCodigoAsync(codigo, cancellationToken);
            if (!existe)
            {
                return codigo;
            }
        }

        throw new InvalidOperationException(
            "No fue posible generar un código de barras único tras varios intentos.");
    }
}
