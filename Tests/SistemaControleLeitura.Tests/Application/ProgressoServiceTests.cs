using Moq;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Services;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Domain.Enums;
using SistemaControleLeitura.Domain.Interfaces;

namespace SistemaControleLeitura.Tests.Application {
    public class ProgressoServiceTests {

        private readonly Mock<IProgressoRepository> _repositoryMock;
        private readonly ProgressoService _progressoService;

        public ProgressoServiceTests() {
            _repositoryMock = new Mock<IProgressoRepository>();
            _progressoService = new ProgressoService(_repositoryMock.Object);
        }

        private static Leitura CriarLeitura() {
            return new Leitura {
                Id = 1,
                ItemEstanteId = 1,
                Status = StatusLeitura.Lendo
            };
        }

        [Fact]
        public async Task AdicionarRegistroAsync_DeveRegistrarProgressoComSucesso() {
            var leitura = CriarLeitura();

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1))
                .ReturnsAsync(leitura);

            _repositoryMock
                .Setup(r => r.ObterTotalPaginasAsync(1, 1))
                .ReturnsAsync(256);

            _repositoryMock
                .Setup(r => r.ObterUltimoRegistroAsync(1))
                .ReturnsAsync((RegistroProgresso?)null);

            _repositoryMock
                .Setup(r => r.AdicionarRegistroAsync(It.IsAny<RegistroProgresso>()))
                .Returns(Task.CompletedTask);

            _repositoryMock
                .Setup(r => r.SalvarAlteracoesAsync())
                .Returns(Task.CompletedTask);

            var dto = new ProgressoRegistroDto {
                Pagina = 50
            };

            var resultado = await _progressoService.AdicionarRegistroAsync(1, 1, dto);

            Assert.Equal(50, leitura.ProgressoAtual);
            Assert.Equal(1, resultado.LeituraId);
            Assert.Equal(50, resultado.Pagina);
            Assert.NotEqual(default, resultado.DataRegistro);

            _repositoryMock.Verify(
                r => r.AdicionarRegistroAsync(It.IsAny<RegistroProgresso>()),
                Times.Once);

            _repositoryMock.Verify(
                r => r.SalvarAlteracoesAsync(),
                Times.Once);
        }


        [Fact]
        public async Task AdicionarRegistroAsync_DeveRetornarPercentualDeConclusao() {
            var leitura = CriarLeitura();

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1))
                .ReturnsAsync(leitura);

            _repositoryMock
                .Setup(r => r.ObterTotalPaginasAsync(1, 1))
                .ReturnsAsync(200);

            _repositoryMock
                .Setup(r => r.ObterUltimoRegistroAsync(1))
                .ReturnsAsync((RegistroProgresso?)null);

            _repositoryMock
                .Setup(r => r.AdicionarRegistroAsync(It.IsAny<RegistroProgresso>()))
                .Returns(Task.CompletedTask);

            _repositoryMock
                .Setup(r => r.SalvarAlteracoesAsync())
                .Returns(Task.CompletedTask);

            var dto = new ProgressoRegistroDto { Pagina = 50 };

            var resultado = await _progressoService.AdicionarRegistroAsync(1, 1, dto);

            Assert.Equal("25%", resultado.PercentualConclusao);
        }


        [Fact]
        public async Task AdicionarRegistroAsync_ComPaginaAcimaDoTotal_DeveLancarExcecao() {
            var leitura = CriarLeitura();

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1))
                .ReturnsAsync(leitura);

            _repositoryMock
                .Setup(r => r.ObterTotalPaginasAsync(1, 1))
                .ReturnsAsync(256);

            var dto = new ProgressoRegistroDto {
                Pagina = 300
            };

            await Assert.ThrowsAsync<ArgumentException>(
                () => _progressoService.AdicionarRegistroAsync(1, 1, dto));

            _repositoryMock.Verify(
                r => r.AdicionarRegistroAsync(It.IsAny<RegistroProgresso>()),
                Times.Never);
        }

        [Fact]
        public async Task AdicionarRegistroAsync_DeveAceitarPaginaIgualAoTotalDePaginas() {
            var leitura = CriarLeitura();

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1))
                .ReturnsAsync(leitura);

            _repositoryMock
                .Setup(r => r.ObterTotalPaginasAsync(1, 1))
                .ReturnsAsync(200);

            _repositoryMock
                .Setup(r => r.ObterUltimoRegistroAsync(1))
                .ReturnsAsync((RegistroProgresso?)null);

            _repositoryMock
                .Setup(r => r.AdicionarRegistroAsync(It.IsAny<RegistroProgresso>()))
                .Returns(Task.CompletedTask);

            _repositoryMock
                .Setup(r => r.SalvarAlteracoesAsync())
                .Returns(Task.CompletedTask);

            var dto = new ProgressoRegistroDto { Pagina = 200 };

            var resultado = await _progressoService.AdicionarRegistroAsync(1, 1, dto);

            Assert.Equal(200, leitura.ProgressoAtual);
            Assert.Equal(200, resultado.Pagina);
            Assert.Equal("100%", resultado.PercentualConclusao);

            _repositoryMock.Verify(
                r => r.AdicionarRegistroAsync(It.IsAny<RegistroProgresso>()),
                Times.Once);
        }

        [Fact]
        public async Task AdicionarRegistroAsync_ComPaginaIgualAoUltimoRegistro_DeveLancarExcecao() {
            var leitura = CriarLeitura();
            var ultimoRegistro = new RegistroProgresso(1, 50, DateTime.Now);

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1, default))
                .ReturnsAsync(leitura);

            _repositoryMock
                .Setup(r => r.ObterTotalPaginasAsync(1, 1, default))
                .ReturnsAsync(256);

            _repositoryMock
                .Setup(r => r.ObterUltimoRegistroAsync(1, default))
                .ReturnsAsync(ultimoRegistro);

            var dto = new ProgressoRegistroDto { Pagina = 50 };

            var excecao = await Assert.ThrowsAsync<ArgumentException>(
                () => _progressoService.AdicionarRegistroAsync(1, 1, dto)
            );

            Assert.Equal(
                "A página informada deve ser maior que o último progresso registrado.",
                excecao.Message
            );

            _repositoryMock.Verify(
                r => r.AdicionarRegistroAsync(It.IsAny<RegistroProgresso>(), default),
                Times.Never
            );
        }

        [Fact]
        public async Task AdicionarRegistroAsync_ComPaginaMenorQueUltimoRegistro_DeveLancarExcecao() {
            var leitura = CriarLeitura();
            var ultimoRegistro = new RegistroProgresso(1, 100, DateTime.Now);

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1, default))
                .ReturnsAsync(leitura);

            _repositoryMock
                .Setup(r => r.ObterTotalPaginasAsync(1, 1, default))
                .ReturnsAsync(256);

            _repositoryMock
                .Setup(r => r.ObterUltimoRegistroAsync(1, default))
                .ReturnsAsync(ultimoRegistro);

            var dto = new ProgressoRegistroDto { Pagina = 80 };

            var excecao = await Assert.ThrowsAsync<ArgumentException>(
                () => _progressoService.AdicionarRegistroAsync(1, 1, dto)
            );

            Assert.Equal(
                "A página informada deve ser maior que o último progresso registrado.",
                excecao.Message
            );

            _repositoryMock.Verify(
                r => r.AdicionarRegistroAsync(It.IsAny<RegistroProgresso>(), default),
                Times.Never
            );
        }

        [Fact]
        public async Task AdicionarRegistroAsync_ComPaginaZero_DeveLancarExcecao() {
            var dto = new ProgressoRegistroDto { Pagina = 0 };

            var excecao = await Assert.ThrowsAsync<ArgumentException>(
                () => _progressoService.AdicionarRegistroAsync(1, 1, dto)
            );

            Assert.Equal("A página deve ser maior que zero.", excecao.Message);

            _repositoryMock.Verify(
                r => r.ObterLeituraDoUsuarioAsync(1, 1, default),
                Times.Never
            );

            _repositoryMock.Verify(
                r => r.AdicionarRegistroAsync(It.IsAny<RegistroProgresso>(), default),
                Times.Never
            );
        }

        [Fact]
        public async Task AdicionarRegistroAsync_ComLeituraInexistente_DeveLancarExcecao() {
            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1, default))
                .ReturnsAsync((Leitura?)null);

            var dto = new ProgressoRegistroDto { Pagina = 50 };

            var excecao = await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _progressoService.AdicionarRegistroAsync(1, 1, dto)
            );

            Assert.Equal("Leitura não encontrada.", excecao.Message);

            _repositoryMock.Verify(
                r => r.ObterTotalPaginasAsync(1, 1, default),
                Times.Never
            );

            _repositoryMock.Verify(
                r => r.AdicionarRegistroAsync(It.IsAny<RegistroProgresso>(), default),
                Times.Never
            );
        }

        [Fact]
        public async Task ObterHistoricoAsync_DeveRetornarHistoricoComSucesso() {

            var leitura = CriarLeitura();

            var historico = new List<RegistroProgresso>{
                new RegistroProgresso(1, 50, DateTime.Now),
                new RegistroProgresso(1, 100, DateTime.Now)
            };

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1, default))
                .ReturnsAsync(leitura);

            _repositoryMock
                .Setup(r => r.ObterHistoricoAsync(1, default))
                .ReturnsAsync(historico);

            _repositoryMock
                .Setup(r => r.ObterTotalPaginasAsync(1, 1, default))
                .ReturnsAsync(200);

            var resposta = await _progressoService.ObterHistoricoAsync(1, 1);

            Assert.Equal(2, resposta.Count);
            Assert.Equal(50, resposta[0].Pagina);
            Assert.Equal(100, resposta[1].Pagina);
            Assert.Equal("25%", resposta[0].PercentualConclusao);
            Assert.Equal("50%", resposta[1].PercentualConclusao);
        }

        [Fact]
        public async Task ObterHistoricoAsync_ComLeituraInexistente_DeveLancarExcecao() {

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1, default))
                .ReturnsAsync((Leitura?)null);

            var excecao = await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _progressoService.ObterHistoricoAsync(1, 1)
            );

            Assert.Equal("Leitura não encontrada.", excecao.Message);

            _repositoryMock.Verify(
                r => r.ObterHistoricoAsync(1, default),
                Times.Never
            );
        }

        [Fact]
        public async Task ExcluirRegistroAsync_DeveRestaurarProgressoAnterior() {

            var leitura = CriarLeitura();
            leitura.ProgressoAtual = 100;

            var registroAnterior = new RegistroProgresso(1, 50, DateTime.Now);
            var ultimoRegistro = new RegistroProgresso(1, 100, DateTime.Now);

            typeof(RegistroProgresso)
                .GetProperty("Id")!
                .SetValue(registroAnterior, 1);

            typeof(RegistroProgresso)
                .GetProperty("Id")!
                .SetValue(ultimoRegistro, 2);

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1, default))
                .ReturnsAsync(leitura);

            _repositoryMock
                .Setup(r => r.ObterUltimoRegistroAsync(1, default))
                .ReturnsAsync(ultimoRegistro);

            _repositoryMock
                .Setup(r => r.ObterHistoricoAsync(1, default))
                .ReturnsAsync(new List<RegistroProgresso>
                {
            registroAnterior,
            ultimoRegistro
                });

            _repositoryMock
                .Setup(r => r.ExcluirRegistroAsync(ultimoRegistro, default))
                .Returns(Task.CompletedTask);

            _repositoryMock
                .Setup(r => r.SalvarAlteracoesAsync(default))
                .Returns(Task.CompletedTask);

            await _progressoService.ExcluirRegistroAsync(1, 1);

            Assert.Equal(50, leitura.ProgressoAtual);

            _repositoryMock.Verify(
                r => r.ExcluirRegistroAsync(ultimoRegistro, default),
                Times.Once
            );

            _repositoryMock.Verify(
                r => r.SalvarAlteracoesAsync(default),
                Times.Once
            );
        }

        [Fact]
        public async Task AdicionarRegistroAsync_DevePermitirNovoRegistroAposExcluirUltimo() {
            var leitura = CriarLeitura();
            leitura.ProgressoAtual = 100;

            var registroAnterior = new RegistroProgresso(1, 50, DateTime.Now);
            var ultimoRegistro = new RegistroProgresso(1, 100, DateTime.Now);

            typeof(RegistroProgresso)
                .GetProperty("Id")!
                .SetValue(registroAnterior, 1);

            typeof(RegistroProgresso)
                .GetProperty("Id")!
                .SetValue(ultimoRegistro, 2);

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1, default))
                .ReturnsAsync(leitura);

            _repositoryMock
                .SetupSequence(r => r.ObterUltimoRegistroAsync(1, default))
                .ReturnsAsync(ultimoRegistro)
                .ReturnsAsync(registroAnterior);

            _repositoryMock
                .Setup(r => r.ObterHistoricoAsync(1, default))
                .ReturnsAsync(new List<RegistroProgresso>
                {
            registroAnterior,
            ultimoRegistro
                });

            _repositoryMock
                .Setup(r => r.ObterTotalPaginasAsync(1, 1, default))
                .ReturnsAsync(200);

            _repositoryMock
                .Setup(r => r.ExcluirRegistroAsync(ultimoRegistro, default))
                .Returns(Task.CompletedTask);

            _repositoryMock
                .Setup(r => r.AdicionarRegistroAsync(It.IsAny<RegistroProgresso>(), default))
                .Returns(Task.CompletedTask);

            _repositoryMock
                .Setup(r => r.SalvarAlteracoesAsync(default))
                .Returns(Task.CompletedTask);

            await _progressoService.ExcluirRegistroAsync(1, 1);

            var dto = new ProgressoRegistroDto { Pagina = 80 };

            var resultado = await _progressoService.AdicionarRegistroAsync(1, 1, dto);

            Assert.Equal(80, leitura.ProgressoAtual);
            Assert.Equal(80, resultado.Pagina);
            Assert.Equal("40%", resultado.PercentualConclusao);

            _repositoryMock.Verify(
                r => r.ExcluirRegistroAsync(ultimoRegistro, default),
                Times.Once);

            _repositoryMock.Verify(
                r => r.AdicionarRegistroAsync(It.IsAny<RegistroProgresso>(), default),
                Times.Once);

            _repositoryMock.Verify(
                r => r.SalvarAlteracoesAsync(default),
                Times.Exactly(2));
        }

        [Fact]
        public async Task ExcluirRegistroAsync_ComApenasUmRegistro_DeveZerarProgresso() {

            var leitura = CriarLeitura();
            leitura.ProgressoAtual = 50;

            var ultimoRegistro = new RegistroProgresso(1, 50, DateTime.Now);

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1, default))
                .ReturnsAsync(leitura);

            _repositoryMock
                .Setup(r => r.ObterUltimoRegistroAsync(1, default))
                .ReturnsAsync(ultimoRegistro);

            _repositoryMock
                .Setup(r => r.ObterHistoricoAsync(1, default))
                .ReturnsAsync(new List<RegistroProgresso> { ultimoRegistro });

            _repositoryMock
                .Setup(r => r.ExcluirRegistroAsync(ultimoRegistro, default))
                .Returns(Task.CompletedTask);

            _repositoryMock
                .Setup(r => r.SalvarAlteracoesAsync(default))
                .Returns(Task.CompletedTask);

            await _progressoService.ExcluirRegistroAsync(1, 1);

            Assert.Equal(0, leitura.ProgressoAtual);

            _repositoryMock.Verify(
                r => r.ExcluirRegistroAsync(ultimoRegistro, default),
                Times.Once
            );
        }

        [Fact]
        public async Task ExcluirRegistroAsync_ComLeituraConcluida_DeveRetornarParaLendo() {

            var leitura = CriarLeitura();
            leitura.Status = StatusLeitura.Lido;
            leitura.ProgressoAtual = 256;
            leitura.DataTermino = DateTime.Now;

            var ultimoRegistro = new RegistroProgresso(1, 256, DateTime.Now);

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1, default))
                .ReturnsAsync(leitura);

            _repositoryMock
                .Setup(r => r.ObterUltimoRegistroAsync(1, default))
                .ReturnsAsync(ultimoRegistro);

            _repositoryMock
                .Setup(r => r.ObterHistoricoAsync(1, default))
                .ReturnsAsync(new List<RegistroProgresso> { ultimoRegistro });

            _repositoryMock
                .Setup(r => r.ExcluirRegistroAsync(ultimoRegistro, default))
                .Returns(Task.CompletedTask);

            _repositoryMock
                .Setup(r => r.SalvarAlteracoesAsync(default))
                .Returns(Task.CompletedTask);

            await _progressoService.ExcluirRegistroAsync(1, 1);

            Assert.Equal(StatusLeitura.Lendo, leitura.Status);
            Assert.Null(leitura.DataTermino);
            Assert.Equal(0, leitura.ProgressoAtual);
        }

        [Fact]
        public async Task ExcluirRegistroAsync_ComLeituraInexistente_DeveLancarExcecao() {

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1, default))
                .ReturnsAsync((Leitura?)null);

            var excecao = await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _progressoService.ExcluirRegistroAsync(1, 1)
            );

            Assert.Equal("Leitura não encontrada.", excecao.Message);

            _repositoryMock.Verify(
                r => r.ObterUltimoRegistroAsync(1, default),
                Times.Never
            );
        }

        [Fact]
        public async Task ExcluirRegistroAsync_SemRegistros_DeveLancarExcecao() {

            var leitura = CriarLeitura();

            _repositoryMock
                .Setup(r => r.ObterLeituraDoUsuarioAsync(1, 1, default))
                .ReturnsAsync(leitura);

            _repositoryMock
                .Setup(r => r.ObterUltimoRegistroAsync(1, default))
                .ReturnsAsync((RegistroProgresso?)null);

            var excecao = await Assert.ThrowsAsync<ArgumentException>(
                () => _progressoService.ExcluirRegistroAsync(1, 1)
            );

            Assert.Equal("Leitura não possui registro anterior.", excecao.Message);

            _repositoryMock.Verify(
                r => r.ExcluirRegistroAsync(It.IsAny<RegistroProgresso>(), default),
                Times.Never
            );
        }
    }
}
