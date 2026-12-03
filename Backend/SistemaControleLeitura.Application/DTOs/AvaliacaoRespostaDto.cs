namespace SistemaControleLeitura.Application.DTOs;

public class AvaliacaoRespostaDto
{
    public int Id { get; set; }
    public int ItemEstanteId { get; set; }
    public int Nota { get; set; }

    // Representação visual da nota, no estilo Goodreads (ex.: nota 4 -> "★★★★☆").
    public string Estrelas { get; set; } = string.Empty;

    public string? Comentario { get; set; }
    public DateTime DataAvaliacao { get; set; }
}
