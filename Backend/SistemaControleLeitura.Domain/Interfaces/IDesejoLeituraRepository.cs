using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Domain.Interfaces;

public interface IDesejoLeituraRepository
{
    Task AdicionarAsync(DesejoLeitura desejo);

    Task<List<DesejoLeitura>> ListarPorUsuarioAsync(
        int usuarioId,
        int? categoriaId = null);

    Task<DesejoLeitura?> ObterPorIdAsync(
        int usuarioId,
        int desejoId);

    Task RemoverAsync(DesejoLeitura desejo);
}