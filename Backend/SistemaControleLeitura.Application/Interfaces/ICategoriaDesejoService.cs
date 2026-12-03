using SistemaControleLeitura.Application.DTOs;

namespace SistemaControleLeitura.Application.Interfaces;

public interface ICategoriaDesejoService
{
    Task<CategoriaDesejoRespostaDto> CriarAsync(
        int usuarioId,
        CategoriaDesejoCadastroDto dto);

    Task<List<CategoriaDesejoRespostaDto>> ListarAsync(int usuarioId);

    Task<CategoriaDesejoRespostaDto> EditarAsync(
        int usuarioId,
        int id,
        CategoriaDesejoCadastroDto dto);

    Task ExcluirAsync(int usuarioId, int id);
}