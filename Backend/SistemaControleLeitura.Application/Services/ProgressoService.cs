using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Domain.Enums;
using SistemaControleLeitura.Domain.Interfaces;

namespace SistemaControleLeitura.Application.Services {
    public class ProgressoService : IProgressoService {

        private readonly IProgressoRepository _progressoRepository;

        public ProgressoService(IProgressoRepository progressoRepository) {
            _progressoRepository = progressoRepository;
        }

        public async Task<ProgressoRespostaDto> AdicionarRegistroAsync(int idLeitura, int idUsuario, ProgressoRegistroDto dto) {

            if (dto.Pagina <= 0)
                throw new ArgumentException("A página deve ser maior que zero.");

            var leitura = await _progressoRepository.ObterLeituraDoUsuarioAsync(idLeitura, idUsuario);

            if (leitura == null)
                throw new KeyNotFoundException("Leitura não encontrada.");

            var totalPaginas = await _progressoRepository.ObterTotalPaginasAsync(idLeitura, idUsuario);

            if (totalPaginas == null)
                throw new KeyNotFoundException("Livro não encontrado.");

            if (dto.Pagina > totalPaginas)
                throw new ArgumentException("A página informada ultrapassa o total de páginas do livro.");

            var ultimoRegistro = await _progressoRepository.ObterUltimoRegistroAsync(idLeitura);

            if (ultimoRegistro != null && dto.Pagina <= ultimoRegistro.Pagina)
                throw new ArgumentException("A página informada deve ser maior que o último progresso registrado.");

            var progressoRegistro = new RegistroProgresso(
                idLeitura,
                dto.Pagina,
                DateTime.UtcNow
                );

            await _progressoRepository.AdicionarRegistroAsync(progressoRegistro);

            leitura.ProgressoAtual = dto.Pagina;
            await _progressoRepository.SalvarAlteracoesAsync();

            var resposta = new ProgressoRespostaDto {
                Id = progressoRegistro.Id,
                LeituraId = idLeitura,
                Pagina = dto.Pagina,
                DataRegistro = progressoRegistro.DataRegistro,
                PercentualConclusao = $"{CalcularPercentual(dto.Pagina, totalPaginas.Value):0}%"
            };

            return resposta;
        }

        public async Task ExcluirRegistroAsync(int idLeitura, int idUsuario) {

            var leitura = await _progressoRepository.ObterLeituraDoUsuarioAsync(idLeitura, idUsuario);

            if (leitura == null)
                throw new KeyNotFoundException("Leitura não encontrada.");

            var ultimoRegistro = await _progressoRepository.ObterUltimoRegistroAsync(idLeitura);

            if (ultimoRegistro == null) throw new ArgumentException("Leitura não possui registro anterior.");

            var historico = await _progressoRepository.ObterHistoricoAsync(idLeitura);

            var registroAnterior = historico
                .Where(r => r.Id != ultimoRegistro.Id)
                .LastOrDefault();

            await _progressoRepository.ExcluirRegistroAsync(ultimoRegistro);



            if (registroAnterior != null) {
                leitura.ProgressoAtual = registroAnterior.Pagina;
            }
            else {
                leitura.ProgressoAtual = 0;
            }

            if (leitura.Status == StatusLeitura.Lido) {

                leitura.Status = StatusLeitura.Lendo;
                leitura.DataTermino = null;
            }

            await _progressoRepository.SalvarAlteracoesAsync();

        }

        public async Task<List<ProgressoRespostaDto>> ObterHistoricoAsync(int idLeitura, int idUsuario) {

            var leitura = await _progressoRepository.ObterLeituraDoUsuarioAsync(idLeitura, idUsuario);

            if (leitura == null)
                throw new KeyNotFoundException("Leitura não encontrada.");

            var totalPaginas = await _progressoRepository.ObterTotalPaginasAsync(idLeitura, idUsuario);

            if (totalPaginas == null)
                throw new KeyNotFoundException("Livro não encontrado.");

            var historico = await _progressoRepository.ObterHistoricoAsync(idLeitura);

            var resposta = new List<ProgressoRespostaDto>();

            foreach (var registro in historico) {

                var progresso = new ProgressoRespostaDto {
                    Id = registro.Id,
                    LeituraId = registro.LeituraId,
                    Pagina = registro.Pagina,
                    DataRegistro = registro.DataRegistro,
                    PercentualConclusao = $"{CalcularPercentual(registro.Pagina, totalPaginas.Value):0}%"
                };
                resposta.Add(progresso);
            }
            return resposta;
        }

        private static decimal CalcularPercentual(int pagina, int totalPaginas) {
            return Math.Round((decimal)pagina / totalPaginas * 100, 0);
        }
    }
}
