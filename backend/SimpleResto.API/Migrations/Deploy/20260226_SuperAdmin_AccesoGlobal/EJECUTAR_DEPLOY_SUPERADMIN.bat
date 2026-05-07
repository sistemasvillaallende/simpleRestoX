@echo off
setlocal EnableExtensions EnableDelayedExpansion

REM Uso:
REM   EJECUTAR_DEPLOY_SUPERADMIN.bat <SERVER> <DATABASE> [SQL_USER] [SQL_PASSWORD]
REM Ejemplos:
REM   EJECUTAR_DEPLOY_SUPERADMIN.bat . SimpleRestoDB
REM   EJECUTAR_DEPLOY_SUPERADMIN.bat 10.0.0.5 SimpleRestoDB sa MiPassword123

if "%~1"=="" goto :usage
if "%~2"=="" goto :usage

set "SERVER=%~1"
set "DATABASE=%~2"
set "SQL_USER=%~3"
set "SQL_PASSWORD=%~4"

where sqlcmd >nul 2>&1
if errorlevel 1 (
  echo [ERROR] No se encontro sqlcmd en PATH.
  echo Instala SQL Server Command Line Utilities o agrega sqlcmd al PATH.
  exit /b 1
)

set "BASEDIR=%~dp0"
set "SCRIPTS=01_Verificar_Rol_SuperAdmin.sql 02_Verificar_Usuario_y_Roles.sql 03_Asignar_Rol_SuperAdmin.sql 04_Verificar_Post_Asignacion.sql"

echo =========================================================
echo Deploy SuperAdmin - Acceso Global
echo Server:   %SERVER%
echo Database: %DATABASE%
echo Path:     %BASEDIR%
echo =========================================================

if "%SQL_USER%"=="" (
  set "AUTH=-E"
  echo Autenticacion: Windows Integrated
) else (
  set "AUTH=-U %SQL_USER% -P %SQL_PASSWORD%"
  echo Autenticacion: SQL Login ^(%SQL_USER%^)
)

for %%S in (%SCRIPTS%) do (
  echo.
  echo [RUN] %%S
  sqlcmd -S "%SERVER%" -d "%DATABASE%" %AUTH% -b -i "%BASEDIR%%%S"
  if errorlevel 1 (
    echo [ERROR] Fallo en %%S
    exit /b 1
  )
  echo [OK] %%S
)

echo.
echo [OK] Deploy finalizado correctamente.
exit /b 0

:usage
echo Uso:
echo   %~nx0 ^<SERVER^> ^<DATABASE^> [SQL_USER] [SQL_PASSWORD]
echo.
echo Ejemplos:
echo   %~nx0 . SimpleRestoDB
echo   %~nx0 10.0.0.5 SimpleRestoDB sa MiPassword123
exit /b 1
