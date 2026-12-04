using Microsoft.AspNetCore.Mvc;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;

namespace SistemaControleLeitura.Api.Controllers;

[ApiController]
[Route("api/desejos")]
public class DesejosController : BaseController {
    private readonly IDesejoLeituraService _service;

    public DesejosController(IDesejoLeituraService service) {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Adicionar(
        [FromBody] DesejoLeituraCadastroDto dto) {

        var desejo = await _service.AdicionarAsync(UsuarioId, dto);

        return StatusCode(201, new RespostaDto<DesejoLeituraRespostaDto> {
            Sucesso = true,
            Mensagem = "Livro adicionado à lista de desejos.",
            Dados = desejo
        });
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int? categoriaId) {

        var desejos = await _service.ListarAsync(
            UsuarioId, categoriaId);

        return Ok(new RespostaDto<List<DesejoLeituraRespostaDto>> {
            Sucesso = true,
            Mensagem = "Lista de desejos consultada com sucesso.",
            Dados = desejos
        });
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id) {

        await _service.RemoverAsync(UsuarioId, id);

        return Ok(new RespostaDto<object> {
            Sucesso = true,
            Mensagem = "Desejo removido com sucesso."
        });
    }
}