CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    ALTER DATABASE CHARACTER SET utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE TABLE `perfis` (
        `id_perfil` int NOT NULL AUTO_INCREMENT,
        `nome` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        `descricao` varchar(255) CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_perfis` PRIMARY KEY (`id_perfil`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE TABLE `vulnerabilidades` (
        `id_vulnerabilidade` int NOT NULL AUTO_INCREMENT,
        `cve_id` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
        `source_identifier` varchar(100) CHARACTER SET utf8mb4 NULL,
        `vuln_status` varchar(40) CHARACTER SET utf8mb4 NULL,
        `published` datetime(6) NULL,
        `last_modified` datetime(6) NULL,
        `description` longtext CHARACTER SET utf8mb4 NULL,
        `description_lang` varchar(10) CHARACTER SET utf8mb4 NULL,
        `cvss_version` varchar(10) CHARACTER SET utf8mb4 NULL,
        `cvss_vector_string` varchar(120) CHARACTER SET utf8mb4 NULL,
        `cvss_base_score` decimal(3,1) NULL,
        `cvss_base_severity` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `exploitability_score` decimal(3,1) NULL,
        `impact_score` decimal(3,1) NULL,
        `cwe_id` varchar(30) CHARACTER SET utf8mb4 NULL,
        `cwe_name` varchar(200) CHARACTER SET utf8mb4 NULL,
        `cwe_description` longtext CHARACTER SET utf8mb4 NULL,
        `cpe_criteria` varchar(255) CHARACTER SET utf8mb4 NULL,
        `references_json` longtext CHARACTER SET utf8mb4 NULL,
        `data_sincronizacao` datetime(6) NOT NULL,
        CONSTRAINT `PK_vulnerabilidades` PRIMARY KEY (`id_vulnerabilidade`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE TABLE `usuarios` (
        `id_usuario` int NOT NULL AUTO_INCREMENT,
        `nome` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `email` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
        `senha` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `id_perfil` int NOT NULL,
        `ativo` tinyint(1) NOT NULL,
        `data_cadastro` datetime(6) NOT NULL,
        CONSTRAINT `PK_usuarios` PRIMARY KEY (`id_usuario`),
        CONSTRAINT `FK_usuarios_perfis_id_perfil` FOREIGN KEY (`id_perfil`) REFERENCES `perfis` (`id_perfil`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE TABLE `versoes_afetadas` (
        `id_versao` int NOT NULL AUTO_INCREMENT,
        `id_vulnerabilidade` int NOT NULL,
        `match_criteria_id` varchar(64) CHARACTER SET utf8mb4 NULL,
        `criteria` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `vulnerable` tinyint(1) NOT NULL,
        `cpe_part` varchar(10) CHARACTER SET utf8mb4 NULL,
        `vendor` varchar(100) CHARACTER SET utf8mb4 NULL,
        `product` varchar(150) CHARACTER SET utf8mb4 NULL,
        `version` varchar(100) CHARACTER SET utf8mb4 NULL,
        `version_start_including` varchar(100) CHARACTER SET utf8mb4 NULL,
        `version_start_excluding` varchar(100) CHARACTER SET utf8mb4 NULL,
        `version_end_including` varchar(100) CHARACTER SET utf8mb4 NULL,
        `version_end_excluding` varchar(100) CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_versoes_afetadas` PRIMARY KEY (`id_versao`),
        CONSTRAINT `FK_versoes_afetadas_vulnerabilidades_id_vulnerabilidade` FOREIGN KEY (`id_vulnerabilidade`) REFERENCES `vulnerabilidades` (`id_vulnerabilidade`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE TABLE `ativos` (
        `id_ativo` int NOT NULL AUTO_INCREMENT,
        `nome` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `tipo` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
        `sistema_operacional` varchar(100) CHARACTER SET utf8mb4 NULL,
        `endereco_ip` varchar(45) CHARACTER SET utf8mb4 NULL,
        `fabricante` varchar(100) CHARACTER SET utf8mb4 NULL,
        `modelo` varchar(100) CHARACTER SET utf8mb4 NULL,
        `criticidade` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `nivel_exposicao` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `servico` varchar(150) CHARACTER SET utf8mb4 NULL,
        `responsavel` int NULL,
        `data_cadastro` datetime(6) NOT NULL,
        `ativo` tinyint(1) NOT NULL,
        CONSTRAINT `PK_ativos` PRIMARY KEY (`id_ativo`),
        CONSTRAINT `FK_ativos_usuarios_responsavel` FOREIGN KEY (`responsavel`) REFERENCES `usuarios` (`id_usuario`) ON DELETE SET NULL
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE TABLE `historico_alteracoes` (
        `id_historico` int NOT NULL AUTO_INCREMENT,
        `id_usuario` int NOT NULL,
        `tabela_alterada` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
        `tipo_acao` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `descricao` longtext CHARACTER SET utf8mb4 NOT NULL,
        `data_alteracao` datetime(6) NOT NULL,
        CONSTRAINT `PK_historico_alteracoes` PRIMARY KEY (`id_historico`),
        CONSTRAINT `FK_historico_alteracoes_usuarios_id_usuario` FOREIGN KEY (`id_usuario`) REFERENCES `usuarios` (`id_usuario`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE TABLE `ativo_vulnerabilidades` (
        `id_registro` int NOT NULL AUTO_INCREMENT,
        `id_ativo` int NOT NULL,
        `id_vulnerabilidade` int NOT NULL,
        `data_identificacao` datetime(6) NOT NULL,
        `status` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
        `observacao` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_ativo_vulnerabilidades` PRIMARY KEY (`id_registro`),
        CONSTRAINT `FK_ativo_vulnerabilidades_ativos_id_ativo` FOREIGN KEY (`id_ativo`) REFERENCES `ativos` (`id_ativo`) ON DELETE RESTRICT,
        CONSTRAINT `FK_ativo_vulnerabilidades_vulnerabilidades_id_vulnerabilidade` FOREIGN KEY (`id_vulnerabilidade`) REFERENCES `vulnerabilidades` (`id_vulnerabilidade`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE TABLE `priorizacoes` (
        `id_priorizacao` int NOT NULL AUTO_INCREMENT,
        `id_registro` int NOT NULL,
        `id_analista` int NOT NULL,
        `pontuacao_risco` decimal(5,2) NOT NULL,
        `nivel_risco` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `justificativa` longtext CHARACTER SET utf8mb4 NULL,
        `data_priorizacao` datetime(6) NOT NULL,
        CONSTRAINT `PK_priorizacoes` PRIMARY KEY (`id_priorizacao`),
        CONSTRAINT `FK_priorizacoes_ativo_vulnerabilidades_id_registro` FOREIGN KEY (`id_registro`) REFERENCES `ativo_vulnerabilidades` (`id_registro`) ON DELETE RESTRICT,
        CONSTRAINT `FK_priorizacoes_usuarios_id_analista` FOREIGN KEY (`id_analista`) REFERENCES `usuarios` (`id_usuario`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE TABLE `recomendacoes_ia` (
        `id_recomendacao` int NOT NULL AUTO_INCREMENT,
        `id_registro` int NOT NULL,
        `recomendacao` longtext CHARACTER SET utf8mb4 NOT NULL,
        `justificativa` longtext CHARACTER SET utf8mb4 NULL,
        `nivel_urgencia` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
        `data_geracao` datetime(6) NOT NULL,
        CONSTRAINT `PK_recomendacoes_ia` PRIMARY KEY (`id_recomendacao`),
        CONSTRAINT `FK_recomendacoes_ia_ativo_vulnerabilidades_id_registro` FOREIGN KEY (`id_registro`) REFERENCES `ativo_vulnerabilidades` (`id_registro`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE TABLE `tratamentos` (
        `id_tratamento` int NOT NULL AUTO_INCREMENT,
        `id_registro` int NOT NULL,
        `id_analista` int NOT NULL,
        `acao_realizada` longtext CHARACTER SET utf8mb4 NOT NULL,
        `status` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
        `data_inicio` datetime(6) NOT NULL,
        `data_conclusao` datetime(6) NULL,
        `observacoes` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_tratamentos` PRIMARY KEY (`id_tratamento`),
        CONSTRAINT `FK_tratamentos_ativo_vulnerabilidades_id_registro` FOREIGN KEY (`id_registro`) REFERENCES `ativo_vulnerabilidades` (`id_registro`) ON DELETE RESTRICT,
        CONSTRAINT `FK_tratamentos_usuarios_id_analista` FOREIGN KEY (`id_analista`) REFERENCES `usuarios` (`id_usuario`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE INDEX `IX_ativo_vulnerabilidades_id_ativo` ON `ativo_vulnerabilidades` (`id_ativo`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE INDEX `IX_ativo_vulnerabilidades_id_vulnerabilidade` ON `ativo_vulnerabilidades` (`id_vulnerabilidade`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE INDEX `IX_ativos_responsavel` ON `ativos` (`responsavel`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE INDEX `IX_historico_alteracoes_id_usuario` ON `historico_alteracoes` (`id_usuario`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE UNIQUE INDEX `IX_perfis_nome` ON `perfis` (`nome`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE INDEX `IX_priorizacoes_id_analista` ON `priorizacoes` (`id_analista`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE INDEX `IX_priorizacoes_id_registro` ON `priorizacoes` (`id_registro`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE INDEX `IX_recomendacoes_ia_id_registro` ON `recomendacoes_ia` (`id_registro`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE INDEX `IX_tratamentos_id_analista` ON `tratamentos` (`id_analista`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE INDEX `IX_tratamentos_id_registro` ON `tratamentos` (`id_registro`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE UNIQUE INDEX `IX_usuarios_email` ON `usuarios` (`email`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE INDEX `IX_usuarios_id_perfil` ON `usuarios` (`id_perfil`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE INDEX `IX_versoes_afetadas_id_vulnerabilidade` ON `versoes_afetadas` (`id_vulnerabilidade`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    CREATE UNIQUE INDEX `IX_vulnerabilidades_cve_id` ON `vulnerabilidades` (`cve_id`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203061053_InitialCreate') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261203061053_InitialCreate', '8.0.11');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

