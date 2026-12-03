using Microsoft.EntityFrameworkCore;
using VulnManager.Web.Config;
using VulnManager.Web.Data.Entities;
using VulnManager.Web.Services;

namespace VulnManager.Web.Data;

// Seed inicial: quando o banco sobe vazio, ja cria os 3 perfis padrao, contas de teste e 2 ativos de exemplo
public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context, PasswordService passwordService)
    {
        // So insere os perfis se a tabela ainda estiver vazia
        if (!await context.Perfis.AnyAsync())
        {
            context.Perfis.AddRange(
                new Perfil
                {
                    Nome = RoleNames.Administrador,
                    Descricao = "Controle total de usuários, perfis, ativos, sincronização de CVEs e dashboards."
                },
                new Perfil
                {
                    Nome = RoleNames.AnalistaSeguranca,
                    Descricao = "Gestão de ativos, análise e priorização de riscos, registro de tratamentos e dashboards."
                },
                new Perfil
                {
                    Nome = RoleNames.Usuario,
                    Descricao = "Acesso restrito para consulta dos próprios dados pessoais (LGPD — Art. 14)."
                }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Usuarios.AnyAsync())
        {
            var adminPerfil = await context.Perfis.FirstAsync(p => p.Nome == RoleNames.Administrador);
            var analistaPerfil = await context.Perfis.FirstAsync(p => p.Nome == RoleNames.AnalistaSeguranca);
            var usuarioPerfil = await context.Perfis.FirstAsync(p => p.Nome == RoleNames.Usuario);

            var admin = new Usuario
            {
                Nome = "Administrador do Sistema",
                Email = "admin@vulnmanager.local",
                IdPerfil = adminPerfil.IdPerfil,
                Ativo = true,
                DataCadastro = DateTime.UtcNow
            };
            admin.Senha = passwordService.HashPassword(admin, "Admin@123");

            var analista = new Usuario
            {
                Nome = "Ana Silva (Analista)",
                Email = "analista@vulnmanager.local",
                IdPerfil = analistaPerfil.IdPerfil,
                Ativo = true,
                DataCadastro = DateTime.UtcNow
            };
            analista.Senha = passwordService.HashPassword(analista, "Analista@123");

            var usuario = new Usuario
            {
                Nome = "Carlos Souza (Usuário)",
                Email = "usuario@vulnmanager.local",
                IdPerfil = usuarioPerfil.IdPerfil,
                Ativo = true,
                DataCadastro = DateTime.UtcNow
            };
            usuario.Senha = passwordService.HashPassword(usuario, "Usuario@123");

            context.Usuarios.AddRange(admin, analista, usuario);
            await context.SaveChangesAsync();

            if (!await context.Ativos.AnyAsync())
            {
                var ativo1 = new Ativo
                {
                    Nome = "SRV-WEB-01",
                    Tipo = "Servidor",
                    SistemaOperacional = "Ubuntu Server 22.04 LTS",
                    EnderecoIp = "10.0.10.15",
                    Fabricante = "Dell",
                    Modelo = "PowerEdge R740",
                    Criticidade = CriticidadeAtivo.CRITICA,
                    NivelExposicao = NivelExposicaoAtivo.INTERNET,
                    Servico = "Portal Corporativo / API HTTPS",
                    ResponsavelId = analista.IdUsuario,
                    AtivoStatus = true,
                    DataCadastro = DateTime.UtcNow
                };

                var ativo2 = new Ativo
                {
                    Nome = "WS-FIN-04",
                    Tipo = "Estação de Trabalho",
                    SistemaOperacional = "Windows 11 Pro",
                    EnderecoIp = "10.0.20.44",
                    Fabricante = "Lenovo",
                    Modelo = "ThinkCentre M70q",
                    Criticidade = CriticidadeAtivo.MEDIA,
                    NivelExposicao = NivelExposicaoAtivo.INTERNO,
                    Servico = "Financeiro / ERP",
                    ResponsavelId = admin.IdUsuario,
                    AtivoStatus = true,
                    DataCadastro = DateTime.UtcNow
                };

                context.Ativos.AddRange(ativo1, ativo2);
                await context.SaveChangesAsync();

                context.HistoricoAlteracoes.Add(new HistoricoAlteracao
                {
                    IdUsuario = admin.IdUsuario,
                    TabelaAlterada = "ativos",
                    TipoAcao = TipoAcaoAuditoria.INSERT,
                    Descricao = "Carga inicial de ativos de demonstração (SRV-WEB-01 e WS-FIN-04).",
                    DataAlteracao = DateTime.UtcNow
                });
                await context.SaveChangesAsync();
            }
        }
    }
}
