/*
    Script opcional:
    Migra datos de tabla legacy Roles_usuarios / ROLES_USUARIOS
    hacia dbo.USUARIOS_ROLES.

    Requisitos:
    - Haber ejecutado antes:
      20260226_GESTION_USUARIOS_MULTIEMPRESA.sql

    Comportamiento:
    - Si no existe tabla legacy, no hace nada.
    - Detecta columnas más comunes de forma automática.
    - Intenta mapear rol por:
        1) código/texto de rol legacy
        2) id de rol legacy (mapeo 1..4 -> ADMIN_EMPRESA/CAJA/MOZO/COCINA)
    - Completa IdEmpresa/IdSucursal desde USUARIOS si la legacy no las tiene.
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @LegacyTable SYSNAME = NULL;

IF OBJECT_ID('dbo.Roles_usuarios', 'U') IS NOT NULL
    SET @LegacyTable = 'dbo.Roles_usuarios';
ELSE IF OBJECT_ID('dbo.ROLES_USUARIOS', 'U') IS NOT NULL
    SET @LegacyTable = 'dbo.ROLES_USUARIOS';

IF @LegacyTable IS NULL
BEGIN
    PRINT 'No existe Roles_usuarios / ROLES_USUARIOS. Nada para migrar.';
    RETURN;
END

IF OBJECT_ID('dbo.USUARIOS_ROLES', 'U') IS NULL OR OBJECT_ID('dbo.ROLES_SISTEMA', 'U') IS NULL
BEGIN
    RAISERROR('Faltan tablas destino (USUARIOS_ROLES / ROLES_SISTEMA). Ejecutá primero el script principal.', 16, 1);
    RETURN;
END

PRINT 'Tabla legacy detectada: ' + @LegacyTable;

DECLARE @ObjId INT = OBJECT_ID(@LegacyTable);
DECLARE @cIdUsuario SYSNAME = NULL;
DECLARE @cIdEmpresa SYSNAME = NULL;
DECLARE @cIdSucursal SYSNAME = NULL;
DECLARE @cActivo SYSNAME = NULL;
DECLARE @cIdRol SYSNAME = NULL;
DECLARE @cRolTexto SYSNAME = NULL;
DECLARE @cUsuarioTexto SYSNAME = NULL;

;WITH cols AS (
    SELECT name, LOWER(REPLACE(name, '_', '')) AS n
    FROM sys.columns
    WHERE object_id = @ObjId
)
SELECT
    @cIdUsuario  = MAX(CASE WHEN n IN ('idusuario','usuarioid','iduser','idusu','idusuariologin','idusuariossistema','idus') THEN name END),
    @cIdEmpresa  = MAX(CASE WHEN n IN ('idempresa','empresaid') THEN name END),
    @cIdSucursal = MAX(CASE WHEN n IN ('idsucursal','sucursalid') THEN name END),
    @cActivo     = MAX(CASE WHEN n IN ('activo','activa','enabled') THEN name END),
    @cIdRol      = MAX(CASE WHEN n IN ('idrol','rolid') THEN name END),
    @cRolTexto   = MAX(CASE WHEN n IN ('rol','rolcodigo','codigorol','nombrerol') THEN name END),
    @cUsuarioTexto = MAX(CASE WHEN n IN ('usuario','nombreusuario','username','user','login') THEN name END)
FROM cols;

IF @cIdUsuario IS NULL AND @cUsuarioTexto IS NULL
BEGIN
    PRINT 'La tabla legacy no tiene columna de usuario; parece catálogo de roles (no asignación usuario-rol).';
    PRINT 'No se migra asignación a USUARIOS_ROLES desde esta tabla.';
    SELECT name AS ColumnasDetectadas
    FROM sys.columns
    WHERE object_id = @ObjId
    ORDER BY column_id;
    RETURN;
END

IF @cIdRol IS NULL AND @cRolTexto IS NULL
BEGIN
    RAISERROR('No se encontró columna de rol (id o texto) en la tabla legacy.', 16, 1);
    RETURN;
END

PRINT 'Columnas detectadas:';
PRINT '  IdUsuario:  ' + ISNULL(@cIdUsuario, '(null)');
PRINT '  UsuarioTxt: ' + ISNULL(@cUsuarioTexto, '(null)');
PRINT '  IdEmpresa:  ' + ISNULL(@cIdEmpresa, '(null)');
PRINT '  IdSucursal: ' + ISNULL(@cIdSucursal, '(null)');
PRINT '  Activo:     ' + ISNULL(@cActivo, '(null)');
PRINT '  IdRol:      ' + ISNULL(@cIdRol, '(null)');
PRINT '  RolTexto:   ' + ISNULL(@cRolTexto, '(null)');

IF OBJECT_ID('tempdb..#LegacyRoles') IS NOT NULL DROP TABLE #LegacyRoles;
CREATE TABLE #LegacyRoles (
    IdUsuario   INT NOT NULL,
    UsuarioTxt  VARCHAR(120) NULL,
    IdEmpresa   INT NULL,
    IdSucursal  INT NULL,
    CodigoRol   VARCHAR(60) NOT NULL,
    Activo      BIT NOT NULL
);

DECLARE @sql NVARCHAR(MAX) = N'
INSERT INTO #LegacyRoles (IdUsuario, UsuarioTxt, IdEmpresa, IdSucursal, CodigoRol, Activo)
SELECT
    ' + CASE WHEN @cIdUsuario IS NOT NULL THEN N'CAST(l.' + QUOTENAME(@cIdUsuario) + N' AS INT)' ELSE N'0' END + N' AS IdUsuario,
    ' + CASE WHEN @cUsuarioTexto IS NOT NULL THEN N'CAST(l.' + QUOTENAME(@cUsuarioTexto) + N' AS VARCHAR(120))' ELSE N'NULL' END + N' AS UsuarioTxt,
    ' + CASE WHEN @cIdEmpresa IS NOT NULL THEN N'CAST(l.' + QUOTENAME(@cIdEmpresa) + N' AS INT)' ELSE N'NULL' END + N' AS IdEmpresa,
    ' + CASE WHEN @cIdSucursal IS NOT NULL THEN N'CAST(l.' + QUOTENAME(@cIdSucursal) + N' AS INT)' ELSE N'NULL' END + N' AS IdSucursal,
    ' +
    CASE
        WHEN @cRolTexto IS NOT NULL THEN
            N'
            CASE
                WHEN UPPER(LTRIM(RTRIM(CAST(l.' + QUOTENAME(@cRolTexto) + N' AS VARCHAR(100))))) IN (''SUPERADMIN'',''SUPERADMIN_SISTEMA'') THEN ''SUPERADMIN_SISTEMA''
                WHEN UPPER(LTRIM(RTRIM(CAST(l.' + QUOTENAME(@cRolTexto) + N' AS VARCHAR(100))))) IN (''ADMIN'',''ADMIN_EMPRESA'') THEN ''ADMIN_EMPRESA''
                WHEN UPPER(LTRIM(RTRIM(CAST(l.' + QUOTENAME(@cRolTexto) + N' AS VARCHAR(100))))) IN (''ADMIN_SUCURSAL'') THEN ''ADMIN_SUCURSAL''
                WHEN UPPER(LTRIM(RTRIM(CAST(l.' + QUOTENAME(@cRolTexto) + N' AS VARCHAR(100))))) IN (''CAJA'',''CAJERO'') THEN ''CAJA''
                WHEN UPPER(LTRIM(RTRIM(CAST(l.' + QUOTENAME(@cRolTexto) + N' AS VARCHAR(100))))) IN (''MOZO'',''CAMARERO'') THEN ''MOZO''
                WHEN UPPER(LTRIM(RTRIM(CAST(l.' + QUOTENAME(@cRolTexto) + N' AS VARCHAR(100))))) IN (''COCINA'') THEN ''COCINA''
                WHEN UPPER(LTRIM(RTRIM(CAST(l.' + QUOTENAME(@cRolTexto) + N' AS VARCHAR(100))))) IN (''CONSULTA'',''LECTURA'') THEN ''CONSULTA''
                ELSE ''CONSULTA''
            END'
        ELSE
            N'
            CASE CAST(l.' + QUOTENAME(@cIdRol) + N' AS INT)
                WHEN 1 THEN ''ADMIN_EMPRESA''
                WHEN 2 THEN ''CAJA''
                WHEN 3 THEN ''MOZO''
                WHEN 4 THEN ''COCINA''
                ELSE ''CONSULTA''
            END'
    END + N' AS CodigoRol,
    ' + CASE WHEN @cActivo IS NOT NULL THEN N'CAST(l.' + QUOTENAME(@cActivo) + N' AS BIT)' ELSE N'1' END + N' AS Activo
FROM ' + @LegacyTable + N' l;
';

BEGIN TRY
    BEGIN TRAN;

    EXEC sp_executesql @sql;

    ;WITH Norm AS (
        SELECT
            COALESCE(NULLIF(lr.IdUsuario, 0), u.ID) AS IdUsuario,
            COALESCE(lr.IdEmpresa, u.ID_EMPRESA) AS IdEmpresa,
            COALESCE(lr.IdSucursal, u.ID_SUCURSAL) AS IdSucursal,
            lr.CodigoRol,
            lr.Activo
        FROM #LegacyRoles lr
        LEFT JOIN dbo.USUARIOS u
            ON (lr.IdUsuario <> 0 AND u.ID = lr.IdUsuario)
            OR (lr.IdUsuario = 0 AND lr.UsuarioTxt IS NOT NULL AND UPPER(LTRIM(RTRIM(u.USUARIO))) = UPPER(LTRIM(RTRIM(lr.UsuarioTxt))))
        WHERE lr.Activo = 1
    )
    INSERT INTO dbo.USUARIOS_ROLES (IdUsuario, IdRol, IdEmpresa, IdSucursal, Activo)
    SELECT n.IdUsuario, r.IdRol, n.IdEmpresa, n.IdSucursal, 1
    FROM Norm n
    INNER JOIN dbo.ROLES_SISTEMA r ON r.Codigo = n.CodigoRol AND r.Activo = 1
    WHERE n.IdEmpresa IS NOT NULL
      AND n.IdSucursal IS NOT NULL
      AND NOT EXISTS (
          SELECT 1
          FROM dbo.USUARIOS_ROLES ur
          WHERE ur.IdUsuario = n.IdUsuario
            AND ur.IdRol = r.IdRol
            AND ISNULL(ur.IdEmpresa, -1) = ISNULL(n.IdEmpresa, -1)
            AND ISNULL(ur.IdSucursal, -1) = ISNULL(n.IdSucursal, -1)
            AND ur.Activo = 1
      );

    COMMIT TRAN;

    PRINT 'Migración desde tabla legacy completada.';

    SELECT TOP 50
        ur.IdUsuario,
        ur.IdEmpresa,
        ur.IdSucursal,
        r.Codigo AS RolCodigo,
        ur.Activo,
        ur.FechaAlta
    FROM dbo.USUARIOS_ROLES ur
    INNER JOIN dbo.ROLES_SISTEMA r ON r.IdRol = ur.IdRol
    ORDER BY ur.IdUsuarioRol DESC;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    DECLARE @Err NVARCHAR(4000) = ERROR_MESSAGE();
    DECLARE @Line INT = ERROR_LINE();
    RAISERROR('Error al migrar Roles_usuarios (línea %d): %s', 16, 1, @Line, @Err);
END CATCH;
