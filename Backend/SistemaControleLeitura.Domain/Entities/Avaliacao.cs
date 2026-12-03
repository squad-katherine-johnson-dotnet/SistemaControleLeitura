namespace SistemaControleLeitura.Domain.Entities;

// A avaliação é a opinião de uma usuária sobre um livro que ela já leu.
// Ela pertence ao ItemEstante (o livro na estante), e não ao Livro nem a uma Leitura:
// assim existe no máximo UMA avaliação por livro da estante, mesmo que ele seja relido.
//
// As regras que valem sempre ficam aqui, na entidade, como em Livro:
// nota de 1 a 5 e comentário opcional de até 2000 caracteres.
public class Avaliacao
{
    public const int NotaMinima = 1;
    public const int NotaMaxima = 5;
    public const int TamanhoMaximoComentario = 2000;

    public int Id { get; private set; }
    public int ItemEstanteId { get; private set; }
    public int Nota { get; private set; }
    public string? Comentario { get; private set; }
    public DateTime DataAvaliacao { get; private set; }

    // Os nomes dos parâmetros são iguais aos das propriedades de propósito:
    // é assim que o EF Core consegue usar este construtor ao ler do banco.
    public Avaliacao(int itemEstanteId, int nota, string? comentario, DateTime dataAvaliacao)
    {
        if (itemEstanteId <= 0)
            throw new ArgumentException("O identificador do item da estante deve ser maior que zero.");

        if (dataAvaliacao == default)
            throw new ArgumentException("A data da avaliação deve ser informada.");

        ValidarNota(nota);
        var comentarioNormalizado = NormalizarComentario(comentario);

        ItemEstanteId = itemEstanteId;
        Nota = nota;
        Comentario = comentarioNormalizado;
        DataAvaliacao = dataAvaliacao;
    }

    // Altera nota e comentário. Valida tudo ANTES de mudar qualquer campo,
    // então uma avaliação nunca fica pela metade. A data original é mantida.
    public void Atualizar(int nota, string? comentario)
    {
        ValidarNota(nota);
        var comentarioNormalizado = NormalizarComentario(comentario);

        Nota = nota;
        Comentario = comentarioNormalizado;
    }

    private static void ValidarNota(int nota)
    {
        if (nota < NotaMinima || nota > NotaMaxima)
            throw new ArgumentException("A nota deve ser um número inteiro entre 1 e 5.");
    }

    // Comentário é opcional: vazio ou só espaços vira null.
    // Fora isso, guarda sem espaços nas pontas e confere o limite de tamanho.
    private static string? NormalizarComentario(string? comentario)
    {
        if (string.IsNullOrWhiteSpace(comentario))
            return null;

        var texto = comentario.Trim();

        if (texto.Length > TamanhoMaximoComentario)
            throw new ArgumentException(
                $"O comentário deve ter no máximo {TamanhoMaximoComentario} caracteres.");

        return texto;
    }
}
