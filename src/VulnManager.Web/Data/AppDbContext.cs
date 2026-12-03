using Microsoft.EntityFrameworkCore;
using VulnManager.Web.Data.Entities;

namespace VulnManager.Web.Data;

// Contexto principal do Entity Framework Core: faz a ponte entre as classes C# e as 10 tabelas do MySQL
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Cada DbSet abaixo vira uma tabela no banco de dados (seguindo o DER de 10 tabelas)
    public DbSet<Perfil> Perfis => Set<Perfil>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<HistoricoAlteracao> HistoricoAlteracoes => Set<HistoricoAlteracao>();
    public DbSet<Ativo> Ativos => Set<Ativo>();
    public DbSet<Vulnerabilidade> Vulnerabilidades => Set<Vulnerabilidade>();
    public DbSet<VersaoAfetada> VersoesAfetadas => Set<VersaoAfetada>();
    public DbSet<AtivoVulnerabilidade> AtivoVulnerabilidades => Set<AtivoVulnerabilidade>();
    public DbSet<Priorizacao> Priorizacoes => Set<Priorizacao>();
    public DbSet<RecomendacaoIa> RecomendacoesIa => Set<RecomendacaoIa>();
    public DbSet<Tratamento> Tratamentos => Set<Tratamento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Perfil>(entity =>
        {
            entity.HasIndex(e => e.Nome).IsUnique();
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasOne(e => e.Perfil)
                  .WithMany(p => p.Usuarios)
                  .HasForeignKey(e => e.IdPerfil)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HistoricoAlteracao>(entity =>
        {
            entity.Property(e => e.TipoAcao)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.HasOne(e => e.Usuario)
                  .WithMany(u => u.HistoricoAlteracoes)
                  .HasForeignKey(e => e.IdUsuario)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Ativo>(entity =>
        {
            entity.Property(e => e.Criticidade)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.Property(e => e.NivelExposicao)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.HasOne(e => e.Responsavel)
                  .WithMany(u => u.AtivosResponsaveis)
                  .HasForeignKey(e => e.ResponsavelId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Vulnerabilidade>(entity =>
        {
            entity.HasIndex(e => e.CveId).IsUnique();
            entity.Property(e => e.CvssBaseSeverity)
                  .HasConversion<string>()
                  .HasMaxLength(20);
        });

        modelBuilder.Entity<VersaoAfetada>(entity =>
        {
            entity.HasOne(e => e.Vulnerabilidade)
                  .WithMany(v => v.VersoesAfetadas)
                  .HasForeignKey(e => e.IdVulnerabilidade)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AtivoVulnerabilidade>(entity =>
        {
            entity.Property(e => e.Status)
                  .HasConversion<string>()
                  .HasMaxLength(30);

            // Restrict pra evitar cascata dupla (multiple cascade paths) e preservar historico
            entity.HasOne(e => e.Ativo)
                  .WithMany(a => a.AtivoVulnerabilidades)
                  .HasForeignKey(e => e.IdAtivo)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Vulnerabilidade)
                  .WithMany(v => v.AtivoVulnerabilidades)
                  .HasForeignKey(e => e.IdVulnerabilidade)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Priorizacao>(entity =>
        {
            entity.Property(e => e.NivelRisco)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.HasOne(e => e.AtivoVulnerabilidade)
                  .WithMany(av => av.Priorizacoes)
                  .HasForeignKey(e => e.IdRegistro)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Analista)
                  .WithMany(u => u.Priorizacoes)
                  .HasForeignKey(e => e.IdAnalista)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RecomendacaoIa>(entity =>
        {
            entity.Property(e => e.NivelUrgencia)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.HasOne(e => e.AtivoVulnerabilidade)
                  .WithMany(av => av.RecomendacoesIa)
                  .HasForeignKey(e => e.IdRegistro)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Tratamento>(entity =>
        {
            entity.Property(e => e.Status)
                  .HasConversion<string>()
                  .HasMaxLength(30);

            entity.HasOne(e => e.AtivoVulnerabilidade)
                  .WithMany(av => av.Tratamentos)
                  .HasForeignKey(e => e.IdRegistro)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Analista)
                  .WithMany(u => u.Tratamentos)
                  .HasForeignKey(e => e.IdAnalista)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
