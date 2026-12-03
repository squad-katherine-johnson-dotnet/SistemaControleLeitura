using Microsoft.EntityFrameworkCore;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Domain.Interfaces;
using SistemaControleLeitura.Infrastructure.Data;

namespace SistemaControleLeitura.Infrastructure.Repositories;

public class AvaliacaoRepository : IAvaliacaoRepository
{
    private readonly AppDbContext _context;

    public AvaliacaoRepository(AppDbContext context)
    {
        _context = context;
    }

    // Sem AsNoTracking: o Service pode alterar a avaliação e depois chamar AtualizarAsync.
    public async Task<Avaliacao?> ObterPorItemEstanteAsync(int itemEstanteId)
    {
        return await _context.Avaliacoes
            .FirstOrDefaultAsync(a => a.ItemEstanteId == itemEstanteId);
    }

    public async Task AdicionarAsync(Avaliacao avaliacao)
    {
        _context.Avaliacoes.Add(avaliacao);

        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Avaliacao avaliacao)
    {
        _context.Avaliacoes.Update(avaliacao);

        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Avaliacao avaliacao)
    {
        _context.Avaliacoes.Remove(avaliacao);

        await _context.SaveChangesAsync();
    }
}
