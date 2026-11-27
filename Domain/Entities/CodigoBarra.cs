namespace Domain.Entities;

public class CodigoBarra
{
    public int IdCodigoBarra { get; set; }
    public string UniqueCodigo { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public int IdProducto { get; set; }

    public ExpProducto Producto { get; set; } = null!;
}
