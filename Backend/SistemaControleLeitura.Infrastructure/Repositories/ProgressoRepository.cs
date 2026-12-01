using Microsoft.EntityFrameworkCore;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Domain.Interfaces;
using SistemaControleLeitura.Infrastructure.Data;

namespace SistemaControleLeitura.Infrastructure.Repositories {
    public class ProgressoRepository : IProgressoRepository {
        private readonly AppDbContext _context;

        public ProgressoRepository(AppDbContext context) {
            _context = context;
        }

        public async Task<Leitura?> ObterLeituraDoUsuarioAsync(int idLeitura, int usuarioId, CancellationToken cancellationToken = default) {

            return await (
                from leitura in _context.Leituras
                join item in _context.ItensEstante
                    on leitura.ItemEstanteId equals item.Id
                join livro in _context.Livros
                    on item.LivroId equals livro.Id
                where leitura.Id == idLeitura
                    && livro.UsuarioId == usuarioId
                select leitura
                ).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<RegistroProgresso>> ObterHistoricoAsync(int idLeitura, CancellationToken cancellationToken = default) {

            return await _context.RegistrosProgresso
                .Where(r => r.LeituraId == idLeitura)
                .OrderBy(r => r.Id)
                .ToListAsync(cancellationToken);
        }

        public Task AdicionarRegistroAsync(RegistroProgresso registro, CancellationToken cancellationToken = default) {

            _context.RegistrosProgresso.Add(registro);
            return Task.CompletedTask;
        }

        public async Task<RegistroProgresso?> ObterUltimoRegistroAsync(int idLeitura, CancellationToken cancellationToken = default) {

            return await _context.RegistrosProgresso
                .Where(r => r.LeituraId == idLeitura)
                .OrderByDescending(r => r.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task ExcluirRegistroAsync(RegistroProgresso registro, CancellationToken cancellationToken = default) {

            _context.RegistrosProgresso.Remove(registro);
            return Task.CompletedTask;
        }

        public async Task<int?> ObterTotalPaginasAsync(int idLeitura, int usuarioId, CancellationToken cancellationToken = default) {

            return await (
             from leitura in _context.Leituras
             join item in _context.ItensEstante
                 on leitura.ItemEstanteId equals item.Id
             join livro in _context.Livros
                 on item.LivroId equals livro.Id
             where leitura.Id == idLeitura
                 && livro.UsuarioId == usuarioId
             select (int?)livro.NumeroPaginas
            ).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default) {

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
