using Application.DTOs;
using Application.Interfaces;
using Application.Strategies;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services;

public class ProductoService : IProductoService
{
    private const int MaxIntentosGeneracionCodigo = 10;

    private readonly IUnitOfWork _unitOfWork;
    private readonly IEstrategiaNegocioManager _estrategiaManager;
    private readonly ICodigoUnicoGenerator _codigoUnicoGenerator;

    public ProductoService(
        IUnitOfWork unitOfWork,
        IEstrategiaNegocioManager estrategiaManager,
        ICodigoUnicoGenerator codigoUnicoGenerator)
    {
        _unitOfWork = unitOfWork;
        _estrategiaManager = estrategiaManager;
        _codigoUnicoGenerator = codigoUnicoGenerator;
    }

    public async Task<ProductoErpResult> RegistrarProductoErpAsync(
        RegistrarProductoErpRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var nombre = request.Nombre?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new BusinessRuleException("El nombre del producto es obligatorio.");
        }

        if (nombre.Length > 150)
        {
            throw new BusinessRuleException("El nombre del producto no puede superar los 150 caracteres.");
        }

        var observaciones = string.IsNullOrWhiteSpace(request.Observaciones)
            ? null
            : request.Observaciones.Trim();

        if (observaciones?.Length > 500)
        {
            throw new BusinessRuleException("Las observaciones no pueden superar los 500 caracteres.");
        }

        if (request.FechaVencimiento == default)
        {
            throw new BusinessRuleException("La fecha de vencimiento del producto es obligatoria.");
        }

        if (request.Costo < 0)
        {
            throw new BusinessRuleException("El costo del producto no puede ser negativo.");
        }

        if (request.StockInicial < 0)
        {
            throw new BusinessRuleException("El stock inicial del producto no puede ser negativo.");
        }

        var tipoExiste = await _unitOfWork.TiposProducto.ExistsAsync(
            t => t.IdTipoProducto == request.IdTipoProducto,
            cancellationToken);

        if (!tipoExiste)
        {
            throw new BusinessRuleException(
                $"No existe un tipo de producto con Id {request.IdTipoProducto}.");
        }

        var estrategia = _estrategiaManager.EstrategiaActual;
        var precioCalculado = estrategia.CalcularPrecio(request.Costo);
        var uniqueCodigo = await GenerarCodigoErpUnicoAsync(cancellationToken);

        var expProducto = new ExpProducto
        {
            Nombre = nombre,
            Precio = precioCalculado,
            Activo = true,
            FechaVencimiento = request.FechaVencimiento,
            Observaciones = observaciones,
            IdTipoProducto = request.IdTipoProducto,
            ErpProducto = new ErpProducto
            {
                Costo = request.Costo,
                UniqueCodigo = uniqueCodigo,
                FechaRegistro = DateTime.Now,
                Stock = request.StockInicial
            }
        };

        await _unitOfWork.Productos.AddAsync(expProducto, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ProductoErpResult(
            expProducto.IdProducto,
            expProducto.Nombre,
            expProducto.ErpProducto.Costo,
            expProducto.Precio,
            expProducto.ErpProducto.UniqueCodigo,
            expProducto.ErpProducto.Stock,
            estrategia.Tipo);
    }

    private async Task<string> GenerarCodigoErpUnicoAsync(CancellationToken cancellationToken)
    {
        for (var intento = 0; intento < MaxIntentosGeneracionCodigo; intento++)
        {
            var codigo = _codigoUnicoGenerator.GenerarCodigoProductoErp();
            var existe = await _unitOfWork.Productos.ExistsErpUniqueCodigoAsync(codigo, cancellationToken);
            if (!existe)
            {
                return codigo;
            }
        }

        throw new InvalidOperationException(
            "No fue posible generar un código único para el producto ERP tras varios intentos.");
    }
}
