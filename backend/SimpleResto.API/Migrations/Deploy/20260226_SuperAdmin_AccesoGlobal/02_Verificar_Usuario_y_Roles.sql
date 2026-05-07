SET NOCOUNT ON;

DECLARE @Usuario SYSNAME = 'admin';

SELECT
    u.ID,
    u.USUARIO,
    u.CUIT,
    u.ID_EMPRESA,
    u.ID_SUCURSAL,
    u.ACTIVO
FROM dbo.USUARIOS u
WHERE u.USUARIO = @Usuario;

SELECT
    ur.IdUsuarioRol,
    ur.IdUsuario,
    ur.IdEmpresa,
    ur.IdSucursal,
    r.Codigo AS RolCodigo,
    ur.Activo
FROM dbo.USUARIOS_ROLES ur
INNER JOIN dbo.ROLES_SISTEMA r ON r.IdRol = ur.IdRol
WHERE ur.IdUsuario = (
    SELECT TOP 1 u.ID
    FROM dbo.USUARIOS u
    WHERE u.USUARIO = @Usuario
    ORDER BY u.ID DESC
)
ORDER BY ur.IdUsuarioRol DESC;
