namespace Domain.Entities;

public class ErpProducto
{
    public int IdProducto { get; set; }
    public decimal Costo { get; set; }
    public string UniqueCodigo { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public int Stock { get; set; }
    public byte[] RowVersion { get; set; } = null!;

    public ExpProducto ExpProducto { get; set; } = null!;
}
