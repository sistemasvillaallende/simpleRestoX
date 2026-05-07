SET NOCOUNT ON;

DECLARE @Usuario SYSNAME = 'admin';

SELECT TOP 20
    ur.IdUsuarioRol,
    u.USUARIO,
    r.Codigo AS RolCodigo,
    ur.IdEmpresa,
    ur.IdSucursal,
    ur.Activo,
    ur.FechaAlta
FROM dbo.USUARIOS_ROLES ur
INNER JOIN dbo.USUARIOS u ON u.ID = ur.IdUsuario
INNER JOIN dbo.ROLES_SISTEMA r ON r.IdRol = ur.IdRol
WHERE u.USUARIO = @Usuario
ORDER BY ur.IdUsuarioRol DESC;
