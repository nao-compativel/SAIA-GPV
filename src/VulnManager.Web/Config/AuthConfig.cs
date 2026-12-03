using Microsoft.AspNetCore.Authentication.Cookies;

namespace VulnManager.Web.Config;

// Nomes exatos dos perfis salvos na tabela 'perfis' pra evitar erro de digitacao nos controllers
public static class RoleNames
{
    public const string Administrador = "Administrador";
    public const string AnalistaSeguranca = "Analista de Segurança";
    public const string Usuario = "Usuário";
}

// Nomes das politicas de permissao baseadas na tabela "2 FUNCOES POR PERFIL" do documento
public static class PolicyNames
{
    public const string GerenciarUsuarios = "GerenciarUsuarios";
    public const string GerenciarPerfis = "GerenciarPerfis";
    public const string GerenciarAtivos = "GerenciarAtivos";
    public const string SincronizarCves = "SincronizarCves";
    public const string VisualizarRiscos = "VisualizarRiscos";
    public const string PriorizarVulnerabilidades = "PriorizarVulnerabilidades";
    public const string RegistrarTratamento = "RegistrarTratamento";
    public const string AlterarStatusCorrecao = "AlterarStatusCorrecao";
    public const string ConsultarDashboards = "ConsultarDashboards";
    public const string ConsultarPropriosDados = "ConsultarPropriosDados";
}

public static class AuthConfig
{
    public static IServiceCollection AddAuthConfiguration(this IServiceCollection services)
    {
        // Usa autenticacao por cookie (sessao simples no navegador)
        services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Auth/Login";
                options.LogoutPath = "/Auth/Logout";
                options.AccessDeniedPath = "/Auth/AccessDenied"; // redireciona pra ca quando o perfil nao tem permissao
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true; // renova o tempo da sessao enquanto o usuario usa o sistema
            });

        services.AddAuthorization(options =>
        {
            // Regras de acesso por perfil (RBAC) conforme a especificacao do projeto
            options.AddPolicy(PolicyNames.GerenciarUsuarios, p =>
                p.RequireRole(RoleNames.Administrador));

            options.AddPolicy(PolicyNames.GerenciarPerfis, p =>
                p.RequireRole(RoleNames.Administrador));

            // Admin e Analista podem cadastrar e editar ativos
            options.AddPolicy(PolicyNames.GerenciarAtivos, p =>
                p.RequireRole(RoleNames.Administrador, RoleNames.AnalistaSeguranca));

            options.AddPolicy(PolicyNames.SincronizarCves, p =>
                p.RequireRole(RoleNames.Administrador, RoleNames.AnalistaSeguranca));

            options.AddPolicy(PolicyNames.VisualizarRiscos, p =>
                p.RequireRole(RoleNames.Administrador, RoleNames.AnalistaSeguranca));

            // Funcoes tecnicas exclusivas do Analista de Seguranca (usadas nas proximas semanas)
            options.AddPolicy(PolicyNames.PriorizarVulnerabilidades, p =>
                p.RequireRole(RoleNames.AnalistaSeguranca));

            options.AddPolicy(PolicyNames.RegistrarTratamento, p =>
                p.RequireRole(RoleNames.AnalistaSeguranca));

            options.AddPolicy(PolicyNames.AlterarStatusCorrecao, p =>
                p.RequireRole(RoleNames.AnalistaSeguranca));

            options.AddPolicy(PolicyNames.ConsultarDashboards, p =>
                p.RequireRole(RoleNames.Administrador, RoleNames.AnalistaSeguranca));

            // LGPD Art. 14: todos os perfis tem acesso aos proprios dados sem pedir pro admin
            options.AddPolicy(PolicyNames.ConsultarPropriosDados, p =>
                p.RequireRole(RoleNames.Administrador, RoleNames.AnalistaSeguranca, RoleNames.Usuario));
        });

        return services;
    }
}
