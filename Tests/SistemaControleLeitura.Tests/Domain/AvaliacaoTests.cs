using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Tests.Domain;

public class AvaliacaoTests
{
    private static readonly DateTime Data = new DateTime(2026, 12, 1, 10, 0, 0);

    // ---------- Construtor ----------

    [Fact]
    public void Construtor_QuandoDadosValidos_DeveCriarAvaliacao()
    {
        var avaliacao = new Avaliacao(5, 4, "Muito bom", Data);

        Assert.Equal(5, avaliacao.ItemEstanteId);
        Assert.Equal(4, avaliacao.Nota);
        Assert.Equal("Muito bom", avaliacao.Comentario);
        Assert.Equal(Data, avaliacao.DataAvaliacao);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public void Construtor_QuandoNotaNosLimites_DeveAceitar(int nota)
    {
        var avaliacao = new Avaliacao(5, nota, null, Data);

        Assert.Equal(nota, avaliacao.Nota);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    [InlineData(100)]
    public void Construtor_QuandoNotaForaDoIntervalo_DeveLancarArgumentException(int nota)
    {
        var erro = Assert.Throws<ArgumentException>(() => new Avaliacao(5, nota, null, Data));

        Assert.Equal("A nota deve ser um número inteiro entre 1 e 5.", erro.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Construtor_QuandoComentarioVazio_DeveGuardarNull(string? comentario)
    {
        var avaliacao = new Avaliacao(5, 3, comentario, Data);

        Assert.Null(avaliacao.Comentario);
    }

    [Fact]
    public void Construtor_QuandoComentarioTemEspacosNasPontas_DeveGuardarSemEspacos()
    {
        var avaliacao = new Avaliacao(5, 3, "  Gostei  ", Data);

        Assert.Equal("Gostei", avaliacao.Comentario);
    }

    [Fact]
    public void Construtor_QuandoComentarioTemExatamenteOLimiteDeCaracteres_DeveAceitar()
    {
        var comentario = new string('a', Avaliacao.TamanhoMaximoComentario);

        var avaliacao = new Avaliacao(5, 3, comentario, Data);

        Assert.Equal(Avaliacao.TamanhoMaximoComentario, avaliacao.Comentario!.Length);
    }

    [Fact]
    public void Construtor_QuandoComentarioPassaDoLimiteDeCaracteres_DeveLancarArgumentException()
    {
        var comentario = new string('a', Avaliacao.TamanhoMaximoComentario + 1);

        var erro = Assert.Throws<ArgumentException>(() => new Avaliacao(5, 3, comentario, Data));

        Assert.Equal("O comentário deve ter no máximo 2000 caracteres.", erro.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Construtor_QuandoItemEstanteIdNaoPositivo_DeveLancarArgumentException(int itemId)
    {
        Assert.Throws<ArgumentException>(() => new Avaliacao(itemId, 3, null, Data));
    }

    [Fact]
    public void Construtor_QuandoDataNaoInformada_DeveLancarArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Avaliacao(5, 3, null, default));
    }

    // ---------- Atualizar ----------

    [Fact]
    public void Atualizar_QuandoDadosValidos_DeveAlterarNotaEComentarioEManterData()
    {
        var avaliacao = new Avaliacao(5, 3, "Razoável", Data);

        avaliacao.Atualizar(5, "  Melhorou muito  ");

        Assert.Equal(5, avaliacao.Nota);
        Assert.Equal("Melhorou muito", avaliacao.Comentario);
        Assert.Equal(Data, avaliacao.DataAvaliacao);
        Assert.Equal(5, avaliacao.ItemEstanteId);
    }

    [Fact]
    public void Atualizar_QuandoComentarioVazio_DeveRemoverOComentario()
    {
        var avaliacao = new Avaliacao(5, 3, "Razoável", Data);

        avaliacao.Atualizar(3, null);

        Assert.Null(avaliacao.Comentario);
    }

    [Fact]
    public void Atualizar_QuandoNotaInvalida_DeveLancarExcecaoESemAlterarNada()
    {
        var avaliacao = new Avaliacao(5, 3, "Razoável", Data);

        Assert.Throws<ArgumentException>(() => avaliacao.Atualizar(9, "Novo comentário"));

        Assert.Equal(3, avaliacao.Nota);
        Assert.Equal("Razoável", avaliacao.Comentario);
    }

    [Fact]
    public void Atualizar_QuandoComentarioLongoDemais_DeveLancarExcecaoESemAlterarNada()
    {
        var avaliacao = new Avaliacao(5, 3, "Razoável", Data);

        // nota válida, comentário inválido: nenhum dos dois campos pode mudar
        Assert.Throws<ArgumentException>(() => avaliacao.Atualizar(5, new string('a', Avaliacao.TamanhoMaximoComentario + 1)));

        Assert.Equal(3, avaliacao.Nota);
        Assert.Equal("Razoável", avaliacao.Comentario);
    }
}
