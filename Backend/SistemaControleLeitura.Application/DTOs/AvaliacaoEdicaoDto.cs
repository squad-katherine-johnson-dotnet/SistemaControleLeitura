using System.ComponentModel.DataAnnotations;
using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Application.DTOs;

// O item da estante vem na rota (PUT /api/avaliacoes/{itemEstanteId}),
// então o corpo traz só o que muda.
public class AvaliacaoEdicaoDto
{
    [Required(ErrorMessage = "A nota é obrigatória.")]
    [Range(Avaliacao.NotaMinima, Avaliacao.NotaMaxima,
        ErrorMessage = "A nota deve ser um número inteiro entre 1 e 5.")]
    public int? Nota { get; set; }

    // Enviar o comentário vazio ou omiti-lo remove o comentário (o PUT substitui os dois campos).
    [StringLength(Avaliacao.TamanhoMaximoComentario,
        ErrorMessage = "O comentário deve ter no máximo 2000 caracteres.")]
    public string? Comentario { get; set; }
}
