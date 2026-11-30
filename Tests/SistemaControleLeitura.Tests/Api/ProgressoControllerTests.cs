using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SistemaControleLeitura.Api.Controllers;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;
using System.Security.Claims;

namespace SistemaControleLeitura.Tests.Api {
    public class ProgressoControllerTests {

        private readonly Mock<IProgressoService> _serviceMock;
        private readonly ProgressoController _progressoController;

        public ProgressoControllerTests() {
            _serviceMock = new Mock<IProgressoService>();
            _progressoController = new ProgressoController(_serviceMock.Object);

            var usuario = new ClaimsPrincipal(new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.NameIdentifier, "1")
            }, "Test"));

            _progressoController.ControllerContext = new ControllerContext {
                HttpContext = new DefaultHttpContext {
                    User = usuario
                }
            };
        }

        [Fact]
        public async Task AdicionarRegistroAsync_QuandoDadosValidos_DeveRetornarCreated() {
            var dto = new ProgressoRegistroDto { Pagina = 50 };

            var progresso = new ProgressoRespostaDto {
                Id = 1,
                LeituraId = 1,
                Pagina = 50,
                DataRegistro = DateTime.Now
            };

            _serviceMock
                .Setup(s => s.AdicionarRegistroAsync(1, 1, dto))
                .ReturnsAsync(progresso);

            var resultado = await _progressoController.AdicionarRegistroAsync(1, dto);

            var createdResult = Assert.IsType<ObjectResult>(resultado);
            Assert.Equal(201, createdResult.StatusCode);

            var resposta = Assert.IsType<RespostaDto<ProgressoRespostaDto>>(createdResult.Value);
            Assert.True(resposta.Sucesso);
            Assert.Equal(progresso.Pagina, resposta.Dados!.Pagina);

            _serviceMock.Verify(s => s.AdicionarRegistroAsync(1, 1, dto), Times.Once);
        }

        [Fact]
        public async Task AdicionarRegistroAsync_QuandoPaginaInvalida_DeveRetornarBadRequest() {
            var dto = new ProgressoRegistroDto { Pagina = 0 };

            _serviceMock
                .Setup(s => s.AdicionarRegistroAsync(1, 1, dto))
                .ThrowsAsync(new ArgumentException("A página deve ser maior que zero."));

            var resultado = await _progressoController.AdicionarRegistroAsync(1, dto);

            var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
            var resposta = Assert.IsType<RespostaDto<object>>(badRequest.Value);

            Assert.False(resposta.Sucesso);
            Assert.Equal("A página deve ser maior que zero.", resposta.Mensagem);
        }

        [Fact]
        public async Task ObterHistoricoAsync_QuandoExistiremRegistros_DeveRetornarOk() {
            var historico = new List<ProgressoRespostaDto>
            {
                new() { Id = 1, LeituraId = 1, Pagina = 30, DataRegistro = DateTime.Now },
                new() { Id = 2, LeituraId = 1, Pagina = 50, DataRegistro = DateTime.Now }
            };

            _serviceMock
                .Setup(s => s.ObterHistoricoAsync(1, 1))
                .ReturnsAsync(historico);

            var resultado = await _progressoController.ObterHistoricoAsync(1);

            var okResult = Assert.IsType<OkObjectResult>(resultado);
            var resposta = Assert.IsType<RespostaDto<List<ProgressoRespostaDto>>>(okResult.Value);

            Assert.True(resposta.Sucesso);
            Assert.Equal(2, resposta.Dados!.Count);
            Assert.Equal(30, resposta.Dados[0].Pagina);
            Assert.Equal(50, resposta.Dados[1].Pagina);
        }

        [Fact]
        public async Task ObterHistoricoAsync_QuandoNaoExistiremRegistros_DeveRetornarListaVazia() {
            _serviceMock
                .Setup(s => s.ObterHistoricoAsync(1, 1))
                .ReturnsAsync(new List<ProgressoRespostaDto>());

            var resultado = await _progressoController.ObterHistoricoAsync(1);

            var okResult = Assert.IsType<OkObjectResult>(resultado);
            var resposta = Assert.IsType<RespostaDto<List<ProgressoRespostaDto>>>(okResult.Value);

            Assert.True(resposta.Sucesso);
            Assert.Empty(resposta.Dados!);
            Assert.Equal("Nenhum registro encontrado.", resposta.Mensagem);
        }

        [Fact]
        public async Task ExcluirRegistroAsync_QuandoExistirRegistro_DeveRetornarOk() {
            _serviceMock
                .Setup(s => s.ExcluirRegistroAsync(1, 1))
                .Returns(Task.CompletedTask);

            var resultado = await _progressoController.ExcluirRegistroAsync(1);

            var okResult = Assert.IsType<OkObjectResult>(resultado);
            var resposta = Assert.IsType<RespostaDto<object>>(okResult.Value);

            Assert.True(resposta.Sucesso);
            Assert.Equal("Último registro de progresso excluído com sucesso!", resposta.Mensagem);

            _serviceMock.Verify(s => s.ExcluirRegistroAsync(1, 1), Times.Once);
        }

        [Fact]
        public async Task ExcluirRegistroAsync_QuandoNaoExistirRegistro_DeveRetornarBadRequest() {
            _serviceMock
                .Setup(s => s.ExcluirRegistroAsync(1, 1))
                .ThrowsAsync(new ArgumentException("Leitura não possui registro anterior."));

            var resultado = await _progressoController.ExcluirRegistroAsync(1);

            var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
            var resposta = Assert.IsType<RespostaDto<object>>(badRequest.Value);

            Assert.False(resposta.Sucesso);
            Assert.Equal("Leitura não possui registro anterior.", resposta.Mensagem);
        }
    }
}


