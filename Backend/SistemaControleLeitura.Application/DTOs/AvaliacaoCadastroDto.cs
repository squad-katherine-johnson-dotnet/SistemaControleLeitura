using System.ComponentModel.DataAnnotations;
using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Application.DTOs;

public class AvaliacaoCadastroDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe um item da estante válido.")]
    public int ItemEstanteId { get; set; }

    // int? para distinguir "nota não enviada" (null) de uma nota inválida.
    [Required(ErrorMessage = "A nota é obrigatória.")]
    [Range(Avaliacao.NotaMinima, Avaliacao.NotaMaxima,
        ErrorMessage = "A nota deve ser um número inteiro entre 1 e 5.")]
    public int? Nota { get; set; }

    [StringLength(Avaliacao.TamanhoMaximoComentario,
        ErrorMessage = "O comentário deve ter no máximo 2000 caracteres.")]
    public string? Comentario { get; set; }
}
