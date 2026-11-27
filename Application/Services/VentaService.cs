using Application.DTOs;
using Application.Interfaces;
using Application.Strategies;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services;

public class VentaService : IVentaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEstrategiaNegocioManager _estrategiaManager;

    public VentaService(
        IUnitOfWork unitOfWork,
        IEstrategiaNegocioManager estrategiaManager)
    {
        _unitOfWork = unitOfWork;
        _estrategiaManager = estrategiaManager;
    }

    public async Task<VentaResult> RegistrarVentaAsync(
        RegistrarVentaRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Cantidad <= 0)
        {
            throw new BusinessRuleException("La cantidad a vender debe ser mayor a cero.");
        }

        var cliente = string.IsNullOrWhiteSpace(request.Cliente)
            ? null
            : request.Cliente.Trim();

        if (cliente?.Length > 150)
        {
            throw new BusinessRuleException("El nombre del cliente no puede superar los 150 caracteres.");
        }

        var producto = await _unitOfWork.Productos.GetWithErpAndCategoriasAsync(
            request.IdProducto,
            cancellationToken);

        if (producto is null)
        {
            throw new BusinessRuleException($"No existe un producto con Id {request.IdProducto}.");
        }

        if (!producto.Activo)
        {
            throw new BusinessRuleException(
                $"El producto '{producto.Nombre}' está inactivo y no puede venderse.");
        }

        if (producto.ErpProducto is null)
        {
            throw new BusinessRuleException(
                $"El producto '{producto.Nombre}' no tiene registro ERP asociado.");
        }

        var estrategia = _estrategiaManager.EstrategiaActual;

        // Regla 4: validación de stock según estrategia activa
        estrategia.ValidarStockParaVenta(producto.ErpProducto.Stock, request.Cantidad);

        // Regla 3: descuento solo si tiene exactamente 1 categoría asociada
        var cantidadCategorias = producto.ProductosCategorias.Count;
        var porcentajeDescuento = estrategia.CalcularPorcentajeDescuento(cantidadCategorias);

        var subtotal = Math.Round(
            producto.Precio * request.Cantidad,
            2,
            MidpointRounding.AwayFromZero);

        decimal? montoDescuento = porcentajeDescuento > 0m
            ? Math.Round(subtotal * porcentajeDescuento, 2, MidpointRounding.AwayFromZero)
            : null;

        var total = subtotal - (montoDescuento ?? 0m);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var venta = new VentaExpress
            {
                Fecha = DateTime.Now,
                Cliente = cliente,
                Producto = producto.Nombre,
                UniqueProducto = producto.ErpProducto.UniqueCodigo, // Regla 2
                Cantidad = request.Cantidad,
                Precio = producto.Precio,
                Descuento = montoDescuento,
                Total = total,
                IdProducto = producto.IdProducto
            };

            await _unitOfWork.VentasExpress.AddAsync(venta, cancellationToken);

            // Regla 5: descontar stock en la misma transacción
            producto.ErpProducto.Stock -= request.Cantidad;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return new VentaResult(
                venta.Id,
                venta.Fecha,
                venta.Cliente,
                venta.Producto,
                venta.UniqueProducto,
                venta.Cantidad,
                venta.Precio,
                porcentajeDescuento,
                venta.Descuento,
                venta.Total,
                producto.ErpProducto.Stock,
                estrategia.Tipo);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
