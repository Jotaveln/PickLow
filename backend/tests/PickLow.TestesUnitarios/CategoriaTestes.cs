using PickLow.Domain.Entidades.Catalogo;
namespace PickLow.TestesUnitarios;

public class CategoriaTestes
{
    [Fact]
    public void CriarCategoria_ComNomeValido_DeveCriarCategoria()
    {
        var nome = "Informática";
        var categoria = new Categoria(nome);
        
        Assert.Equal(nome, categoria.Nome);
        Assert.NotEqual(Guid.Empty, categoria.Id);
    }
    [Fact]
    public void CriarCategoria_ComNomeVazio_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() => new Categoria(""));
    }

    [Fact]
    public void CriarCategoria_ComNomeNulo_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() => new Categoria(null!));
    }
    [Fact]
    public void DefinirCategoriaPai_ComCategoriaValida_DeveEstabelecerRelacionamento()
    {
        // Arrange
        var pai = new Categoria("Informática");
        var filha = new Categoria("Periféricos");

        // Act
        filha.DefinirCategoriaPai(pai);

        // Assert
        Assert.Equal(pai, filha.CategoriaPai);
        Assert.Equal(pai.Id, filha.CategoriaPaiId);
        Assert.Contains(filha, pai.Subcategorias);
    }
    [Fact]
    public void DefinirCategoriaPai_ComElaMesma_DeveLancarExcecao()
    {
        // Arrange
        var categoria = new Categoria("Informática");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => categoria.DefinirCategoriaPai(categoria)
        );
    }
    [Fact]
    public void DefinirCategoriaPai_ComCiclo_DeveLancarExcecao()
    {
        // Arrange
        var categoriaPai = new Categoria("Informática");
        var categoriaFilha = new Categoria("Periféricos");

        categoriaFilha.DefinirCategoriaPai(categoriaPai);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => categoriaPai.DefinirCategoriaPai(categoriaFilha)
        );
    }
}
