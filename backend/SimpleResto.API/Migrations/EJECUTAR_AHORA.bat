@echo off
echo ============================================
echo   EJECUTAR MIGRACION - VERSION SIMPLE
echo ============================================
echo.
echo Estas en: %CD%
echo.
echo EJECUTA estos comandos UNO POR UNO:
echo.
echo PASO 1 - Agregar campos de jerarquia:
echo -------------------------------------------------------
echo sqlcmd -S 10.0.0.23 -d simpleresto -U general -i "002_AgregarCamposJerarquiaCategorias.sql"
echo -------------------------------------------------------
echo.
echo PASO 2 - Crear productos ejemplo (OPCIONAL):
echo -------------------------------------------------------  
echo sqlcmd -S 10.0.0.23 -d simpleresto -U general -i "003_ProductosEjemplo.sql"
echo -------------------------------------------------------
echo.
echo.
echo Presiona Enter para continuar o Ctrl+C para salir...
pause > nul

echo.
echo Ejecutando PASO 1...
echo.
sqlcmd -S 10.0.0.23 -d simpleresto -U general -i "002_AgregarCamposJerarquiaCategorias.sql"

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: La migracion fallo.
    pause
    exit /b 1
)

echo.
echo ============================================
echo   MIGRACION COMPLETADA!
echo ============================================
echo.
echo Ahora debes:
echo 1. Reiniciar el backend API
echo 2. Refrescar el navegador con Ctrl+Shift+R
echo.
pause
