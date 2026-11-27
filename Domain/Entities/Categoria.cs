namespace Domain.Entities;

public class Categoria
{
    public int IdCategoria { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public int? IdCategoriaPadre { get; set; }

    public Categoria? CategoriaPadre { get; set; }
    public ICollection<Categoria> Hijas { get; set; } = new List<Categoria>();
    public ICollection<ProductoCategoria> ProductosCategorias { get; set; } = new List<ProductoCategoria>();
}
