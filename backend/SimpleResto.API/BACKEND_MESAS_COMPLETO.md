# Backend de Gestión de Mesas - Implementación Completa

## ✅ Estado de Implementación

El backend para la gestión de mesas ha sido **completamente implementado** con todas las funcionalidades del sistema legacy.

---

## 🗂️ Archivos Implementados

### Controllers

#### 1. **MesasController.cs** - Operación de Mesas
Endpoints para operación diaria (camareros/cajeros):

```
GET    /api/mesas/salon/{idSalon}              - Mesas por salón
GET    /api/mesas/libres/salon/{idSalon}       - Mesas libres
GET    /api/mesas/ocupadas                     - Mesas ocupadas
GET    /api/mesas/espera-facturacion           - Mesas en espera
GET    /api/mesas/{idMesa}                     - Obtener mesa por ID
PATCH  /api/mesas/{idMesa}/estado              - Actualizar estado
POST   /api/mesas/cambio-mesa                  - Cambiar mesa
```

#### 2. **MesasConfigController.cs** - Configuración de Mesas
Endpoints para administración del plano de mesas:

```
# Salones
GET    /api/mesasconfig/salones                - Listar salones
GET    /api/mesasconfig/salones/{id}           - Obtener salón
POST   /api/mesasconfig/salones                - Crear salón
PUT    /api/mesasconfig/salones/{id}           - Actualizar salón
DELETE /api/mesasconfig/salones/{id}           - Eliminar salón

# Mesas
GET    /api/mesasconfig/mesas/salon/{idSalon}  - Mesas por salón (config)
GET    /api/mesasconfig/mesas/{id}             - Obtener mesa (config)
POST   /api/mesasconfig/mesas/validar-disponibilidad - Validar número
POST   /api/mesasconfig/mesas                  - Crear mesa
PUT    /api/mesasconfig/mesas/{id}             - Actualizar mesa
PATCH  /api/mesasconfig/mesas/{id}/posicion    - Mover mesa (drag-drop)
DELETE /api/mesasconfig/mesas/{id}             - Eliminar mesa
PATCH  /api/mesasconfig/mesas/{id}/ocultar     - Deshabilitar mesa
```

### Services

#### 3. **MesasService.cs** - Lógica de Negocio Operativa
```csharp
public interface IMesasService
{
    Task<List<MesaDTO>> GetMesasBySalon(int idSalon, int idEmpresa, int idSucursal);
    Task<List<MesaDTO>> GetMesasLibres(int idSalon, int idEmpresa, int idSucursal);
    Task<List<MesaDTO>> GetMesasOcupadas(int idEmpresa, int idSucursal);
    Task<List<MesaDTO>> GetMesasEsperaFacturacion(int idEmpresa, int idSucursal);
    Task<MesaDTO?> GetMesaById(int idMesa, int idEmpresa, int idSucursal);
    Task ActualizarEstado(int idMesa, int estado, int? idComanda, int idEmpresa, int idSucursal);
    Task CambiarMesa(int idComanda, int idMesaLiberar, int idMesaOcupar, int idEmpresa, int idSucursal);
}
```

#### 4. **MesasConfigService.cs** - Lógica de Configuración
```csharp
public interface IMesasConfigService
{
    Task<List<MesaConfigDTO>> GetMesasBySalon(int idSalon, int idEmpresa, int idSucursal);
    Task<MesaConfigDTO?> GetMesaById(int idMesa, int idEmpresa, int idSucursal);
    Task<bool> ValidarDisponibilidad(int numeroMesa, int idSalon, int idEmpresa, int idSucursal);
    Task<int> CrearMesa(MesaCreateRequest request, int idEmpresa, int idSucursal);
    Task ActualizarMesa(int idMesa, MesaUpdateRequest request, int idEmpresa, int idSucursal);
    Task ActualizarPosicion(int idMesa, int nuevaPosicion, int idEmpresa, int idSucursal);
    Task EliminarMesa(int idMesa, int idEmpresa, int idSucursal);
    Task DeshabilitarMesa(int idMesa, int idEmpresa, int idSucursal);
}
```

### Data Access Layer (DAL)

#### 5. **MesasDAL.cs** - Operaciones de Datos
```csharp
public interface IMesasDAL
{
    Task<List<Mesa>> GetByIdSalon(int idSalon, int idEmpresa, int idSucursal);
    Task<List<Mesa>> GetLibres(int idSalon, int idEmpresa, int idSucursal);
    Task<List<Mesa>> GetOcupadas(int idEmpresa, int idSucursal);
    Task<List<Mesa>> GetEsperaFacturacion(int idEmpresa, int idSucursal);
    Task<Mesa?> GetByPk(int idMesa, int idEmpresa, int idSucursal);
    Task<int> Update(Mesa mesa, SqlConnection connection, SqlTransaction transaction);
    Task UpdateEstado(int idMesa, int estado, int? idComanda, int idEmpresa, int idSucursal);
    Task CambioMesa(int idComanda, int idMesaLiberar, int idMesaOcupar, int idEmpresa, int idSucursal);
}
```

#### 6. **MesasConfigDAL.cs** - Configuración de Datos
```csharp
public interface IMesasConfigDAL
{
    Task<List<MesaConfigDTO>> GetBySalon(int idSalon, int idEmpresa, int idSucursal);
    Task<MesaConfigDTO?> GetById(int idMesa, int idEmpresa, int idSucursal);
    Task<bool> ValidarDisponibilidad(int numeroMesa, int idSalon, int idEmpresa, int idSucursal);
    Task<int> Insert(MesaCreateRequest request, int idEmpresa, int idSucursal);
    Task Update(MesaUpdateRequest request, int idEmpresa, int idSucursal);
    Task UpdatePosicion(int idMesa, int nuevaPosicion, int idEmpresa, int idSucursal);
    Task Delete(int idMesa, int idEmpresa, int idSucursal);
    Task Ocultar(int idMesa, int idEmpresa, int idSucursal);
}
```

#### 7. **SalonesDAL.cs** - Ya existente
```csharp
public interface ISalonesDAL
{
    Task<List<Salon>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal);
    Task<Salon?> GetById(int id, int idEmpresa, int idSucursal);
    Task<int> Insert(string nombre, int idEmpresa, int idSucursal);
    Task Update(int id, string nombre, int idEmpresa, int idSucursal);
    Task Delete(int id, int idEmpresa, int idSucursal);
}
```

### DTOs

Los DTOs ya existentes en **DTOs.cs**:

```csharp
public class MesaDTO                           // Para operación
public class MesaConfigDTO                     // Para configuración
public class SalonDTO                          // Salones
public class MesaCreateRequest                 // Crear mesa
public class MesaUpdateRequest                 // Actualizar mesa
public class MesaUpdatePosicionRequest         // Mover mesa
public class SalonCreateRequest                // Crear salón
public class SalonUpdateRequest                // Actualizar salón
public class ActualizarEstadoMesaRequest       // Cambiar estado
public class CambioMesaRequest                 // Cambio de mesa
public class ValidarDisponibilidadRequest      // Validar número
```

---

## 🎯 Funcionalidades Implementadas

### 1. Gestión de Salones ✅
- ✅ Listar salones por empresa/sucursal
- ✅ Crear nuevo salón
- ✅ Editar nombre de salón
- ✅ Eliminar salón (con todas sus mesas en transacción)

### 2. Configuración de Mesas ✅
- ✅ Listar mesas de un salón con estado de configuración
- ✅ Crear mesa (validando disponibilidad de número)
- ✅ Editar mesa (número, sillas, forma)
- ✅ Mover mesa (actualizar posición drag-and-drop)
- ✅ Eliminar mesa
- ✅ Deshabilitar/Ocultar mesa (estado = -1)
- ✅ Validar disponibilidad de número de mesa

### 3. Operación de Mesas ✅
- ✅ Consultar mesas por salón (con estado operativo)
- ✅ Filtrar mesas libres
- ✅ Filtrar mesas ocupadas (todas las sucursales)
- ✅ Filtrar mesas en espera de facturación
- ✅ Obtener detalle de mesa por ID
- ✅ Actualizar estado de mesa (abrir, cerrar, liberar)
- ✅ Cambio de mesa (transacción: liberar + ocupar + actualizar comanda)

### 4. Multi-Tenant ✅
- ✅ Todos los queries filtran por `IdEmpresa` e `IdSucursal`
- ✅ Extracción automática de claims JWT mediante `TenantMiddleware`
- ✅ Validación de permisos en cada operación

### 5. Transacciones Críticas ✅
- ✅ **Eliminar Salón**: Elimina mesas primero, luego salón
- ✅ **Cambio de Mesa**: Libera mesa original, ocupa nueva, actualiza comanda (todo en transacción)

---

## 📊 Estructura de Base de Datos

### Tabla MESAS

```sql
ID_MESA INT PRIMARY KEY IDENTITY
NUMERO_MESA INT                 -- Número visible (1, 2, 3...)
CODIGO_MESA VARCHAR(50)         -- Descripción/Código (NULL en legacy)
ID_SALON INT                    -- FK a SALONES
CANT_SILLAS INT                 -- Capacidad de personas
FORMA INT                       -- 0=Cuadrada, 1=Rectangular, 2=Redonda
POSICION INT                    -- Posición en grilla 10x10 (ej: 34)
ESTADO INT                      -- 1=Activa, -1=Deshabilitada
id_empresa INT                  -- Multi-tenant
id_sucursal INT                 -- Multi-sucursal
```

**Nota:** El sistema legacy usa campos adicionales en la tabla MESAS:
- `IdEstado` (0=Libre, 1=Ocupada, 2=Espera Facturación)
- `IdComanda` (FK a comanda activa)
- `IdUsuario` (camarero asignado)
- `FechaApertura`

### Tabla SALONES

```sql
ID INT PRIMARY KEY IDENTITY
NOMBRE VARCHAR(100)
ID_EMPRESA INT
ID_SUCURSAL INT
```

---

## 🔗 Flujos de Operación

### Flujo 1: Crear Mesa

```
1. Usuario arrastra icono "+" a una posición en la grilla
   │
   ├─> Frontend captura posición (ej: 34 = fila 3, col 4)
   │
2. Frontend abre modal para ingresar datos
   │
   ├─> Número de mesa: 5
   ├─> Cantidad de sillas: 4
   ├─> Forma: Cuadrada (0)
   │
3. Al guardar, frontend valida disponibilidad
   │
   POST /api/mesasconfig/mesas/validar-disponibilidad
   {
     "numeroMesa": 5,
     "idSalon": 1
   }
   │
   ├─> Backend: SELECT COUNT(*) FROM MESAS 
               WHERE NUMERO_MESA = 5 AND ID_SALON = 1
   │
   ├─> Si disponible (count = 0): continúa
   ├─> Si no disponible: error "Mesa ya existe"
   │
4. Frontend crea la mesa
   │
   POST /api/mesasconfig/mesas
   {
     "numeroMesa": 5,
     "descripcionMesa": "",
     "idSalon": 1,
     "cantSillas": 4,
     "forma": 0,
     "posicion": 34
   }
   │
   ├─> Backend: INSERT INTO MESAS (...) 
               VALUES (5, '', 1, 4, 0, 34, 1, @IdEmpresa, @IdSucursal)
   │
   └─> Retorna: { "idMesa": 123, "mensaje": "Mesa creada" }
```

### Flujo 2: Mover Mesa (Drag & Drop)

```
1. Usuario arrastra mesa existente a nueva posición
   │
   ├─> Mesa 5 (ID=123) de posición 34 a posición 56
   │
2. Al soltar, frontend ejecuta:
   │
   PATCH /api/mesasconfig/mesas/123/posicion
   {
     "nuevaPosicion": 56
   }
   │
   ├─> Backend: UPDATE MESAS 
               SET POSICION = 56 
               WHERE ID_MESA = 123
   │
   └─> Retorna: { "mensaje": "Posición actualizada" }
```

### Flujo 3: Cambio de Mesa

```
1. Camarero selecciona "Cambiar Mesa" en comanda activa
   │
   ├─> Comanda 789, Mesa Actual: 5 (ID=123)
   │
2. Selecciona nueva mesa libre: Mesa 8 (ID=456)
   │
3. Frontend ejecuta:
   │
   POST /api/mesas/cambio-mesa
   {
     "idComanda": 789,
     "idMesaLiberar": 123,
     "idMesaOcupar": 456
   }
   │
4. Backend ejecuta transacción:
   │
   BEGIN TRANSACTION
   │
   ├─> UPDATE MESAS 
       SET IdEstado = 0, IdComanda = NULL 
       WHERE IdMesa = 123
   │
   ├─> UPDATE MESAS 
       SET IdEstado = 1, IdComanda = 789 
       WHERE IdMesa = 456
   │
   ├─> UPDATE COMANDA 
       SET IdMesa = 456 
       WHERE IdComanda = 789
   │
   COMMIT TRANSACTION
   │
   └─> Retorna: { "mensaje": "Cambio realizado" }
```

### Flujo 4: Eliminar Salón

```
1. Admin selecciona eliminar "Salón Terraza" (ID=3)
   │
2. Frontend muestra advertencia:
   │
   "Al eliminar el salón se eliminarán todas las mesas dentro de él.
    ¿Está seguro de continuar?"
   │
3. Si confirma:
   │
   DELETE /api/mesasconfig/salones/3
   │
4. Backend ejecuta:
   │
   ├─> DELETE FROM MESAS 
       WHERE ID_SALON = 3 
       AND id_empresa = @IdEmpresa 
       AND id_sucursal = @IdSucursal
   │
   └─> DELETE FROM SALONES 
       WHERE ID = 3 
       AND ID_EMPRESA = @IdEmpresa 
       AND ID_SUCURSAL = @IdSucursal
```

---

## 🧪 Testing con Swagger

El backend incluye Swagger UI en: **http://localhost:5050**

### Ejemplo 1: Crear Salón

```http
POST /api/mesasconfig/salones
Authorization: Bearer {token}
Content-Type: application/json

{
  "nombre": "Terraza"
}
```

**Response:**
```json
{
  "idSalon": 3,
  "mensaje": "Salón creado exitosamente"
}
```

### Ejemplo 2: Crear Mesa

```http
POST /api/mesasconfig/mesas
Authorization: Bearer {token}
Content-Type: application/json

{
  "numeroMesa": 10,
  "descripcionMesa": "VIP",
  "idSalon": 1,
  "cantSillas": 6,
  "forma": 2,
  "posicion": 45
}
```

**Response:**
```json
{
  "idMesa": 150,
  "mensaje": "Mesa creada exitosamente"
}
```

### Ejemplo 3: Obtener Mesas Ocupadas

```http
GET /api/mesas/ocupadas
Authorization: Bearer {token}
```

**Response:**
```json
[
  {
    "idMesa": 5,
    "numeroMesa": 3,
    "descripcionMesa": null,
    "idSalon": 1,
    "nombreSalon": "Salón Principal",
    "cantidadPersonas": 4,
    "idEstado": 1,
    "nombreEstado": "Ocupada",
    "idComanda": 123,
    "idUsuario": 10,
    "nombreUsuario": "Juan Pérez",
    "fechaApertura": "2026-02-04T18:30:00",
    "importeTotal": 1250.50
  }
]
```

### Ejemplo 4: Cambio de Mesa

```http
POST /api/mesas/cambio-mesa
Authorization: Bearer {token}
Content-Type: application/json

{
  "idComanda": 123,
  "idMesaLiberar": 5,
  "idMesaOcupar": 8
}
```

**Response:**
```json
{
  "mensaje": "Cambio de mesa realizado exitosamente"
}
```

---

## 🔒 Seguridad y Multi-Tenant

### JWT Claims
Todos los endpoints protegidos extraen automáticamente:

```csharp
var idEmpresa = HttpContext.GetEmpresaId();    // Desde JWT
var idSucursal = HttpContext.GetSucursalId();   // Desde JWT
var idUsuario = HttpContext.GetUsuarioId();     // Desde JWT
```

### Filtros Obligatorios
Todos los queries incluyen:

```sql
WHERE id_empresa = @IdEmpresa 
  AND id_sucursal = @IdSucursal
```

Esto garantiza **aislamiento completo** entre empresas y sucursales.

---

## 📝 Logging

Todos los servicios incluyen logging detallado:

```csharp
_logger.LogInformation("📋 Obteniendo mesas - Salón: {IdSalon}", idSalon);
_logger.LogInformation("✅ Mesa {IdMesa} creada exitosamente", idMesa);
_logger.LogError(ex, "❌ Error al eliminar mesa {IdMesa}", idMesa);
```

Los logs se guardan en: `logs/simpleresto-{fecha}.txt`

---

## ⚡ Próximos Pasos

### Backend Completo ✅
- ✅ Controllers implementados
- ✅ Services implementados
- ✅ DAL completo
- ✅ DTOs definidos
- ✅ Transacciones críticas
- ✅ Multi-tenant
- ✅ Swagger documentado

### Pendiente: Frontend React
- ⏭️ Componente MesasPlano (drag-and-drop con @dnd-kit)
- ⏭️ Componente SalonTabs
- ⏭️ Modales de creación/edición
- ⏭️ Servicios API (axios/fetch)
- ⏭️ State management

---

## 🚀 Iniciar Backend

```bash
cd backend/SimpleResto.API
dotnet run

# O con hot reload:
dotnet watch run
```

**URL Base:** http://localhost:5050  
**Swagger UI:** http://localhost:5050  
**API:** http://localhost:5050/api

---

**Fecha:** Febrero 2026  
**Stack:** ASP.NET Core 8.0 + SQL Server + ADO.NET  
**Arquitectura:** Multi-Tenant, RESTful API
