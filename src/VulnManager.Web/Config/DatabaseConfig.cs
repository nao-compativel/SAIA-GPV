using Microsoft.EntityFrameworkCore;
using VulnManager.Web.Data;

namespace VulnManager.Web.Config;

// Classe de configuracao do banco de dados separada pra nao poluir o Program.cs
public static class DatabaseConfig
{
    public static IServiceCollection AddDatabaseConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Le qual banco usar no appsettings.json (se nao tiver nada, vai de MySql)
        var provider = configuration["Database:Provider"] ?? "MySql";

        if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
        {
            var sqliteConnection = configuration.GetConnectionString("Sqlite")
                ?? "Data Source=vuln_manager_dev.db";

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(sqliteConnection));
        }
        else
        {
            var mysqlConnection = configuration.GetConnectionString("MySql")
                ?? throw new InvalidOperationException("Connection string 'MySql' não configurada.");

            // Fixando versao 8.0 do MySQL pra conseguir gerar migrations mesmo com o banco desligado
            var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));

            services.AddDbContext<AppDbContext>(options =>
                options.UseMySql(mysqlConnection, serverVersion));
        }

        return services;
    }
}
