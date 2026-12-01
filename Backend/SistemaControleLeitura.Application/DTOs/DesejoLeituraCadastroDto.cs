using System.ComponentModel.DataAnnotations;

namespace SistemaControleLeitura.Application.DTOs;

public class DesejoLeituraCadastroDto
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(120, MinimumLength = 2)]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "O autor é obrigatório.")]
    [StringLength(120, MinimumLength = 2)]
    public string Autor { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Informe uma categoria válida.")]
    public int CategoriaId { get; set; }
}