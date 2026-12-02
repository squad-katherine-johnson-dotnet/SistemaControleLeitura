using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Domain.Interfaces {
    public interface IProgressoRepository {

        Task<Leitura?> ObterLeituraDoUsuarioAsync(int idLeitura, int usuarioId, CancellationToken cancellationToken = default);
        Task<List<RegistroProgresso>> ObterHistoricoAsync(int idLeitura, CancellationToken cancellationToken = default);
        Task AdicionarRegistroAsync(RegistroProgresso registro, CancellationToken cancellationToken = default);
        Task<RegistroProgresso?> ObterUltimoRegistroAsync (int idLeitura, CancellationToken cancellationToken = default);
        Task ExcluirRegistroAsync(RegistroProgresso registro, CancellationToken cancellationToken = default);
        Task<int?> ObterTotalPaginasAsync(int idLeitura, int usuarioId, CancellationToken cancellationToken = default);
        Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
    }
}

