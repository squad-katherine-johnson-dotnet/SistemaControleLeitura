namespace SistemaControleLeitura.Domain.Entities;

public class DesejoLeitura
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public DateTime DataAdicao { get; set; }

    public CategoriaDesejo? Categoria { get; set; }

    public DesejoLeitura() { }

    public DesejoLeitura(int usuarioId, string titulo, string autor,int categoriaId)
    {
        if (usuarioId <= 0)
            throw new ArgumentException("Usuário inválido.");

        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("O título é obrigatório.");

        if (string.IsNullOrWhiteSpace(autor))
            throw new ArgumentException("O autor é obrigatório.");

        if (categoriaId <= 0)
            throw new ArgumentException("A categoria é obrigatória.");

        UsuarioId = usuarioId;
        Titulo = titulo.Trim();
        Autor = autor.Trim();
        CategoriaId = categoriaId;
        DataAdicao = DateTime.UtcNow;
    }
}