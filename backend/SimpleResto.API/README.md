# SimpleResto.API - Backend Multi-Tenant

## 🎯 Arquitectura

- **Framework**: ASP.NET Core 8.0 Web API
- **Autenticación**: JWT Bearer con multi-tenant (IdEmpresa, IdSucursal en claims)
- **Data Access**: ADO.NET directo (SIN ORM como Entity Framework o Dapper)
- **Logging**: Serilog (console + file rotating)
- **Documentación**: Swagger/OpenAPI

## 🏢 Multi-Tenant

**CRÍTICO**: Este sistema es multi-empresa y multi-sucursal. 

### Flujo de Autenticación
1. Usuario selecciona **Empresa** en el login
2. Ingresa usuario/contraseña
3. JWT contiene claims: `IdEmpresa`, `IdSucursal`, `IdUsuario`, `Role`
4. TenantMiddleware extrae y valida en **cada request**

### Validación en Todas las Capas
- ✅ **DAL**: Todos los queries filtran por `IdEmpresa` AND `IdSucursal`
- ✅ **Services**: Reciben parámetros de tenant desde controllers
- ✅ **Controllers**: Extraen tenant del `HttpContext` usando TenantMiddleware

```csharp
// Ejemplo en Controller
var idEmpresa = HttpContext.GetEmpresaId();
var idSucursal = HttpContext.GetSucursalId();
var idUsuario = HttpContext.GetUsuarioId();
```

## 📁 Estructura del Proyecto

```
SimpleResto.API/
├── Controllers/           # Endpoints REST
│   ├── AuthController.cs          # Login multi-tenant
│   ├── MesasController.cs         # Gestión de mesas
│   ├── ComandasController.cs      # Comandas (órdenes)
│   └── ProductosController.cs     # Catálogo de productos
│
├── Services/              # Lógica de negocio
│   ├── AuthService.cs             # Autenticación + JWT
│   ├── MesasService.cs            # Mesas
│   ├── ComandasService.cs         # Comandas con transacciones
│   └── ProductosService.cs        # Productos
│
├── DAL/                   # Acceso a datos (ADO.NET)
│   ├── EmpresasDAL.cs             # Empresas (tenant root)
│   ├── UsuariosDAL.cs             # Usuarios
│   ├── MesasDAL.cs                # Mesas
│   ├── ComandasDAL.cs             # Comandas
│   ├── DetalleComandasDAL.cs      # Detalles de comandas
│   ├── ProductosDAL.cs            # Productos
│   └── SalonesDAL.cs              # Salones (áreas del restaurante)
│
├── Entities/              # Modelos de dominio
│   ├── Empresa.cs
│   ├── Sucursal.cs
│   ├── Usuario.cs
│   ├── Mesa.cs
│   ├── Comanda.cs
│   ├── DetalleComanda.cs
│   ├── Producto.cs
│   └── Salon.cs
│
├── DTOs/                  # Data Transfer Objects
│   └── DTOs.cs                    # Todos los DTOs
│
├── Middleware/
│   └── TenantMiddleware.cs        # Validación multi-tenant
│
├── appsettings.json       # Configuración de producción
├── appsettings.Development.json   # Configuración de desarrollo
└── Program.cs             # Startup y middleware pipeline
```

## 🚀 Configuración Inicial

### 1. Configurar Connection String

Editar `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=TU_SERVIDOR;Database=SimpleRestoDB;User Id=sa;Password=TU_PASSWORD;TrustServerCertificate=True;"
  }
}
```

### 2. Configurar JWT Secret

Editar `appsettings.json`:

```json
{
  "Jwt": {
    "Key": "TU_SECRET_KEY_MINIMO_32_CARACTERES_SUPER_SECRETO",
    "Issuer": "SimpleRestoAPI",
    "Audience": "SimpleRestoFrontend",
    "ExpirationMinutes": 480
  }
}
```

**IMPORTANTE**: En producción, mover el `Jwt:Key` a variables de entorno o Azure Key Vault.

### 3. Verificar CORS

Si tu frontend está en otro puerto, ajustar `appsettings.json`:

```json
{
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:3000",
      "http://localhost:5173",
      "http://localhost:4200"
    ]
  }
}
```

## 🗄️ Base de Datos

### Tablas Requeridas

El sistema requiere las siguientes tablas (todas con `IdEmpresa` y `IdSucursal` excepto EMPRESA):

- `EMPRESA` (IdEmpresa, RazonSocial, NombreFantasia, CUIT, Activo, ...)
- `SUCURSALES` (IdSucursal, IdEmpresa, Nombre, ...)
- `USUARIOS` (IdUsuario, IdEmpresa, IdSucursal, NombreUsuario, Password, Rol, ...)
- `SALONES` (IdSalon, IdEmpresa, IdSucursal, Nombre, ...)
- `MESAS` (IdMesa, IdEmpresa, IdSucursal, IdSalon, NumeroMesa, IdEstado, IdComanda, ...)
- `COMANDA` (IdComanda, IdEmpresa, IdSucursal, IdMesa, FechaApertura, ImporteTotal, ...)
- `DETALLE_COMANDA` (IdDetalleComanda, IdComanda, IdProducto, Cantidad, Precio, ...)
- `PRODUCTOS` (IdProducto, IdEmpresa, Codigo, Nombre, Precio, ...)
- `CATEGORIA_PRODUCTOS` (IdCategoria, IdEmpresa, Nombre, ...)

### Script de Ejemplo

```sql
-- Crear empresa de prueba
INSERT INTO EMPRESA (RazonSocial, NombreFantasia, CUIT, Activo)
VALUES ('Resto Test S.A.', 'Resto Test', '20-12345678-9', 1);

-- Crear sucursal
INSERT INTO SUCURSALES (IdEmpresa, Nombre, Activo)
VALUES (1, 'Sucursal Centro', 1);

-- Crear usuario (password: "admin123")
INSERT INTO USUARIOS (IdEmpresa, IdSucursal, NombreUsuario, Password, NombreCompleto, Rol, Activo)
VALUES (1, 1, 'admin', 'admin123', 'Administrador', 1, 1);
```

## 🏃 Ejecución

### Opción 1: Visual Studio
1. Abrir `SimpleResto.API.csproj`
2. Presionar `F5`

### Opción 2: CLI
```bash
cd backend/SimpleResto.API
dotnet restore
dotnet run
```

### Opción 3: Watch Mode (desarrollo)
```bash
dotnet watch run
```

La API estará disponible en:
- **HTTPS**: https://localhost:7001
- **HTTP**: http://localhost:5000
- **Swagger**: https://localhost:7001/swagger

## 📡 Endpoints Principales

### Auth (Sin autenticación)
```http
GET  /api/auth/empresas          # Lista de empresas para login
POST /api/auth/login             # Login multi-tenant
GET  /api/auth/verify            # Verificar token (requiere JWT)
```

### Mesas (Requiere JWT)
```http
GET /api/mesas/salon/{idSalon}   # Obtener mesas de un salón
```

### Comandas (Requiere JWT)
```http
POST /api/comandas/abrir-mesa    # Abrir mesa (crear comanda)
GET  /api/comandas/{id}          # Obtener comanda con detalles
POST /api/comandas/{id}/items    # Agregar item a comanda
```

### Productos (Requiere JWT)
```http
GET /api/productos               # Productos de la empresa
```

## 🔐 Autenticación JWT

### 1. Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "idEmpresa": 1,
  "usuario": "admin",
  "password": "admin123"
}
```

**Response**:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "idUsuario": 5,
  "nombreCompleto": "Juan Pérez",
  "idEmpresa": 1,
  "nombreEmpresa": "Resto Test S.A.",
  "idSucursal": 1,
  "nombreSucursal": "Sucursal Centro",
  "rol": 1
}
```

### 2. Usar Token en Requests
```http
GET /api/mesas/salon/1
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

### 3. Claims en el JWT
- `nameid`: IdUsuario
- `unique_name`: NombreUsuario
- `role`: Rol (1=Admin, 2=Cajero, 3=Mozo, 4=Cocina)
- `IdEmpresa`: ID de la empresa (MULTI-TENANT)
- `IdSucursal`: ID de la sucursal (MULTI-TENANT)
- `NombreCompleto`: Nombre del usuario

## 🔄 Patrón de Transacciones

El sistema sigue el patrón del sistema legacy:

```csharp
using var connection = new SqlConnection(connectionString);
await connection.OpenAsync();
using var transaction = connection.BeginTransaction();

try
{
    // 1. Operación en tabla A
    await _dalA.Insert(entity, connection, transaction);
    
    // 2. Operación en tabla B
    await _dalB.Update(entity, connection, transaction);
    
    // 3. Commit
    await transaction.CommitAsync();
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
```

## 📊 Logging

Los logs se guardan en:
- **Console**: Salida estándar (desarrollo)
- **File**: `logs/simpleresto-YYYYMMDD.log` (rotación diaria)

Niveles de log:
- `Information`: Operaciones normales (login, queries, etc.)
- `Warning`: Situaciones anormales pero controladas
- `Error`: Errores que requieren atención

Ejemplos de logs:
```
[INF] ✅ Login exitoso - Usuario: admin, Empresa: 1, Sucursal: 1
[INF] 🔍 Consultando mesas - Salón: 1, Empresa: 1, Sucursal: 1
[INF] ✅ Mesa abierta exitosamente - Mesa: 5, Comanda: 123
[ERR] ❌ Error al abrir mesa 5
```

## 🧪 Testing con Swagger

1. Ir a https://localhost:7001/swagger
2. Ejecutar `POST /api/auth/login` para obtener token
3. Copiar el token del response
4. Hacer clic en el botón **Authorize** (🔓)
5. Pegar: `Bearer {token}`
6. Probar otros endpoints

## 🔧 Troubleshooting

### Error: "Cannot access a disposed object"
- Verificar que `SqlConnection` se pase como parámetro en DAL
- No usar `using` en DAL cuando se recibe connection/transaction

### Error: "JWT Key no configurada"
- Verificar `appsettings.json` → `Jwt:Key`
- Mínimo 32 caracteres

### Error: 401 Unauthorized en endpoints protegidos
- Verificar que el JWT contenga claims: `IdEmpresa`, `IdSucursal`
- TenantMiddleware valida presencia de estos claims

### Error: "Mesa no encontrada o no pertenece a esta empresa/sucursal"
- Validación multi-tenant funcionando correctamente
- Verificar que el usuario esté consultando recursos de su empresa/sucursal

## 📝 TODO / Mejoras Futuras

- [ ] Implementar BCrypt para passwords (actualmente es comparación simple)
- [ ] Agregar FluentValidation validators para DTOs
- [ ] Endpoint para cerrar comandas (facturar)
- [ ] Endpoint para imprimir comandas en cocina
- [ ] Manejo de stock de productos
- [ ] Reportes y dashboards
- [ ] Integración con impresoras fiscales
- [ ] WebSockets para actualización en tiempo real de mesas

## 📚 Documentación del Sistema Legacy

Ver archivos en la raíz:
- `RESUMEN_EJECUTIVO.md`
- `PROPUESTA_MIGRACION.md`
- `ESPECIFICACIONES_TECNICAS.md`

## 🆘 Soporte

Para consultas o issues, contactar al equipo de desarrollo.
