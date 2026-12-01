using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Domain.Interfaces;

namespace SistemaControleLeitura.Application.Services;

public class CategoriaDesejoService : ICategoriaDesejoService
{
    private readonly ICategoriaDesejoRepository _repository;

    public CategoriaDesejoService(ICategoriaDesejoRepository repository)
    {
        _repository = repository;
    }

    public async Task<CategoriaDesejoRespostaDto> CriarAsync(int usuarioId, CategoriaDesejoCadastroDto dto)
    {
        ValidarNome(dto.Nome);

        var categoria = new CategoriaDesejo(usuarioId, dto.Nome);

        await _repository.AdicionarAsync(categoria);

        return ParaDto(categoria);
    }

    public async Task<List<CategoriaDesejoRespostaDto>> ListarAsync(int usuarioId)
    {
        var categorias = await _repository.ListarPorUsuarioAsync(usuarioId);

        return categorias.Select(ParaDto).ToList();
    }

    public async Task<CategoriaDesejoRespostaDto> EditarAsync(int usuarioId, int id, CategoriaDesejoCadastroDto dto)
    {
        ValidarNome(dto.Nome);

        var categoria = await _repository.ObterPorIdAsync(usuarioId, id);

        if (categoria == null)
            throw new KeyNotFoundException("Categoria não encontrada.");

        categoria.Nome = dto.Nome.Trim();

        await _repository.AtualizarAsync(categoria);

        return ParaDto(categoria);
    }

    public async Task ExcluirAsync(int usuarioId, int id)
    {
        var categoria = await _repository.ObterPorIdAsync(usuarioId, id);

        if (categoria == null)
            throw new KeyNotFoundException("Categoria não encontrada.");

        if (await _repository.PossuiDesejosAsync(id))
            throw new InvalidOperationException(
                "Não é possível excluir uma categoria que possui desejos associados.");

        await _repository.RemoverAsync(categoria);
    }

    private static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome) ||
            nome.Trim().Length < 2 ||
            nome.Trim().Length > 80)
        {
            throw new ArgumentException(
                "O nome da categoria deve conter entre 2 e 80 caracteres.");
        }
    }

    private static CategoriaDesejoRespostaDto ParaDto(CategoriaDesejo categoria)
    {
        return new CategoriaDesejoRespostaDto
        {
            Id = categoria.Id,
            Nome = categoria.Nome
        };
    }
}