# ESPECIFICACIONES TÉCNICAS - MIGRACIÓN SIMPLERESTO

**Documento técnico de referencia para el equipo de desarrollo**

**ARQUITECTURA:** Multi-Tenant (Multiempresa) - SaaS

---

## IMPORTANTE: ARQUITECTURA MULTIEMPRESA (MULTI-TENANT)

### Concepto

SimpleResto es un sistema **SaaS multiempresa** donde múltiples bares/restaurantes utilizan la misma instancia del sistema, cada uno con sus propios datos aislados.

### Modelo de Tenancy

**Tenant = Empresa/Bar/Restaurante**

- Cada empresa tiene su propio conjunto de datos
- Aislamiento de datos a nivel de base de datos (todas las tablas tienen `ID_EMPRESA` y `ID_SUCURSAL`)
- Autenticación en dos pasos:
  1. Selección de empresa desde dropdown
  2. Credenciales de usuario (usuario/contraseña)

### Flujo de Login

```
1. Usuario accede al sistema
2. Selecciona su EMPRESA/BAR del dropdown
3. Ingresa usuario y contraseña
4. Sistema valida credenciales dentro del contexto de la empresa seleccionada
5. Token JWT incluye: userId, empresaId, sucursalId, rol
```

---

## 1. STACK TECNOLÓGICO DETALLADO

### Frontend

```json
{
  "framework": "React 18.2+",
  "lenguaje": "TypeScript 5.0+",
  "routing": "React Router 6",
  "stateManagement": "Redux Toolkit o Context API",
  "httpClient": "Axios 1.x",
  "uiLibrary": "Material-UI 5 o Ant Design 5",
  "forms": "React Hook Form 7",
  "dataFetching": "React Query 4",
  "buildTool": "Vite 4",
  "cssFramework": "TailwindCSS 3 (opcional)",
  "testing": "Jest + React Testing Library"
}
```

**Estructura de proyecto:**
```
frontend-simpleresto/
├── public/
├── src/
│   ├── assets/          # Imágenes, fonts, etc.
│   ├── components/      # Componentes reutilizables
│   │   ├── common/      # Button, Input, Modal, etc.
│   │   ├── layout/      # Header, Sidebar, Footer
│   │   └── forms/       # Formularios complejos
│   ├── pages/           # Vistas principales
│   │   ├── Mesas/
│   │   ├── Ventas/
│   │   ├── Caja/
│   │   ├── Productos/
│   │   └── Admin/
│   ├── services/        # API clients
│   │   ├── api.ts
│   │   ├── mesasService.ts
│   │   └── ventasService.ts
│   ├── hooks/           # Custom hooks
│   ├── context/         # Context providers
│   ├── types/           # TypeScript types/interfaces
│   ├── utils/           # Helpers
│   ├── constants/       # Constantes
│   ├── App.tsx
│   └── main.tsx
├── package.json
├── tsconfig.json
└── vite.config.ts
```

---

### Backend

```json
{
  "framework": "ASP.NET Core 8.0",
  "lenguaje": "C# 12",
  "targetFramework": "net8.0",
  "dataAccess": "ADO.NET (System.Data.SqlClient)",
  "authentication": "JWT Bearer",
  "logging": "Serilog",
  "validation": "FluentValidation",
  "mapping": "AutoMapper",
  "documentation": "Swashbuckle (Swagger/OpenAPI)",
  "testing": "xUnit + Moq"
}
```

**Estructura de solución:**
```
SimpleRestoAPI/
├── SimpleResto.API/              # Proyecto Web API
│   ├── Controllers/
│   ├── Middleware/
│   ├── Filters/
│   ├── Program.cs
│   └── appsettings.json
│
├── SimpleResto.Core/             # Lógica de negocio
│   ├── Services/
│   ├── Interfaces/
│   ├── DTOs/
│   └── Validators/
│
├── SimpleResto.DAL/              # Acceso a datos
│   ├── Base/
│   │   ├── DALBase.cs
│   │   └── TransactionHelper.cs
│   ├── Repositories/
│   └── Interfaces/
│
├── SimpleResto.Entities/         # Entidades
│   ├── Mesa.cs
│   ├── Comanda.cs
│   └── ...
│
├── SimpleResto.Integrations/     # Integraciones
│   ├── AFIP/
│   ├── Print/
│   └── MercadoPago/
│
└── SimpleResto.Tests/            # Tests
    ├── Unit/
    └── Integration/
```

---

## 2. CONFIGURACIÓN DE PROYECTOS

### Frontend - package.json

```json
{
  "name": "simpleresto-frontend",
  "version": "1.0.0",
  "type": "module",
  "scripts": {
    "dev": "vite",
    "build": "tsc && vite build",
    "preview": "vite preview",
    "test": "jest",
    "lint": "eslint . --ext ts,tsx"
  },
  "dependencies": {
    "react": "^18.2.0",
    "react-dom": "^18.2.0",
    "react-router-dom": "^6.20.0",
    "@reduxjs/toolkit": "^2.0.0",
    "react-redux": "^9.0.0",
    "axios": "^1.6.0",
    "@mui/material": "^5.14.0",
    "@emotion/react": "^11.11.0",
    "@emotion/styled": "^11.11.0",
    "react-hook-form": "^7.48.0",
    "@tanstack/react-query": "^5.8.0",
    "date-fns": "^2.30.0"
  },
  "devDependencies": {
    "@types/react": "^18.2.0",
    "@types/react-dom": "^18.2.0",
    "@vitejs/plugin-react": "^4.2.0",
    "typescript": "^5.3.0",
    "vite": "^5.0.0",
    "eslint": "^8.54.0",
    "@typescript-eslint/eslint-plugin": "^6.12.0",
    "@typescript-eslint/parser": "^6.12.0"
  }
}
```

### Backend - SimpleResto.API.csproj

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Swashbuckle.AspNetCore" Version="6.5.0" />
    <PackageReference Include="Serilog.AspNetCore" Version="8.0.0" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.0" />
    <PackageReference Include="System.Data.SqlClient" Version="4.8.6" />
    <PackageReference Include="FluentValidation.AspNetCore" Version="11.3.0" />
    <PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="12.0.1" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\SimpleResto.Core\SimpleResto.Core.csproj" />
    <ProjectReference Include="..\SimpleResto.DAL\SimpleResto.DAL.csproj" />
    <ProjectReference Include="..\SimpleResto.Entities\SimpleResto.Entities.csproj" />
    <ProjectReference Include="..\SimpleResto.Integrations\SimpleResto.Integrations.csproj" />
  </ItemGroup>
</Project>
```

---

## 3. CONFIGURACIÓN DE SERVICIOS (Program.cs)

```csharp
using SimpleResto.Core.Services;
using SimpleResto.DAL.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ===== LOGGING CON SERILOG =====
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/simpleresto-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// ===== CORS =====
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // Vite dev server
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// ===== AUTHENTICATION JWT =====
var jwtKey = builder.Configuration["Jwt:Key"];
var key = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.Zero
    };
});

// ===== DEPENDENCY INJECTION =====
// DAL Base
builder.Services.AddScoped<SimpleResto.DAL.Base.IDALBase, SimpleResto.DAL.Base.DALBase>();

// Repositories (DAL)
builder.Services.AddScoped<IMesasDAL, MesasDAL>();
builder.Services.AddScoped<IComandasDAL, ComandasDAL>();
builder.Services.AddScoped<IVentasDAL, VentasDAL>();
builder.Services.AddScoped<ICajaDAL, CajaDAL>();
builder.Services.AddScoped<IProductosDAL, ProductosDAL>();
builder.Services.AddScoped<IUsuariosDAL, UsuariosDAL>();

// Services (Business Logic)
builder.Services.AddScoped<IMesasService, MesasService>();
builder.Services.AddScoped<IComandasService, ComandasService>();
builder.Services.AddScoped<IVentasService, VentasService>();
builder.Services.AddScoped<ICajaService, CajaService>();
builder.Services.AddScoped<IProductosService, ProductosService>();
builder.Services.AddScoped<IUsuariosService, UsuariosService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Integrations
builder.Services.AddScoped<IAFIPService, AFIPService>();
builder.Services.AddScoped<IPrintService, PrintService>();

// ===== AUTOMAPPER =====
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// ===== FLUENT VALIDATION =====
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// ===== CONTROLLERS =====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ===== SWAGGER =====
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "SimpleResto API", 
        Version = "v1",
        Description = "API REST para sistema de gestión gastronómica"
    });
    
    // JWT en Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ===== MIDDLEWARE PIPELINE =====
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
```

---

## 4. ESTRUCTURA DE ENTIDADES

### Ejemplo: Mesa.cs

```csharp
namespace SimpleResto.Entities
{
    public class Mesa
    {
        public int IdMesa { get; set; }
        public int NumeroMesa { get; set; }
        public int IdSalon { get; set; }
        public string? NombreSalon { get; set; }
        public int CantidadPersonas { get; set; }
        public int IdEstado { get; set; }
        public string? NombreEstado { get; set; }
        public int? IdComanda { get; set; }
        public int? IdVenta { get; set; }
        public decimal? ImporteTotal { get; set; }
        public int? IdMozo { get; set; }
        public string? NombreMozo { get; set; }
        public DateTime? FechaApertura { get; set; }
        
        // MULTIEMPRESA: Claves de tenant
        public int IdEmpresa { get; set; }
        public int IdSucursal { get; set; }
    }
}
```

### Ejemplo: Empresa.cs (Entidad Tenant)

```csharp
namespace SimpleResto.Entities
{
    public class Empresa
    {
        public int IdEmpresa { get; set; }
        public string RazonSocial { get; set; } = string.Empty;
        public string NombreFantasia { get; set; } = string.Empty;
        public string CUIT { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Localidad { get; set; } = string.Empty;
        public string Provincia { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public DateTime FechaAlta { get; set; }
        
        // Navegación
        public List<Sucursal>? Sucursales { get; set; }
    }
    
    public class Sucursal
    {
        public int IdSucursal { get; set; }
        public int IdEmpresa { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}
```

### Ejemplo: Comanda.cs

```csharp
namespace SimpleResto.Entities
{
    public class Comanda
    {
        public int Id { get; set; }
        public DateTime FechaApertura { get; set; }
        public int UsuarioApertura { get; set; }
        public string? NombreUsuarioApertura { get; set; }
        public int IdMesa { get; set; }
        public int NumeroMesa { get; set; }
        public int IdCliente { get; set; }
        public string? NombreCliente { get; set; }
        public DateTime? FechaCierre { get; set; }
        public int? UsuarioCierre { get; set; }
        public int Estado { get; set; }
        public string? NombreEstado { get; set; }
        public int CantPersonas { get; set; }
        public string? Observaciones { get; set; }
        public decimal ImporteTotal { get; set; }
        public int IdEmpresa { get; set; }
        public int IdSucursal { get; set; }
        
        // Navegación
        public List<DetalleComanda>? Detalles { get; set; }
    }
    
    public class DetalleComanda
    {
        public int Id { get; set; }
        public int IdComanda { get; set; }
        public int IdProducto { get; set; }
        public string? NombreProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Importe { get; set; }
        public string? Observaciones { get; set; }
        public bool Enviado { get; set; }
        public DateTime FechaHora { get; set; }
    }
}
```

---

## 5. PATRÓN DE ACCESO A DATOS (DAL)

### DALBase.cs

```csharp
using System.Data.SqlClient;

namespace SimpleResto.DAL.Base
{
    public interface IDALBase
    {
        SqlConnection GetConnection();
        string GetConnectionString();
    }
    
    public class DALBase : IDALBase
    {
        private readonly IConfiguration _configuration;
        
        public DALBase(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        
        public SqlConnection GetConnection()
        {
            var connectionString = _configuration.GetConnectionString("DBMain");
            return new SqlConnection(connectionString);
        }
        
        public string GetConnectionString()
        {
            return _configuration.GetConnectionString("DBMain") ?? 
                throw new InvalidOperationException("Connection string 'DBMain' not found");
        }
    }
}
```

### Ejemplo: MesasDAL.cs

```csharp
using System.Data;
using System.Data.SqlClient;
using SimpleResto.Entities;

namespace SimpleResto.DAL.Repositories
{
    public interface IMesasDAL
    {
        Task<List<Mesa>> GetByIdSalon(int idSalon, int idEmpresa, int idSucursal);
        Task<Mesa?> GetByPk(int idMesa, int idEmpresa, int idSucursal);
        Task UpdateEstado(int idMesa, int estado, int? idComanda, int idEmpresa, 
            int idSucursal, SqlConnection connection, SqlTransaction transaction);
    }
    
    public class MesasDAL : IMesasDAL
    {
        private readonly IDALBase _dalBase;
        
        public MesasDAL(IDALBase dalBase)
        {
            _dalBase = dalBase;
        }
        
        public async Task<List<Mesa>> GetByIdSalon(int idSalon, int idEmpresa, int idSucursal)
        {
            var mesas = new List<Mesa>();
            
            var sql = @"
                SELECT 
                    m.ID_MESA AS IdMesa,
                    m.NUMERO_MESA AS NumeroMesa,
                    m.ID_SALON AS IdSalon,
                    s.NOMBRE AS NombreSalon,
                    m.CANT_PERSONAS AS CantidadPersonas,
                    m.ID_ESTADO AS IdEstado,
                    e.DESCRIPCION AS NombreEstado,
                    m.ID_COMANDA AS IdComanda,
                    m.ID_VENTA AS IdVenta,
                    ISNULL(c.IMPORTE_TOTAL, 0) AS ImporteTotal,
                    c.USUARIO_APERTURA AS IdMozo,
                    u.USUARIO AS NombreMozo,
                    c.FECHA_APERTURA AS FechaApertura
                FROM MESAS m
                INNER JOIN SALONES s ON m.ID_SALON = s.ID
                INNER JOIN ESTADOS_MESA e ON m.ID_ESTADO = e.ID
                LEFT JOIN COMANDA c ON m.ID_COMANDA = c.ID
                LEFT JOIN USUARIOS u ON c.USUARIO_APERTURA = u.ID
                WHERE m.ID_SALON = @IdSalon
                    AND m.ID_EMPRESA = @IdEmpresa
                    AND m.ID_SUCURSAL = @IdSucursal
                ORDER BY m.NUMERO_MESA";
            
            using var connection = _dalBase.GetConnection();
            await connection.OpenAsync();
            
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@IdSalon", idSalon);
            command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
            command.Parameters.AddWithValue("@IdSucursal", idSucursal);
            
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                mesas.Add(MapFromReader(reader));
            }
            
            return mesas;
        }
        
        public async Task<Mesa?> GetByPk(int idMesa, int idEmpresa, int idSucursal)
        {
            // Similar implementation...
            throw new NotImplementedException();
        }
        
        public async Task UpdateEstado(int idMesa, int estado, int? idComanda, 
            int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction)
        {
            var sql = @"
                UPDATE MESAS 
                SET ID_ESTADO = @Estado,
                    ID_COMANDA = @IdComanda
                WHERE ID_MESA = @IdMesa
                    AND ID_EMPRESA = @IdEmpresa
                    AND ID_SUCURSAL = @IdSucursal";
            
            using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.AddWithValue("@IdMesa", idMesa);
            command.Parameters.AddWithValue("@Estado", estado);
            command.Parameters.AddWithValue("@IdComanda", (object?)idComanda ?? DBNull.Value);
            command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
            command.Parameters.AddWithValue("@IdSucursal", idSucursal);
            
            await command.ExecuteNonQueryAsync();
        }
        
        private Mesa MapFromReader(SqlDataReader reader)
        {
            return new Mesa
            {
                IdMesa = reader.GetInt32("IdMesa"),
                NumeroMesa = reader.GetInt32("NumeroMesa"),
                IdSalon = reader.GetInt32("IdSalon"),
                NombreSalon = reader.GetString("NombreSalon"),
                CantidadPersonas = reader.GetInt32("CantidadPersonas"),
                IdEstado = reader.GetInt32("IdEstado"),
                NombreEstado = reader.GetString("NombreEstado"),
                IdComanda = reader.IsDBNull("IdComanda") ? null : reader.GetInt32("IdComanda"),
                IdVenta = reader.IsDBNull("IdVenta") ? null : reader.GetInt32("IdVenta"),
                ImporteTotal = reader.GetDecimal("ImporteTotal"),
                IdMozo = reader.IsDBNull("IdMozo") ? null : reader.GetInt32("IdMozo"),
                NombreMozo = reader.IsDBNull("NombreMozo") ? null : reader.GetString("NombreMozo"),
                FechaApertura = reader.IsDBNull("FechaApertura") ? null : reader.GetDateTime("FechaApertura")
            };
        }
    }
}
```

---

## 6. SERVICIOS (LÓGICA DE NEGOCIO)

### Ejemplo: ComandasService.cs

```csharp
using SimpleResto.Entities;
using SimpleResto.DAL.Repositories;
using SimpleResto.Core.DTOs;
using AutoMapper;

namespace SimpleResto.Core.Services
{
    public interface IComandasService
    {
        Task<ComandaDTO> AbrirComanda(AbrirComandaRequest request);
        Task<ComandaDTO> GetById(int id, int idEmpresa, int idSucursal);
        Task AgregarProductos(int idComanda, List<ProductoComandaRequest> productos, 
            int idEmpresa, int idSucursal);
    }
    
    public class ComandasService : IComandasService
    {
        private readonly IComandasDAL _comandasDAL;
        private readonly IMesasDAL _mesasDAL;
        private readonly IDALBase _dalBase;
        private readonly IMapper _mapper;
        private readonly ILogger<ComandasService> _logger;
        
        public ComandasService(
            IComandasDAL comandasDAL,
            IMesasDAL mesasDAL,
            IDALBase dalBase,
            IMapper mapper,
            ILogger<ComandasService> logger)
        {
            _comandasDAL = comandasDAL;
            _mesasDAL = mesasDAL;
            _dalBase = dalBase;
            _mapper = mapper;
            _logger = logger;
        }
        
        public async Task<ComandaDTO> AbrirComanda(AbrirComandaRequest request)
        {
            using var connection = _dalBase.GetConnection();
            await connection.OpenAsync();
            
            using var transaction = connection.BeginTransaction();
            
            try
            {
                // 1. Crear comanda
                var comanda = new Comanda
                {
                    FechaApertura = DateTime.Now,
                    UsuarioApertura = request.IdUsuario,
                    IdMesa = request.IdMesa,
                    IdCliente = request.IdCliente ?? 0,
                    Estado = 1, // Abierta
                    CantPersonas = request.CantPersonas,
                    Observaciones = request.Observaciones,
                    IdEmpresa = request.IdEmpresa,
                    IdSucursal = request.IdSucursal
                };
                
                var idComanda = await _comandasDAL.Insert(comanda, connection, transaction);
                
                // 2. Actualizar estado de mesa
                await _mesasDAL.UpdateEstado(
             AuthController.cs (MULTIEMPRESA)

```csharp
using Microsoft.AspNetCore.Mvc;
using SimpleResto.Core.Services;
using SimpleResto.Core.DTOs;

namespace SimpleResto.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;
        
        public AuthController(
            IAuthService authService,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }
        
        /// <summary>
        /// Obtiene la lista de empresas disponibles para login
        /// </summary>
        [HttpGet("empresas")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<EmpresaLoginDTO>>> GetEmpresas()
        {
            try
            {
                var empresas = await _authService.GetEmpresasActivas();
                return Ok(empresas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener empresas");
                return StatusCode(500, new { message = "Error al obtener empresas" });
            }
        }
        
        /// <summary>
        /// Login multiempresa - requiere selección de empresa
        /// </summary>
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                // Validar que la empresa exista y esté activa
                var empresaValida = await _authService.ValidarEmpresa(request.IdEmpresa);
                if (!empresaValida)
                {
                    return Unauthorized(new { message = "Empresa no válida o inactiva" });
                }
                
                // Autenticar usuario dentro del contexto de la empresa
                var loginResult = await _authService.Login(
                    request.IdEmpresa,
                    request.Usuario,
                    request.Password
                );
                
                if (loginResult == null)
                {
                    _logger.LogWarning("Intento de login fallido para usuario {Usuario} en empresa {IdEmpresa}", 
                        request.Usuario, request.IdEmpresa);
                    return Unauthorized(new { message = "Usuario o contraseña incorrectos" });
                }
                
                _logger.LogInformation("Login exitoso: Usuario {Usuario} en empresa {IdEmpresa}", 
                    request.Usuario, request.IdEmpresa);
                
                return Ok(loginResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en login");
                return StatusCode(500, new { message = "Error al procesar login" });
            }
        }
        
        /// <summary>
        /// Obtiene información del usuario autenticado
        /// </summary>
        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UsuarioDTO>> GetCurrentUser()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var empresaId = int.Parse(User.FindFirst("IdEmpresa")?.Value ?? "0");
                var sucursalId = int.Parse(User.FindFirst("IdSucursal")?.Value ?? "0");
                
                var usuario = await _authService.GetUsuarioById(userId, empresaId, sucursalId);
                
                if (usuario == null)
                    return NotFound();
                
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuario actual");
                return StatusCode(500, new { message = "Error al obtener usuario" });
            }
        }
    }
}
```

### AuthService.cs (Lógica de Autenticación Multiempresa)

```csharp
using SimpleResto.Entities;
using SimpleResto.DAL.Repositories;
using SimpleResto.Core.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SimpleResto.Core.Services
{
    public interface IAuthService
    {
        Task<List<EmpresaLoginDTO>> GetEmpresasActivas();
        Task<bool> ValidarEmpresa(int idEmpresa);
        Task<LoginResponse?> Login(int idEmpresa, string usuario, string password);
        Task<UsuarioDTO?> GetUsuarioById(int userId, int empresaId, int sucursalId);
    }
    
    public class AuthService : IAuthService
    {
        private readonly IEmpresasDAL _empresasDAL;
        private readonly IUsuariosDAL _usuariosDAL;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;
        
        public AuthService(
            IEmpresasDAL empresasDAL,
            IUsuariosDAL usuariosDAL,
            IConfiguration configuration,
            ILogger<AuthService> logger)
        {
            _empresasDAL = empresasDAL;
            _usuariosDAL = usuariosDAL;
            _configuration = configuration;
            _logger = logger;
        }
        
        public async Task<List<EmpresaLoginDTO>> GetEmpresasActivas()
        {
            var empresas = await _empresasDAL.GetEmpresasActivas();
            
            return empresas.Select(e => new EmpresaLoginDTO
            {
                IdEmpresa = e.IdEmpresa,
                NombreFantasia = e.NombreFantasia,
                Logo = e.Logo // opcional
        
        // Info de empresa (para validación)
        public int IdEmpresa { get; set; }
        public int IdSucursal { get; set; }
    }
    
    public class DetalleComandaDTO
    {
        public int Id { get; set; }
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Importe { get; set; }
        public string? Observaciones { get; set; }
        public DateTime FechaHora { get; set; }
    }
    
    public class AbrirComandaRequest
    {
        // IdUsuario, IdEmpresa, IdSucursal se toman del JWT
        public int IdMesa { get; set; }
        public int? IdCliente { get; set; }
        public int CantPersonas { get; set; }
        public string? Observaciones { get; set; }
    }
    
    public class ProductoComandaRequest
    {
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public string? Observaciones { get; set; }
    }
    
    public class UsuarioDTO
    {
        public int IdUsuario { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Rol { get; set; }
        public string NombreRol { get; set; } = string.Empty;
        
        // Multiempresa
        public int IdEmpresa { get; set; }
        public string NombreEmpresa { get; set; } = string.Empty;
        public int IdSucursal { get; set; }
        public string NombreSucursal { get; set; } = string.Empty;
    }
}
```

---

## 9. MIDDLEWARE DE TENANT (MULTIEMPRESA)

### TenantMiddleware.cs

```csharp
using System.Security.Claims;

namespace SimpleResto.API.Middleware
{
    /// <summary>
    /// Middleware que extrae y valida el tenant (empresa) del JWT
    /// </summary>
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TenantMiddleware> _logger;
        
        public TenantMiddleware(RequestDelegate next, ILogger<TenantMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        
        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var empresaId = context.User.FindFirst("IdEmpresa")?.Value;
                var sucursalId = context.User.FindFirst("IdSucursal")?.Value;
                
                if (string.IsNullOrEmpty(empresaId) || string.IsNullOrEmpty(sucursalId))
                {
                    _logger.LogWarning("Request sin información de tenant");
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsJsonAsync(new 
                    { 
                        message = "Token inválido: falta información de empresa" 
    1. FRONTEND - SERVICIO DE AUTENTICACIÓN (React)

### authService.ts

```typescript
import axios from 'axios';

const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

export interface Empresa {
  idEmpresa: number;
  nombreFantasia: string;
  logo?: string;
}

export interface LoginRequest {
  idEmpresa: number;
  usuario: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  usuario: string;
  nombreCompleto: string;
  idEmpresa: number;
  nombreEmpresa: string;
  idSucursal: number;
  nombreSucursal: string;
  rol: number;
  expiresAt: string;
}

class AuthService {
  async getEmpresas(): Promise<Empresa[]> {
    const response = await axios.get(`${API_URL}/auth/empresas`);
    return response.data;
  }

  async login(request: LoginRequest): Promise<LoginResponse> {
    const response = await axios.post(`${API_URL}/auth/login`, request);
    const data = response.data;
    
    // Guardar token y datos de sesión
    localStorage.setItem('token', data.token);
    localStorage.setItem('user', JSON.stringify(data));
    
    return data;
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
  }

  getCurrentUser(): LoginResponse | null {
    const userStr = localStorage.getItem('user');
    if (userStr) {
      return JSON.parse(userStr);
    }
    return null;
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  isAuthenticated(): boolean {
    const token = this.getToken();
    const user = this.getCurrentUser();
    
    if (!token || !user) {
      return false;
    }
    
    // Verificar expiración
    const expiresAt = new Date(user.expiresAt);
    return expiresAt > new Date();
  }
}

export default new AuthService();
```

### LoginPage.tsx (React)

```typescript
import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import authService, { Empresa } from '../services/authService';

export default function LoginPage() {
  const [empresas, setEmpresas] = useState<Empresa[]>([]);
  const [selectedEmpresa, setSelectedEmpresa] = useState<number | null>(null);
  const [usuario, setUsuario] = useState('');
  const [password, setPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const navigate = useNavigate();

  useEffect(() => {
    loadEmpresas();
  }, []);

  const loadEmpresas = async () => {
    try {
      const data = await authService.getEmpresas();
      setEmpresas(data);
    } catch (err) {
      setError('Error al cargar empresas');
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!selectedEmpresa) {
      setError('Debe seleccionar una empresa');
      return;
    }

    setLoading(true);
    setError('');

    try {
      await authService.login({
        idEmpresa: selectedEmpresa,
        usuario,
        password
      });
      
      navigate('/mesas');
    } catch (err: any) {
      setError(err.response?.data?.message || 'Usuario o contraseña incorrectos');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="login-container">
      <div className="login-card">
        <div className="login-header">
          <div className="login-logo">SR</div>
          <h1>SimpleResto</h1>
          <p>Sistema de Gestión Gastronómica</p>
        </div>

        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label>Seleccione su Empresa</label>
            <select
              value={selectedEmpresa || ''}
              onChange={(e) => setSelectedEmpresa(Number(e.target.value))}
              required
            >
              <option value="">-- Seleccione un establecimiento --</option>
              {empresas.map((emp) => (
                <option key={emp.idEmpresa} value={emp.idEmpresa}>
                  {emp.nombreFantasia}
                </option>
              ))}
            </select>
          </div>

          {selectedEmpresa && (
            <>
              <div className="form-group">
                <label>Usuario</label>
                <input
                  type="text"
                  value={usuario}
                  onChange={(e) => setUsuario(e.target.value)}
                  required
                />
              </div>

              <div className="form-group">
                <label>Contraseña</label>
                <input
                  type="password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  required
                />
              </div>
            </>
          )}

          {error && <div className="error-message">{error}</div>}

          <button 
            type="submit" 
            disabled={loading || !selectedEmpresa}
            className="btn btn-primary"
          >
            {loading ? 'Iniciando...' : 'Iniciar Sesión'}
          </button>
        </form>
      </div>
    </div>
  );
}
```

---

## 12               });
                    return;
                }
                
                // Agregar al contexto para acceso rápido
                context.Items["IdEmpresa"] = int.Parse(empresaId);
                context.Items["IdSucursal"] = int.Parse(sucursalId);
                context.Items["IdUsuario"] = int.Parse(
                    context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"
                );
                
                _logger.LogDebug("Request procesado para empresa {EmpresaId}, sucursal {SucursalId}", 
                    empresaId, sucursalId);
            }
            
            await _next(context);
        }
    }
    
    public static class TenantMiddlewareExtensions
    {
        public static IApplicationBuilder UseTenantMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<TenantMiddleware>();
        }
    }
}
```

### Uso en Program.cs

```csharp
// ... después de UseAuthentication() y antes de UseAuthorization()
app.UseAuthentication();
app.UseTenantMiddleware(); // <-- Middleware de tenant
app.UseAuthorization();
```

---

## 10            NombreSucursal = user.NombreSucursal,
                Rol = user.Rol,
                ExpiresAt = DateTime.UtcNow.AddMinutes(
                    int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "480")
                )
            };
        }
        
        private string GenerateJwtToken(Usuario user)
        {
            var securityKey = new SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured"))
            );
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            
            // IMPORTANTE: Claims incluyen información de tenant
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, user.Usuario),
                new Claim(ClaimTypes.Role, user.Rol.ToString()),
                new Claim("IdEmpresa", user.IdEmpresa.ToString()),
                new Claim("IdSucursal", user.IdSucursal.ToString()),
                new Claim("NombreCompleto", user.NombreCompleto)
            };
            
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "480")
                ),
                signingCredentials: credentials
            );
            
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        
        private bool VerifyPassword(string password, string hashedPassword)
        {
            // Implementar verificación de contraseña (bcrypt, PBKDF2, etc.)
            // Por ahora, comparación simple (en producción usar hashing)
            return password == hashedPassword; // CAMBIAR EN PRODUCCIÓN
        }
        
        public async Task<UsuarioDTO?> GetUsuarioById(int userId, int empresaId, int sucursalId)
        {
            var usuario = await _usuariosDAL.GetByPk(userId, empresaId, sucursalId);
            
            if (usuario == null)
                return null;
            
            return new UsuarioDTO
            {
                IdUsuario = usuario.IdUsuario,
                Usuario = usuario.Usuario,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email,
                Rol = usuario.Rol,
                IdEmpresa = usuario.IdEmpresa,
                NombreEmpresa = usuario.NombreEmpresa,
                IdSucursal = usuario.IdSucursal,
                NombreSucursal = usuario.NombreSucursal
            };
        }
    }
}
```

### DTOs de Autenticación

```csharp
namespace SimpleResto.Core.DTOs
{
    public class EmpresaLoginDTO
    {
        public int IdEmpresa { get; set; }
        public string NombreFantasia { get; set; } = string.Empty;
        public string? Logo { get; set; }
    }
    
    public class LoginRequest
    {
        public int IdEmpresa { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
    
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public int IdEmpresa { get; set; }
        public string NombreEmpresa { get; set; } = string.Empty;
        public int IdSucursal { get; set; }
        public string NombreSucursal { get; set; } = string.Empty;
        public int Rol { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
```

### Ejemplo:        request.IdMesa,
                    1, // Ocupada
                    idComanda,
                    request.IdEmpresa,
                    request.IdSucursal,
                    connection,
                    transaction
                );
                
                await transaction.CommitAsync();
                
                _logger.LogInformation("Comanda {IdComanda} abierta para mesa {IdMesa}", 
                    idComanda, request.IdMesa);
                
                // 3. Obtener comanda completa
                var comandaCompleta = await _comandasDAL.GetByPk(idComanda, 
                    request.IdEmpresa, request.IdSucursal);
                
                return _mapper.Map<ComandaDTO>(comandaCompleta);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error al abrir comanda para mesa {IdMesa}", request.IdMesa);
                throw;
            }
        }
        
        // ... resto de métodos
    }
}
```

---

## 7. CONTROLLERS

### Ejemplo: ComandasController.cs

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SimpleResto.Core.Services;
using SimpleResto.Core.DTOs;
using System.Security.Claims;

namespace SimpleResto.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ComandasController : ControllerBase
    {
        private readonly IComandasService _comandasService;
        private readonly ILogger<ComandasController> _logger;
        
        public ComandasController(
            IComandasService comandasService,
            ILogger<ComandasController> logger)
        {
            _comandasService = comandasService;
            _logger = logger;
        }
        
        /// <summary>
        /// Abre una nueva comanda en una mesa
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ComandaDTO>> AbrirComanda([FromBody] AbrirComandaRequest request)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                    return Unauthorized();
                
                request.IdUsuario = int.Parse(userId);
                
                var comanda = await _comandasService.AbrirComanda(request);
                
                return CreatedAtAction(nameof(GetComanda), 
                    new { id = comanda.Id }, 
                    comanda);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al abrir comanda");
                return StatusCode(500, new { message = "Error al abrir comanda" });
            }
        }
        
        /// <summary>
        /// Obtiene una comanda por ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ComandaDTO>> GetComanda(int id)
        {
            try
            {
                var idEmpresa = int.Parse(User.FindFirst("IdEmpresa")?.Value ?? "1");
                var idSucursal = int.Parse(User.FindFirst("IdSucursal")?.Value ?? "1");
                
                var comanda = await _comandasService.GetById(id, idEmpresa, idSucursal);
                
                if (comanda == null)
                    return NotFound();
                
                return Ok(comanda);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener comanda {Id}", id);
                return StatusCode(500, new { message = "Error al obtener comanda" });
            }
        }
        
        /// <summary>
        /// Agrega productos a una comanda
        /// </summary>
        [HttpPost("{id}/productos")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AgregarProductos(int id, 
            [FromBody] List<ProductoComandaRequest> productos)
        {
            try
            {
                var idEmpresa = int.Parse(User.FindFirst("IdEmpresa")?.Value ?? "1");
                var idSucursal = int.Parse(User.FindFirst("IdSucursal")?.Value ?? "1");
                
                await _comandasService.AgregarProductos(id, productos, idEmpresa, idSucursal);
                
                return Ok(new { message = "Productos agregados correctamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar productos a comanda {Id}", id);
                return StatusCode(500, new { message = "Error al agregar productos" });
            }
        }
    }
}
```

---

## 8. DTOs (DATA TRANSFER OBJECTS)

```csharp
namespace SimpleResto.Core.DTOs
{
    public class ComandaDTO
    {
        public int Id { get; set; }
        public DateTime FechaApertura { get; set; }
        public string NombreUsuarioApertura { get; set; } = string.Empty;
        public int NumeroMesa { get; set; }
        public string? NombreCliente { get; set; }
        public int CantPersonas { get; set; }
        public string? Observaciones { get; set; }
        public decimal ImporteTotal { get; set; }
        public List<DetalleComandaDTO> Detalles { get; set; } = new();
    }
    
    public class DetalleComandaDTO
    {
        public int Id { get; set; }
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Importe { get; set; }
        public string? Observaciones { get; set; }
        public DateTime FechaHora { get; set; }
    }
    
    public class AbrirComandaRequest
    {
        public int IdUsuario { get; set; } // Completado desde JWT
        public int IdMesa { get; set; }
        public int? IdCliente { get; set; }
        public int CantPersonas { get; set; }
        public string? Observaciones { get; set; }
        public int IdEmpresa { get; set; }
        public int IdSucursal { get; set; }
    }
    
    public class ProductoComandaRequest
    {
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public string? Observaciones { get; set; }
    }
}
```

---

## 9. CONFIGURACIÓN APPSETTINGS.JSON

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DBMain": "Server=10.0.0.23;Database=simpleresto;User Id=general;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "YOUR_SECRET_KEY_MIN_32_CHARACTERS_LONG",
    "Issuer": "SimpleRestoAPI",
    "Audience": "SimpleRestoFrontend",
    "ExpirationMinutes": 480
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Console"
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/simpleresto-.txt",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 30
        }
      }
    ]
  },
  "AFIP": {
    "CUIT": "27303757312",
    "CertificadoPath": "certificados/certificado.pfx",
    "CertificadoPassword": "YOUR_CERT_PASSWORD",
    "Ambiente": "Homologacion",
    "UrlWSAA": "https://wsaahomo.afip.gov.ar/ws/services/LoginCms",
    "UrlWSFE": "https://wswhomo.afip.gov.ar/wsfev1/service.asmx"
  }
}
```

---

## 10. COMANDOS ÚTILES

### Frontend

```bash
# Crear proyecto Vite + React + TypeScript
npm create vite@latest simpleresto-frontend -- --template react-ts

# Instalar dependencias
cd simpleresto-frontend
npm install

# Instalar librerías adicionales
npm install react-router-dom @reduxjs/toolkit react-redux axios @mui/material @emotion/react @emotion/styled
npm install react-hook-form @tanstack/react-query date-fns

# Desarrollo
npm run dev

# Build producción
npm run build

# Preview build
npm run preview
```

### Backend

```bash
# Crear solución
dotnet new sln -n SimpleRestoAPI

# Crear proyectos
dotnet new webapi -n SimpleResto.API
dotnet new classlib -n SimpleResto.Core
dotnet new classlib -n SimpleResto.DAL
dotnet new classlib -n SimpleResto.Entities
dotnet new classlib -n SimpleResto.Integrations
dotnet new xunit -n SimpleResto.Tests

# Agregar proyectos a la solución
dotnet sln add SimpleResto.API/SimpleResto.API.csproj
dotnet sln add SimpleResto.Core/SimpleResto.Core.csproj
dotnet sln add SimpleResto.DAL/SimpleResto.DAL.csproj
dotnet sln add SimpleResto.Entities/SimpleResto.Entities.csproj
dotnet sln add SimpleResto.Integrations/SimpleResto.Integrations.csproj
dotnet sln add SimpleResto.Tests/SimpleResto.Tests.csproj

# Agregar referencias
cd SimpleResto.API
dotnet add reference ../SimpleResto.Core/SimpleResto.Core.csproj
dotnet add reference ../SimpleResto.DAL/SimpleResto.DAL.csproj
dotnet add reference ../SimpleResto.Entities/SimpleResto.Entities.csproj
dotnet add reference ../SimpleResto.Integrations/SimpleResto.Integrations.csproj

# Instalar paquetes
dotnet add package Swashbuckle.AspNetCore
dotnet add package Serilog.AspNetCore
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package System.Data.SqlClient
dotnet add package FluentValidation.AspNetCore
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection

# Ejecutar
dotnet run

# Build
dotnet build

# Publish
dotnet publish -c Release -o ./publish
```

---

## 11. TESTING

### Unit Test Ejemplo

```csharp
using Xunit;
using Moq;
using SimpleResto.Core.Services;
using SimpleResto.DAL.Repositories;
using SimpleResto.Entities;

namespace SimpleResto.Tests.Unit
{
    public class ComandasServiceTests
    {
        private readonly Mock<IComandasDAL> _comandasDALMock;
        private readonly Mock<IMesasDAL> _mesasDALMock;
        private readonly Mock<IDALBase> _dalBaseMock;
        private readonly ComandasService _service;
        
        public ComandasServiceTests()
        {
            _comandasDALMock = new Mock<IComandasDAL>();
            _mesasDALMock = new Mock<IMesasDAL>();
            _dalBaseMock = new Mock<IDALBase>();
            
            _service = new ComandasService(
                _comandasDALMock.Object,
                _mesasDALMock.Object,
                _dalBaseMock.Object,
                null, // mapper
                null  // logger
            );
        }
        
        [Fact]
        public async Task AbrirComanda_DebeCrearComandaYActualizarMesa()
        {
            // Arrange
            var request = new AbrirComandaRequest
            {
                IdUsuario = 1,
                IdMesa = 1,
                CantPersonas = 4,
                IdEmpresa = 1,
                IdSucursal = 1
            };
            
            _comandasDALMock
                .Setup(x => x.Insert(It.IsAny<Comanda>(), It.IsAny<SqlConnection>(), It.IsAny<SqlTransaction>()))
                .ReturnsAsync(1);
            
            // Act
            var result = await _service.AbrirComanda(request);
            
            // Assert
            Assert.NotNull(result);
            _comandasDALMock.Verify(x => x.Insert(It.IsAny<Comanda>(), 
                It.IsAny<SqlConnection>(), It.IsAny<SqlTransaction>()), Times.Once);
            _mesasDALMock.Verify(x => x.UpdateEstado(1, 1, 1, 1, 1, 
                It.IsAny<SqlConnection>(), It.IsAny<SqlTransaction>()), Times.Once);
        }
    }
}
```

---

## 12. DEPLOYMENT

### Docker (Opcional)

**Dockerfile (Backend):**
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["SimpleResto.API/SimpleResto.API.csproj", "SimpleResto.API/"]
RUN dotnet restore "SimpleResto.API/SimpleResto.API.csproj"
COPY . .
WORKDIR "/src/SimpleResto.API"
RUN dotnet build "SimpleResto.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SimpleResto.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SimpleResto.API.dll"]
```

**docker-compose.yml:**
```yaml
version: '3.8'

services:
  api:
    build:
      context: .
      dockerfile: Dockerfile
    ports:
      - "5000:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DBMain=Server=sqlserver;Database=simpleresto;User Id=sa;Password=YourPassword123!
    depends_on:
      - sqlserver
      
  frontend:
    image: node:18-alpine
    working_dir: /app
    volumes:
      - ./frontend:/app
    ports:
      - "5173:5173"
    command: npm run dev
    
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourPassword123!
    ports:
      - "1433:1433"
```

---

**FIN DE ESPECIFICACIONES TÉCNICAS**

Este documento debe usarse como guía de referencia durante toda la implementación.
