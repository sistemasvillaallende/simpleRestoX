/*
  Script de chequeo posterior a:
  20260226_GESTION_USUARIOS_MULTIEMPRESA.sql
*/

SET NOCOUNT ON;

PRINT '=== TABLAS ===';
SELECT name
FROM sys.tables
WHERE name IN (
    'ROLES_SISTEMA',
    'USUARIOS_ROLES',
    'USUARIOS_X_EMPRESA_SUCURSAL',
    'PASSWORD_RECOVERY_CODES',
    'AUDIT_USUARIOS'
)
ORDER BY name;

PRINT '=== COLUMNAS DE SEGURIDAD EN USUARIOS ===';
SELECT c.name AS Columna
FROM sys.columns c
INNER JOIN sys.tables t ON c.object_id = t.object_id
WHERE t.name = 'USUARIOS'
  AND c.name IN (
      'TELEFONO',
      'PASSWORD_HASH_V2',
      'PASSWORD_SALT',
      'PASSWORD_ALGO',
      'FORZAR_CAMBIO_CLAVE',
      'INTENTOS_FALLIDOS',
      'BLOQUEADO_HASTA',
      'ULTIMO_LOGIN_AT',
      'EMAIL_VERIFICADO',
      'WHATSAPP_VERIFICADO'
  )
ORDER BY c.name;

PRINT '=== ROLES SEED ===';
SELECT IdRol, Codigo, Nombre, EsGlobal, Activo
FROM dbo.ROLES_SISTEMA
ORDER BY IdRol;

PRINT '=== TOP 20 USUARIOS + ROL ASIGNADO ===';
SELECT TOP 20
    u.ID AS IdUsuario,
    u.USUARIO,
    u.ID_EMPRESA,
    u.ID_SUCURSAL,
    ur.Activo AS RolActivo,
    r.Codigo AS RolCodigo
FROM dbo.USUARIOS u
LEFT JOIN dbo.USUARIOS_ROLES ur ON ur.IdUsuario = u.ID AND ur.Activo = 1
LEFT JOIN dbo.ROLES_SISTEMA r ON r.IdRol = ur.IdRol
ORDER BY u.ID DESC;

