using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VulnManager.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "perfis",
                columns: table => new
                {
                    id_perfil = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    descricao = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_perfis", x => x.id_perfil);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "vulnerabilidades",
                columns: table => new
                {
                    id_vulnerabilidade = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    cve_id = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    source_identifier = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    vuln_status = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    published = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    last_modified = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description_lang = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cvss_version = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cvss_vector_string = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cvss_base_score = table.Column<decimal>(type: "decimal(3,1)", nullable: true),
                    cvss_base_severity = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    exploitability_score = table.Column<decimal>(type: "decimal(3,1)", nullable: true),
                    impact_score = table.Column<decimal>(type: "decimal(3,1)", nullable: true),
                    cwe_id = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cwe_name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cwe_description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cpe_criteria = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    references_json = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_sincronizacao = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vulnerabilidades", x => x.id_vulnerabilidade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id_usuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    senha = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_perfil = table.Column<int>(type: "int", nullable: false),
                    ativo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_cadastro = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id_usuario);
                    table.ForeignKey(
                        name: "FK_usuarios_perfis_id_perfil",
                        column: x => x.id_perfil,
                        principalTable: "perfis",
                        principalColumn: "id_perfil",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "versoes_afetadas",
                columns: table => new
                {
                    id_versao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_vulnerabilidade = table.Column<int>(type: "int", nullable: false),
                    match_criteria_id = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    criteria = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    vulnerable = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    cpe_part = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    vendor = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    product = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    version = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    version_start_including = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    version_start_excluding = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    version_end_including = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    version_end_excluding = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_versoes_afetadas", x => x.id_versao);
                    table.ForeignKey(
                        name: "FK_versoes_afetadas_vulnerabilidades_id_vulnerabilidade",
                        column: x => x.id_vulnerabilidade,
                        principalTable: "vulnerabilidades",
                        principalColumn: "id_vulnerabilidade",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ativos",
                columns: table => new
                {
                    id_ativo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tipo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    sistema_operacional = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_ip = table.Column<string>(type: "varchar(45)", maxLength: 45, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    fabricante = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    modelo = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    criticidade = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nivel_exposicao = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    servico = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    responsavel = table.Column<int>(type: "int", nullable: true),
                    data_cadastro = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ativo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ativos", x => x.id_ativo);
                    table.ForeignKey(
                        name: "FK_ativos_usuarios_responsavel",
                        column: x => x.responsavel,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "historico_alteracoes",
                columns: table => new
                {
                    id_historico = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_usuario = table.Column<int>(type: "int", nullable: false),
                    tabela_alterada = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tipo_acao = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_historico_alteracoes", x => x.id_historico);
                    table.ForeignKey(
                        name: "FK_historico_alteracoes_usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ativo_vulnerabilidades",
                columns: table => new
                {
                    id_registro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_ativo = table.Column<int>(type: "int", nullable: false),
                    id_vulnerabilidade = table.Column<int>(type: "int", nullable: false),
                    data_identificacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    status = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    observacao = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ativo_vulnerabilidades", x => x.id_registro);
                    table.ForeignKey(
                        name: "FK_ativo_vulnerabilidades_ativos_id_ativo",
                        column: x => x.id_ativo,
                        principalTable: "ativos",
                        principalColumn: "id_ativo",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ativo_vulnerabilidades_vulnerabilidades_id_vulnerabilidade",
                        column: x => x.id_vulnerabilidade,
                        principalTable: "vulnerabilidades",
                        principalColumn: "id_vulnerabilidade",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "priorizacoes",
                columns: table => new
                {
                    id_priorizacao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_registro = table.Column<int>(type: "int", nullable: false),
                    id_analista = table.Column<int>(type: "int", nullable: false),
                    pontuacao_risco = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    nivel_risco = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    justificativa = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_priorizacao = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_priorizacoes", x => x.id_priorizacao);
                    table.ForeignKey(
                        name: "FK_priorizacoes_ativo_vulnerabilidades_id_registro",
                        column: x => x.id_registro,
                        principalTable: "ativo_vulnerabilidades",
                        principalColumn: "id_registro",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_priorizacoes_usuarios_id_analista",
                        column: x => x.id_analista,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "recomendacoes_ia",
                columns: table => new
                {
                    id_recomendacao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_registro = table.Column<int>(type: "int", nullable: false),
                    recomendacao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    justificativa = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nivel_urgencia = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_geracao = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recomendacoes_ia", x => x.id_recomendacao);
                    table.ForeignKey(
                        name: "FK_recomendacoes_ia_ativo_vulnerabilidades_id_registro",
                        column: x => x.id_registro,
                        principalTable: "ativo_vulnerabilidades",
                        principalColumn: "id_registro",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tratamentos",
                columns: table => new
                {
                    id_tratamento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_registro = table.Column<int>(type: "int", nullable: false),
                    id_analista = table.Column<int>(type: "int", nullable: false),
                    acao_realizada = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_inicio = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_conclusao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    observacoes = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tratamentos", x => x.id_tratamento);
                    table.ForeignKey(
                        name: "FK_tratamentos_ativo_vulnerabilidades_id_registro",
                        column: x => x.id_registro,
                        principalTable: "ativo_vulnerabilidades",
                        principalColumn: "id_registro",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tratamentos_usuarios_id_analista",
                        column: x => x.id_analista,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_ativo_vulnerabilidades_id_ativo",
                table: "ativo_vulnerabilidades",
                column: "id_ativo");

            migrationBuilder.CreateIndex(
                name: "IX_ativo_vulnerabilidades_id_vulnerabilidade",
                table: "ativo_vulnerabilidades",
                column: "id_vulnerabilidade");

            migrationBuilder.CreateIndex(
                name: "IX_ativos_responsavel",
                table: "ativos",
                column: "responsavel");

            migrationBuilder.CreateIndex(
                name: "IX_historico_alteracoes_id_usuario",
                table: "historico_alteracoes",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "IX_perfis_nome",
                table: "perfis",
                column: "nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_priorizacoes_id_analista",
                table: "priorizacoes",
                column: "id_analista");

            migrationBuilder.CreateIndex(
                name: "IX_priorizacoes_id_registro",
                table: "priorizacoes",
                column: "id_registro");

            migrationBuilder.CreateIndex(
                name: "IX_recomendacoes_ia_id_registro",
                table: "recomendacoes_ia",
                column: "id_registro");

            migrationBuilder.CreateIndex(
                name: "IX_tratamentos_id_analista",
                table: "tratamentos",
                column: "id_analista");

            migrationBuilder.CreateIndex(
                name: "IX_tratamentos_id_registro",
                table: "tratamentos",
                column: "id_registro");

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_email",
                table: "usuarios",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_id_perfil",
                table: "usuarios",
                column: "id_perfil");

            migrationBuilder.CreateIndex(
                name: "IX_versoes_afetadas_id_vulnerabilidade",
                table: "versoes_afetadas",
                column: "id_vulnerabilidade");

            migrationBuilder.CreateIndex(
                name: "IX_vulnerabilidades_cve_id",
                table: "vulnerabilidades",
                column: "cve_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "historico_alteracoes");

            migrationBuilder.DropTable(
                name: "priorizacoes");

            migrationBuilder.DropTable(
                name: "recomendacoes_ia");

            migrationBuilder.DropTable(
                name: "tratamentos");

            migrationBuilder.DropTable(
                name: "versoes_afetadas");

            migrationBuilder.DropTable(
                name: "ativo_vulnerabilidades");

            migrationBuilder.DropTable(
                name: "ativos");

            migrationBuilder.DropTable(
                name: "vulnerabilidades");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "perfis");
        }
    }
}
