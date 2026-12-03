using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SistemaControleLeitura.Api.Controllers;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;

namespace SistemaControleLeitura.Tests.Api;

public class CategoriasDesejoControllerTests
{
    private readonly Mock<ICategoriaDesejoService> _serviceMock;
    private readonly CategoriasDesejoController _controller;

    public CategoriasDesejoControllerTests()
    {
        _serviceMock = new Mock<ICategoriaDesejoService>();
        _controller = new CategoriasDesejoController(_serviceMock.Object);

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
    public async Task Criar_QuandoDadosValidos_DeveRetornarCreated()
    {
        var dto = new CategoriaDesejoCadastroDto
        {
            Nome = "Quero comprar"
        };

        var categoria = new CategoriaDesejoRespostaDto
        {
            Id = 1,
            Nome = "Quero comprar"
        };

        _serviceMock
            .Setup(s => s.CriarAsync(1, dto))
            .ReturnsAsync(categoria);

        var resultado = await _controller.Criar(dto);

        var created = Assert.IsType<ObjectResult>(resultado);
        Assert.Equal(201, created.StatusCode);

        var resposta =
            Assert.IsType<RespostaDto<CategoriaDesejoRespostaDto>>(created.Value);

        Assert.True(resposta.Sucesso);
        Assert.Equal("Categoria criada com sucesso.", resposta.Mensagem);
        Assert.NotNull(resposta.Dados);
        Assert.Equal(1, resposta.Dados.Id);
        Assert.Equal("Quero comprar", resposta.Dados.Nome);

        _serviceMock.Verify(s => s.CriarAsync(1, dto), Times.Once);
    }

    [Fact]
    public async Task Criar_QuandoDadosInvalidos_DeveRetornarBadRequest()
    {
        var dto = new CategoriaDesejoCadastroDto
        {
            Nome = ""
        };

        _serviceMock
            .Setup(s => s.CriarAsync(1, dto))
            .ThrowsAsync(new ArgumentException("Nome da categoria inválido."));

        var resultado = await _controller.Criar(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(badRequest.Value);

        Assert.Equal(400, badRequest.StatusCode);
        Assert.False(resposta.Sucesso);
        Assert.Equal("Nome da categoria inválido.", resposta.Mensagem);
        Assert.Null(resposta.Dados);
    }

    [Fact]
    public async Task Listar_QuandoExistiremCategorias_DeveRetornarOk()
    {
        var categorias = new List<CategoriaDesejoRespostaDto>
        {
            new() { Id = 1, Nome = "Quero comprar" },
            new() { Id = 2, Nome = "Livros futuros" }
        };

        _serviceMock
            .Setup(s => s.ListarAsync(1))
            .ReturnsAsync(categorias);

        var resultado = await _controller.Listar();

        var ok = Assert.IsType<OkObjectResult>(resultado);
        var resposta =
            Assert.IsType<RespostaDto<List<CategoriaDesejoRespostaDto>>>(ok.Value);

        Assert.Equal(200, ok.StatusCode);
        Assert.True(resposta.Sucesso);
        Assert.Equal("Categorias consultadas com sucesso.", resposta.Mensagem);
        Assert.NotNull(resposta.Dados);
        Assert.Equal(2, resposta.Dados.Count);
        Assert.Equal("Quero comprar", resposta.Dados[0].Nome);

        _serviceMock.Verify(s => s.ListarAsync(1), Times.Once);
    }

    [Fact]
    public async Task Listar_QuandoNaoExistiremCategorias_DeveRetornarListaVazia()
    {
        _serviceMock
            .Setup(s => s.ListarAsync(1))
            .ReturnsAsync(new List<CategoriaDesejoRespostaDto>());

        var resultado = await _controller.Listar();

        var ok = Assert.IsType<OkObjectResult>(resultado);
        var resposta =
            Assert.IsType<RespostaDto<List<CategoriaDesejoRespostaDto>>>(ok.Value);

        Assert.True(resposta.Sucesso);
        Assert.NotNull(resposta.Dados);
        Assert.Empty(resposta.Dados);
    }

    [Fact]
    public async Task Editar_QuandoCategoriaExiste_DeveRetornarOk()
    {
        var dto = new CategoriaDesejoCadastroDto
        {
            Nome = "Livros para comprar"
        };

        var categoria = new CategoriaDesejoRespostaDto
        {
            Id = 5,
            Nome = "Livros para comprar"
        };

        _serviceMock
            .Setup(s => s.EditarAsync(1, 5, dto))
            .ReturnsAsync(categoria);

        var resultado = await _controller.Editar(5, dto);

        var ok = Assert.IsType<OkObjectResult>(resultado);
        var resposta =
            Assert.IsType<RespostaDto<CategoriaDesejoRespostaDto>>(ok.Value);

        Assert.Equal(200, ok.StatusCode);
        Assert.True(resposta.Sucesso);
        Assert.Equal("Categoria atualizada com sucesso.", resposta.Mensagem);
        Assert.Equal("Livros para comprar", resposta.Dados!.Nome);

        _serviceMock.Verify(s => s.EditarAsync(1, 5, dto), Times.Once);
    }

    [Fact]
    public async Task Editar_QuandoDadosInvalidos_DeveRetornarBadRequest()
    {
        var dto = new CategoriaDesejoCadastroDto
        {
            Nome = ""
        };

        _serviceMock
            .Setup(s => s.EditarAsync(1, 5, dto))
            .ThrowsAsync(new ArgumentException("Nome da categoria inválido."));

        var resultado = await _controller.Editar(5, dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(badRequest.Value);

        Assert.Equal(400, badRequest.StatusCode);
        Assert.False(resposta.Sucesso);
        Assert.Equal("Nome da categoria inválido.", resposta.Mensagem);
    }

    [Fact]
    public async Task Editar_QuandoCategoriaNaoExiste_DeveRetornarNotFound()
    {
        var dto = new CategoriaDesejoCadastroDto
        {
            Nome = "Nova categoria"
        };

        _serviceMock
            .Setup(s => s.EditarAsync(1, 99, dto))
            .ThrowsAsync(new KeyNotFoundException("Categoria não encontrada."));

        var resultado = await _controller.Editar(99, dto);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(notFound.Value);

        Assert.Equal(404, notFound.StatusCode);
        Assert.False(resposta.Sucesso);
        Assert.Equal("Categoria não encontrada.", resposta.Mensagem);
    }

    [Fact]
    public async Task Excluir_QuandoCategoriaExiste_DeveRetornarOk()
    {
        _serviceMock
            .Setup(s => s.ExcluirAsync(1, 5))
            .Returns(Task.CompletedTask);

        var resultado = await _controller.Excluir(5);

        var ok = Assert.IsType<OkObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(ok.Value);

        Assert.Equal(200, ok.StatusCode);
        Assert.True(resposta.Sucesso);
        Assert.Equal("Categoria excluída com sucesso.", resposta.Mensagem);

        _serviceMock.Verify(s => s.ExcluirAsync(1, 5), Times.Once);
    }

    [Fact]
    public async Task Excluir_QuandoCategoriaNaoExiste_DeveRetornarNotFound()
    {
        _serviceMock
            .Setup(s => s.ExcluirAsync(1, 99))
            .ThrowsAsync(new KeyNotFoundException("Categoria não encontrada."));

        var resultado = await _controller.Excluir(99);

        var notFound = Assert.IsType<NotFoundObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(notFound.Value);

        Assert.Equal(404, notFound.StatusCode);
        Assert.False(resposta.Sucesso);
        Assert.Equal("Categoria não encontrada.", resposta.Mensagem);
    }

    [Fact]
    public async Task Excluir_QuandoCategoriaPossuiDesejos_DeveRetornarConflict()
    {
        _serviceMock
            .Setup(s => s.ExcluirAsync(1, 5))
            .ThrowsAsync(new InvalidOperationException(
                "Não é possível excluir uma categoria que possui desejos."));

        var resultado = await _controller.Excluir(5);

        var conflict = Assert.IsType<ConflictObjectResult>(resultado);
        var resposta = Assert.IsType<RespostaDto<object>>(conflict.Value);

        Assert.Equal(409, conflict.StatusCode);
        Assert.False(resposta.Sucesso);
        Assert.Equal(
            "Não é possível excluir uma categoria que possui desejos.",
            resposta.Mensagem);
    }
}