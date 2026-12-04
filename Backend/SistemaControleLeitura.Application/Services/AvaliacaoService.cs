using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Domain.Enums;
using SistemaControleLeitura.Domain.Interfaces;

namespace SistemaControleLeitura.Application.Services;

// Segue a convenção de erros do projeto (a mesma do EstanteService):
//   ArgumentException        -> o Controller responde 400 (dado inválido)
//   KeyNotFoundException     -> 404 (não existe ou não é da usuária)
//   InvalidOperationException-> 409 (a regra de negócio não permite agora)
public class AvaliacaoService : IAvaliacaoService
{
    private readonly IAvaliacaoRepository _avaliacaoRepository;
    private readonly IEstanteRepository _estanteRepository;

    public AvaliacaoService(
        IAvaliacaoRepository avaliacaoRepository,
        IEstanteRepository estanteRepository)
    {
        _avaliacaoRepository = avaliacaoRepository;
        _estanteRepository = estanteRepository;
    }

    public async Task<AvaliacaoRespostaDto> CadastrarAsync(int usuarioId, AvaliacaoCadastroDto dto)
    {
        if (dto.ItemEstanteId <= 0)
            throw new ArgumentException("ID do item da estante inválido.");

        if (dto.Nota is null)
            throw new ArgumentException("A nota é obrigatória.");

        // 1. Cria a entidade primeiro: ela valida nota e comentário.
        //    Assim, dado inválido sempre dá 400, antes de qualquer consulta ao banco.
        var avaliacao = new Avaliacao(
            dto.ItemEstanteId,
            dto.Nota.Value,
            dto.Comentario,
            DateTime.UtcNow);

        // 2. O item precisa existir e ser da usuária (senão 404, sem revelar que existe).
        var (_, ultimaLeitura) = await ObterItemDaUsuarioAsync(dto.ItemEstanteId, usuarioId);

        // 3. Regra: só se avalia o que foi concluído (status atual = Lido).
        if (ultimaLeitura.Status != StatusLeitura.Lido)
            throw new InvalidOperationException(
                "Só é possível avaliar um livro com status Lido.");

        // 4. Regra: uma avaliação por item da estante.
        var existente = await _avaliacaoRepository.ObterPorItemEstanteAsync(dto.ItemEstanteId);

        if (existente != null)
            throw new InvalidOperationException("Este livro já foi avaliado.");

        await _avaliacaoRepository.AdicionarAsync(avaliacao);

        return ParaDto(avaliacao);
    }

    public async Task<AvaliacaoRespostaDto> ObterAsync(int usuarioId, int itemEstanteId)
    {
        var avaliacao = await ObterAvaliacaoDaUsuarioAsync(usuarioId, itemEstanteId);

        return ParaDto(avaliacao);
    }

    public async Task<AvaliacaoRespostaDto> EditarAsync(
        int usuarioId,
        int itemEstanteId,
        AvaliacaoEdicaoDto dto)
    {
        if (dto.Nota is null)
            throw new ArgumentException("A nota é obrigatória.");

        var avaliacao = await ObterAvaliacaoDaUsuarioAsync(usuarioId, itemEstanteId);

        // A entidade valida e só então altera. Editar é permitido mesmo que uma
        // releitura tenha começado: a opinião é da pessoa e continua sendo dela.
        avaliacao.Atualizar(dto.Nota.Value, dto.Comentario);

        await _avaliacaoRepository.AtualizarAsync(avaliacao);

        return ParaDto(avaliacao);
    }

    public async Task ExcluirAsync(int usuarioId, int itemEstanteId)
    {
        var avaliacao = await ObterAvaliacaoDaUsuarioAsync(usuarioId, itemEstanteId);

        await _avaliacaoRepository.RemoverAsync(avaliacao);
    }

    // Busca o item da estante SOMENTE se ele for da usuária (o IEstanteRepository já filtra
    // pelo dono do livro). Devolve também a última leitura, que define o status atual.
    private async Task<(ItemEstante Item, Leitura UltimaLeitura)> ObterItemDaUsuarioAsync(
        int itemEstanteId,
        int usuarioId)
    {
        var resultado = await _estanteRepository
            .ObterItemComUltimaLeituraAsync(itemEstanteId, usuarioId);

        if (resultado.Item == null || resultado.UltimaLeitura == null)
            throw new KeyNotFoundException("Livro não encontrado na estante.");

        return (resultado.Item, resultado.UltimaLeitura);
    }

    // Usado por consultar, editar e excluir: valida o id, confere o dono e acha a avaliação.
    private async Task<Avaliacao> ObterAvaliacaoDaUsuarioAsync(int usuarioId, int itemEstanteId)
    {
        if (itemEstanteId <= 0)
            throw new ArgumentException("ID do item da estante inválido.");

        await ObterItemDaUsuarioAsync(itemEstanteId, usuarioId);

        var avaliacao = await _avaliacaoRepository.ObterPorItemEstanteAsync(itemEstanteId);

        if (avaliacao == null)
            throw new KeyNotFoundException("Avaliação não encontrada.");

        return avaliacao;
    }

    // Estrelas cheias (★) até a nota e vazias (☆) até a nota máxima.
    private static string MontarEstrelas(int nota)
    {
        return new string('★', nota) + new string('☆', Avaliacao.NotaMaxima - nota);
    }

    private static AvaliacaoRespostaDto ParaDto(Avaliacao avaliacao)
    {
        return new AvaliacaoRespostaDto
        {
            Id = avaliacao.Id,
            ItemEstanteId = avaliacao.ItemEstanteId,
            Nota = avaliacao.Nota,
            Estrelas = MontarEstrelas(avaliacao.Nota),
            Comentario = avaliacao.Comentario,
            DataAvaliacao = avaliacao.DataAvaliacao
        };
    }
}
