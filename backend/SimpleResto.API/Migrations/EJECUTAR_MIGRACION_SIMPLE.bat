@echo off
REM =====================================================
REM Script BAT simple para ejecutar migración
REM =====================================================

echo =================================================
echo   MIGRACION CATEGORIAS JERARQUICAS
echo =================================================
echo.

REM Configuración de conexión
set SERVER=10.0.0.23
set DATABASE=simpleresto
set USERNAME=general

REM Solicitar contraseña
set /p PASSWORD="Ingrese la contrasena de la base de datos: "

echo.
echo Ejecutando migracion 002...
sqlcmd -S %SERVER% -d %DATABASE% -U %USERNAME% -P "%PASSWORD%" -i "002_AgregarCamposJerarquiaCategorias.sql" -b

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: La migracion fallo. Revise los mensajes anteriores.
    pause
    exit /b 1
)

echo.
echo Migracion completada exitosamente!
echo.

set /p EJEMPLO="Desea crear productos de ejemplo? (S/N): "
if /i "%EJEMPLO%"=="S" (
    echo.
    echo Creando productos de ejemplo...
    sqlcmd -S %SERVER% -d %DATABASE% -U %USERNAME% -P "%PASSWORD%" -i "003_ProductosEjemplo.sql" -b
)

echo.
echo =================================================
echo   MIGRACION COMPLETADA
echo =================================================
echo.
echo Proximos pasos:
echo 1. Reiniciar el backend API
echo 2. Refrescar el navegador (Ctrl+F5)
echo 3. Probar el filtro de categorias en Tomar Pedido
echo.

pause
