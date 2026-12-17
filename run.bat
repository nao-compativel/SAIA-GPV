@echo off
setlocal
chcp 65001 >nul
cd /d "%~dp0"

echo ==================================================
echo   VulnManager - Modo Rapido (SQLite / Faculdade)
echo ==================================================
echo.

where dotnet >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo [ERRO] Comando 'dotnet' nao encontrado no PATH.
    echo Instale o .NET 8 SDK antes de executar este script.
    echo.
    pause
    exit /b 1
)

dotnet --version >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo [ERRO] Nenhum .NET SDK encontrado nesta maquina.
    echo Instale o .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0
    echo.
    pause
    exit /b 1
)

echo Contas de teste (seed inicial):
echo   Administrador        : admin@vulnmanager.local     / Admin@123
echo   Analista de Seguranca: analista@vulnmanager.local  / Analista@123
echo   Usuario              : usuario@vulnmanager.local   / Usuario@123
echo.
echo Iniciando aplicacao... (Ctrl+C para encerrar)
echo.

dotnet run --project src\VulnManager.Web

echo.
echo Aplicacao encerrada (codigo %ERRORLEVEL%).
pause
endlocal