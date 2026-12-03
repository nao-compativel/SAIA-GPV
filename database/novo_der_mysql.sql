-- ============================================================================
-- NOVO DER — PLATAFORMA DE GESTAO E PRIORIZACAO DE VULNERABILIDADES (MySQL 8)
-- Tabelas `vulnerabilidades` e `versoes_afetadas` alinhadas 1:1 ao JSON da
-- NVD API v2.0 e CWE-CAPEC REST API.
-- Pronto para importar no MySQL Workbench (File > Import > Reverse Engineer MySQL Create Script)
-- ============================================================================

CREATE DATABASE IF NOT EXISTS `vuln_manager`
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE `vuln_manager`;

-- 1. PERFIS
CREATE TABLE `perfis` (
  `id_perfil` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(50) NOT NULL,
  `descricao` VARCHAR(255) NULL,
  PRIMARY KEY (`id_perfil`),
  UNIQUE KEY `uq_perfis_nome` (`nome`)
) ENGINE=InnoDB;

-- 2. USUARIOS
CREATE TABLE `usuarios` (
  `id_usuario` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(100) NOT NULL,
  `email` VARCHAR(150) NOT NULL,
  `senha` VARCHAR(255) NOT NULL,
  `id_perfil` INT NOT NULL,
  `ativo` TINYINT(1) NOT NULL DEFAULT 1,
  `data_cadastro` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_usuario`),
  UNIQUE KEY `uq_usuarios_email` (`email`),
  KEY `idx_usuarios_perfil` (`id_perfil`),
  CONSTRAINT `fk_usuarios_perfis`
    FOREIGN KEY (`id_perfil`) REFERENCES `perfis` (`id_perfil`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 3. HISTORICO DE ALTERACOES (AUDITORIA)
CREATE TABLE `historico_alteracoes` (
  `id_historico` INT NOT NULL AUTO_INCREMENT,
  `id_usuario` INT NOT NULL,
  `tabela_alterada` VARCHAR(100) NOT NULL,
  `tipo_acao` ENUM('INSERT', 'UPDATE', 'DELETE') NOT NULL,
  `descricao` TEXT NOT NULL,
  `data_alteracao` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_historico`),
  KEY `idx_historico_usuario` (`id_usuario`),
  KEY `idx_historico_tabela` (`tabela_alterada`),
  CONSTRAINT `fk_historico_usuarios`
    FOREIGN KEY (`id_usuario`) REFERENCES `usuarios` (`id_usuario`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 4. ATIVOS
CREATE TABLE `ativos` (
  `id_ativo` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(100) NOT NULL,
  `tipo` VARCHAR(50) NOT NULL,
  `sistema_operacional` VARCHAR(100) NULL,
  `endereco_ip` VARCHAR(45) NULL,
  `fabricante` VARCHAR(100) NULL,
  `modelo` VARCHAR(100) NULL,
  `criticidade` ENUM('BAIXA', 'MEDIA', 'ALTA', 'CRITICA') NOT NULL DEFAULT 'MEDIA',
  `nivel_exposicao` ENUM('INTERNO', 'DMZ', 'INTERNET') NOT NULL DEFAULT 'INTERNO',
  `servico` VARCHAR(150) NULL,
  `responsavel` INT NULL,
  `data_cadastro` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `ativo` TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`id_ativo`),
  KEY `idx_ativos_responsavel` (`responsavel`),
  CONSTRAINT `fk_ativos_usuarios`
    FOREIGN KEY (`responsavel`) REFERENCES `usuarios` (`id_usuario`)
    ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 5. VULNERABILIDADES (Alinhada ao JSON da NVD API v2.0 + CWE-CAPEC REST API)
CREATE TABLE `vulnerabilidades` (
  `id_vulnerabilidade` INT NOT NULL AUTO_INCREMENT,
  `cve_id` VARCHAR(30) NOT NULL COMMENT 'NVD: cve.id',
  `source_identifier` VARCHAR(100) NULL COMMENT 'NVD: cve.sourceIdentifier',
  `vuln_status` VARCHAR(40) NULL COMMENT 'NVD: cve.vulnStatus',
  `published` DATETIME NULL COMMENT 'NVD: cve.published',
  `last_modified` DATETIME NULL COMMENT 'NVD: cve.lastModified',
  `description` TEXT NULL COMMENT 'NVD: cve.descriptions[].value',
  `description_lang` VARCHAR(10) NULL COMMENT 'NVD: cve.descriptions[].lang',
  `cvss_version` VARCHAR(10) NULL COMMENT 'NVD: cvssData.version',
  `cvss_vector_string` VARCHAR(120) NULL COMMENT 'NVD: cvssData.vectorString',
  `cvss_base_score` DECIMAL(3,1) NULL COMMENT 'NVD: cvssData.baseScore',
  `cvss_base_severity` ENUM('NONE', 'LOW', 'MEDIUM', 'HIGH', 'CRITICAL') NOT NULL DEFAULT 'NONE' COMMENT 'NVD: cvssData.baseSeverity',
  `exploitability_score` DECIMAL(3,1) NULL COMMENT 'NVD: cvssMetric.exploitabilityScore',
  `impact_score` DECIMAL(3,1) NULL COMMENT 'NVD: cvssMetric.impactScore',
  `cwe_id` VARCHAR(30) NULL COMMENT 'NVD: weaknesses[].description[].value',
  `cwe_name` VARCHAR(200) NULL COMMENT 'CWE-CAPEC: Weaknesses[].Name',
  `cwe_description` TEXT NULL COMMENT 'CWE-CAPEC: Weaknesses[].Description',
  `cpe_criteria` VARCHAR(255) NULL COMMENT 'NVD: principal cpeMatch.criteria',
  `references_json` JSON NULL COMMENT 'NVD: cve.references[]',
  `data_sincronizacao` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_vulnerabilidade`),
  UNIQUE KEY `uq_vulnerabilidades_cve_id` (`cve_id`),
  KEY `idx_vulnerabilidades_severity` (`cvss_base_severity`),
  KEY `idx_vulnerabilidades_cwe_id` (`cwe_id`)
) ENGINE=InnoDB;

-- 6. VERSOES AFETADAS (Alinhada a configurations[].nodes[].cpeMatch[] da NVD v2.0)
CREATE TABLE `versoes_afetadas` (
  `id_versao` INT NOT NULL AUTO_INCREMENT,
  `id_vulnerabilidade` INT NOT NULL,
  `match_criteria_id` VARCHAR(64) NULL COMMENT 'NVD: cpeMatch.matchCriteriaId',
  `criteria` VARCHAR(255) NOT NULL COMMENT 'NVD: cpeMatch.criteria (CPE 2.3)',
  `vulnerable` TINYINT(1) NOT NULL DEFAULT 1 COMMENT 'NVD: cpeMatch.vulnerable',
  `cpe_part` VARCHAR(10) NULL COMMENT 'CPE 2.3: part (a, o, h)',
  `vendor` VARCHAR(100) NULL COMMENT 'CPE 2.3: vendor',
  `product` VARCHAR(150) NULL COMMENT 'CPE 2.3: product',
  `version` VARCHAR(100) NULL COMMENT 'CPE 2.3: version',
  `version_start_including` VARCHAR(100) NULL COMMENT 'NVD: cpeMatch.versionStartIncluding',
  `version_start_excluding` VARCHAR(100) NULL COMMENT 'NVD: cpeMatch.versionStartExcluding',
  `version_end_including` VARCHAR(100) NULL COMMENT 'NVD: cpeMatch.versionEndIncluding',
  `version_end_excluding` VARCHAR(100) NULL COMMENT 'NVD: cpeMatch.versionEndExcluding',
  PRIMARY KEY (`id_versao`),
  KEY `idx_versoes_vulnerabilidade` (`id_vulnerabilidade`),
  KEY `idx_versoes_vendor_product` (`vendor`, `product`),
  CONSTRAINT `fk_versoes_vulnerabilidades`
    FOREIGN KEY (`id_vulnerabilidade`) REFERENCES `vulnerabilidades` (`id_vulnerabilidade`)
    ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 7. ATIVO_VULNERABILIDADES
CREATE TABLE `ativo_vulnerabilidades` (
  `id_registro` INT NOT NULL AUTO_INCREMENT,
  `id_ativo` INT NOT NULL,
  `id_vulnerabilidade` INT NOT NULL,
  `data_identificacao` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `status` ENUM('ABERTA', 'EM_ANALISE', 'EM_CORRECAO', 'MITIGADA', 'CORRIGIDA', 'FALSO_POSITIVO') NOT NULL DEFAULT 'ABERTA',
  `observacao` TEXT NULL,
  PRIMARY KEY (`id_registro`),
  KEY `idx_av_ativo` (`id_ativo`),
  KEY `idx_av_vulnerabilidade` (`id_vulnerabilidade`),
  CONSTRAINT `fk_av_ativos`
    FOREIGN KEY (`id_ativo`) REFERENCES `ativos` (`id_ativo`)
    ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_av_vulnerabilidades`
    FOREIGN KEY (`id_vulnerabilidade`) REFERENCES `vulnerabilidades` (`id_vulnerabilidade`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 8. PRIORIZACOES
CREATE TABLE `priorizacoes` (
  `id_priorizacao` INT NOT NULL AUTO_INCREMENT,
  `id_registro` INT NOT NULL,
  `id_analista` INT NOT NULL,
  `pontuacao_risco` DECIMAL(5,2) NOT NULL,
  `nivel_risco` ENUM('BAIXO', 'MEDIO', 'ALTO', 'CRITICO') NOT NULL DEFAULT 'MEDIO',
  `justificativa` TEXT NULL,
  `data_priorizacao` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_priorizacao`),
  KEY `idx_priorizacoes_registro` (`id_registro`),
  KEY `idx_priorizacoes_analista` (`id_analista`),
  CONSTRAINT `fk_priorizacoes_registro`
    FOREIGN KEY (`id_registro`) REFERENCES `ativo_vulnerabilidades` (`id_registro`)
    ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_priorizacoes_analista`
    FOREIGN KEY (`id_analista`) REFERENCES `usuarios` (`id_usuario`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 9. RECOMENDACOES IA
CREATE TABLE `recomendacoes_ia` (
  `id_recomendacao` INT NOT NULL AUTO_INCREMENT,
  `id_registro` INT NOT NULL,
  `recomendacao` TEXT NOT NULL,
  `justificativa` TEXT NULL,
  `nivel_urgencia` ENUM('BAIXA', 'MEDIA', 'ALTA', 'IMEDIATA') NOT NULL DEFAULT 'MEDIA',
  `data_geracao` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_recomendacao`),
  KEY `idx_recomendacoes_registro` (`id_registro`),
  CONSTRAINT `fk_recomendacoes_registro`
    FOREIGN KEY (`id_registro`) REFERENCES `ativo_vulnerabilidades` (`id_registro`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 10. TRATAMENTOS
CREATE TABLE `tratamentos` (
  `id_tratamento` INT NOT NULL AUTO_INCREMENT,
  `id_registro` INT NOT NULL,
  `id_analista` INT NOT NULL,
  `acao_realizada` TEXT NOT NULL,
  `status` ENUM('PENDENTE', 'EM_ANDAMENTO', 'CONCLUIDO', 'CANCELADO') NOT NULL DEFAULT 'PENDENTE',
  `data_inicio` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `data_conclusao` DATETIME NULL,
  `observacoes` TEXT NULL,
  PRIMARY KEY (`id_tratamento`),
  KEY `idx_tratamentos_registro` (`id_registro`),
  KEY `idx_tratamentos_analista` (`id_analista`),
  CONSTRAINT `fk_tratamentos_registro`
    FOREIGN KEY (`id_registro`) REFERENCES `ativo_vulnerabilidades` (`id_registro`)
    ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_tratamentos_analista`
    FOREIGN KEY (`id_analista`) REFERENCES `usuarios` (`id_usuario`)
    ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;
