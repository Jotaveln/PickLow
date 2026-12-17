namespace PickLow.Domain.Entidades.Catalogo;

public class Marca
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public Marca(string nome, string? descricao = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome da marca é obrigatório.", nameof(nome));
        Id = Guid.NewGuid();
        Nome = nome.Trim();
    }
}


