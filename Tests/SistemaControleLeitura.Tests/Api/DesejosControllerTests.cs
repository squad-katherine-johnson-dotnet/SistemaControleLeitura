using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SistemaControleLeitura.Api.Controllers;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;

namespace SistemaControleLeitura.Tests.Api;

public class DesejosControllerTests
{
    private readonly Mock<IDesejoLeituraService> _serviceMock;
    private readonly DesejosController _controller;

    public DesejosControllerTests()
    {
        _serviceMock = new Mock<IDesejoLeituraService>();
        _controller = new DesejosController(_serviceMock.Object);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "1")
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }

    [Fact]
    public async Task Adicionar_QuandoDadosValidos_DeveRetornarCreated()
    {
        var dto = new DesejoLeituraCadastroDto
        {
            Titulo = "Dom Casmurro",
            Autor = "Machado de Assis",
            CategoriaId = 10
        };

        var desejo = new DesejoLeituraRespostaDto
        {
            Id = 1,
            Titulo = "Dom Casmurro",
            Autor = "Machado de Assis",
            CategoriaId = 10,
            NomeCategoria = "Quero comprar",
            DataAdicao = DateTime.Now
        };

        _serviceMock
            .Setup(s => s.AdicionarAsync(1, dto))
            .ReturnsAsync(desejo);

        var resultado = await _controller.Adicionar(dto);

        var created = Assert.IsType<ObjectResult>(resultado);
        Assert.Equal(201, created.StatusCode);

        var resposta =
            Assert.IsType<RespostaDto<DesejoLeituraRespostaDto>>(created.Value);

        Assert.True(resposta.Sucesso);
        Assert.Equal("Livro adicionado à lista de desejos.", resposta.Mensagem);
        Assert.NotNull(resposta.Dados);
        Assert.Equal("Dom Casmurro", resposta.Dados.Titulo);
        Assert.Equal("Machado de Assis", resposta.Dados.Autor);
        Assert.Equal(10, resposta.Dados.CategoriaId);

        _serviceMock.Verify(s => s.AdicionarAsync(1, dto), Times.Once);
    }

    [Fact]
    public async Task Adicionar_QuandoDadosInvalidos_DeveRetornarBadRequest()
    {
        var dto = new DesejoLeituraCadastroDto
        {
            Titulo = "",
            Autor = "Machado de Assis",
            CategoriaId = 10
        };

        _serviceMock
            .Setup(s => s.AdicionarAsync(1, dto))
            .ThrowsAsync(new ArgumentException("O título é obrigatório."));

        var resultado = await _controller.Adicionar(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(badRequest.Value);

        Assert.Equal(400, badRequest.StatusCode);
        Assert.False(resposta.Sucesso);
        Assert.Equal("O título é obrigatório.", resposta.Mensagem);
    }

    [Fact]
    public async Task Adicionar_QuandoCategoriaNaoExisteOuNaoPertenceAoUsuario_DeveRetornarNotFound()
    {
        var dto = new DesejoLeituraCadastroDto
        {
            Titulo = "Dom Casmurro",
            Autor = "Machado de Assis",
            CategoriaId = 99
        };

        _serviceMock
            .Setup(s => s.AdicionarAsync(1, dto))
            .ThrowsAsync(new KeyNotFoundException("Categoria não encontrada."));

        var resultado = await _controller.Adicionar(dto);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(notFound.Value);

        Assert.Equal(404, notFound.StatusCode);
        Assert.False(resposta.Sucesso);
        Assert.Equal("Categoria não encontrada.", resposta.Mensagem);
    }

    [Fact]
    public async Task Adicionar_QuandoTituloDuplicado_DeveRetornarConflict()
    {
        var dto = new DesejoLeituraCadastroDto
        {
            Titulo = "Dom Casmurro",
            Autor = "Machado de Assis",
            CategoriaId = 10
        };

        _serviceMock
            .Setup(s => s.AdicionarAsync(1, dto))
            .ThrowsAsync(new InvalidOperationException(
                "Este livro já está na sua lista de desejos."));

        var resultado = await _controller.Adicionar(dto);

        var conflict = Assert.IsType<ConflictObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(conflict.Value);

        Assert.Equal(409, conflict.StatusCode);
        Assert.False(resposta.Sucesso);
        Assert.Equal(
            "Este livro já está na sua lista de desejos.",
            resposta.Mensagem);
    }

    [Fact]
    public async Task Listar_QuandoExistiremDesejos_DeveRetornarOk()
    {
        var desejos = new List<DesejoLeituraRespostaDto>
        {
            new()
            {
                Id = 1,
                Titulo = "Dom Casmurro",
                Autor = "Machado de Assis",
                CategoriaId = 10,
                NomeCategoria = "Quero comprar",
                DataAdicao = DateTime.Now
            },
            new()
            {
                Id = 2,
                Titulo = "O Cortiço",
                Autor = "Aluísio Azevedo",
                CategoriaId = 10,
                NomeCategoria = "Quero comprar",
                DataAdicao = DateTime.Now
            }
        };

        _serviceMock
            .Setup(s => s.ListarAsync(1, null))
            .ReturnsAsync(desejos);

        var resultado = await _controller.Listar(null);

        var ok = Assert.IsType<OkObjectResult>(resultado);
        var resposta =
            Assert.IsType<RespostaDto<List<DesejoLeituraRespostaDto>>>(ok.Value);

        Assert.Equal(200, ok.StatusCode);
        Assert.True(resposta.Sucesso);
        Assert.Equal("Lista de desejos consultada com sucesso.", resposta.Mensagem);
        Assert.NotNull(resposta.Dados);
        Assert.Equal(2, resposta.Dados.Count);
        Assert.Equal("Dom Casmurro", resposta.Dados[0].Titulo);

        _serviceMock.Verify(s => s.ListarAsync(1, null), Times.Once);
    }

    [Fact]
    public async Task Listar_QuandoNaoExistiremDesejos_DeveRetornarListaVazia()
    {
        _serviceMock
            .Setup(s => s.ListarAsync(1, null))
            .ReturnsAsync(new List<DesejoLeituraRespostaDto>());

        var resultado = await _controller.Listar(null);

        var ok = Assert.IsType<OkObjectResult>(resultado);
        var resposta =
            Assert.IsType<RespostaDto<List<DesejoLeituraRespostaDto>>>(ok.Value);

        Assert.True(resposta.Sucesso);
        Assert.NotNull(resposta.Dados);
        Assert.Empty(resposta.Dados);
    }

    [Fact]
    public async Task Listar_QuandoFiltrarPorCategoria_DeveEnviarCategoriaAoService()
    {
        var desejos = new List<DesejoLeituraRespostaDto>
        {
            new()
            {
                Id = 1,
                Titulo = "Dom Casmurro",
                Autor = "Machado de Assis",
                CategoriaId = 10,
                NomeCategoria = "Quero comprar",
                DataAdicao = DateTime.Now
            }
        };

        _serviceMock
            .Setup(s => s.ListarAsync(1, 10))
            .ReturnsAsync(desejos);

        var resultado = await _controller.Listar(10);

        var ok = Assert.IsType<OkObjectResult>(resultado);
        var resposta =
            Assert.IsType<RespostaDto<List<DesejoLeituraRespostaDto>>>(ok.Value);

        Assert.True(resposta.Sucesso);
        Assert.Single(resposta.Dados!);
        Assert.Equal(10, resposta.Dados[0].CategoriaId);

        _serviceMock.Verify(s => s.ListarAsync(1, 10), Times.Once);
    }

    [Fact]
    public async Task Listar_QuandoCategoriaInvalida_DeveRetornarBadRequest()
    {
        _serviceMock
            .Setup(s => s.ListarAsync(1, 0))
            .ThrowsAsync(new ArgumentException("Categoria inválida."));

        var resultado = await _controller.Listar(0);

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(badRequest.Value);

        Assert.Equal(400, badRequest.StatusCode);
        Assert.False(resposta.Sucesso);
        Assert.Equal("Categoria inválida.", resposta.Mensagem);
    }

    [Fact]
    public async Task Listar_QuandoCategoriaNaoPertenceAoUsuario_DeveRetornarNotFound()
    {
        _serviceMock
            .Setup(s => s.ListarAsync(1, 99))
            .ThrowsAsync(new KeyNotFoundException("Categoria não encontrada."));

        var resultado = await _controller.Listar(99);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(notFound.Value);

        Assert.Equal(404, notFound.StatusCode);
        Assert.False(resposta.Sucesso);
        Assert.Equal("Categoria não encontrada.", resposta.Mensagem);
    }

    [Fact]
    public async Task Remover_QuandoDesejoExiste_DeveRetornarOk()
    {
        _serviceMock
            .Setup(s => s.RemoverAsync(1, 5))
            .Returns(Task.CompletedTask);

        var resultado = await _controller.Remover(5);

        var ok = Assert.IsType<OkObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(ok.Value);

        Assert.Equal(200, ok.StatusCode);
        Assert.True(resposta.Sucesso);
        Assert.Equal("Desejo removido com sucesso.", resposta.Mensagem);

        _serviceMock.Verify(s => s.RemoverAsync(1, 5), Times.Once);
    }

    [Fact]
    public async Task Remover_QuandoDesejoNaoExisteOuNaoPertenceAoUsuario_DeveRetornarNotFound()
    {
        _serviceMock
            .Setup(s => s.RemoverAsync(1, 99))
            .ThrowsAsync(new KeyNotFoundException("Desejo não encontrado."));

        var resultado = await _controller.Remover(99);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(notFound.Value);

        Assert.Equal(404, notFound.StatusCode);
        Assert.False(resposta.Sucesso);
        Assert.Equal("Desejo não encontrado.", resposta.Mensagem);
    }
}