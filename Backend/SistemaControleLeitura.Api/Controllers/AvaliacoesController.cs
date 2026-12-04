using Microsoft.AspNetCore.Mvc;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;

namespace SistemaControleLeitura.Api.Controllers;

// A avaliação é identificada pelo ItemEstanteId: existe no máximo uma por item da estante.
[ApiController]
[Route("api/avaliacoes")]
public class AvaliacoesController : BaseController {
    private readonly IAvaliacaoService _service;

    public AvaliacoesController(IAvaliacaoService service) {
        _service = service;
    }

    // POST /api/avaliacoes
    [HttpPost]
    public async Task<IActionResult> CadastrarAsync([FromBody] AvaliacaoCadastroDto dto) {

        var avaliacao = await _service.CadastrarAsync(UsuarioId, dto);

        return StatusCode(201, new RespostaDto<AvaliacaoRespostaDto> {
            Sucesso = true,
            Mensagem = "Avaliação cadastrada com sucesso.",
            Dados = avaliacao
        });
    }

    // GET /api/avaliacoes/{itemEstanteId}
    [HttpGet("{itemEstanteId:int}")]
    public async Task<IActionResult> ObterAsync(int itemEstanteId) {

        var avaliacao = await _service.ObterAsync(UsuarioId, itemEstanteId);

        return Ok(new RespostaDto<AvaliacaoRespostaDto> {
            Sucesso = true,
            Mensagem = "Avaliação consultada com sucesso.",
            Dados = avaliacao
        });
    }

    // PUT /api/avaliacoes/{itemEstanteId}
    [HttpPut("{itemEstanteId:int}")]
    public async Task<IActionResult> EditarAsync(
        int itemEstanteId,
        [FromBody] AvaliacaoEdicaoDto dto) {

        var avaliacao = await _service.EditarAsync(UsuarioId, itemEstanteId, dto);

        return Ok(new RespostaDto<AvaliacaoRespostaDto> {
            Sucesso = true,
            Mensagem = "Avaliação atualizada com sucesso.",
            Dados = avaliacao
        });
    }

    // DELETE /api/avaliacoes/{itemEstanteId}
    [HttpDelete("{itemEstanteId:int}")]
    public async Task<IActionResult> ExcluirAsync(int itemEstanteId) {

        await _service.ExcluirAsync(UsuarioId, itemEstanteId);

        return Ok(new RespostaDto<object> {
            Sucesso = true,
            Mensagem = "Avaliação excluída com sucesso.",
            Dados = null
        });
    }
}
