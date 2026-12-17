# Plataforma de Gestão e Priorização de Vulnerabilidades (ASP.NET Core MVC)

Projeto acadêmico em **C# (ASP.NET Core 8 MVC)** com **Entity Framework Core** e **MySQL**, estruturado seguindo a especificação do DER (10 tabelas) e o cronograma da **Etapa 1 (Semanas 01 a 04)**.

## Estrutura do Projeto (MVC + Modular)

```text
├── docs/
│   └── especificacao-apis.md         # Relatório de especificação das APIs NVD v2.0 e CWE-CAPEC
├── database/
│   ├── novo_der_mysql.sql            # Script MySQL 8 limpo para importar no MySQL Workbench e gerar o DER
│   └── schema_mysql.sql              # Script SQL MySQL gerado a partir das migrations EF Core
└── src/
    └── VulnManager.Web/
        ├── Config/                   # Configurações de Banco (MySQL/SQLite), Auth/RBAC e APIs
        ├── Controllers/              # Controllers MVC (Auth, Lgpd, Users, Profiles, Assets, AuditHistory, Home)
        ├── Data/
        │   ├── Entities/             # 10 Entidades do DER mapeadas no EF Core
        │   ├── Migrations/           # Migrations EF Core para MySQL
        │   ├── AppDbContext.cs
        │   └── DbInitializer.cs      # Seed inicial (Perfis, Usuários e Ativos de exemplo)
        ├── Modules/
        │   ├── Assets/Dto/
        │   ├── Auth/Dto/
        │   ├── NvdSync/Queues/       # Estrutura base preparada para próximas semanas
        │   ├── Prioritization/Dto/
        │   └── Vulnerabilities/Dto/
        ├── Services/                 # PasswordService, AuditLogService, Extensions
        ├── Views/                    # Views Razor MVC organizadas por Controller
        └── wwwroot/                  # Arquivos estáticos (CSS)
```

## Funcionalidades Implementadas (Semanas 01–04)

- **Semana 01:** Revisão do DER (10 tabelas), projeto ASP.NET Core MVC, repositório Git e estrutura `Config`, `Data`, `Modules`, `Controllers`, `Views`.
- **Semana 02:** Documentação de consumo das APIs NVD e CWE-CAPEC ([`docs/especificacao-apis.md`](docs/especificacao-apis.md)), 10 entidades C# e Migrations EF Core para MySQL.
- **Semana 03:** Módulo `Auth` (Login, Auto-cadastro, Logout), RBAC por perfil (`Administrador`, `Analista de Segurança`, `Usuário`), gerenciamento completo de Usuários e Perfis (Administrador), tela **Meus Dados (LGPD — Art. 14)** e **Relatório de Atualizações da Conta (LGPD)** com exportação JSON/CSV acessível a todos os perfis.
- **Semana 04:** Módulo `Assets` (cadastro, edição, busca, filtros por criticidade/exposição e ativação/desativação de ativos) + gravação automática de logs na tabela `historico_alteracoes` e tela de consulta de auditoria.

## Documentação do Projeto

### Consumo de APIs Públicas (NVD v2.0 e CWE-CAPEC)

A plataforma integra dados públicos de vulnerabilidades e fraquezas para alimentar o catálogo (`vulnerabilidades` e `versoes_afetadas`):

- **NVD API v2.0** (`https://services.nvd.nist.gov/rest/json/cves/2.0`): consulta de CVEs, métricas CVSS v3.1/v3.0/v2.0, descrições, referências e configurações CPE 2.3, com suporte opcional a `apiKey` e controle de *rate limit* (5 req/30s sem chave; 50 req/30s com chave).
- **CWE-CAPEC REST API** (`https://cwe-api.mitre.org/api/v1`): enriquecimento das fraquezas (`CWE-ID`) com nome, descrição e potenciais mitigações.
- **Mapeamento 1:1 para o Banco:** colunas das tabelas `vulnerabilidades` e `versoes_afetadas` espelham diretamente os campos JSON retornados pelas APIs.

Consulte a especificação completa de endpoints, parâmetros, exemplos de payload e mapeamento de colunas em: [`docs/especificacao-apis.md`](docs/especificacao-apis.md).

## Como Executar

### 1. Com MySQL 8 (Padrão)

1. Inicie o serviço MySQL (`MySQL80`) e ajuste a string de conexão em `src/VulnManager.Web/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "MySql": "Server=localhost;Port=3306;Database=vuln_manager;User=root;Password=SUA_SENHA;"
   }
   ```
2. Execute a aplicação (as migrations são aplicadas automaticamente na inicialização):
   ```powershell
   dotnet run --project src/VulnManager.Web
   ```

### 2. Modo Rápido Local (SQLite sem precisar subir MySQL)

```powershell
$env:Database__Provider = "Sqlite"
dotnet run --project src/VulnManager.Web
```

## Contas de Teste (Seed Inicial)

| Perfil | E-mail | Senha |
| --- | --- | --- |
| **Administrador** | `admin@vulnmanager.local` | `Admin@123` |
| **Analista de Segurança** | `analista@vulnmanager.local` | `Analista@123` |
| **Usuário** | `usuario@vulnmanager.local` | `Usuario@123` |
