using SistemaControleLeitura.Application.DTOs;

namespace SistemaControleLeitura.Application.Interfaces;

public interface IDesejoLeituraService
{
    Task<DesejoLeituraRespostaDto> AdicionarAsync(
        int usuarioId,
        DesejoLeituraCadastroDto dto);

    Task<List<DesejoLeituraRespostaDto>> ListarAsync(
        int usuarioId,
        int? categoriaId);

    Task RemoverAsync(int usuarioId, int id);
}