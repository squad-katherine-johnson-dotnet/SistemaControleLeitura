using Moq;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Services;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Domain.Enums;
using SistemaControleLeitura.Domain.Interfaces;

namespace SistemaControleLeitura.Tests.Application;

public class AvaliacaoServiceTests
{
    private const int UsuarioId = 1;
    private const int ItemId = 5;

    // Repositórios "falsos" (Moq): o teste controla o que eles devolvem
    // e confere se o Service os chamou do jeito certo, sem precisar de banco.
    private readonly Mock<IAvaliacaoRepository> _avaliacaoRepositoryMock = new();
    private readonly Mock<IEstanteRepository> _estanteRepositoryMock = new();
    private readonly AvaliacaoService _service;

    public AvaliacaoServiceTests()
    {
        _service = new AvaliacaoService(
            _avaliacaoRepositoryMock.Object,
            _estanteRepositoryMock.Object);
    }

    // ---------- Montagem dos dados de teste ----------

    // Simula "o item ItemId é da usuária UsuarioId e a leitura mais recente está com este status".
    private void ItemDaUsuarioComStatus(StatusLeitura status)
    {
        var item = new ItemEstante { Id = ItemId, LivroId = 1, DataAdicao = new DateTime(2026, 1, 5) };
        var livro = new Livro(UsuarioId, "Dom Casmurro", "Machado de Assis", 256);
        var leitura = new Leitura { Id = 1, ItemEstanteId = ItemId, Status = status };

        _estanteRepositoryMock
            .Setup(r => r.ObterItemComUltimaLeituraAsync(ItemId, UsuarioId))
            .ReturnsAsync(((ItemEstante?)item, (Livro?)livro, (Leitura?)leitura));
    }

    // Simula "o item não existe ou é de outra usuária".
    private void ItemNaoEncontrado(int usuarioId)
    {
        _estanteRepositoryMock
            .Setup(r => r.ObterItemComUltimaLeituraAsync(ItemId, usuarioId))
            .ReturnsAsync(((ItemEstante?)null, (Livro?)null, (Leitura?)null));
    }

    private void ItemJaAvaliado(Avaliacao avaliacao)
    {
        _avaliacaoRepositoryMock
            .Setup(r => r.ObterPorItemEstanteAsync(ItemId))
            .ReturnsAsync(avaliacao);
    }

    private static Avaliacao NovaAvaliacao(int nota = 4, string? comentario = "Muito bom")
    {
        var avaliacao = new Avaliacao(ItemId, nota, comentario, new DateTime(2026, 12, 1));

        // O Id é gerado pelo banco; no teste, definimos à mão.
        typeof(Avaliacao)
            .GetProperty(nameof(Avaliacao.Id))!
            .SetValue(avaliacao, 10);

        return avaliacao;
    }

    private void VerificarQueNaoGravou()
    {
        _avaliacaoRepositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Avaliacao>()), Times.Never);
        _avaliacaoRepositoryMock.Verify(r => r.AtualizarAsync(It.IsAny<Avaliacao>()), Times.Never);
        _avaliacaoRepositoryMock.Verify(r => r.RemoverAsync(It.IsAny<Avaliacao>()), Times.Never);
    }

    // ---------- Cadastrar ----------

    [Fact]
    public async Task CadastrarAsync_QuandoLivroLido_DeveGravarEDevolverDto()
    {
        ItemDaUsuarioComStatus(StatusLeitura.Lido);
        var dto = new AvaliacaoCadastroDto { ItemEstanteId = ItemId, Nota = 5, Comentario = "  Excelente  " };

        var resultado = await _service.CadastrarAsync(UsuarioId, dto);

        Assert.Equal(ItemId, resultado.ItemEstanteId);
        Assert.Equal(5, resultado.Nota);
        Assert.Equal("Excelente", resultado.Comentario);
        _avaliacaoRepositoryMock.Verify(
            r => r.AdicionarAsync(It.Is<Avaliacao>(a =>
                a.ItemEstanteId == ItemId && a.Nota == 5 && a.Comentario == "Excelente")),
            Times.Once);
    }

    [Fact]
    public async Task CadastrarAsync_QuandoSemComentario_DeveAceitar()
    {
        ItemDaUsuarioComStatus(StatusLeitura.Lido);
        var dto = new AvaliacaoCadastroDto { ItemEstanteId = ItemId, Nota = 3, Comentario = null };

        var resultado = await _service.CadastrarAsync(UsuarioId, dto);

        Assert.Equal(3, resultado.Nota);
        Assert.Null(resultado.Comentario);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-2)]
    public async Task CadastrarAsync_QuandoNotaAusenteOuInvalida_DeveLancarArgumentException(int? nota)
    {
        ItemDaUsuarioComStatus(StatusLeitura.Lido);
        var dto = new AvaliacaoCadastroDto { ItemEstanteId = ItemId, Nota = nota };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CadastrarAsync(UsuarioId, dto));

        VerificarQueNaoGravou();
    }

    [Fact]
    public async Task CadastrarAsync_QuandoComentarioPassaDoLimiteDeCaracteres_DeveLancarArgumentException()
    {
        ItemDaUsuarioComStatus(StatusLeitura.Lido);
        var dto = new AvaliacaoCadastroDto
        {
            ItemEstanteId = ItemId,
            Nota = 4,
            Comentario = new string('a', Avaliacao.TamanhoMaximoComentario + 1)
        };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CadastrarAsync(UsuarioId, dto));

        VerificarQueNaoGravou();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CadastrarAsync_QuandoIdDoItemInvalido_DeveLancarArgumentException(int itemId)
    {
        var dto = new AvaliacaoCadastroDto { ItemEstanteId = itemId, Nota = 4 };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CadastrarAsync(UsuarioId, dto));

        VerificarQueNaoGravou();
    }

    [Fact]
    public async Task CadastrarAsync_QuandoItemNaoExisteOuEhDeOutraUsuaria_DeveLancarKeyNotFoundException()
    {
        ItemNaoEncontrado(UsuarioId);
        var dto = new AvaliacaoCadastroDto { ItemEstanteId = ItemId, Nota = 4 };

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.CadastrarAsync(UsuarioId, dto));

        VerificarQueNaoGravou();
    }

    [Theory]
    [InlineData(StatusLeitura.QueroLer)]
    [InlineData(StatusLeitura.Lendo)]
    public async Task CadastrarAsync_QuandoLivroNaoEstaLido_DeveLancarInvalidOperationException(StatusLeitura status)
    {
        ItemDaUsuarioComStatus(status);
        var dto = new AvaliacaoCadastroDto { ItemEstanteId = ItemId, Nota = 4 };

        var erro = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CadastrarAsync(UsuarioId, dto));

        Assert.Equal("Só é possível avaliar um livro com status Lido.", erro.Message);
        VerificarQueNaoGravou();
    }

    [Fact]
    public async Task CadastrarAsync_QuandoItemJaFoiAvaliado_DeveLancarInvalidOperationException()
    {
        ItemDaUsuarioComStatus(StatusLeitura.Lido);
        ItemJaAvaliado(NovaAvaliacao());
        var dto = new AvaliacaoCadastroDto { ItemEstanteId = ItemId, Nota = 2 };

        var erro = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CadastrarAsync(UsuarioId, dto));

        Assert.Equal("Este livro já foi avaliado.", erro.Message);
        VerificarQueNaoGravou();
    }

    [Theory]
    [InlineData(1, "★☆☆☆☆")]
    [InlineData(3, "★★★☆☆")]
    [InlineData(5, "★★★★★")]
    public async Task CadastrarAsync_DeveDevolverAEstrelasCorrespondenteANota(int nota, string estrelasEsperadas)
    {
        ItemDaUsuarioComStatus(StatusLeitura.Lido);
        var dto = new AvaliacaoCadastroDto { ItemEstanteId = ItemId, Nota = nota };

        var resultado = await _service.CadastrarAsync(UsuarioId, dto);

        Assert.Equal(estrelasEsperadas, resultado.Estrelas);
    }

    // ---------- Obter ----------

    [Fact]
    public async Task ObterAsync_QuandoExiste_DeveDevolverDto()
    {
        ItemDaUsuarioComStatus(StatusLeitura.Lido);
        ItemJaAvaliado(NovaAvaliacao(4, "Muito bom"));

        var resultado = await _service.ObterAsync(UsuarioId, ItemId);

        Assert.Equal(10, resultado.Id);
        Assert.Equal(4, resultado.Nota);
        Assert.Equal("Muito bom", resultado.Comentario);
    }

    [Fact]
    public async Task ObterAsync_QuandoItemNaoEhDaUsuaria_DeveLancarKeyNotFoundESemConsultarAvaliacao()
    {
        // A usuária 2 tenta ver a avaliação do item da usuária 1.
        ItemNaoEncontrado(usuarioId: 2);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.ObterAsync(2, ItemId));

        _estanteRepositoryMock.Verify(
            r => r.ObterItemComUltimaLeituraAsync(ItemId, 2), Times.Once);
        _avaliacaoRepositoryMock.Verify(
            r => r.ObterPorItemEstanteAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task ObterAsync_QuandoLivroAindaNaoFoiAvaliado_DeveLancarKeyNotFoundException()
    {
        ItemDaUsuarioComStatus(StatusLeitura.Lido);
        _avaliacaoRepositoryMock
            .Setup(r => r.ObterPorItemEstanteAsync(ItemId))
            .ReturnsAsync((Avaliacao?)null);

        var erro = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.ObterAsync(UsuarioId, ItemId));

        Assert.Equal("Avaliação não encontrada.", erro.Message);
    }

    [Fact]
    public async Task ObterAsync_QuandoIdInvalido_DeveLancarArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.ObterAsync(UsuarioId, 0));
    }

    // ---------- Editar ----------

    [Fact]
    public async Task EditarAsync_QuandoDadosValidos_DeveAlterarESalvar()
    {
        ItemDaUsuarioComStatus(StatusLeitura.Lido);
        var avaliacao = NovaAvaliacao(3, "Razoável");
        ItemJaAvaliado(avaliacao);
        var dto = new AvaliacaoEdicaoDto { Nota = 5, Comentario = "Melhorou muito" };

        var resultado = await _service.EditarAsync(UsuarioId, ItemId, dto);

        Assert.Equal(5, resultado.Nota);
        Assert.Equal("Melhorou muito", resultado.Comentario);
        _avaliacaoRepositoryMock.Verify(r => r.AtualizarAsync(avaliacao), Times.Once);
    }

    [Fact]
    public async Task EditarAsync_QuandoUmaReleituraJaComecou_DevePermitirEditar()
    {
        // A avaliação é da pessoa: continua editável mesmo com uma nova leitura em andamento.
        ItemDaUsuarioComStatus(StatusLeitura.QueroLer);
        var avaliacao = NovaAvaliacao(3, "Razoável");
        ItemJaAvaliado(avaliacao);
        var dto = new AvaliacaoEdicaoDto { Nota = 4, Comentario = null };

        var resultado = await _service.EditarAsync(UsuarioId, ItemId, dto);

        Assert.Equal(4, resultado.Nota);
        Assert.Null(resultado.Comentario);
        _avaliacaoRepositoryMock.Verify(r => r.AtualizarAsync(avaliacao), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(6)]
    public async Task EditarAsync_QuandoNotaAusenteOuInvalida_DeveLancarArgumentExceptionESemSalvar(int? nota)
    {
        ItemDaUsuarioComStatus(StatusLeitura.Lido);
        var avaliacao = NovaAvaliacao(3, "Razoável");
        ItemJaAvaliado(avaliacao);
        var dto = new AvaliacaoEdicaoDto { Nota = nota, Comentario = "Novo" };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.EditarAsync(UsuarioId, ItemId, dto));

        VerificarQueNaoGravou();
        Assert.Equal(3, avaliacao.Nota);
    }

    [Fact]
    public async Task EditarAsync_QuandoItemNaoEhDaUsuaria_DeveLancarKeyNotFoundException()
    {
        ItemNaoEncontrado(usuarioId: 2);
        var dto = new AvaliacaoEdicaoDto { Nota = 5, Comentario = "Invasão" };

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.EditarAsync(2, ItemId, dto));

        VerificarQueNaoGravou();
    }

    [Fact]
    public async Task EditarAsync_QuandoLivroNaoTemAvaliacao_DeveLancarKeyNotFoundException()
    {
        ItemDaUsuarioComStatus(StatusLeitura.Lido);
        _avaliacaoRepositoryMock
            .Setup(r => r.ObterPorItemEstanteAsync(ItemId))
            .ReturnsAsync((Avaliacao?)null);
        var dto = new AvaliacaoEdicaoDto { Nota = 5 };

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.EditarAsync(UsuarioId, ItemId, dto));

        VerificarQueNaoGravou();
    }

    // ---------- Excluir ----------

    [Fact]
    public async Task ExcluirAsync_QuandoExiste_DeveRemover()
    {
        ItemDaUsuarioComStatus(StatusLeitura.Lido);
        var avaliacao = NovaAvaliacao();
        ItemJaAvaliado(avaliacao);

        await _service.ExcluirAsync(UsuarioId, ItemId);

        _avaliacaoRepositoryMock.Verify(r => r.RemoverAsync(avaliacao), Times.Once);
    }

    [Fact]
    public async Task ExcluirAsync_QuandoItemNaoEhDaUsuaria_DeveLancarKeyNotFoundESemRemover()
    {
        ItemNaoEncontrado(usuarioId: 2);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.ExcluirAsync(2, ItemId));

        VerificarQueNaoGravou();
    }

    [Fact]
    public async Task ExcluirAsync_QuandoLivroNaoTemAvaliacao_DeveLancarKeyNotFoundException()
    {
        ItemDaUsuarioComStatus(StatusLeitura.Lido);
        _avaliacaoRepositoryMock
            .Setup(r => r.ObterPorItemEstanteAsync(ItemId))
            .ReturnsAsync((Avaliacao?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.ExcluirAsync(UsuarioId, ItemId));

        VerificarQueNaoGravou();
    }
}
