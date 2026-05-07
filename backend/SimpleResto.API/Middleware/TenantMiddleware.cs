using System.Security.Claims;

namespace SimpleResto.API.Middleware;

/// <summary>
/// Middleware que extrae y valida el tenant (empresa/sucursal) del JWT
/// CRÍTICO: Todas las peticiones autenticadas deben tener IdEmpresa e IdSucursal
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
            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var roleCode = context.User.FindFirst("RoleCode")?.Value;
            var role = context.User.FindFirst(ClaimTypes.Role)?.Value;
            var isSuperAdmin = string.Equals(roleCode, "SUPERADMIN_SISTEMA", StringComparison.OrdinalIgnoreCase)
                               || role == "0";

            if (!isSuperAdmin && (string.IsNullOrEmpty(empresaId) || string.IsNullOrEmpty(sucursalId)))
            {
                _logger.LogWarning("❌ Request sin información de tenant. Usuario: {UserId}", userId);
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Token inválido: falta información de empresa/sucursal"
                });
                return;
            }

            context.Items["IdUsuario"] = int.Parse(userId ?? "0");

            if (!string.IsNullOrEmpty(empresaId))
                context.Items["IdEmpresa"] = int.Parse(empresaId);
            if (!string.IsNullOrEmpty(sucursalId))
                context.Items["IdSucursal"] = int.Parse(sucursalId);

            _logger.LogDebug("✅ Tenant validado - Empresa: {EmpresaId}, Sucursal: {SucursalId}, Usuario: {UserId}",
                empresaId, sucursalId, userId);
        }

        await _next(context);
    }
}

/// <summary>
/// Clase helper para acceder a información de tenant desde controllers
/// </summary>
public static class TenantContextExtensions
{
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

    public static int GetUsuarioId(this HttpContext context)
    {
        return context.Items.ContainsKey("IdUsuario")
            ? (int)context.Items["IdUsuario"]!
            : 0;
    }
}
