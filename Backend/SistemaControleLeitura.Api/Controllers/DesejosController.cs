using Microsoft.AspNetCore.Mvc;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;

namespace SistemaControleLeitura.Api.Controllers;

[ApiController]
[Route("api/desejos")]
public class DesejosController : BaseController
{
    private readonly IDesejoLeituraService _service;

    public DesejosController(IDesejoLeituraService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Adicionar(
        [FromBody] DesejoLeituraCadastroDto dto)
    {
        try
        {
            var desejo = await _service.AdicionarAsync(UsuarioId, dto);

            return StatusCode(201, new RespostaDto<DesejoLeituraRespostaDto>
            {
                Sucesso = true,
                Mensagem = "Livro adicionado à lista de desejos.",
                Dados = desejo
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(Erro(ex.Message));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(Erro(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(Erro(ex.Message));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int? categoriaId)
    {
        try
        {
            var desejos = await _service.ListarAsync(
                UsuarioId, categoriaId);

            return Ok(new RespostaDto<List<DesejoLeituraRespostaDto>>
            {
                Sucesso = true,
                Mensagem = "Lista de desejos consultada com sucesso.",
                Dados = desejos
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(Erro(ex.Message));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(Erro(ex.Message));
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id)
    {
        try
        {
            await _service.RemoverAsync(UsuarioId, id);

            return Ok(new RespostaDto<object>
            {
                Sucesso = true,
                Mensagem = "Desejo removido com sucesso."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(Erro(ex.Message));
        }
    }

    private static RespostaDto<object> Erro(string mensagem)
    {
        return new RespostaDto<object>
        {
            Sucesso = false,
            Mensagem = mensagem
        };
    }
}