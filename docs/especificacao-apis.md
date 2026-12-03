# Relatório de Especificação de Consumo das APIs Públicas (NVD e CWE-CAPEC)

**Projeto:** Gestão e Priorização de Vulnerabilidades  
**Etapa:** 1 — Semanas 01 e 02 (12/11/2026 a 19/11/2026)  
**Stack:** C# / ASP.NET Core 8 + Entity Framework Core + MySQL 8  

---

## 1. Objetivo

Este documento especifica os endpoints, parâmetros de consulta, limites de requisição (rate limits), autenticação e o mapeamento dos campos JSON das APIs públicas da **NVD (National Vulnerability Database)** e da **CWE-CAPEC REST API** para o modelo relacional (DER de 10 tabelas) da plataforma de Gestão e Priorização de Vulnerabilidades.

---

## 2. API Pública da NVD (API v2.0)

- **Documentação oficial:** https://nvd.nist.gov/developers/vulnerabilities
- **Base URL:** `https://services.nvd.nist.gov/rest/json/cves/2.0`
- **Método:** `GET`
- **Formato de resposta:** `application/json`
- **Autenticação:** Opcional via header HTTP `apiKey: <CHAVE_NVD>`
- **Rate Limits:**
  - Sem `apiKey`: 5 requisições a cada 30 segundos (janela deslizante).
  - Com `apiKey`: 50 requisições a cada 30 segundos.
  - Recomendação oficial: aguardar intervalo entre requisições (ex.: 6s sem chave ou 0,6s com chave) e implementar retry exponencial para HTTP `403` / `429`.

### 2.1 Principais Parâmetros de Consulta

| Parâmetro | Tipo | Descrição | Exemplo |
| --- | --- | --- | --- |
| `cveId` | string | Busca uma vulnerabilidade específica pelo identificador CVE. | `CVE-2017-11882` |
| `cpeName` | string | Filtra CVEs associadas a uma string CPE 2.3 específica. | `cpe:2.3:a:microsoft:office:2017:*:*:*:*:*:*:*` |
| `keywordSearch` | string | Pesquisa palavras-chave na descrição da CVE. | `Microsoft Office` |
| `cvssV3Severity` | enum | Filtra por severidade CVSS v3 (`LOW`, `MEDIUM`, `HIGH`, `CRITICAL`). | `CRITICAL` |
| `pubStartDate` / `pubEndDate` | ISO-8601 | Intervalo de publicação (máximo de 120 dias por janela). | `2026-10-01T00:00:00.000` |
| `lastModStartDate` / `lastModEndDate` | ISO-8601 | Intervalo de última modificação (ideal para sincronização incremental). | `2026-11-01T00:00:00.000` |
| `resultsPerPage` | int | Quantidade de itens por página (padrão/máximo: `2000`). | `100` |
| `startIndex` | int | Índice inicial para paginação (`0`, `100`, `200`, ...). | `0` |

### 2.2 Exemplo de Payload JSON (Simplificado — NVD v2.0)

```json
{
  "resultsPerPage": 1,
  "startIndex": 0,
  "totalResults": 1,
  "vulnerabilities": [
    {
      "cve": {
        "id": "CVE-2017-11882",
        "sourceIdentifier": "secure@microsoft.com",
        "published": "2017-11-15T03:29:00.627",
        "lastModified": "2025-04-20T01:37:25.860",
        "descriptions": [
          {
            "lang": "en",
            "value": "Microsoft Office 2007 SP3, 2010 SP2, 2013 SP1, and 2016 allow remote code execution..."
          }
        ],
        "metrics": {
          "cvssMetricV31": [
            {
              "source": "nvd@nist.gov",
              "type": "Primary",
              "cvssData": {
                "version": "3.1",
                "vectorString": "CVSS:3.1/AV:L/AC:L/PR:N/UI:R/S:U/C:H/I:H/A:H",
                "baseScore": 7.8,
                "baseSeverity": "HIGH"
              }
            }
          ]
        },
        "weaknesses": [
          {
            "source": "nvd@nist.gov",
            "type": "Primary",
            "description": [
              { "lang": "en", "value": "CWE-787" }
            ]
          }
        ],
        "configurations": [
          {
            "nodes": [
              {
                "operator": "OR",
                "cpeMatch": [
                  {
                    "vulnerable": true,
                    "criteria": "cpe:2.3:a:microsoft:office:2016:*:*:*:*:*:*:*",
                    "versionStartIncluding": "2007",
                    "versionEndExcluding": "2019"
                  }
                ]
              }
            ]
          }
        ]
      }
    }
  ]
}
```

---

## 3. API Pública CWE-CAPEC (MITRE REST API)

- **Documentação oficial:** https://github.com/CWE-CAPEC/REST-API-wg/blob/main/Quick%20Start.md
- **Base URL:** `https://cwe-api.mitre.org/api/v1`
- **Método:** `GET`
- **Formato de resposta:** `application/json`
- **Autenticação:** Não requerida (API pública).

### 3.1 Principais Endpoints

| Endpoint | Descrição | Exemplo |
| --- | --- | --- |
| `GET /cwe/version` | Retorna a versão atual do catálogo CWE. | `/api/v1/cwe/version` |
| `GET /cwe/{ids}` | Consulta resumida de um ou mais IDs CWE (separados por vírgula). | `/api/v1/cwe/787,79` |
| `GET /cwe/weakness/{ids}` | Detalhes completos de fraquezas (nome, descrição, consequências e mitigações). | `/api/v1/cwe/weakness/787` |
| `GET /cwe/category/{ids}` | Detalhes de categorias CWE. | `/api/v1/cwe/category/1000` |

### 3.2 Exemplo de Payload JSON (Simplificado — CWE REST API)

```json
{
  "Weaknesses": [
    {
      "ID": "787",
      "Name": "Out-of-bounds Write",
      "Abstraction": "Base",
      "Status": "Stable",
      "Description": "The product writes data past the end, or before the beginning, of the intended buffer.",
      "PotentialMitigations": [
        {
          "Phase": ["Implementation"],
          "Description": "Use a language or compiler that performs automatic bounds checking."
        }
      ]
    }
  ]
}
```

---

## 4. Mapeamento JSON → Banco de Dados MySQL (DER)

### 4.1 Tabela `vulnerabilidades`

| Coluna MySQL | Tipo | Origem (API) | Caminho JSON / Regra de Transformação |
| --- | --- | --- | --- |
| `id_vulnerabilidade` | `INT(11) PK AI` | Interno | Chave primária autoincremento. |
| `cve` | `VARCHAR(30) UNIQUE` | NVD | `vulnerabilities[].cve.id` (ex.: `CVE-2017-11882`). |
| `descricao` | `TEXT` | NVD | Primeiro item em `cve.descriptions[]` com `lang == "pt"` ou fallback `"en"`. |
| `cvss` | `DECIMAL(3,1)` | NVD | `metrics.cvssMetricV31[0].cvssData.baseScore` (fallback para `cvssMetricV30` ou `cvssMetricV2`). |
| `severidade` | `ENUM` | NVD | `metrics.cvssMetricV31[0].cvssData.baseSeverity` mapeado: `LOW`→`BAIXA`, `MEDIUM`→`MEDIA`, `HIGH`→`ALTA`, `CRITICAL`→`CRITICA`. |
| `cwe` | `VARCHAR(30)` | NVD / CWE-CAPEC | `weaknesses[0].description[0].value` (ex.: `CWE-787`), enriquecido via `/api/v1/cwe/weakness/{id}`. |
| `data_publicacao` | `DATE` | NVD | `cve.published` (conversão ISO-8601 → `YYYY-MM-DD`). |
| `data_modificacao` | `DATE` | NVD | `cve.lastModified` (conversão ISO-8601 → `YYYY-MM-DD`). |
| `cpe` | `VARCHAR(255)` | NVD | Primeiro `configurations[].nodes[].cpeMatch[].criteria` com `vulnerable == true`. |
| `fonte` | `VARCHAR(100)` | NVD | `cve.sourceIdentifier` (ou `"NVD"` quando ausente). |
| `data_sincronizacao` | `DATETIME` | Interno | Timestamp UTC (`DateTime.UtcNow`) no momento da ingestão. |

### 4.2 Tabela `versoes_afetadas`

Cada objeto em `configurations[].nodes[].cpeMatch[]` com `vulnerable == true` gera um registro em `versoes_afetadas`, fazendo o parse do padrão **CPE 2.3**:

`cpe:2.3:<part>:<vendor>:<product>:<version>:<update>:...`

| Coluna MySQL | Tipo | Caminho JSON / Regra de Parse CPE 2.3 |
| --- | --- | --- |
| `id_versao` | `INT(11) PK AI` | Chave primária autoincremento. |
| `id_vulnerabilidade` | `INT(11) FK` | Chave estrangeira para `vulnerabilidades.id_vulnerabilidade`. |
| `fabricante` | `VARCHAR(100)` | 4º segmento (`<vendor>`) da string `cpeMatch.criteria`. |
| `produto` | `VARCHAR(150)` | 5º segmento (`<product>`) da string `cpeMatch.criteria`. |
| `versao` | `VARCHAR(100)` | 6º segmento (`<version>`) da string `cpeMatch.criteria`. |
| `versao_inicial` | `VARCHAR(100)` | `cpeMatch.versionStartIncluding` ou `cpeMatch.versionStartExcluding`. |
| `versao_final` | `VARCHAR(100)` | `cpeMatch.versionEndIncluding` ou `cpeMatch.versionEndExcluding`. |

---

## 5. Revisão do DER (10 Tabelas)

As 10 tabelas definidas na proposta do projeto foram revisadas e implementadas via **Entity Framework Core** (`AppDbContext`):

1. `perfis` — Perfis de acesso (`Administrador`, `Analista de Segurança`, `Usuário`).
2. `usuarios` — Cadastro de usuários, credenciais com hash seguro e vínculo ao perfil.
3. `historico_alteracoes` — Log de auditoria automática (`INSERT`, `UPDATE`, `DELETE`) vinculado ao usuário autor.
4. `ativos` — Inventário de máquinas, servidores e serviços (criticidade, exposição, SO, IP, fabricante, modelo, responsável).
5. `vulnerabilidades` — Catálogo de CVEs sincronizadas da NVD com CVSS, severidade, CWE e CPE.
6. `versoes_afetadas` — Produtos, fabricantes e faixas de versões vulneráveis extraídas dos CPEs.
7. `ativo_vulnerabilidades` — Correlação entre ativos cadastrados e vulnerabilidades identificadas.
8. `priorizacoes` — Pontuação contextualizada de risco e justificativa atribuídas por analistas.
9. `recomendacoes_ia` — Sugestões automatizadas de mitigação e nível de urgência geradas por IA.
10. `tratamentos` — Acompanhamento do ciclo de vida de correção/mitigação das vulnerabilidades.
