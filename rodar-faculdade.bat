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

set Database__Provider=Sqlite
set APP_URL=http://localhost:5080

echo Contas de teste (seed inicial):
echo   Administrador        : admin@vulnmanager.local     / Admin@123
echo   Analista de Seguranca: analista@vulnmanager.local  / Analista@123
echo   Usuario              : usuario@vulnmanager.local   / Usuario@123
echo.
echo Iniciando aplicacao em %APP_URL% ...
echo O navegador sera aberto automaticamente assim que o servidor subir.
echo (Pressione Ctrl+C para encerrar)
echo.

start "" /b powershell -NoProfile -WindowStyle Hidden -Command "$u='%APP_URL%'; for($i=0;$i -lt 60;$i++){ try{$c=New-Object Net.Sockets.TcpClient('127.0.0.1',5080);$c.Close();Start-Process $u;break}catch{Start-Sleep -Milliseconds 500} }"

dotnet run --project src\VulnManager.Web -- --Database:Provider=Sqlite --urls "%APP_URL%"

echo.
echo Aplicacao encerrada (codigo %ERRORLEVEL%).
pause
endlocal