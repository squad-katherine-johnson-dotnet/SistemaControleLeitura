using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SistemaControleLeitura.Api.Controllers;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;

namespace SistemaControleLeitura.Tests.Api;

public class EstanteControllerTests
{
    private readonly Mock<IEstanteService> _serviceMock;
    private readonly EstanteController _controller;

    public EstanteControllerTests()
    {
        _serviceMock = new Mock<IEstanteService>();
        _controller = new EstanteController(_serviceMock.Object);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, "1")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }

    [Fact]
    public async Task ObterDetalhesItemAsync_QuandoItemExiste_DeveRetornarOk()
    {
        var detalhesDto = new EstanteItemDetalhesDto
        {
            ItemEstanteId = 1,
            LivroId = 1,
            LeituraId = 1,
            Titulo = "Dom Casmurro",
            Autor = "Machado de Assis",
            NumeroPaginas = 256,
            Status = "Lendo",
            DataAdicao = new DateTime(2026, 1, 5),
            DataInicio = new DateTime(2026, 1, 10),
            DataTermino = null,
            ProgressoAtual = 120,
            Avaliacao = null
        };

        _serviceMock
            .Setup(s => s.ObterDetalhesItemAsync(1, 1))
            .ReturnsAsync(detalhesDto);

        var resultado = await _controller.ObterDetalhesItemAsync(1);

        var okResult = Assert.IsType<OkObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<EstanteItemDetalhesDto>>(okResult.Value);

        Assert.Equal(200, okResult.StatusCode);
        Assert.True(resposta.Sucesso);
        Assert.Equal("Detalhes do livro na estante consultados com sucesso.", resposta.Mensagem);
        Assert.NotNull(resposta.Dados);
        Assert.Equal("Dom Casmurro", resposta.Dados.Titulo);
        Assert.Equal(120, resposta.Dados.ProgressoAtual);
        Assert.Null(resposta.Dados.Avaliacao);

        _serviceMock.Verify(s => s.ObterDetalhesItemAsync(1, 1), Times.Once);
    }

    [Fact]
    public async Task ObterDetalhesItemAsync_QuandoIdInvalido_DeveRetornarBadRequest()
    {
        _serviceMock
            .Setup(s => s.ObterDetalhesItemAsync(0, 1))
            .ThrowsAsync(new ArgumentException("ID do item da estante inválido."));

        var resultado = await _controller.ObterDetalhesItemAsync(0);

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(badRequest.Value);

        Assert.Equal(400, badRequest.StatusCode);
        Assert.False(resposta.Sucesso);
        Assert.Equal("ID do item da estante inválido.", resposta.Mensagem);
        Assert.Null(resposta.Dados);
    }

    [Fact]
    public async Task ObterDetalhesItemAsync_QuandoItemNaoEncontrado_DeveRetornarNotFound()
    {
        _serviceMock
            .Setup(s => s.ObterDetalhesItemAsync(99, 1))
            .ThrowsAsync(new KeyNotFoundException("Livro não encontrado na estante."));

        var resultado = await _controller.ObterDetalhesItemAsync(99);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(notFound.Value);

        Assert.Equal(404, notFound.StatusCode);
        Assert.False(resposta.Sucesso);
        Assert.Equal("Livro não encontrado na estante.", resposta.Mensagem);
        Assert.Null(resposta.Dados);
    }
}