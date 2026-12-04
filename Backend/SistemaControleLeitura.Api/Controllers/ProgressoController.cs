using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;

namespace SistemaControleLeitura.Api.Controllers {

    [ApiController]
    [Route("/api/leituras")]
    [Authorize]
    public class ProgressoController : BaseController {

        private readonly IProgressoService _progressoService;

        public ProgressoController(IProgressoService progressoService) {
            _progressoService = progressoService;
        }

        [HttpPost("{idLeitura:int}/progresso")]
        public async Task<IActionResult> AdicionarRegistroAsync(int idLeitura, [FromBody] ProgressoRegistroDto dto) {

            var progresso = await _progressoService.AdicionarRegistroAsync(idLeitura, base.UsuarioId, dto);

            var respostaPadrao = new RespostaDto<ProgressoRespostaDto> {
                Sucesso = true,
                Mensagem = "Progresso registrado com sucesso!",
                Dados = progresso
            };

            return StatusCode(201, respostaPadrao);
        }

        [HttpGet("{idLeitura:int}/progresso")]
        public async Task<IActionResult> ObterHistoricoAsync(int idLeitura) {

            var historico = await _progressoService.ObterHistoricoAsync(idLeitura, base.UsuarioId);

            if (!historico.Any()) {
                var respostaVazia = new RespostaDto<List<ProgressoRespostaDto>> {
                    Sucesso = true,
                    Mensagem = "Nenhum registro encontrado.",
                    Dados = new List<ProgressoRespostaDto>()
                };

                return Ok(respostaVazia);
            }

            var respostaPadrao = new RespostaDto<List<ProgressoRespostaDto>> {
                Sucesso = true,
                Mensagem = "Registros de progresso encontrados!",
                Dados = historico
            };

            return Ok(respostaPadrao);
        }

        [HttpDelete("{idLeitura:int}/progresso/ultimo")]
        public async Task<IActionResult> ExcluirRegistroAsync(int idLeitura) {

            await _progressoService.ExcluirRegistroAsync(idLeitura, base.UsuarioId);

            var respostaPadrao = new RespostaDto<object> {
                Sucesso = true,
                Mensagem = "Último registro de progresso excluído com sucesso!",
                Dados = null
            };

            return Ok(respostaPadrao);
        }
    }
}
