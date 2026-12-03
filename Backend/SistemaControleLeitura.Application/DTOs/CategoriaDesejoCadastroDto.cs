using System.ComponentModel.DataAnnotations;

namespace SistemaControleLeitura.Application.DTOs;

public class CategoriaDesejoCadastroDto
{
    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    [StringLength(80, MinimumLength = 2)]
    public string Nome { get; set; } = string.Empty;
}