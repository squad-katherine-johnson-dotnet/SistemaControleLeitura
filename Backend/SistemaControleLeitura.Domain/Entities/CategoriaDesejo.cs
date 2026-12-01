namespace SistemaControleLeitura.Domain.Entities;

public class CategoriaDesejo
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;

    public ICollection<DesejoLeitura> Desejos { get; set; }
        = new List<DesejoLeitura>();

    public CategoriaDesejo() { }

    public CategoriaDesejo(int usuarioId, string nome)
    {
        if (usuarioId <= 0)
            throw new ArgumentException("Usuário inválido.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome da categoria é obrigatório.");

        UsuarioId = usuarioId;
        Nome = nome.Trim();
    }
}