using Moq;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Services;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Domain.Interfaces;

namespace SistemaControleLeitura.Tests.Application;

public class CategoriaDesejoServiceTests
{
    private readonly Mock<ICategoriaDesejoRepository> _repositoryMock = new();
    private readonly CategoriaDesejoService _service;

    public CategoriaDesejoServiceTests()
    {
        _service = new CategoriaDesejoService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CriarAsync_DeveCriarCategoriaValida()
    {
        var dto = new CategoriaDesejoCadastroDto
        {
            Nome = "Quero comprar"
        };

        var resultado = await _service.CriarAsync(1, dto);

        Assert.Equal("Quero comprar", resultado.Nome);

        _repositoryMock.Verify(
            r => r.AdicionarAsync(It.IsAny<CategoriaDesejo>()),
            Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("A")]
    public async Task CriarAsync_DeveRecusarNomeInvalido(string nome)
    {
        var dto = new CategoriaDesejoCadastroDto
        {
            Nome = nome
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CriarAsync(1, dto));

        _repositoryMock.Verify(
            r => r.AdicionarAsync(It.IsAny<CategoriaDesejo>()),
            Times.Never);
    }

    [Fact]
    public async Task ListarAsync_DeveRetornarCategoriasDoUsuario()
    {
        var categorias = new List<CategoriaDesejo>
        {
            new(1, "Quero comprar") { Id = 1 },
            new(1, "Quero ler") { Id = 2 }
        };

        _repositoryMock
            .Setup(r => r.ListarPorUsuarioAsync(1))
            .ReturnsAsync(categorias);

        var resultado = await _service.ListarAsync(1);

        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, c => c.Nome == "Quero comprar");
        Assert.Contains(resultado, c => c.Nome == "Quero ler");
    }

    [Fact]
    public async Task EditarAsync_DeveAtualizarCategoriaExistente()
    {
        var categoria = new CategoriaDesejo(1, "Antigo")
        {
            Id = 5
        };

        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(1, 5))
            .ReturnsAsync(categoria);

        var dto = new CategoriaDesejoCadastroDto
        {
            Nome = "Novos livros"
        };

        var resultado = await _service.EditarAsync(1, 5, dto);

        Assert.Equal("Novos livros", resultado.Nome);

        _repositoryMock.Verify(
            r => r.AtualizarAsync(categoria),
            Times.Once);
    }

    [Fact]
    public async Task EditarAsync_DeveRecusarCategoriaInexistente()
    {
        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(1, 99))
            .ReturnsAsync((CategoriaDesejo?)null);

        var dto = new CategoriaDesejoCadastroDto
        {
            Nome = "Nova categoria"
        };

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.EditarAsync(1, 99, dto));

        _repositoryMock.Verify(
            r => r.AtualizarAsync(It.IsAny<CategoriaDesejo>()),
            Times.Never);
    }

    [Fact]
    public async Task ExcluirAsync_DeveImpedirCategoriaComDesejos()
    {
        var categoria = new CategoriaDesejo(1, "Quero comprar")
        {
            Id = 5
        };

        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(1, 5))
            .ReturnsAsync(categoria);

        _repositoryMock
            .Setup(r => r.PossuiDesejosAsync(5))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ExcluirAsync(1, 5));

        _repositoryMock.Verify(
            r => r.RemoverAsync(It.IsAny<CategoriaDesejo>()),
            Times.Never);
    }

    [Fact]
    public async Task ExcluirAsync_DeveExcluirCategoriaVazia()
    {
        var categoria = new CategoriaDesejo(1, "Quero comprar")
        {
            Id = 5
        };

        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(1, 5))
            .ReturnsAsync(categoria);

        _repositoryMock
            .Setup(r => r.PossuiDesejosAsync(5))
            .ReturnsAsync(false);

        await _service.ExcluirAsync(1, 5);

        _repositoryMock.Verify(
            r => r.RemoverAsync(categoria),
            Times.Once);
    }

    [Fact]
    public async Task ExcluirAsync_DeveRecusarCategoriaInexistente()
    {
        _repositoryMock
            .Setup(r => r.ObterPorIdAsync(1, 99))
            .ReturnsAsync((CategoriaDesejo?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.ExcluirAsync(1, 99));

        _repositoryMock.Verify(
            r => r.RemoverAsync(It.IsAny<CategoriaDesejo>()),
            Times.Never);
    }
}