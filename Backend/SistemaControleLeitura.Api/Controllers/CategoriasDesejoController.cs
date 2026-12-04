using Microsoft.AspNetCore.Mvc;
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;

namespace SistemaControleLeitura.Api.Controllers;

[ApiController]
[Route("api/categorias-desejo")]
public class CategoriasDesejoController : BaseController {
    private readonly ICategoriaDesejoService _service;

    public CategoriasDesejoController(ICategoriaDesejoService service) {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CategoriaDesejoCadastroDto dto) {

        var categoria = await _service.CriarAsync(UsuarioId, dto);

        return StatusCode(201, new RespostaDto<CategoriaDesejoRespostaDto> {
            Sucesso = true,
            Mensagem = "Categoria criada com sucesso.",
            Dados = categoria
        });
    }

    [HttpGet]
    public async Task<IActionResult> Listar() {
        var categorias = await _service.ListarAsync(UsuarioId);

        return Ok(new RespostaDto<List<CategoriaDesejoRespostaDto>> {
            Sucesso = true,
            Mensagem = "Categorias consultadas com sucesso.",
            Dados = categorias
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Editar(int id, [FromBody] CategoriaDesejoCadastroDto dto) {

        var categoria = await _service.EditarAsync(
            UsuarioId, id, dto);

        return Ok(new RespostaDto<CategoriaDesejoRespostaDto> {
            Sucesso = true,
            Mensagem = "Categoria atualizada com sucesso.",
            Dados = categoria
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id) {

        await _service.ExcluirAsync(UsuarioId, id);

        return Ok(new RespostaDto<object> {
            Sucesso = true,
            Mensagem = "Categoria excluída com sucesso."
        });
    }

}