using Microsoft.AspNetCore.Mvc;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;

namespace SistemaControleLeitura.Api.Controllers;

[ApiController]
[Route("api")]
public class EstanteController : BaseController {
    private readonly IEstanteService _service;

    public EstanteController(IEstanteService service) {
        _service = service;
    }

    [HttpPost("estante")]
    public async Task<IActionResult> AdicionarLivroAsync(
        [FromBody] AdicionarEstanteDto dto) {

        var livro = await _service.AdicionarLivroAsync(
            dto.LivroId, UsuarioId);

        return StatusCode(201, new RespostaDto<object> {
            Sucesso = true,
            Mensagem = "Livro adicionado à estante com sucesso.",
            Dados = livro
        });
    }

    [HttpPatch("leituras/{id}/status")]
    public async Task<IActionResult> AlterarStatusAsync(
        int id,
        [FromBody] AtualizarStatusLeituraDto dto) {

        var leitura = await _service.AlterarStatusAsync(
            id, UsuarioId, dto);

        return Ok(new RespostaDto<object> {
            Sucesso = true,
            Mensagem = "Status da leitura atualizado com sucesso.",
            Dados = leitura
        });
    }

    [HttpPost("estante/{id}/leituras")]
    public async Task<IActionResult> IniciarReleituraAsync(int id) {

        var leitura = await _service.IniciarReleituraAsync(
            id, UsuarioId);

        return StatusCode(201, new RespostaDto<object> {
            Sucesso = true,
            Mensagem = "Nova leitura iniciada com sucesso.",
            Dados = leitura
        });
    }


    [HttpGet("estante")]
    public async Task<IActionResult> ListarEstanteAsync(
        [FromQuery] string? status,
        [FromQuery] int? ano) {

        var livros = await _service.ListarEstanteAsync(
            UsuarioId, status, ano);

        return Ok(new RespostaDto<List<EstanteItemDto>> {
            Sucesso = true,
            Mensagem = livros.Count > 0
                ? "Estante consultada com sucesso."
                : "Nenhum livro encontrado.",
            Dados = livros
        });
    }


    [HttpGet("estante/{id}/detalhes")]
    public async Task<IActionResult> ObterDetalhesItemAsync(int id) {

        var detalhes = await _service.ObterDetalhesItemAsync(id, UsuarioId);

        return Ok(new RespostaDto<EstanteItemDetalhesDto> {
            Sucesso = true,
            Mensagem = "Detalhes do livro na estante consultados com sucesso.",
            Dados = detalhes
        });
    }

    [HttpDelete("estante/{id}")]
    public async Task<IActionResult> RemoverLivroAsync(int id) {

        await _service.RemoverLivroAsync(id, UsuarioId);

        return Ok(new RespostaDto<object> {
            Sucesso = true,
            Mensagem = "Livro retirado da estante com sucesso.",
            Dados = null
        });
    }
}