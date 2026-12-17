namespace PickLow.Domain.Entidades.Catalogo;

public class Categoria
{
    public Guid Id { get; private set; }

    public string Nome { get; private set; }

    public string? Descricao { get; private set; }

    public Guid? CategoriaPaiId { get; private set; }

    public Categoria? CategoriaPai { get; private set; }

    private readonly List<Categoria> _subcategorias = new();

    public IReadOnlyCollection<Categoria> Subcategorias => _subcategorias.AsReadOnly();

    public Categoria(string nome, string? descricao = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome da categoria é obrigatório.", nameof(nome));

        Id = Guid.NewGuid();
        Nome = nome.Trim();
        Descricao = descricao?.Trim();
    }

    public void DefinirCategoriaPai(Categoria? categoriaPai)
    {
        if (ReferenceEquals(categoriaPai, this))
            throw new InvalidOperationException(
                "Uma categoria não pode ser pai dela mesma.");

        var ancestral = categoriaPai;

        while (ancestral != null)
        {
            if (ReferenceEquals(ancestral, this))
                throw new InvalidOperationException(
                    "Não é possível criar ciclos na hierarquia de categorias.");

            ancestral = ancestral.CategoriaPai;
        }

        CategoriaPai?._subcategorias.Remove(this);

        CategoriaPai = categoriaPai;
        CategoriaPaiId = categoriaPai?.Id;

        categoriaPai?._subcategorias.Add(this);
    }
}


