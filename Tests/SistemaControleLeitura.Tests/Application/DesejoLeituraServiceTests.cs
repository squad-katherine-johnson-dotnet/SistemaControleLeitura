using Moq;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Services;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Domain.Interfaces;

namespace SistemaControleLeitura.Tests.Application;

public class DesejoLeituraServiceTests
{
    private readonly Mock<IDesejoLeituraRepository> _desejoMock = new();
    private readonly Mock<ICategoriaDesejoRepository> _categoriaMock = new();
    private readonly DesejoLeituraService _service;

    public DesejoLeituraServiceTests()
    {
        _service = new DesejoLeituraService(
            _desejoMock.Object,
            _categoriaMock.Object);
    }

    private static CategoriaDesejo CriarCategoria()
    {
        return new CategoriaDesejo(1, "Quero comprar") { Id = 10 };
    }

    private static DesejoLeituraCadastroDto CriarDto(
        string titulo = "Dom Casmurro",
        string autor = "Machado de Assis")
    {
        return new DesejoLeituraCadastroDto
        {
            Titulo = titulo,
            Autor = autor,
            CategoriaId = 10
        };
    }

    [Fact]
    public async Task AdicionarAsync_DeveAdicionarDesejoValido()
    {
        _categoriaMock
            .Setup(r => r.ObterPorIdAsync(1, 10))
            .ReturnsAsync(CriarCategoria());

        _desejoMock
            .Setup(r => r.ListarPorUsuarioAsync(1, null))
            .ReturnsAsync(new List<DesejoLeitura>());

        var resultado = await _service.AdicionarAsync(1, CriarDto());

        Assert.Equal("Dom Casmurro", resultado.Titulo);
        Assert.Equal("Machado de Assis", resultado.Autor);
        Assert.Equal(10, resultado.CategoriaId);
        Assert.Equal("Quero comprar", resultado.NomeCategoria);

        _desejoMock.Verify(
            r => r.AdicionarAsync(It.IsAny<DesejoLeitura>()),
            Times.Once);
    }

    [Fact]
    public async Task AdicionarAsync_DeveImpedirTituloDuplicado()
    {
        _categoriaMock
            .Setup(r => r.ObterPorIdAsync(1, 10))
            .ReturnsAsync(CriarCategoria());

        var existente = new DesejoLeitura(
            1, "Dom Casmurro", "Machado de Assis", 10);

        _desejoMock
            .Setup(r => r.ListarPorUsuarioAsync(1, null))
            .ReturnsAsync(new List<DesejoLeitura> { existente });

        var dto = CriarDto(" DOM   CASMURRO ");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.AdicionarAsync(1, dto));

        _desejoMock.Verify(
            r => r.AdicionarAsync(It.IsAny<DesejoLeitura>()),
            Times.Never);
    }

    [Fact]
    public async Task AdicionarAsync_DevePermitirTituloComAcentuacaoDiferente()
    {
        _categoriaMock
            .Setup(r => r.ObterPorIdAsync(1, 10))
            .ReturnsAsync(CriarCategoria());

        var existente = new DesejoLeitura(
            1, "Historia", "Autor", 10);

        _desejoMock
            .Setup(r => r.ListarPorUsuarioAsync(1, null))
            .ReturnsAsync(new List<DesejoLeitura> { existente });

        var resultado = await _service.AdicionarAsync(
            1, CriarDto("História", "Autor"));

        Assert.Equal("História", resultado.Titulo);

        _desejoMock.Verify(
            r => r.AdicionarAsync(It.IsAny<DesejoLeitura>()),
            Times.Once);
    }

    [Fact]
    public async Task AdicionarAsync_DeveRecusarCategoriaDeOutroUsuario()
    {
        _categoriaMock
            .Setup(r => r.ObterPorIdAsync(1, 10))
            .ReturnsAsync((CategoriaDesejo?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.AdicionarAsync(1, CriarDto()));

        _desejoMock.Verify(
            r => r.AdicionarAsync(It.IsAny<DesejoLeitura>()),
            Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("A")]
    public async Task AdicionarAsync_DeveRecusarTituloInvalido(string titulo)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AdicionarAsync(1, CriarDto(titulo)));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("A")]
    public async Task AdicionarAsync_DeveRecusarAutorInvalido(string autor)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AdicionarAsync(1, CriarDto("Livro", autor)));
    }

    [Fact]
    public async Task ListarAsync_DeveListarDesejosDoUsuario()
    {
        var desejos = new List<DesejoLeitura>
        {
            new(1, "Dom Casmurro", "Machado de Assis", 10)
            {
                Categoria = CriarCategoria()
            }
        };

        _desejoMock
            .Setup(r => r.ListarPorUsuarioAsync(1, null))
            .ReturnsAsync(desejos);

        var resultado = await _service.ListarAsync(1, null);

        Assert.Single(resultado);
        Assert.Equal("Dom Casmurro", resultado[0].Titulo);
        Assert.Equal("Quero comprar", resultado[0].NomeCategoria);
    }

    [Fact]
    public async Task ListarAsync_DeveFiltrarPorCategoria()
    {
        _categoriaMock
            .Setup(r => r.ObterPorIdAsync(1, 10))
            .ReturnsAsync(CriarCategoria());

        _desejoMock
            .Setup(r => r.ListarPorUsuarioAsync(1, 10))
            .ReturnsAsync(new List<DesejoLeitura>());

        var resultado = await _service.ListarAsync(1, 10);

        Assert.Empty(resultado);

        _desejoMock.Verify(
            r => r.ListarPorUsuarioAsync(1, 10),
            Times.Once);
    }

    [Fact]
    public async Task ListarAsync_DeveRecusarCategoriaInexistente()
    {
        _categoriaMock
            .Setup(r => r.ObterPorIdAsync(1, 99))
            .ReturnsAsync((CategoriaDesejo?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.ListarAsync(1, 99));
    }

    [Fact]
    public async Task ListarAsync_DeveRecusarCategoriaInvalida()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ListarAsync(1, 0));
    }

    [Fact]
    public async Task RemoverAsync_DeveRemoverDesejoExistente()
    {
        var desejo = new DesejoLeitura(
            1, "Dom Casmurro", "Machado de Assis", 10);

        _desejoMock
            .Setup(r => r.ObterPorIdAsync(1, 5))
            .ReturnsAsync(desejo);

        await _service.RemoverAsync(1, 5);

        _desejoMock.Verify(
            r => r.RemoverAsync(desejo),
            Times.Once);
    }

    [Fact]
    public async Task RemoverAsync_DeveRecusarDesejoInexistente()
    {
        _desejoMock
            .Setup(r => r.ObterPorIdAsync(1, 99))
            .ReturnsAsync((DesejoLeitura?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.RemoverAsync(1, 99));

        _desejoMock.Verify(
            r => r.RemoverAsync(It.IsAny<DesejoLeitura>()),
            Times.Never);
    }
}