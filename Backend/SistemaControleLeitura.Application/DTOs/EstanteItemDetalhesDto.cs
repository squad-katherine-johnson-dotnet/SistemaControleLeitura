namespace SistemaControleLeitura.Application.DTOs;

public class EstanteItemDetalhesDto
{
    public int ItemEstanteId { get; set; }
    public int LivroId { get; set; }
    public int LeituraId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int NumeroPaginas { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime DataAdicao { get; set; }
    public DateTime? DataInicio { get; set; }
    public DateTime? DataTermino { get; set; }
    public int ProgressoAtual { get; set; }
    public AvaliacaoResumoDto? Avaliacao { get; set; }
}