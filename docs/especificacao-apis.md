# Documentação Técnica — Consumo de APIs Públicas (NVD e CWE-CAPEC)

> Parte da documentação oficial do projeto **VulnManager (Gestão e Priorização de Vulnerabilidades)**.  
> Voltar para a [documentação principal](../README.md).

**Stack de Integração:** C# / ASP.NET Core 8 + Entity Framework Core + MySQL 8

## Índice

1. [Objetivo](#1-objetivo)
2. [API Pública da NVD (API v2.0)](#2-api-pública-da-nvd-api-v20)
3. [API Pública CWE-CAPEC (MITRE REST API)](#3-api-pública-cwe-capec-mitre-rest-api)
4. [Mapeamento JSON → Banco de Dados MySQL](#4-mapeamento-json--banco-de-dados-mysql-der-alinhado-11-com-as-apis)
5. [Modelo Relacional (DER — 10 Tabelas)](#5-revisão-do-der-10-tabelas)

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

## 4. Mapeamento JSON → Banco de Dados MySQL (DER Alinhado 1:1 com as APIs)

Para facilitar a ingestão, o tratamento dos dados e o suporte futuro, as tabelas `vulnerabilidades` e `versoes_afetadas` espelham diretamente os nomes e tipos dos campos retornados pelos JSONs da **NVD API v2.0** e da **CWE-CAPEC REST API**.

### 4.1 Tabela `vulnerabilidades`

| Coluna MySQL | Tipo | Origem (API) | Caminho JSON / Regra |
| --- | --- | --- | --- |
| `id_vulnerabilidade` | `INT PK AI` | Interno | Chave primária autoincremento. |
| `cve_id` | `VARCHAR(30) UNIQUE` | NVD | `vulnerabilities[].cve.id` (ex.: `CVE-2017-11882`). |
| `source_identifier` | `VARCHAR(100)` | NVD | `cve.sourceIdentifier`. |
| `vuln_status` | `VARCHAR(40)` | NVD | `cve.vulnStatus` (`Analyzed`, `Modified`, `Rejected`, etc.). |
| `published` | `DATETIME` | NVD | `cve.published` (timestamp ISO-8601 completo). |
| `last_modified` | `DATETIME` | NVD | `cve.lastModified` (usado para sync incremental). |
| `description` | `TEXT` | NVD | `cve.descriptions[].value` (prioriza `pt`, fallback `en`). |
| `description_lang` | `VARCHAR(10)` | NVD | `cve.descriptions[].lang` (ex.: `en`, `pt`). |
| `cvss_version` | `VARCHAR(10)` | NVD | `metrics.cvssMetricV31[0].cvssData.version` (`3.1`, `3.0`, `2.0`). |
| `cvss_vector_string` | `VARCHAR(120)` | NVD | `metrics.cvssMetricV31[0].cvssData.vectorString`. |
| `cvss_base_score` | `DECIMAL(3,1)` | NVD | `metrics.cvssMetricV31[0].cvssData.baseScore`. |
| `cvss_base_severity` | `ENUM('NONE','LOW','MEDIUM','HIGH','CRITICAL')` | NVD | `metrics.cvssMetricV31[0].cvssData.baseSeverity`. |
| `exploitability_score` | `DECIMAL(3,1)` | NVD | `metrics.cvssMetricV31[0].exploitabilityScore`. |
| `impact_score` | `DECIMAL(3,1)` | NVD | `metrics.cvssMetricV31[0].impactScore`. |
| `cwe_id` | `VARCHAR(30)` | NVD | `weaknesses[0].description[0].value` (ex.: `CWE-787`). |
| `cwe_name` | `VARCHAR(200)` | CWE-CAPEC | `Weaknesses[0].Name` (`/api/v1/cwe/weakness/{id}`). |
| `cwe_description` | `TEXT` | CWE-CAPEC | `Weaknesses[0].Description` (`/api/v1/cwe/weakness/{id}`). |
| `cpe_criteria` | `VARCHAR(255)` | NVD | Primeiro `cpeMatch[].criteria` principal com `vulnerable == true`. |
| `references_json` | `JSON / LONGTEXT` | NVD | Array `cve.references[]` serializado para consulta de patches/advisories. |
| `data_sincronizacao` | `DATETIME` | Interno | Timestamp UTC (`DateTime.UtcNow`) da última sincronização. |

### 4.2 Tabela `versoes_afetadas`

Cada objeto em `configurations[].nodes[].cpeMatch[]` gera um registro em `versoes_afetadas`, preservando o critério original da NVD, os segmentos do padrão **CPE 2.3** (`cpe:2.3:<part>:<vendor>:<product>:<version>:...`) e os 4 limites de versão sem perda de semântica:

| Coluna MySQL | Tipo | Caminho JSON / Regra |
| --- | --- | --- |
| `id_versao` | `INT PK AI` | Chave primária autoincremento. |
| `id_vulnerabilidade` | `INT FK` | Chave estrangeira para `vulnerabilidades.id_vulnerabilidade`. |
| `match_criteria_id` | `VARCHAR(64)` | `cpeMatch.matchCriteriaId`. |
| `criteria` | `VARCHAR(255)` | `cpeMatch.criteria` (string CPE 2.3 completa). |
| `vulnerable` | `TINYINT(1)` | `cpeMatch.vulnerable` (`true`/`false`). |
| `cpe_part` | `VARCHAR(10)` | 3º segmento (`a`, `o`, `h`) do CPE 2.3. |
| `vendor` | `VARCHAR(100)` | 4º segmento (`<vendor>`) do CPE 2.3. |
| `product` | `VARCHAR(150)` | 5º segmento (`<product>`) do CPE 2.3. |
| `version` | `VARCHAR(100)` | 6º segmento (`<version>`) do CPE 2.3. |
| `version_start_including` | `VARCHAR(100)` | `cpeMatch.versionStartIncluding`. |
| `version_start_excluding` | `VARCHAR(100)` | `cpeMatch.versionStartExcluding`. |
| `version_end_including` | `VARCHAR(100)` | `cpeMatch.versionEndIncluding`. |
| `version_end_excluding` | `VARCHAR(100)` | `cpeMatch.versionEndExcluding`. |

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
