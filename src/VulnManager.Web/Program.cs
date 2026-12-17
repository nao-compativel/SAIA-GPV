using Microsoft.EntityFrameworkCore;
using VulnManager.Web.Config;
using VulnManager.Web.Data;
using VulnManager.Web.Modules.NvdSync.Queues;
using VulnManager.Web.Modules.NvdSync.Services;
using VulnManager.Web.Services;

// Arquivo principal que sobe a aplicacao ASP.NET Core MVC
var builder = WebApplication.CreateBuilder(args);

// Carrega as URLs das APIs externas (NVD e CWE-CAPEC) que estao no appsettings.json
builder.Services.Configure<ExternalApisOptions>(
    builder.Configuration.GetSection(ExternalApisOptions.SectionName));

// Configura a conexao com o banco (MySQL por padrao, ou SQLite se quiser testar rapido)
builder.Services.AddDatabaseConfiguration(builder.Configuration);

// Configura autenticacao por cookie e as politicas de acesso por perfil (RBAC)
builder.Services.AddAuthConfiguration();

// Servicos auxiliares usados nos controllers (hash de senha e log automatico de auditoria)
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<AuditLogService>();

// Modulo NvdSync: fila em segundo plano, cliente NVD/CWE e HostedService
builder.Services.AddHttpClient();
builder.Services.AddSingleton<NvdSyncStatusTracker>();
builder.Services.AddSingleton<NvdSyncQueue>();
builder.Services.AddSingleton<INvdSyncQueue>(sp => sp.GetRequiredService<NvdSyncQueue>());
builder.Services.AddScoped<NvdSyncService>();
builder.Services.AddHostedService<NvdSyncBackgroundService>();

// Habilita o padrao MVC (Controllers + Views Razor)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Na inicializacao do sistema, garante que o banco existe e cria os dados iniciais (perfis e contas de teste)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var passwordService = scope.ServiceProvider.GetRequiredService<PasswordService>();
    var provider = builder.Configuration["Database:Provider"] ?? "MySql";

    if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
    {
        // No modo sqlite local so cria o arquivo .db direto sem rodar migration do mysql
        await db.Database.EnsureCreatedAsync();
    }
    else
    {
        // No MySQL aplica as migrations do EF Core automaticamente
        await db.Database.MigrateAsync();
    }

    await DbInitializer.SeedAsync(db, passwordService);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Index");
    app.UseHsts();
}

// Permite servir arquivos estaticos da pasta wwwroot (tipo o site.css)
app.UseStaticFiles();
app.UseRouting();

// A ordem aqui importa: primeiro identifica quem e o usuario, depois checa o que ele pode acessar
app.UseAuthentication();
app.UseAuthorization();

// Rota padrao do MVC: /{Controller}/{Action}/{id opcional}
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
