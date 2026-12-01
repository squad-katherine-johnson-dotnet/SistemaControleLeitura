namespace SistemaControleLeitura.Application.DTOs;

public class DesejoLeituraRespostaDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public string NomeCategoria { get; set; } = string.Empty;
    public DateTime DataAdicao { get; set; }
}