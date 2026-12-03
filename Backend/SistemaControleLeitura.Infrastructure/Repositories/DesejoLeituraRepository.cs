using Microsoft.EntityFrameworkCore;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Domain.Interfaces;
using SistemaControleLeitura.Infrastructure.Data;

namespace SistemaControleLeitura.Infrastructure.Repositories;

public class DesejoLeituraRepository : IDesejoLeituraRepository
{
    private readonly AppDbContext _context;

    public DesejoLeituraRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(DesejoLeitura desejo)
    {
        _context.Set<DesejoLeitura>().Add(desejo);
        await _context.SaveChangesAsync();
    }

    public async Task<List<DesejoLeitura>> ListarPorUsuarioAsync(int usuarioId, int? categoriaId = null)
    {
        IQueryable<DesejoLeitura> consulta =
            _context.Set<DesejoLeitura>()
                .AsNoTracking()
                .Include(d => d.Categoria)
                .Where(d => d.UsuarioId == usuarioId);

        if (categoriaId.HasValue)
            consulta = consulta.Where(
                d => d.CategoriaId == categoriaId.Value);

        return await consulta
            .OrderByDescending(d => d.DataAdicao)
            .ToListAsync();
    }

    public async Task<DesejoLeitura?> ObterPorIdAsync(
        int usuarioId,
        int desejoId)
    {
        return await _context.Set<DesejoLeitura>()
            .FirstOrDefaultAsync(d =>
                d.Id == desejoId &&
                d.UsuarioId == usuarioId);
    }

    public async Task RemoverAsync(DesejoLeitura desejo)
    {
        _context.Set<DesejoLeitura>().Remove(desejo);
        await _context.SaveChangesAsync();
    }
}