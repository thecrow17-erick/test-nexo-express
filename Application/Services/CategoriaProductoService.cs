using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services;

public class CategoriaProductoService : ICategoriaProductoService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaProductoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AsignarCategoriaResult> AsignarCategoriaAsync(
        int idProducto,
        int idCategoria,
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
                $"El producto '{producto.Nombre}' está inactivo y no se le pueden asignar categorías.");
        }

        var categoria = await _unitOfWork.Categorias.GetByIdAsync(idCategoria, cancellationToken);
        if (categoria is null)
        {
            throw new BusinessRuleException($"No existe una categoría con Id {idCategoria}.");
        }

        if (!categoria.Activo)
        {
            throw new BusinessRuleException(
                $"La categoría '{categoria.Descripcion}' está inactiva y no puede asignarse.");
        }

        var yaExiste = await _unitOfWork.ProductosCategorias.ExistsAsignacionAsync(
            idProducto,
            idCategoria,
            cancellationToken);

        if (yaExiste)
        {
            throw new BusinessRuleException(
                $"El producto '{producto.Nombre}' ya tiene asignada la categoría '{categoria.Descripcion}'.");
        }

        var asignacion = new ProductoCategoria
        {
            IdProducto = idProducto,
            IdCategoria = idCategoria,
            FechaCreacion = DateTime.Now
        };

        await _unitOfWork.ProductosCategorias.AddAsync(asignacion, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var totalCategorias = await _unitOfWork.ProductosCategorias.CountByProductoIdAsync(
            idProducto,
            cancellationToken);

        return new AsignarCategoriaResult(
            asignacion.IdDetalle,
            producto.IdProducto,
            producto.Nombre,
            categoria.IdCategoria,
            categoria.Descripcion,
            asignacion.FechaCreacion,
            totalCategorias);
    }
}
