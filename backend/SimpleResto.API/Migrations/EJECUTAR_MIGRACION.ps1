# =====================================================
# Script PowerShell para ejecutar migración de categorías
# =====================================================

Write-Host "=================================================" -ForegroundColor Cyan
Write-Host "  MIGRACIÓN CATEGORÍAS JERÁRQUICAS" -ForegroundColor Cyan
Write-Host "=================================================" -ForegroundColor Cyan
Write-Host ""

# Configuración de conexión (ajustar según tu entorno)
$Server = "10.0.0.23"
$Database = "simpleresto"
$Username = "general"
$Password = Read-Host "Ingrese la contraseña de la base de datos" -AsSecureString
$BSTR = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($Password)
$PlainPassword = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto($BSTR)

# Rutas de scripts
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$Migration002 = Join-Path $ScriptDir "002_AgregarCamposJerarquiaCategorias.sql"
$Migration003 = Join-Path $ScriptDir "003_ProductosEjemplo.sql"
$VerificacionScript = Join-Path $ScriptDir "VERIFICAR_CATEGORIAS.sql"

# Función para ejecutar script SQL
function Execute-SqlScript {
    param(
        [string]$ScriptPath,
        [string]$Description
    )
    
    Write-Host ""
    Write-Host "Ejecutando: $Description" -ForegroundColor Yellow
    Write-Host "Script: $ScriptPath" -ForegroundColor Gray
    
    try {
        $sqlcmd = "sqlcmd -S $Server -d $Database -U $Username -P `"$PlainPassword`" -i `"$ScriptPath`" -b"
        Invoke-Expression $sqlcmd
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host "✓ $Description - Completado" -ForegroundColor Green
            return $true
        } else {
            Write-Host "✗ $Description - Error" -ForegroundColor Red
            return $false
        }
    }
    catch {
        Write-Host "✗ Error al ejecutar: $_" -ForegroundColor Red
        return $false
    }
}

# Validar que existan los archivos
Write-Host "Validando archivos de migración..." -ForegroundColor Cyan

if (-not (Test-Path $Migration002)) {
    Write-Host "✗ No se encuentra: $Migration002" -ForegroundColor Red
    exit 1
}

if (-not (Test-Path $Migration003)) {
    Write-Host "⚠ No se encuentra script de productos ejemplo (opcional)" -ForegroundColor Yellow
}

# Ejecutar migraciones
Write-Host ""
Write-Host "Iniciando proceso de migración..." -ForegroundColor Cyan

# Paso 1: Agregar campos de jerarquía
$result1 = Execute-SqlScript -ScriptPath $Migration002 -Description "Agregar campos de jerarquía a categorías"

if (-not $result1) {
    Write-Host ""
    Write-Host "✗ Error en la migración. Revise los mensajes anteriores." -ForegroundColor Red
    exit 1
}

# Paso 2: Agregar productos ejemplo (opcional)
Write-Host ""
$respuesta = Read-Host "¿Desea crear productos de ejemplo? (S/N)"
if ($respuesta -eq "S" -or $respuesta -eq "s") {
    if (Test-Path $Migration003) {
        $result2 = Execute-SqlScript -ScriptPath $Migration003 -Description "Crear productos de ejemplo"
    } else {
        Write-Host "⚠ Script de productos no encontrado, omitiendo..." -ForegroundColor Yellow
    }
}

# Paso 3: Verificación (opcional)
Write-Host ""
$respuesta = Read-Host "¿Desea ejecutar script de verificación? (S/N)"
if ($respuesta -eq "S" -or $respuesta -eq "s") {
    if (Test-Path $VerificacionScript) {
        Execute-SqlScript -ScriptPath $VerificacionScript -Description "Verificar estructura de categorías"
    }
}

Write-Host ""
Write-Host "=================================================" -ForegroundColor Cyan
Write-Host "  ✓ MIGRACIÓN COMPLETADA" -ForegroundColor Green
Write-Host "=================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Próximos pasos:" -ForegroundColor Yellow
Write-Host "1. Reiniciar el backend API" -ForegroundColor White
Write-Host "2. Refrescar el navegador (Ctrl+F5)" -ForegroundColor White
Write-Host "3. Probar el filtro de categorías en Tomar Pedido" -ForegroundColor White
Write-Host ""

# LimpiarPassword de memoria
$PlainPassword = $null
[System.GC]::Collect()
