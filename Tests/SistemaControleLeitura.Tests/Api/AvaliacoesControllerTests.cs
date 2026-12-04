using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SistemaControleLeitura.Api.Controllers;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;

namespace SistemaControleLeitura.Tests.Api;

public class AvaliacoesControllerTests
{
    private readonly Mock<IAvaliacaoService> _serviceMock;
    private readonly AvaliacoesController _controller;

    public AvaliacoesControllerTests()
    {
        _serviceMock = new Mock<IAvaliacaoService>();
        _controller = new AvaliacoesController(_serviceMock.Object);

        // Simula a usuária 1 autenticada (o UsuarioId vem do token).
        var identity = new ClaimsIdentity(
            new List<Claim> { new Claim(ClaimTypes.NameIdentifier, "1") },
            "TestAuth");

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
    }

    private static AvaliacaoRespostaDto UmaAvaliacao() => new AvaliacaoRespostaDto
    {
        Id = 10,
        ItemEstanteId = 5,
        Nota = 4,
        Comentario = "Muito bom",
        DataAvaliacao = new DateTime(2026, 12, 1)
    };

    // ---------- POST ----------

    [Fact]
    public async Task CadastrarAsync_QuandoDadosValidos_DeveRetornar201()
    {
        var dto = new AvaliacaoCadastroDto { ItemEstanteId = 5, Nota = 4, Comentario = "Muito bom" };
        _serviceMock.Setup(s => s.CadastrarAsync(1, dto)).ReturnsAsync(UmaAvaliacao());

        var resultado = await _controller.CadastrarAsync(dto);

        var objeto = Assert.IsType<ObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<AvaliacaoRespostaDto>>(objeto.Value);

        Assert.Equal(201, objeto.StatusCode);
        Assert.True(resposta.Sucesso);
        Assert.Equal("Avaliação cadastrada com sucesso.", resposta.Mensagem);
        Assert.Equal(4, resposta.Dados!.Nota);
        _serviceMock.Verify(s => s.CadastrarAsync(1, dto), Times.Once);
    }

    [Fact]
    public async Task CadastrarAsync_QuandoDadoInvalido_DeveRetornar400()
    {
        var dto = new AvaliacaoCadastroDto { ItemEstanteId = 5, Nota = 9 };
        _serviceMock
            .Setup(s => s.CadastrarAsync(1, dto))
            .ThrowsAsync(new ArgumentException("A nota deve ser um número inteiro entre 1 e 5."));

        var excecao = await Assert.ThrowsAsync<ArgumentException>(
            () => _controller.CadastrarAsync(dto));

        Assert.Equal("A nota deve ser um número inteiro entre 1 e 5.", excecao.Message);
    }

    [Fact]
    public async Task CadastrarAsync_QuandoItemNaoExiste_DeveRetornar404()
    {
        var dto = new AvaliacaoCadastroDto { ItemEstanteId = 99, Nota = 4 };
        _serviceMock
            .Setup(s => s.CadastrarAsync(1, dto))
            .ThrowsAsync(new KeyNotFoundException("Livro não encontrado na estante."));

        var excecao = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _controller.CadastrarAsync(dto));

        Assert.Equal("Livro não encontrado na estante.", excecao.Message);
    }

    [Fact]
    public async Task CadastrarAsync_QuandoRegraNaoPermite_DeveRetornar409()
    {
        var dto = new AvaliacaoCadastroDto { ItemEstanteId = 5, Nota = 4 };
        _serviceMock
            .Setup(s => s.CadastrarAsync(1, dto))
            .ThrowsAsync(new InvalidOperationException("Este livro já foi avaliado."));

        var excecao = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _controller.CadastrarAsync(dto));

        Assert.Equal("Este livro já foi avaliado.", excecao.Message);
    }

    // ---------- GET ----------

    [Fact]
    public async Task ObterAsync_QuandoExiste_DeveRetornar200()
    {
        _serviceMock.Setup(s => s.ObterAsync(1, 5)).ReturnsAsync(UmaAvaliacao());

        var resultado = await _controller.ObterAsync(5);

        var ok = Assert.IsType<OkObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<AvaliacaoRespostaDto>>(ok.Value);

        Assert.Equal(200, ok.StatusCode);
        Assert.Equal(5, resposta.Dados!.ItemEstanteId);
        _serviceMock.Verify(s => s.ObterAsync(1, 5), Times.Once);
    }

    [Fact]
    public async Task ObterAsync_QuandoNaoExiste_DeveRetornar404()
    {
        _serviceMock
            .Setup(s => s.ObterAsync(1, 5))
            .ThrowsAsync(new KeyNotFoundException("Avaliação não encontrada."));

        var excecao = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _controller.ObterAsync(5));

        Assert.Equal("Avaliação não encontrada.", excecao.Message);
    }

    [Fact]
    public async Task ObterAsync_QuandoIdInvalido_DeveRetornar400()
    {
        _serviceMock
            .Setup(s => s.ObterAsync(1, 0))
            .ThrowsAsync(new ArgumentException("ID do item da estante inválido."));

        var excecao = await Assert.ThrowsAsync<ArgumentException>(
               () => _controller.ObterAsync(0));

        Assert.Equal("ID do item da estante inválido.", excecao.Message);
    }

    // ---------- PUT ----------

    [Fact]
    public async Task EditarAsync_QuandoDadosValidos_DeveRetornar200()
    {
        var dto = new AvaliacaoEdicaoDto { Nota = 4, Comentario = "Muito bom" };
        _serviceMock.Setup(s => s.EditarAsync(1, 5, dto)).ReturnsAsync(UmaAvaliacao());

        var resultado = await _controller.EditarAsync(5, dto);

        var ok = Assert.IsType<OkObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<AvaliacaoRespostaDto>>(ok.Value);

        Assert.Equal("Avaliação atualizada com sucesso.", resposta.Mensagem);
        _serviceMock.Verify(s => s.EditarAsync(1, 5, dto), Times.Once);
    }

    [Fact]
    public async Task EditarAsync_QuandoDadoInvalido_DeveRetornar400()
    {
        var dto = new AvaliacaoEdicaoDto { Nota = 9 };
        _serviceMock
            .Setup(s => s.EditarAsync(1, 5, dto))
            .ThrowsAsync(new ArgumentException("A nota deve ser um número inteiro entre 1 e 5."));

        var excecao = await Assert.ThrowsAsync<ArgumentException>(
            () => _controller.EditarAsync(5, dto));

        Assert.Equal("A nota deve ser um número inteiro entre 1 e 5.", excecao.Message);
    }

    [Fact]
    public async Task EditarAsync_QuandoNaoExiste_DeveRetornar404()
    {
        var dto = new AvaliacaoEdicaoDto { Nota = 4 };
        _serviceMock
            .Setup(s => s.EditarAsync(1, 5, dto))
            .ThrowsAsync(new KeyNotFoundException("Avaliação não encontrada."));

        var excecao = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _controller.EditarAsync(5, dto));

        Assert.Equal("Avaliação não encontrada.", excecao.Message);
    }

    // ---------- DELETE ----------

    [Fact]
    public async Task ExcluirAsync_QuandoExiste_DeveRetornar200()
    {
        _serviceMock.Setup(s => s.ExcluirAsync(1, 5)).Returns(Task.CompletedTask);

        var resultado = await _controller.ExcluirAsync(5);

        var ok = Assert.IsType<OkObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(ok.Value);

        Assert.True(resposta.Sucesso);
        Assert.Equal("Avaliação excluída com sucesso.", resposta.Mensagem);
        _serviceMock.Verify(s => s.ExcluirAsync(1, 5), Times.Once);
    }

    [Fact]
    public async Task ExcluirAsync_QuandoNaoExiste_DeveRetornar404()
    {
        _serviceMock
            .Setup(s => s.ExcluirAsync(1, 5))
            .ThrowsAsync(new KeyNotFoundException("Avaliação não encontrada."));

        var excecao = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _controller.ExcluirAsync(5));

        Assert.Equal("Avaliação não encontrada.", excecao.Message);
    }
}
