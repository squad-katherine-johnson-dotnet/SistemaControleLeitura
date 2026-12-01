
using SistemaControleLeitura.Application.DTOs;
using SistemaControleLeitura.Application.Interfaces;
using SistemaControleLeitura.Domain.Entities;
using SistemaControleLeitura.Domain.Interfaces;

namespace SistemaControleLeitura.Application.Services;

public class DesejoLeituraService : IDesejoLeituraService
{
    private readonly IDesejoLeituraRepository _desejoRepository;
    private readonly ICategoriaDesejoRepository _categoriaRepository;

    public DesejoLeituraService(
        IDesejoLeituraRepository desejoRepository,
        ICategoriaDesejoRepository categoriaRepository)
    {
        _desejoRepository = desejoRepository;
        _categoriaRepository = categoriaRepository;
    }

    public async Task<DesejoLeituraRespostaDto> AdicionarAsync(int usuarioId, DesejoLeituraCadastroDto dto)
    {
        ValidarTexto(dto.Titulo, "título");
        ValidarTexto(dto.Autor, "autor");

        var categoria = await _categoriaRepository.ObterPorIdAsync(
            usuarioId,
            dto.CategoriaId);

        if (categoria == null)
            throw new KeyNotFoundException(
                "Categoria não encontrada para este usuário.");

        var desejos = await _desejoRepository.ListarPorUsuarioAsync(usuarioId);

        var tituloNormalizado = NormalizarTitulo(dto.Titulo);

        bool duplicado = desejos.Any(d =>
            NormalizarTitulo(d.Titulo) == tituloNormalizado);

        if (duplicado)
            throw new InvalidOperationException(
                "Este título já está na sua lista de desejos.");

        var desejo = new DesejoLeitura(
            usuarioId,
            dto.Titulo,
            dto.Autor,
            dto.CategoriaId);

        await _desejoRepository.AdicionarAsync(desejo);

        return ParaDto(desejo, categoria.Nome);
    }

    public async Task<List<DesejoLeituraRespostaDto>> ListarAsync(int usuarioId, int? categoriaId)
    {
        if (categoriaId.HasValue)
        {
            if (categoriaId.Value <= 0)
                throw new ArgumentException("Categoria inválida.");

            var categoria = await _categoriaRepository.ObterPorIdAsync(
                usuarioId,
                categoriaId.Value);

            if (categoria == null)
                throw new KeyNotFoundException("Categoria não encontrada.");
        }

        var desejos = await _desejoRepository.ListarPorUsuarioAsync(
            usuarioId,
            categoriaId);

        return desejos.Select(d => ParaDto(
            d,
            d.Categoria?.Nome ?? string.Empty
        )).ToList();
    }

    public async Task RemoverAsync(int usuarioId, int id)
    {
        var desejo = await _desejoRepository.ObterPorIdAsync(
            usuarioId,
            id);

        if (desejo == null)
            throw new KeyNotFoundException("Desejo não encontrado.");

        await _desejoRepository.RemoverAsync(desejo);
    }

    private static void ValidarTexto(string valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor) ||
            valor.Trim().Length < 2 ||
            valor.Trim().Length > 120)
        {
            throw new ArgumentException(
                $"O {campo} deve conter entre 2 e 120 caracteres.");
        }
    }

    private static string NormalizarTitulo(string titulo)
    {
        return string.Join(
            " ",
            titulo.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries
            )
        ).ToUpperInvariant();
    }

    private static DesejoLeituraRespostaDto ParaDto(DesejoLeitura desejo, string nomeCategoria)
    {
        return new DesejoLeituraRespostaDto
        {
            Id = desejo.Id,
            Titulo = desejo.Titulo,
            Autor = desejo.Autor,
            CategoriaId = desejo.CategoriaId,
            NomeCategoria = nomeCategoria,
            DataAdicao = desejo.DataAdicao
        };
    }
}