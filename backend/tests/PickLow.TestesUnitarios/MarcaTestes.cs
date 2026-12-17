using PickLow.Domain.Entidades.Catalogo;

namespace PickLow.TestesUnitarios;

public class MarcaTestes
{
    [Fact]
    public void CriarMarca_ComNomeValido_DeveCriarMarca()
    {
        // Arrange
        var nome = "Logitech";

        // Act
        var marca = new Marca(nome);

        // Assert
        Assert.Equal(nome, marca.Nome);
        Assert.NotEqual(Guid.Empty, marca.Id);
    }

    [Fact]
    public void CriarMarca_ComNomeVazio_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() => new Marca(""));
    }

    [Fact]
    public void CriarMarca_ComNomeNulo_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() => new Marca(null!));
    }

    [Fact]
    public void CriarMarca_ComNomeComEspacos_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() => new Marca("   "));
    }

    [Fact]
    public void CriarMarca_ComEspacosNasExtremidades_DeveRemoverEspacos()
    {
        // Arrange
        var nome = "  Logitech  ";

        // Act
        var marca = new Marca(nome);

        // Assert
        Assert.Equal("Logitech", marca.Nome);
    }
}