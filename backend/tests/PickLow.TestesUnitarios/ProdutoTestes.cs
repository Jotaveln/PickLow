using PickLow.Domain.Entidades.Catalogo;

namespace PickLow.TestesUnitarios;

public class ProdutoTestes
{
    [Fact]
    public void CriarProduto_ComDadosValidos_DeveCriarProduto()
    {
        // Arrange
        var marca = new Marca("Logitech");
        var categoria = new Categoria("Informática");

        // Act
        var produto = new Produto(
            "Mouse Gamer Logitech",
            "G502",
            marca,
            categoria,
            "Mouse gamer sem fio"
        );

        // Assert
        Assert.Equal("Mouse Gamer Logitech", produto.Nome);
        Assert.Equal("G502", produto.Modelo);
        Assert.Equal("Mouse gamer sem fio", produto.Descricao);
        Assert.Equal(marca.Id, produto.MarcaId);
        Assert.Equal(categoria.Id, produto.CategoriaId);
        Assert.NotEqual(Guid.Empty, produto.Id);
    }

    [Fact]
    public void CriarProduto_ComNomeVazio_DeveLancarExcecao()
    {
        var marca = new Marca("Logitech");
        var categoria = new Categoria("Informática");

        Assert.Throws<ArgumentException>(() =>
            new Produto("", "G502", marca, categoria));
    }

    [Fact]
    public void CriarProduto_ComModeloVazio_DeveLancarExcecao()
    {
        var marca = new Marca("Logitech");
        var categoria = new Categoria("Informática");

        Assert.Throws<ArgumentException>(() =>
            new Produto("Mouse Gamer", "", marca, categoria));
    }

    [Fact]
    public void CriarProduto_ComMarcaNula_DeveLancarExcecao()
    {
        var categoria = new Categoria("Informática");

        Assert.Throws<ArgumentNullException>(() =>
            new Produto("Mouse Gamer", "G502", null!, categoria));
    }

    [Fact]
    public void CriarProduto_ComCategoriaNula_DeveLancarExcecao()
    {
        var marca = new Marca("Logitech");

        Assert.Throws<ArgumentNullException>(() =>
            new Produto("Mouse Gamer", "G502", marca, null!));
    }

    [Fact]
    public void CriarProduto_ComDescricaoNula_DevePermitirCriacao()
    {
        var marca = new Marca("Logitech");
        var categoria = new Categoria("Informática");

        var produto = new Produto(
            "Mouse Gamer",
            "G502",
            marca,
            categoria
        );

        Assert.Null(produto.Descricao);
    }
} 