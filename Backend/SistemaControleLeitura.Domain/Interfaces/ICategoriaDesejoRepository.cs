
using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Domain.Interfaces;

public interface ICategoriaDesejoRepository
{
    Task AdicionarAsync(CategoriaDesejo categoria);

    Task<List<CategoriaDesejo>> ListarPorUsuarioAsync(int usuarioId);

    Task<CategoriaDesejo?> ObterPorIdAsync(
        int usuarioId,
        int categoriaId);

    Task AtualizarAsync(CategoriaDesejo categoria);

    Task<bool> PossuiDesejosAsync(int categoriaId);

    Task RemoverAsync(CategoriaDesejo categoria);
}