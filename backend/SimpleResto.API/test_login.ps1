# Test Login Multi-Tenant
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Testing SimpleResto Login Multi-Tenant" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$baseUrl = "http://localhost:5000/api/auth"

# Test 1: Login inicial con admin
Write-Host "Test 1: Login inicial - usuario 'admin'" -ForegroundColor Yellow
$body1 = @{
    nombreUsuario = "admin"
    password = "admin"
} | ConvertTo-Json

try {
    $response1 = Invoke-RestMethod -Uri "$baseUrl/login-initial" -Method Post -Body $body1 -ContentType "application/json"
    Write-Host "✅ Login inicial exitoso!" -ForegroundColor Green
    Write-Host "Usuario: $($response1.nombreUsuario)" -ForegroundColor White
    Write-Host "Nombre: $($response1.nombreCompleto)" -ForegroundColor White
    Write-Host "Empresas disponibles: $($response1.empresasDisponibles.Count)" -ForegroundColor White
    
    foreach ($empresa in $response1.empresasDisponibles) {
        Write-Host "  - Empresa: $($empresa.nombreEmpresa) (ID: $($empresa.idEmpresa))" -ForegroundColor Gray
        foreach ($sucursal in $empresa.sucursales) {
            Write-Host "    * Sucursal: $($sucursal.nombreSucursal) (ID: $($sucursal.idSucursal))" -ForegroundColor DarkGray
        }
    }
    Write-Host ""
    
    # Test 2: Completar login con primera empresa/sucursal
    if ($response1.empresasDisponibles.Count -gt 0) {
        $empresa = $response1.empresasDisponibles[0]
        $sucursal = $empresa.sucursales[0]
        
        Write-Host "Test 2: Completar login - Empresa: $($empresa.nombreEmpresa), Sucursal: $($sucursal.nombreSucursal)" -ForegroundColor Yellow
        $body2 = @{
            idUsuario = $response1.idUsuario
            idEmpresa = $empresa.idEmpresa
            idSucursal = $sucursal.idSucursal
        } | ConvertTo-Json
        
        $response2 = Invoke-RestMethod -Uri "$baseUrl/login-complete" -Method Post -Body $body2 -ContentType "application/json"
        Write-Host "✅ Login completado!" -ForegroundColor Green
        Write-Host "Token generado (primeros 50 caracteres): $($response2.token.Substring(0, 50))..." -ForegroundColor White
        Write-Host "Usuario: $($response2.usuario.nombreUsuario)" -ForegroundColor White
        Write-Host "Empresa: $($response2.usuario.nombreEmpresa)" -ForegroundColor White
        Write-Host "Sucursal: $($response2.usuario.nombreSucursal)" -ForegroundColor White
        Write-Host ""
    }
    
} catch {
    Write-Host "❌ Error en login: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "Detalles: $responseBody" -ForegroundColor Red
    }
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Tests completados" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
