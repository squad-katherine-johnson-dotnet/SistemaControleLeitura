using Microsoft.EntityFrameworkCore;
using SistemaControleLeitura.Domain.Entities;
namespace SistemaControleLeitura.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options)
    {

    }

    public DbSet<Usuario> Usuarios { get; set; } = null!;
    public DbSet<Livro> Livros { get; set; } = null!;
    public DbSet<Leitura> Leituras { get; set; } = null!;
    public DbSet<MetaAnual> MetasAnuais { get; set; } = null!;
    public DbSet<ItemEstante> ItensEstante { get; set; } = null!;
    public DbSet<DesejoLeitura> DesejosLeitura { get; set; } = null!;
    public DbSet<CategoriaDesejo> CategoriasDesejo { get; set; } = null!;
    public DbSet<RegistroProgresso> RegistrosProgresso { get; set; } = null!;
    public DbSet<Avaliacao> Avaliacoes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Não permite que o email se repita

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(p => p.IdUsuario);
            entity.Property(p => p.Nome).IsRequired().HasMaxLength(120);
            entity.Property(p => p.Email).IsRequired().HasMaxLength(254);
            entity.Property(p => p.SenhaHash).IsRequired().HasMaxLength(256);
            entity.HasIndex(p => p.Email).IsUnique();
        });

        // Cada livro pertence a uma usuaria
        // UsuarioId guarda o ID da dona do livro

        modelBuilder.Entity<Livro>()
        .HasOne<Usuario>()
        .WithMany()
        .HasForeignKey(livro => livro.UsuarioId);

        // Cada ciclo de leitura pertence a 1 livro
        // 1 livro pode ter varios ciclos (releituras)
        // LivroId identifica o livro relacionado
        // restrict impede excluir um livro que tenha ciclos registrados

        modelBuilder.Entity<Leitura>(e =>
        {
            e.Property(l => l.ProgressoAtual).HasDefaultValue(0);
            e.Property(l => l.Status).HasConversion<string>();   // grava "Lido" no banco, não 2
            e.HasOne<ItemEstante>()
            .WithMany()
            .HasForeignKey(l => l.ItemEstanteId)
            .OnDelete(DeleteBehavior.Cascade);
        });

        // Nao deixa uma usuaria com duas metas para o mesmo ano

        modelBuilder.Entity<MetaAnual>()
        .HasIndex(meta => new { meta.UsuarioId, meta.Ano })
        .IsUnique();

        // cada mta pertence a uma usuaria
        // uma usuaria pode ter metas de anos diferetnes
        // usuarioId guarda o id da usuaria

        modelBuilder.Entity<MetaAnual>()
        .HasOne<Usuario>()
        .WithMany()
        .HasForeignKey(meta => meta.UsuarioId);

        // um livro so pode teer um item correspondente na estante
        // livro id guarda o id do libro

        modelBuilder.Entity<ItemEstante>()
        .HasOne<Livro>()
        .WithOne()
        .HasForeignKey<ItemEstante>(item => item.LivroId)
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RegistroProgresso>(entity => { 
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Pagina).IsRequired();
            entity.Property(r => r.DataRegistro).IsRequired();
            entity.HasOne<Leitura>()
            .WithMany()
            .HasForeignKey(r => r.LeituraId)
            .OnDelete(DeleteBehavior.Cascade);
            });

        modelBuilder.Entity<CategoriaDesejo>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(80);

            entity.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Livros desejados independentes da biblioteca pessoal
        modelBuilder.Entity<DesejoLeitura>(entity =>
        {
            entity.HasKey(d => d.Id);

            entity.Property(d => d.Titulo)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(d => d.Autor)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(d => d.DataAdicao)
                .IsRequired();

            entity.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Categoria)
                .WithMany(c => c.Desejos)
                .HasForeignKey(d => d.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Avaliação: no máximo uma por item da estante.
        // WithOne() faz o EF criar um índice ÚNICO em ItemEstanteId, e o banco recusa
        // uma segunda avaliação para o mesmo item (mesmo que o Service falhe em checar).
        // Cascade: ao retirar o livro da estante, a avaliação dele é apagada junto,
        // senão a remoção do item falharia por causa da chave estrangeira.
        modelBuilder.Entity<Avaliacao>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Nota).IsRequired();
            entity.Property(a => a.Comentario).HasMaxLength(Avaliacao.TamanhoMaximoComentario);
            entity.Property(a => a.DataAvaliacao).IsRequired();

            entity.HasOne<ItemEstante>()
                .WithOne()
                .HasForeignKey<Avaliacao>(a => a.ItemEstanteId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}