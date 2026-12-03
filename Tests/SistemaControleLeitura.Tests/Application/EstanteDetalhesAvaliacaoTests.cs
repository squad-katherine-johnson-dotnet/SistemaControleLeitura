using Moq;
using SistemaControleLeitura.Application.Services;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Domain.Enums;
using SistemaControleLeitura.Domain.Interfaces;

namespace SistemaControleLeitura.Tests.Application;

// Integração H9 + H10: a consulta detalhada do item da estante mostra a avaliação quando existe.
public class EstanteDetalhesAvaliacaoTests
{
    private readonly Mock<IEstanteRepository> _repositoryMock = new();
    private readonly EstanteService _service;

    public EstanteDetalhesAvaliacaoTests()
    {
        _service = new EstanteService(_repositoryMock.Object);

        var item = new ItemEstante { Id = 5, LivroId = 1, DataAdicao = new DateTime(2026, 1, 5) };
        var livro = new Livro(1, "Dom Casmurro", "Machado de Assis", 256);
        var leitura = new Leitura { Id = 7, ItemEstanteId = 5, Status = StatusLeitura.Lido };

        _repositoryMock
            .Setup(r => r.ObterItemComUltimaLeituraAsync(5, 1))
            .ReturnsAsync(((ItemEstante?)item, (Livro?)livro, (Leitura?)leitura));
    }

    [Fact]
    public async Task ObterDetalhesItemAsync_QuandoLivroFoiAvaliado_DeveIncluirNotaEComentario()
    {
        var avaliacao = new Avaliacao(5, 4, "Muito bom", new DateTime(2026, 12, 1));
        _repositoryMock
            .Setup(r => r.ObterAvaliacaoDoItemAsync(5))
            .ReturnsAsync(avaliacao);

        var detalhes = await _service.ObterDetalhesItemAsync(5, 1);

        Assert.NotNull(detalhes.Avaliacao);
        Assert.Equal(4, detalhes.Avaliacao!.Nota);
        Assert.Equal("Muito bom", detalhes.Avaliacao.Comentario);
    }

    [Fact]
    public async Task ObterDetalhesItemAsync_QuandoLivroNaoFoiAvaliado_DeveDevolverAvaliacaoNula()
    {
        _repositoryMock
            .Setup(r => r.ObterAvaliacaoDoItemAsync(5))
            .ReturnsAsync((Avaliacao?)null);

        var detalhes = await _service.ObterDetalhesItemAsync(5, 1);

        Assert.Null(detalhes.Avaliacao);
        Assert.Equal("Dom Casmurro", detalhes.Titulo);
    }

    [Fact]
    public async Task ObterDetalhesItemAsync_QuandoAvaliacaoSemComentario_DeveDevolverComentarioNulo()
    {
        var avaliacao = new Avaliacao(5, 3, null, new DateTime(2026, 12, 1));
        _repositoryMock
            .Setup(r => r.ObterAvaliacaoDoItemAsync(5))
            .ReturnsAsync(avaliacao);

        var detalhes = await _service.ObterDetalhesItemAsync(5, 1);

        Assert.Equal(3, detalhes.Avaliacao!.Nota);
        Assert.Null(detalhes.Avaliacao.Comentario);
    }
}
