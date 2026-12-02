using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Domain.Entities;

namespace SistemaControleLeitura.Application.Interfaces {
    public interface IProgressoService {

        Task<ProgressoRespostaDto> AdicionarRegistroAsync(int idLeitura, int idUsuario, ProgressoRegistroDto dto);
        Task<List<ProgressoRespostaDto>> ObterHistoricoAsync(int idLeitura, int idUsuario);
        Task ExcluirRegistroAsync(int idLeitura, int idUsuario);
    }
}
