# ARQUITECTURA MULTI-TENANT - AISLAMIENTO DE DATOS

## 🔒 CONCEPTO CRÍTICO

**SimpleRestoX es un sistema SaaS Multi-Tenant** donde múltiples bares/restaurantes comparten la misma instancia de la aplicación, pero **CADA UNO TIENE SUS DATOS COMPLETAMENTE AISLADOS**.

### Identificadores Obligatorios

```sql
-- TODA tabla debe tener:
id_empresa INT NOT NULL
id_sucursal INT NOT NULL
```

### Regla de Oro

> **NUNCA realizar una consulta, inserción, actualización o eliminación sin filtrar por `id_empresa` y `id_sucursal`**

---

## 🏗️ CAPAS DE SEGURIDAD

### 1. JWT Token (Autenticación)

Cada usuario autenticado recibe un JWT con los siguientes claims:

```json
{
  "sub": "5",                    // ID del usuario
  "IdEmpresa": "1",              // ← CRÍTICO
  "IdSucursal": "1",             // ← CRÍTICO
  "Rol": "Mozo",
  "NombreCompleto": "Juan Pérez",
  "exp": 1728000000
}
```

**Código de generación (AuthService.cs):**

```csharp
var claims = new[]
{
    new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
    new Claim("IdEmpresa", usuario.IdEmpresa.ToString()),      // ← OBLIGATORIO
    new Claim("IdSucursal", usuario.IdSucursal.ToString()),    // ← OBLIGATORIO
    new Claim("Rol", usuario.Rol),
    new Claim("NombreCompleto", usuario.NombreCompleto)
};
```

---

### 2. Middleware de Tenant (TenantMiddleware.cs)

**Ubicación:** `backend/SimpleResto.API/Middleware/TenantMiddleware.cs`

El middleware intercepta **TODAS** las requests autenticadas y:

1. **Extrae** `IdEmpresa` e `IdSucursal` del JWT
2. **Valida** que existan (si no, rechaza con 401)
3. **Inyecta** en `HttpContext.Items` para acceso rápido

```csharp
public async Task InvokeAsync(HttpContext context)
{
    if (context.User.Identity?.IsAuthenticated == true)
    {
        var empresaId = context.User.FindFirst("IdEmpresa")?.Value;
        var sucursalId = context.User.FindFirst("IdSucursal")?.Value;

        // 🔒 VALIDACIÓN CRÍTICA
        if (string.IsNullOrEmpty(empresaId) || string.IsNullOrEmpty(sucursalId))
        {
            _logger.LogWarning("❌ Request sin información de tenant");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Token inválido: falta información de empresa/sucursal"
            });
            return;
        }

        // Inyectar en contexto
        context.Items["IdEmpresa"] = int.Parse(empresaId);
        context.Items["IdSucursal"] = int.Parse(sucursalId);
    }

    await _next(context);
}
```

**Extension methods para acceso:**

```csharp
public static int GetEmpresaId(this HttpContext context)
{
    return context.Items.ContainsKey("IdEmpresa")
        ? (int)context.Items["IdEmpresa"]!
        : 0;
}

public static int GetSucursalId(this HttpContext context)
{
    return context.Items.ContainsKey("IdSucursal")
        ? (int)context.Items["IdSucursal"]!
        : 0;
}
```

---

### 3. Controllers (Extracción de Tenant)

**Patrón OBLIGATORIO en TODOS los endpoints:**

```csharp
[HttpPatch("{idMesa}/estado")]
public async Task<IActionResult> ActualizarEstado(
    int idMesa, 
    [FromBody] ActualizarEstadoMesaRequest request)
{
    try
    {
        // 🔒 SIEMPRE extraer del contexto
        var idEmpresa = HttpContext.GetEmpresaId();
        var idSucursal = HttpContext.GetSucursalId();

        // 🔒 SIEMPRE pasar a los servicios/DAL
        await _mesasService.ActualizarEstado(
            idMesa, 
            request.Estado, 
            request.IdComanda, 
            idEmpresa,     // ← OBLIGATORIO
            idSucursal     // ← OBLIGATORIO
        );

        return Ok(new { mensaje = "Estado actualizado exitosamente" });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error al actualizar estado de mesa {IdMesa}", idMesa);
        return StatusCode(500, new { error = "Error al actualizar estado" });
    }
}
```

---

### 4. Services (Propagación de Tenant)

**Patrón OBLIGATORIO:**

```csharp
public interface IMesasService
{
    Task<List<MesaDTO>> GetMesasBySalon(
        int idSalon, 
        int idEmpresa,    // ← OBLIGATORIO
        int idSucursal    // ← OBLIGATORIO
    );

    Task ActualizarEstado(
        int idMesa, 
        int estado, 
        int? idComanda, 
        int idEmpresa,    // ← OBLIGATORIO
        int idSucursal    // ← OBLIGATORIO
    );
}

public class MesasService : IMesasService
{
    public async Task ActualizarEstado(
        int idMesa, 
        int estado, 
        int? idComanda, 
        int idEmpresa, 
        int idSucursal)
    {
        _logger.LogInformation(
            "🔄 Actualizando estado de mesa {IdMesa} - Empresa: {Empresa}, Sucursal: {Sucursal}", 
            idMesa, idEmpresa, idSucursal
        );

        // 🔒 PASAR A LA CAPA DAL
        await _mesasDAL.UpdateEstado(
            idMesa, 
            estado, 
            idComanda, 
            idEmpresa,    // ← PROPAGACIÓN
            idSucursal    // ← PROPAGACIÓN
        );
    }
}
```

---

### 5. DAL - Data Access Layer (Filtros SQL)

**Patrón OBLIGATORIO en TODAS las queries:**

#### ✅ CONSULTAS (SELECT)

```csharp
public async Task<List<Mesa>> GetByIdSalon(
    int idSalon, 
    int idEmpresa, 
    int idSucursal)
{
    var query = @"
        SELECT m.ID_MESA, m.NUMERO_MESA, m.DESCRIPCION_MESA, 
               c.CANT_PERSONAS, c.ESTADO, c.ID as IdComanda
        FROM MESAS m
        LEFT JOIN COMANDA c ON m.ID_MESA = c.ID_MESA 
            AND m.id_empresa = c.ID_EMPRESA      -- ← JOIN multi-tenant
            AND m.id_sucursal = c.ID_SUCURSAL    -- ← JOIN multi-tenant
            AND c.ESTADO IN (0, 1, 2)
        WHERE m.ID_SALON = @IdSalon 
          AND m.id_empresa = @IdEmpresa          -- ← FILTRO OBLIGATORIO
          AND m.id_sucursal = @IdSucursal        -- ← FILTRO OBLIGATORIO
          AND m.ESTADO = 1
        ORDER BY m.NUMERO_MESA";

    using var command = new SqlCommand(query, connection);
    command.Parameters.AddWithValue("@IdSalon", idSalon);
    command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
    command.Parameters.AddWithValue("@IdSucursal", idSucursal);

    // ...
}
```

#### ✅ ACTUALIZACIONES (UPDATE)

```csharp
public async Task UpdateEstado(
    int idMesa, 
    int estado, 
    int? idComanda, 
    int idEmpresa, 
    int idSucursal)
{
    // Ejemplo: Cerrar comanda al cerrar mesa
    var closeQuery = @"
        UPDATE COMANDA 
        SET ESTADO = 2,
            FECHA_CIERRE = GETDATE()
        WHERE ID = @IdComanda 
          AND id_empresa = @IdEmpresa      -- ← FILTRO OBLIGATORIO
          AND id_sucursal = @IdSucursal    -- ← FILTRO OBLIGATORIO";

    using var cmd = new SqlCommand(closeQuery, connection);
    cmd.Parameters.AddWithValue("@IdComanda", idComanda.Value);
    cmd.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
    cmd.Parameters.AddWithValue("@IdSucursal", idSucursal);

    var affectedRows = await cmd.ExecuteNonQueryAsync();
    
    if (affectedRows == 0)
    {
        throw new Exception($"No se pudo actualizar la comanda {idComanda}");
    }
}
```

#### ✅ INSERCIONES (INSERT)

```csharp
public async Task<int> Insert(Mesa mesa)
{
    var query = @"
        INSERT INTO MESAS (
            id_empresa,          -- ← OBLIGATORIO
            id_sucursal,         -- ← OBLIGATORIO
            ID_SALON, 
            NUMERO_MESA, 
            DESCRIPCION_MESA,
            CANT_SILLAS,
            POSICION,
            FORMA,
            ESTADO
        )
        VALUES (
            @IdEmpresa,          -- ← VALOR DEL TENANT
            @IdSucursal,         -- ← VALOR DEL TENANT
            @IdSalon, 
            @NumeroMesa, 
            @DescripcionMesa,
            @CantSillas,
            @Posicion,
            @Forma,
            1
        );
        SELECT CAST(SCOPE_IDENTITY() AS INT)";

    using var command = new SqlCommand(query, connection);
    command.Parameters.AddWithValue("@IdEmpresa", mesa.IdEmpresa);
    command.Parameters.AddWithValue("@IdSucursal", mesa.IdSucursal);
    command.Parameters.AddWithValue("@IdSalon", mesa.IdSalon);
    // ...

    return (int)(await command.ExecuteScalarAsync())!;
}
```

#### ✅ ELIMINACIONES (DELETE)

```csharp
public async Task Delete(int idMesa, int idEmpresa, int idSucursal)
{
    var query = @"
        UPDATE MESAS 
        SET ESTADO = -1
        WHERE ID_MESA = @IdMesa 
          AND id_empresa = @IdEmpresa      -- ← FILTRO OBLIGATORIO
          AND id_sucursal = @IdSucursal    -- ← FILTRO OBLIGATORIO";

    using var command = new SqlCommand(query, connection);
    command.Parameters.AddWithValue("@IdMesa", idMesa);
    command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
    command.Parameters.AddWithValue("@IdSucursal", idSucursal);

    await command.ExecuteNonQueryAsync();
}
```

---

## 📋 CHECKLIST DE VALIDACIÓN

Antes de hacer **cualquier** operación en base de datos, verificar:

- [ ] ¿El método recibe `idEmpresa` e `idSucursal` como parámetros?
- [ ] ¿La query SQL incluye `WHERE ... AND id_empresa = @IdEmpresa AND id_sucursal = @IdSucursal`?
- [ ] ¿Los JOINs incluyen filtros por `id_empresa` e `id_sucursal`?
- [ ] ¿Los INSERTs incluyen columnas `id_empresa` e `id_sucursal`?
- [ ] ¿Se propagan los valores desde Controller → Service → DAL?
- [ ] ¿Se loggea la operación con empresa y sucursal para auditoría?

---

## ❌ ANTIPATRONES - NUNCA HACER ESTO

### ❌ Query sin filtro de tenant

```csharp
// MAL - Trae datos de TODAS las empresas
var query = "SELECT * FROM MESAS WHERE ID_MESA = @IdMesa";
```

### ❌ Olvidar filtro en JOINs

```csharp
// MAL - El JOIN puede traer datos de otra empresa
var query = @"
    SELECT m.*, c.*
    FROM MESAS m
    LEFT JOIN COMANDA c ON m.ID_MESA = c.ID_MESA  -- ❌ FALTA FILTRO
    WHERE m.id_empresa = @IdEmpresa";
```

### ❌ No propagar idEmpresa/idSucursal

```csharp
// MAL - Service no recibe tenant
public interface IMesasService
{
    Task<Mesa> GetById(int idMesa);  // ❌ FALTA idEmpresa, idSucursal
}
```

### ❌ Hardcodear valores

```csharp
// MAL - Nunca asumir empresa/sucursal
var idEmpresa = 1;  // ❌ HARDCODED
```

---

## 🔍 EJEMPLOS COMPLETOS

### Ejemplo 1: Cerrar Mesa (Implementado)

```csharp
// ===== CONTROLLER =====
[HttpPatch("{idMesa}/estado")]
public async Task<IActionResult> ActualizarEstado(
    int idMesa, 
    [FromBody] ActualizarEstadoMesaRequest request)
{
    var idEmpresa = HttpContext.GetEmpresaId();      // ✅ Extraer
    var idSucursal = HttpContext.GetSucursalId();    // ✅ Extraer

    await _mesasService.ActualizarEstado(
        idMesa, 
        request.Estado, 
        request.IdComanda, 
        idEmpresa,     // ✅ Propagar
        idSucursal     // ✅ Propagar
    );

    return Ok(new { mensaje = "Estado actualizado" });
}

// ===== SERVICE =====
public async Task ActualizarEstado(
    int idMesa, 
    int estado, 
    int? idComanda, 
    int idEmpresa,     // ✅ Recibir
    int idSucursal)    // ✅ Recibir
{
    await _mesasDAL.UpdateEstado(
        idMesa, 
        estado, 
        idComanda, 
        idEmpresa,     // ✅ Propagar
        idSucursal     // ✅ Propagar
    );
}

// ===== DAL =====
public async Task UpdateEstado(
    int idMesa, 
    int estado, 
    int? idComanda, 
    int idEmpresa,     // ✅ Recibir
    int idSucursal)    // ✅ Recibir
{
    if (estado == 2) // Cerrar mesa
    {
        var query = @"
            UPDATE COMANDA 
            SET ESTADO = 2
            WHERE ID = @IdComanda 
              AND id_empresa = @IdEmpresa      // ✅ Filtrar
              AND id_sucursal = @IdSucursal";  // ✅ Filtrar

        command.Parameters.AddWithValue("@IdComanda", idComanda);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
    }
}
```

---

### Ejemplo 2: Cambio de Mesa

```csharp
public async Task CambioMesa(
    int idComanda, 
    int idMesaLiberar, 
    int idMesaOcupar, 
    int idEmpresa,     // ✅ Recibir tenant
    int idSucursal)
{
    // 1. Verificar que la comanda pertenece al tenant
    var verifyQuery = @"
        SELECT ID_MESA 
        FROM COMANDA 
        WHERE ID = @IdComanda 
          AND id_empresa = @IdEmpresa      // ✅ Validar tenant
          AND id_sucursal = @IdSucursal";

    // 2. Actualizar comanda
    var updateQuery = @"
        UPDATE COMANDA 
        SET ID_MESA = @IdMesaOcupar 
        WHERE ID = @IdComanda 
          AND id_empresa = @IdEmpresa      // ✅ Filtrar tenant
          AND id_sucursal = @IdSucursal";
}
```

---

## 🎯 VENTAJAS DEL AISLAMIENTO MULTI-TENANT

### 1. **Seguridad**
- Bar A **NUNCA** puede ver/modificar datos del Bar B
- Protección a nivel de base de datos (no solo UI)

### 2. **Escalabilidad**
- Un solo servidor atiende a N bares/restaurantes
- Reducción de costos de infraestructura

### 3. **Mantenimiento**
- Una sola versión de código para todos los clientes
- Actualizaciones centralizadas

### 4. **Auditoría**
- Todas las operaciones quedan loggeadas con empresa/sucursal
- Trazabilidad completa

---

## 🚨 CONSECUENCIAS DE NO RESPETAR MULTI-TENANT

### Escenario Catastrófico

```csharp
// ❌ CÓDIGO PELIGROSO
var query = @"
    UPDATE COMANDA 
    SET ESTADO = 2 
    WHERE ID = @IdComanda";  // ❌ SIN FILTRO DE TENANT

// Si Bar A cierra su mesa, podría cerrar
// la comanda del Bar B si tienen el mismo ID
```

### Resultado
- ✅ Bar A (empresa 1): Comanda #5 cerrada correctamente
- ❌ Bar B (empresa 2): Comanda #5 cerrada **POR ERROR**
- ❌ Bar C (empresa 3): Comanda #5 cerrada **POR ERROR**

**Impacto:** Pérdida de datos, facturación incorrecta, caos operativo.

---

## 📊 ESTRUCTURA DE BASE DE DATOS

### Tablas Multi-Tenant

**TODAS** las tablas tienen estos campos:

```sql
CREATE TABLE MESAS (
    ID_MESA INT IDENTITY(1,1) PRIMARY KEY,
    id_empresa INT NOT NULL,           -- ← OBLIGATORIO
    id_sucursal INT NOT NULL,          -- ← OBLIGATORIO
    NUMERO_MESA INT NOT NULL,
    DESCRIPCION_MESA VARCHAR(50),
    -- ... más columnas
    
    -- Índice compuesto para performance
    INDEX IX_MESAS_TENANT (id_empresa, id_sucursal, ID_MESA)
);

CREATE TABLE COMANDA (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    id_empresa INT NOT NULL,           -- ← OBLIGATORIO
    id_sucursal INT NOT NULL,          -- ← OBLIGATORIO
    ID_MESA INT NOT NULL,
    ESTADO INT NOT NULL,
    -- ... más columnas
    
    INDEX IX_COMANDA_TENANT (id_empresa, id_sucursal, ID)
);

CREATE TABLE PRODUCTOS (
    ID_PRODUCTO INT IDENTITY(1,1) PRIMARY KEY,
    id_empresa INT NOT NULL,           -- ← OBLIGATORIO (compartido por sucursales)
    CODIGO VARCHAR(20),
    NOMBRE VARCHAR(100),
    -- ...
);
```

### Relaciones Multi-Tenant

```sql
-- JOIN entre MESAS y COMANDA
SELECT m.*, c.*
FROM MESAS m
INNER JOIN COMANDA c 
    ON m.ID_MESA = c.ID_MESA 
    AND m.id_empresa = c.id_empresa      -- ← IMPORTANTE
    AND m.id_sucursal = c.id_sucursal    -- ← IMPORTANTE
WHERE m.id_empresa = @IdEmpresa
  AND m.id_sucursal = @IdSucursal;
```

---

## 🔐 LOGIN MULTI-TENANT

### Flujo de Autenticación

```
1. Usuario accede al sistema
2. Dropdown muestra lista de empresas/bares disponibles
3. Usuario selecciona "Bar Los Robles" (id_empresa=5, id_sucursal=1)
4. Ingresa usuario/contraseña
5. Backend valida credenciales
6. Backend genera JWT con IdEmpresa=5, IdSucursal=1
7. Frontend guarda token
8. Todas las requests incluyen token
9. Middleware extrae IdEmpresa/IdSucursal automáticamente
```

---

## 📝 RESUMEN EJECUTIVO

### Reglas de Oro

1. **JWT DEBE contener `IdEmpresa` e `IdSucursal`**
2. **Controllers DEBEN extraer tenant con `HttpContext.GetEmpresaId()/GetSucursalId()`**
3. **Services DEBEN recibir `idEmpresa` e `idSucursal` como parámetros**
4. **DAL DEBE filtrar TODAS las queries por tenant**
5. **JOINs DEBEN incluir filtros de tenant en la condición ON**
6. **Logging DEBE incluir empresa/sucursal para auditoría**

### Responsabilidades por Capa

| Capa | Responsabilidad Multi-Tenant |
|------|------------------------------|
| **Middleware** | Validar token y extraer tenant del JWT |
| **Controller** | Obtener tenant del contexto y pasar a servicios |
| **Service** | Recibir y propagar tenant a la DAL |
| **DAL** | Aplicar filtros SQL por tenant en TODAS las queries |

---

## ✅ VALIDACIÓN IMPLEMENTACIÓN ACTUAL

He verificado que **SimpleRestoX CUMPLE CORRECTAMENTE** con multi-tenant:

✅ `TenantMiddleware.cs` - Extrae y valida tenant  
✅ `MesasController.cs` - Extrae tenant de contexto  
✅ `MesasService.cs` - Recibe y propaga tenant  
✅ `MesasDAL.cs` - Filtra queries por tenant  
✅ **Funcionalidad "Cerrar Mesa"** respeta multi-tenant

---

## 🎓 CAPACITACIÓN DEL EQUIPO

Todo desarrollador que trabaje en SimpleRestoX debe:

1. Leer este documento
2. Entender el concepto de multi-tenant
3. Seguir los patrones establecidos
4. NUNCA omitir filtros de tenant
5. Hacer code review enfocado en seguridad multi-tenant

---

**Fecha de documento:** Febrero 2026  
**Autor:** Sistema SimpleRestoX  
**Nivel de criticidad:** 🔴 CRÍTICO - SEGURIDAD
