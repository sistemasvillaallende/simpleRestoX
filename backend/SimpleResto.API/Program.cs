using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using SimpleResto.API.DAL;
using SimpleResto.API.Middleware;
using SimpleResto.API.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==================== SERILOG LOGGING ====================
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .WriteTo.File("logs/simpleresto-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// ==================== SERVICES ====================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger con JWT
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SimpleResto API",
        Version = "v1",
        Description = "API REST para sistema de gestión gastronómica multi-tenant",
        Contact = new OpenApiContact
        {
            Name = "SimpleResto Team",
            Email = "info@simpleresto.com"
        }
    });

    // Configuración JWT en Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header usando Bearer scheme. Ejemplo: \"Authorization: Bearer {token}\"",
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

// ==================== JWT AUTHENTICATION ====================
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key no configurada");
var key = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false; // En producción cambiar a true
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// ==================== CORS ====================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() 
            ?? new[] { "http://localhost:3000", "http://localhost:3001", "http://localhost:3002" };

        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// ==================== DEPENDENCY INJECTION ====================
// DAL - Base
builder.Services.AddScoped<DALBase>();

// DAL - Core
builder.Services.AddScoped<IEmpresasDAL, EmpresasDAL>();
builder.Services.AddScoped<ISucursalesDAL, SucursalesDAL>();
builder.Services.AddScoped<IUsuariosDAL, UsuariosDAL>();
builder.Services.AddScoped<IUsuariosEmpresaSucursalDAL, UsuariosEmpresaSucursalDAL>();
builder.Services.AddScoped<ISeguridadDAL, SeguridadDAL>();

// DAL - Mesas y Salones
builder.Services.AddScoped<IMesasDAL, MesasDAL>();
builder.Services.AddScoped<ISalonesDAL, SalonesDAL>();
builder.Services.AddScoped<IMesasConfigDAL, MesasConfigDAL>();

// DAL - Comandas
builder.Services.AddScoped<IComandasDAL, ComandasDAL>();
builder.Services.AddScoped<IDetalleComandasDAL, DetalleComandasDAL>();

// DAL - Productos, Categorías y Proveedores
builder.Services.AddScoped<IProductosDAL, ProductosDAL>();
builder.Services.AddScoped<ICategoriasDAL, CategoriasDAL>();
builder.Services.AddScoped<IProveedoresDAL, ProveedoresDAL>();

// DAL - Ventas
builder.Services.AddScoped<IVentasDAL, VentasDAL>();
builder.Services.AddScoped<IDetalleVentasDAL, DetalleVentasDAL>();
builder.Services.AddScoped<IPagosVentaDAL, PagosVentaDAL>();
builder.Services.AddScoped<IMediosPagoDAL, MediosPagoDAL>();

// DAL - Clientes
builder.Services.AddScoped<IClientesDAL, ClientesDAL>();

// DAL - Catálogos y Referencias
builder.Services.AddScoped<IPaisesDAL, PaisesDAL>();
builder.Services.AddScoped<IProvinciasDAL, ProvinciasDAL>();
builder.Services.AddScoped<ICondicionIvaDAL, CondicionIvaDAL>();
builder.Services.AddScoped<ITiposComprobanteDAL, TiposComprobanteDAL>();

// DAL - Personal y Operaciones
builder.Services.AddScoped<ICamarerosDAL, CamarerosDAL>();
builder.Services.AddScoped<IDescuentosDAL, DescuentosDAL>();
builder.Services.AddScoped<IPlanillaCajaDAL, PlanillaCajaDAL>();

// DAL - Tags y Features
builder.Services.AddScoped<ITagsProductoDAL, TagsProductoDAL>();
builder.Services.AddScoped<ITagsComandaDAL, TagsComandaDAL>();
builder.Services.AddScoped<ICocinasDAL, CocinasDAL>();
builder.Services.AddScoped<IMesasCajeroDAL, MesasCajeroDAL>();
builder.Services.AddScoped<IPlanesPagoDAL, PlanesPagoDAL>();

// DAL - Contabilidad
builder.Services.AddScoped<ITipoCuentaDAL, TipoCuentaDAL>();
builder.Services.AddScoped<IPlanCuentasDAL, PlanCuentasDAL>();
builder.Services.AddScoped<IGrupoCuentasDAL, GrupoCuentasDAL>();
builder.Services.AddScoped<ITipoMovimientoCuentaDAL, TipoMovimientoCuentaDAL>();
builder.Services.AddScoped<IMovimientosCuentaDAL, MovimientosCuentaDAL>();

// DAL - Facturación
builder.Services.AddScoped<ILotesFacturaDAL, LotesFacturaDAL>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMesasService, MesasService>();
builder.Services.AddScoped<IMesasConfigService, MesasConfigService>();
builder.Services.AddScoped<IComandasService, ComandasService>();
builder.Services.AddScoped<IProductosService, ProductosService>();

// Sales service (Cerrar Mesa flow)
builder.Services.AddScoped<IVentasService, VentasService>();

// Configuration
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

var app = builder.Build();

// ==================== MIDDLEWARE PIPELINE ====================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SimpleResto API v1");
        c.RoutePrefix = string.Empty; // Swagger en la raíz
    });
}

app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthentication();

// Middleware Multi-Tenant (extrae empresa/sucursal del JWT)
app.UseMiddleware<TenantMiddleware>();

app.UseAuthorization();

app.MapControllers();

Log.Information("🚀 SimpleResto API iniciada - Multi-Tenant System");
Log.Information("📚 Swagger UI disponible en: http://localhost:5050");

app.Run();
