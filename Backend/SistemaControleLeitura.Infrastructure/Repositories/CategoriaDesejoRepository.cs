using Microsoft.EntityFrameworkCore;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Domain.Interfaces;
using SistemaControleLeitura.Infrastructure.Data;

namespace SistemaControleLeitura.Infrastructure.Repositories;

public class CategoriaDesejoRepository : ICategoriaDesejoRepository
{
    private readonly AppDbContext _context;

    public CategoriaDesejoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(CategoriaDesejo categoria)
    {
        _context.Set<CategoriaDesejo>().Add(categoria);
        await _context.SaveChangesAsync();
    }

    public async Task<List<CategoriaDesejo>> ListarPorUsuarioAsync(
        int usuarioId)
    {
        return await _context.Set<CategoriaDesejo>()
            .AsNoTracking()
            .Where(c => c.UsuarioId == usuarioId)
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    public async Task<CategoriaDesejo?> ObterPorIdAsync(
        int usuarioId,
        int categoriaId)
    {
        return await _context.Set<CategoriaDesejo>()
            .FirstOrDefaultAsync(c =>
                c.Id == categoriaId &&
                c.UsuarioId == usuarioId);
    }

    public async Task AtualizarAsync(CategoriaDesejo categoria)
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> PossuiDesejosAsync(int categoriaId)
    {
        return await _context.Set<DesejoLeitura>()
            .AnyAsync(d => d.CategoriaId == categoriaId);
    }

    public async Task RemoverAsync(CategoriaDesejo categoria)
    {
        _context.Set<CategoriaDesejo>().Remove(categoria);
        await _context.SaveChangesAsync();
    }
}