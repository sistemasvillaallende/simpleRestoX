# SimpleRestoX

> Sistema de gestión integral para restaurantes, bares y cafeterías. Migración moderna del sistema legacy **SimpleResto** (ASP.NET WebForms) hacia una arquitectura desacoplada con API REST en .NET 8 y SPA en React + TypeScript.

---

## Tabla de contenidos

- [Descripción](#descripción)
- [Tecnologías](#tecnologías)
- [Arquitectura](#arquitectura)
- [Funcionalidades principales](#funcionalidades-principales)
- [Puesta en marcha](#puesta-en-marcha)
- [Variables de configuración](#variables-de-configuración)
- [Ejemplos de uso](#ejemplos-de-uso)
- [Roadmap y mejoras futuras](#roadmap-y-mejoras-futuras)
- [Contribución](#contribución)
- [Licencia](#licencia)

---

## Descripción

**SimpleRestoX** es la nueva generación del sistema **SimpleResto**, una plataforma POS (Point of Sale) orientada al rubro gastronómico. El producto resuelve la operación diaria de un restaurante de punta a punta:

- Apertura y administración del **plano de mesas** en tiempo real.
- Toma de **comandas** por mesa con envío a cocina/barra.
- **Cobranza y facturación** con múltiples medios de pago.
- Administración de **productos, categorías, proveedores e inventario**.
- Operación **multi-tenant** (varias empresas y sucursales en una misma instancia), con aislamiento de datos garantizado a nivel de base de datos vía JWT.

El proyecto reemplaza al sistema legacy basado en ASP.NET WebForms (carpeta `legacy/`), conservándolo como **fuente de verdad funcional** durante la migración. La nueva arquitectura desacopla el frontend del backend, habilita despliegues independientes, y prepara al producto para escalar a clientes con múltiples sucursales.

---

## Tecnologías

### Backend

| Componente | Tecnología |
|---|---|
| Framework | .NET 8 (ASP.NET Core Web API) |
| Lenguaje | C# 12 |
| Base de datos | SQL Server |
| Acceso a datos | ADO.NET puro (`SqlConnection` / `SqlCommand`) — sin ORM |
| Autenticación | JWT Bearer (multi-tenant) |
| Logging | Serilog (Console + File sinks) |
| Validación | FluentValidation |
| Documentación API | Swashbuckle / Swagger |

### Frontend

| Componente | Tecnología |
|---|---|
| Framework | React 18 + TypeScript 5 |
| Bundler | Vite 5 |
| Estilos | Tailwind CSS 3 |
| Routing | React Router 6 |
| Estado global | Zustand |
| HTTP client | Axios |
| Drag & drop | dnd-kit |
| Iconografía | lucide-react |

---

## Arquitectura

### Diagrama lógico

```
┌─────────────────────────┐         ┌──────────────────────────┐         ┌────────────────────┐
│  React SPA (Vite)       │  HTTPS  │  ASP.NET Core Web API    │  TDS    │  SQL Server        │
│  http://localhost:3001  ├────────▶│  http://localhost:5050   ├────────▶│  Base: simpleresto │
│  Axios + JWT en header  │         │  Middleware multi-tenant │         │  (multi-empresa)   │
└─────────────────────────┘         └──────────────────────────┘         └────────────────────┘
```

### Estructura del repositorio

```
simpleRestoX/
├── backend/
│   └── SimpleResto.API/
│       ├── Controllers/        # Endpoints REST (Auth, Mesas, Comandas, Productos, ...)
│       ├── Services/           # Lógica de negocio
│       ├── DAL/                # Acceso a datos (ADO.NET puro, hereda de DALBase)
│       ├── Entities/           # Modelos de dominio
│       ├── DTOs/               # Contratos de API (centralizados en DTOs.cs)
│       ├── Middleware/         # TenantMiddleware (extrae idEmpresa/idSucursal del JWT)
│       ├── Migrations/         # Scripts SQL versionados
│       ├── Program.cs
│       └── appsettings.json
│
├── frontend/
│   └── simpleresto-app/
│       ├── src/
│       │   ├── pages/          # Páginas principales (Mesas, Comandas, Productos, ...)
│       │   ├── components/     # Componentes reutilizables
│       │   ├── services/       # Capa de comunicación con la API
│       │   ├── types/          # Interfaces TypeScript
│       │   └── store/          # Zustand stores
│       ├── vite.config.ts
│       └── package.json
│
└── legacy/                     # Sistema ASP.NET WebForms original (referencia funcional)
    └── UIWeb/Secure/           # Pantallas .aspx fuente de la migración
```

### Modelo multi-tenant

Cada usuario pertenece a una **empresa** y opera sobre una **sucursal**. El JWT emitido al hacer login incluye los claims `idEmpresa` e `idSucursal`. El `TenantMiddleware` los extrae en cada request, los inyecta en el contexto de ejecución, y **todas las queries de DAL filtran obligatoriamente** por ambos campos. De esta forma, el aislamiento entre tenants se garantiza en el repositorio de datos sin depender de capas superiores.

### Convenciones de DAL

- `DALBase.GetConnection()` devuelve un `SqlConnection` **sin abrir** — el DAL controla el ciclo de vida.
- Los métodos transaccionales reciben `SqlConnection` y `SqlTransaction` por parámetro, permitiendo composición de operaciones atómicas.
- El esquema legacy mezcla convenciones de nombres (mayúsculas, snake_case, camelCase). El DAL respeta los nombres reales de columnas para evitar romper el sistema legacy en la fase de transición.

---

## Funcionalidades principales

### Implementadas

- **Autenticación multi-tenant en 2 pasos**
  Login → selección de sucursal → JWT con scope de empresa/sucursal.

- **Plano de mesas operativo**
  Visualización en tiempo real del estado de cada mesa: `Libre`, `Ocupada`, `EsperaFacturación`, `Deshabilitada`. Reasignación entre mesas mediante drag & drop.

- **Gestión de comandas**
  Apertura de mesa, toma de pedido por categoría, modificación de ítems, cierre de mesa.

- **Cobranza y facturación**
  Cálculo de total, descuentos, múltiples medios de pago, división de cuenta.

- **Catálogo**
  CRUD de productos, categorías (con árbol padre/hijo), proveedores y unidades de medida. Control de stock opcional por producto.

- **Seguridad**
  Permisos granulares por rol (en migración).

### Pendientes

- AFIP / Factura Electrónica (Factura A y B).
- ABM de clientes.
- Reportes operativos y dashboard.
- Configuración de empresa/sucursal desde la UI.

---

## Puesta en marcha

### Requisitos previos

- **.NET 8 SDK** ([descargar](https://dotnet.microsoft.com/download))
- **Node.js 18+** y npm
- **SQL Server 2019+** (o LocalDB / Express)
- Editor recomendado: Visual Studio 2022 o VS Code con la extensión C# Dev Kit

### 1. Clonar el repositorio

```bash
git clone <url-del-repo> simpleRestoX
cd simpleRestoX
```

### 2. Preparar la base de datos

Crear la base `simpleresto` en SQL Server y ejecutar los scripts en este orden:

```bash
# 1. Esquema base
backend/SimpleResto.API/Database_Setup.sql

# 2. Login multi-tenant
backend/Scripts_Database_Login_MultiTenant.sql

# 3. Migraciones incrementales (Migrations/)
backend/SimpleResto.API/Migrations/20260228_Productos_Fase1.sql
# ... y demás scripts versionados por fecha
```

### 3. Configurar el backend

Editar `backend/SimpleResto.API/appsettings.Development.json` con la cadena de conexión y la clave JWT (ver [Variables de configuración](#variables-de-configuración)).

```bash
cd backend/SimpleResto.API
dotnet restore
dotnet build
dotnet run
```

La API queda disponible en **http://localhost:5050**. Swagger UI: **http://localhost:5050/swagger**.

### 4. Configurar el frontend

```bash
cd frontend/simpleresto-app
npm install
npm run dev
```

La SPA queda disponible en **http://localhost:3001** (o `3000` según disponibilidad).

### 5. Login inicial

Usar las credenciales sembradas por `Database_Setup.sql` para acceder. Tras autenticarse, seleccionar la sucursal de trabajo.

---

## Variables de configuración

### Backend (`appsettings.Development.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<host>;Database=simpleresto;User Id=<user>;Password=<pwd>;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "clave-secreta-de-al-menos-32-caracteres",
    "Issuer": "SimpleRestoAPI",
    "Audience": "SimpleRestoClient",
    "ExpirationMinutes": 480
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

| Variable | Descripción | Obligatoria |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | Cadena de conexión a SQL Server | Sí |
| `Jwt:Key` | Clave HMAC para firmar tokens (mínimo 32 caracteres) | Sí |
| `Jwt:Issuer` | Emisor del token | Sí |
| `Jwt:Audience` | Destinatario del token | Sí |
| `Jwt:ExpirationMinutes` | Vida del token en minutos (default: 480 = 8 h) | No |

> **Importante:** nunca commitear `appsettings.Development.json` con credenciales reales. Para entornos productivos usar **User Secrets**, **Azure Key Vault** o variables de entorno (`ConnectionStrings__DefaultConnection`, `Jwt__Key`, etc.).

### Frontend (`vite.config.ts` / `.env`)

| Variable | Descripción | Default |
|---|---|---|
| `VITE_API_URL` | URL base del backend | `http://localhost:5050` |

Crear un archivo `.env.local` en `frontend/simpleresto-app/` para sobrescribir valores por entorno.

---

## Ejemplos de uso

### Autenticación (paso 1: login)

```http
POST /api/auth/login
Content-Type: application/json

{
  "usuario": "admin",
  "password": "secreta"
}
```

**Respuesta:**

```json
{
  "idUsuario": 1,
  "nombre": "María Pérez",
  "empresas": [
    { "idEmpresa": 10, "razonSocial": "Bar La Esquina S.A." }
  ]
}
```

### Autenticación (paso 2: selección de sucursal y emisión de JWT)

```http
POST /api/auth/seleccionar-sucursal
Content-Type: application/json

{
  "idUsuario": 1,
  "idEmpresa": 10,
  "idSucursal": 1
}
```

**Respuesta:**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiraEn": "2026-05-06T22:30:00Z"
}
```

### Listar mesas de la sucursal activa

```http
GET /api/mesas
Authorization: Bearer <token>
```

### Abrir una mesa y tomar un pedido

```http
POST /api/comandas
Authorization: Bearer <token>
Content-Type: application/json

{
  "idMesa": 5,
  "items": [
    { "idProducto": 23, "cantidad": 2, "observaciones": "sin sal" },
    { "idProducto": 41, "cantidad": 1 }
  ]
}
```

### Cerrar mesa y registrar cobranza

```http
POST /api/ventas/cobrar
Authorization: Bearer <token>
Content-Type: application/json

{
  "idMesa": 5,
  "medioPago": [
    { "idMedio": 1, "monto": 5000 },
    { "idMedio": 3, "monto": 2500 }
  ]
}
```

---

## Roadmap y mejoras futuras

### Corto plazo
- [ ] Integración con AFIP (Factura A, B y Tickets fiscales).
- [ ] Módulo de clientes con cuenta corriente.
- [ ] Dashboard operativo (ventas del día, productos más vendidos, ticket promedio).

### Mediano plazo
- [ ] Aplicación móvil para mozos (React Native / PWA).
- [ ] Impresión directa a comanderas térmicas (cocina/barra).
- [ ] Módulo de delivery con integración a apps externas.
- [ ] Sistema de reservas online.

### Plataforma
- [ ] Migrar de ADO.NET a Dapper o EF Core para reducir boilerplate del DAL (decisión pendiente, evaluar costo/beneficio).
- [ ] Pipeline CI/CD (GitHub Actions) con build + tests + deploy a staging.
- [ ] Tests de integración end-to-end (Playwright).
- [ ] Tests unitarios sobre Services con xUnit + Moq.
- [ ] Health checks y métricas (`/health`, OpenTelemetry).
- [ ] Containerización con Docker Compose (API + SQL Server + frontend).

---

## Contribución

¡Las contribuciones son bienvenidas! Para mantener la coherencia del proyecto, seguir el siguiente flujo:

### Flujo recomendado

1. **Fork** del repositorio y `git clone` de tu fork.
2. Crear una rama desde `main`:
   ```bash
   git checkout -b feature/nombre-corto-descriptivo
   ```
3. Implementar el cambio respetando las convenciones (ver más abajo).
4. Asegurar que el build pasa:
   ```bash
   # backend
   dotnet build
   # frontend
   npm run lint && npm run build
   ```
5. Commitear con mensajes claros (preferentemente [Conventional Commits](https://www.conventionalcommits.org/)):
   ```
   feat(mesas): permitir reordenar mesas vía drag & drop
   fix(cobranza): redondear total cuando hay descuento
   docs(readme): agregar sección de roadmap
   ```
6. Abrir un **Pull Request** contra `main` con:
   - Descripción del cambio y motivación.
   - Capturas (si aplica a UI).
   - Pasos para reproducir/probar manualmente.

### Convenciones de código

**Backend (C#)**
- Nombres en `PascalCase` para clases/métodos, `camelCase` para variables locales.
- Centralizar DTOs en `DTOs/DTOs.cs`.
- Toda nueva tabla o columna debe versionarse en `Migrations/AAAAMMDD_Descripcion.sql`.
- Las queries del DAL **deben** filtrar por `idEmpresa` e `idSucursal` cuando la tabla es multi-tenant.
- Respetar los nombres reales de columnas legacy (ver convenciones en código existente).

**Frontend (TypeScript)**
- Componentes en `PascalCase`, hooks en `camelCase` con prefijo `use`.
- Tipos compartidos en `src/types/`.
- Servicios HTTP centralizados en `src/services/`, no hacer `axios` directo desde componentes.
- Tailwind antes de CSS custom; evitar `style={{...}}` salvo casos justificados.

### Reportar bugs

Abrir un issue indicando:
- Pasos para reproducir.
- Comportamiento esperado vs. actual.
- Logs relevantes (`backend/SimpleResto.API/logs/`) y consola del navegador.
- Versión de .NET, Node y SQL Server.

---

## Licencia

Proyecto privado. Todos los derechos reservados.

Para consultas comerciales o de uso, contactar al equipo del proyecto.

# mandrescba
# mandrescba git branch -M main git remote add origin https://github.com/mandrescba/simpleRestoX.git push -u origin main
# simpleRestoX
