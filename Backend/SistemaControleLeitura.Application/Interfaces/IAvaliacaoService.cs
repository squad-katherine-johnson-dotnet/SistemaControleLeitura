using SistemaControleLeitura.Application.DTOs;

namespace SistemaControleLeitura.Application.Interfaces;

public interface IAvaliacaoService
{
    Task<AvaliacaoRespostaDto> CadastrarAsync(int usuarioId, AvaliacaoCadastroDto dto);

    Task<AvaliacaoRespostaDto> ObterAsync(int usuarioId, int itemEstanteId);

    Task<AvaliacaoRespostaDto> EditarAsync(int usuarioId, int itemEstanteId, AvaliacaoEdicaoDto dto);

    Task ExcluirAsync(int usuarioId, int itemEstanteId);
}
