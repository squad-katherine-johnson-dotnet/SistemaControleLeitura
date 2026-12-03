using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Domain.Interfaces;

// Contrato do repositório de avaliações.
// A checagem de "este item é desta usuária?" NÃO é feita aqui: o Service usa o
// IEstanteRepository (que já filtra pela usuária) antes de chamar estes métodos.
public interface IAvaliacaoRepository
{
    // Devolve null se o item da estante ainda não foi avaliado.
    Task<Avaliacao?> ObterPorItemEstanteAsync(int itemEstanteId);

    Task AdicionarAsync(Avaliacao avaliacao);

    Task AtualizarAsync(Avaliacao avaliacao);

    Task RemoverAsync(Avaliacao avaliacao);
}
