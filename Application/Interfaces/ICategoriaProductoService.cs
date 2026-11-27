namespace Application.Interfaces;

public interface ICategoriaProductoService
{
    Task AsignarCategoriaAsync(
        int idProducto,
        int idCategoria,
        CancellationToken cancellationToken = default);
}
