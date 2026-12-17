namespace PickLow.Domain.Entidades.Catalogo;

public class Produto
{
    public Guid Id { get; private set; }

    public string Nome { get; private set; }

    public string? Descricao { get; private set; }

    public string Modelo { get; private set; }

    public Guid MarcaId { get; private set; }

    public Marca Marca { get; private set; }

    public Guid CategoriaId { get; private set; }

    public Categoria Categoria { get; private set; }

    public Produto(
    string nome,
    string modelo,
    Marca marca,
    Categoria categoria,
    string? descricao = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do produto é obrigatório.", nameof(nome));

        if (string.IsNullOrWhiteSpace(modelo))
            throw new ArgumentException("O modelo do produto é obrigatório.", nameof(modelo));

        ArgumentNullException.ThrowIfNull(marca);
        ArgumentNullException.ThrowIfNull(categoria);

        Id = Guid.NewGuid();
        Nome = nome.Trim();
        Modelo = modelo.Trim();
        Descricao = descricao?.Trim();

        Marca = marca;
        MarcaId = marca.Id;

        Categoria = categoria;
        CategoriaId = categoria.Id;
    }
}