@echo off
REM =====================================================================
REM  Student Registration System - one-command launcher (Windows)
REM  Starts MongoDB (if not running) and the ASP.NET Core application.
REM  Usage:  run.bat          then open  http://localhost:5280
REM =====================================================================
setlocal
set ROOT_DIR=%~dp0
set MONGO_PORT=27017
set MONGO_DBPATH=%ROOT_DIR%backend\data\db
set APP_PORT=5280
set APP_URL=http://localhost:%APP_PORT%

echo [info] Checking prerequisites...

where dotnet >nul 2>nul
if errorlevel 1 (
    echo [error] dotnet SDK not found. Install .NET 10 SDK first.
    pause
    exit /b 1
)

REM ---------- 1. start MongoDB if its port is not listening ------------
netstat -an | findstr /r /c:"127.0.0.1:%MONGO_PORT% .*LISTENING" >nul 2>nul
if errorlevel 1 (
    where mongod >nul 2>nul
    if errorlevel 1 (
        echo [error] mongod not found. Install MongoDB first.
        pause
        exit /b 1
    )
    echo [info] Starting MongoDB (data: %MONGO_DBPATH%)...
    if not exist "%MONGO_DBPATH%" mkdir "%MONGO_DBPATH%"
    start "MongoDB" mongod --dbpath "%MONGO_DBPATH%" --port %MONGO_PORT%
    timeout /t 3 /nobreak >nul
    echo [ok] MongoDB started on port %MONGO_PORT%
) else (
    echo [ok] MongoDB already running on port %MONGO_PORT%
)

REM ---------- 2. start the web application -----------------------------
netstat -an | findstr /r /c:"127.0.0.1:%APP_PORT% .*LISTENING" >nul 2>nul
if not errorlevel 1 (
    echo [ok] Application already running - %APP_URL%
    start "" %APP_URL%
    pause
    exit /b 0
)

echo [info] Building and starting the Student Registration System...
echo [info] Press Ctrl+C to stop.
echo ----------------------------------------------------------------
cd /d "%ROOT_DIR%backend"
dotnet run --urls "http://localhost:%APP_PORT%"
pause
