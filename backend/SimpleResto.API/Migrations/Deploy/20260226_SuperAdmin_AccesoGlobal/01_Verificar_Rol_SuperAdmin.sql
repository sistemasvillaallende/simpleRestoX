SET NOCOUNT ON;

SELECT
    IdRol,
    Codigo,
    Nombre,
    EsGlobal,
    Activo
FROM dbo.ROLES_SISTEMA
WHERE Codigo = 'SUPERADMIN_SISTEMA';
