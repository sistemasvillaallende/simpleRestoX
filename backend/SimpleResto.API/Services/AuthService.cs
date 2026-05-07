using Microsoft.IdentityModel.Tokens;
using SimpleResto.API.DAL;
using SimpleResto.API.DTOs;
using SimpleResto.API.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SimpleResto.API.Services;

public interface IAuthService
{
    Task<List<EmpresaLoginDTO>> GetEmpresasActivas();
    Task<bool> ValidarEmpresa(int idEmpresa);
    Task<LoginResponse?> Login(int idEmpresa, string usuario, string password);
    Task<Usuario?> ValidateCredentials(string cuit, string nombreUsuario, string password);
    Task<LoginResponse> GenerateToken(int idUsuario, int idEmpresa, int idSucursal);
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
            Logo = e.Logo
        }).ToList();
    }

    public async Task<bool> ValidarEmpresa(int idEmpresa)
    {
        var empresa = await _empresasDAL.GetByPk(idEmpresa);
        return empresa != null && empresa.Activo;
    }

    public async Task<LoginResponse?> Login(int idEmpresa, string usuario, string password)
    {
        var user = await _usuariosDAL.GetByUsuarioYEmpresa(usuario, idEmpresa);
        if (user == null || !VerifyPassword(password, user.Password) || !user.Activo)
        {
            return null;
        }

        var token = GenerateJwtToken(user);
        var expirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "480");

        return new LoginResponse
        {
            Token = token,
            Usuario = user.NombreUsuario,
            NombreCompleto = user.NombreCompleto,
            Cuit = user.Cuit ?? string.Empty,
            IdEmpresa = user.IdEmpresa,
            NombreEmpresa = user.NombreEmpresa ?? string.Empty,
            IdSucursal = user.IdSucursal,
            NombreSucursal = user.NombreSucursal ?? string.Empty,
            Rol = user.Rol,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes)
        };
    }

    public async Task<Usuario?> ValidateCredentials(string cuit, string nombreUsuario, string password)
    {
        var user = await _usuariosDAL.GetByUsuarioYCuit(nombreUsuario, cuit);
        if (user == null || !VerifyPassword(password, user.Password))
        {
            _logger.LogWarning("Credenciales invalidas: Cuit={Cuit}, Usuario={Usuario}", cuit, nombreUsuario);
            return null;
        }

        if (!user.Activo)
        {
            return null;
        }

        return user;
    }

    public async Task<LoginResponse> GenerateToken(int idUsuario, int idEmpresa, int idSucursal)
    {
        var user = await _usuariosDAL.GetByUsuarioConEmpresaSucursal(idUsuario, idEmpresa, idSucursal);
        if (user == null)
        {
            throw new InvalidOperationException("Usuario no encontrado");
        }

        var token = GenerateJwtToken(user);
        var expirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "480");

        return new LoginResponse
        {
            Token = token,
            Usuario = user.NombreUsuario,
            NombreCompleto = user.NombreCompleto,
            Cuit = user.Cuit ?? string.Empty,
            IdEmpresa = user.IdEmpresa,
            NombreEmpresa = user.NombreEmpresa ?? string.Empty,
            IdSucursal = user.IdSucursal,
            NombreSucursal = user.NombreSucursal ?? string.Empty,
            Rol = user.Rol,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes)
        };
    }

    private string GenerateJwtToken(Usuario user)
    {
        var key = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key no configurada");
        var securityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.IdUsuario.ToString()),
            new Claim(ClaimTypes.Name, user.NombreUsuario),
            new Claim(ClaimTypes.Role, user.Rol.ToString()),
            new Claim("RoleCode", string.IsNullOrWhiteSpace(user.RolCodigo) ? "CONSULTA" : user.RolCodigo),
            new Claim("IdEmpresa", user.IdEmpresa.ToString()),
            new Claim("IdSucursal", user.IdSucursal.ToString()),
            new Claim("NombreCompleto", user.NombreCompleto),
            new Claim("NombreEmpresa", user.NombreEmpresa ?? string.Empty),
            new Claim("Cuit", user.Cuit ?? string.Empty)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "480")),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private bool VerifyPassword(string password, string hashedPassword)
    {
        var passwordHash = ComputeMD5Hash(password);
        return passwordHash.Equals(hashedPassword, StringComparison.OrdinalIgnoreCase);
    }

    private string ComputeMD5Hash(string input)
    {
        using var md5 = System.Security.Cryptography.MD5.Create();
        byte[] inputBytes = Encoding.ASCII.GetBytes(input);
        byte[] hashBytes = md5.ComputeHash(inputBytes);
        var sb = new StringBuilder();
        for (int i = 0; i < hashBytes.Length; i++)
        {
            sb.Append(hashBytes[i].ToString("x2"));
        }
        return sb.ToString();
    }
}
