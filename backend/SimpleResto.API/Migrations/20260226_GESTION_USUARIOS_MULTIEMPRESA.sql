/*
    Script: 20260226_GESTION_USUARIOS_MULTIEMPRESA.sql
    Motor: SQL Server
    Base objetivo: simpleresto

    Objetivo:
    - Endurecer seguridad de usuarios (sin romper login legacy MD5 actual).
    - Crear base RBAC (roles y asignación por empresa/sucursal).
    - Crear base de recuperación de contraseña (email/whatsapp por OTP).
    - Crear SPs para:
        1) Alta Empresa + Sucursal + Admin
        2) Upsert de usuario con alcance (empresa/sucursal) y rol
        3) Baja lógica usuario
        4) Reset de contraseña

    NOTA:
    - Este script asume esquema legacy usado por el backend actual:
      EMPRESA(ID), SUCURSALES(ID), USUARIOS(ID, USUARIO, PASS, ROL, ID_EMPRESA, ID_SUCURSAL, ...).
    - Es idempotente: se puede ejecutar más de una vez.
*/

SET NOCOUNT ON;

BEGIN TRY
    BEGIN TRAN;

    /* =========================================================
       1) TABLA DE ROLES (RBAC)
       ========================================================= */
    IF OBJECT_ID('dbo.ROLES_SISTEMA', 'U') IS NULL
    BEGIN
        CREATE TABLE dbo.ROLES_SISTEMA (
            IdRol               INT IDENTITY(1,1) PRIMARY KEY,
            Codigo              VARCHAR(60) NOT NULL,
            Nombre              VARCHAR(120) NOT NULL,
            Descripcion         VARCHAR(300) NULL,
            EsGlobal            BIT NOT NULL CONSTRAINT DF_ROLES_SISTEMA_EsGlobal DEFAULT(0),
            Activo              BIT NOT NULL CONSTRAINT DF_ROLES_SISTEMA_Activo DEFAULT(1),
            FechaAlta           DATETIME2 NOT NULL CONSTRAINT DF_ROLES_SISTEMA_FechaAlta DEFAULT(SYSDATETIME()),
            CONSTRAINT UQ_ROLES_SISTEMA_Codigo UNIQUE (Codigo)
        );
    END;

    /* =========================================================
       2) ASIGNACIÓN USUARIO-ROL (con scope empresa/sucursal)
       ========================================================= */
    IF OBJECT_ID('dbo.USUARIOS_ROLES', 'U') IS NULL
    BEGIN
        CREATE TABLE dbo.USUARIOS_ROLES (
            IdUsuarioRol         BIGINT IDENTITY(1,1) PRIMARY KEY,
            IdUsuario            INT NOT NULL,
            IdRol                INT NOT NULL,
            IdEmpresa            INT NULL,
            IdSucursal           INT NULL,
            Activo               BIT NOT NULL CONSTRAINT DF_USUARIOS_ROLES_Activo DEFAULT(1),
            FechaAlta            DATETIME2 NOT NULL CONSTRAINT DF_USUARIOS_ROLES_FechaAlta DEFAULT(SYSDATETIME()),
            FechaBaja            DATETIME2 NULL,
            CreadoPor            INT NULL
        );

        IF OBJECT_ID('dbo.USUARIOS', 'U') IS NOT NULL
            ALTER TABLE dbo.USUARIOS_ROLES
            ADD CONSTRAINT FK_USUARIOS_ROLES_USUARIOS FOREIGN KEY (IdUsuario) REFERENCES dbo.USUARIOS(ID);

        IF OBJECT_ID('dbo.ROLES_SISTEMA', 'U') IS NOT NULL
            ALTER TABLE dbo.USUARIOS_ROLES
            ADD CONSTRAINT FK_USUARIOS_ROLES_ROLES FOREIGN KEY (IdRol) REFERENCES dbo.ROLES_SISTEMA(IdRol);

        IF OBJECT_ID('dbo.EMPRESA', 'U') IS NOT NULL
            ALTER TABLE dbo.USUARIOS_ROLES
            ADD CONSTRAINT FK_USUARIOS_ROLES_EMPRESA FOREIGN KEY (IdEmpresa) REFERENCES dbo.EMPRESA(ID);

        IF OBJECT_ID('dbo.SUCURSALES', 'U') IS NOT NULL
            ALTER TABLE dbo.USUARIOS_ROLES
            ADD CONSTRAINT FK_USUARIOS_ROLES_SUCURSALES FOREIGN KEY (IdSucursal) REFERENCES dbo.SUCURSALES(ID);

        CREATE NONCLUSTERED INDEX IX_USUARIOS_ROLES_USUARIO_ACTIVO
            ON dbo.USUARIOS_ROLES (IdUsuario, Activo);
    END;

    IF COL_LENGTH('dbo.USUARIOS_ROLES', 'CreadoPor') IS NULL
        ALTER TABLE dbo.USUARIOS_ROLES ADD CreadoPor INT NULL;

    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE name = 'UQ_USUARIOS_ROLES_ACTIVO_SCOPE'
          AND object_id = OBJECT_ID('dbo.USUARIOS_ROLES')
    )
    BEGIN
        CREATE UNIQUE NONCLUSTERED INDEX UQ_USUARIOS_ROLES_ACTIVO_SCOPE
            ON dbo.USUARIOS_ROLES (IdUsuario, IdRol, IdEmpresa, IdSucursal)
            WHERE Activo = 1;
    END;

    /* =========================================================
       3) TABLA PUENTE USUARIO-EMPRESA-SUCURSAL (si falta)
       ========================================================= */
    IF OBJECT_ID('dbo.USUARIOS_X_EMPRESA_SUCURSAL', 'U') IS NULL
    BEGIN
        CREATE TABLE dbo.USUARIOS_X_EMPRESA_SUCURSAL (
            IdRelacion          INT IDENTITY(1,1) PRIMARY KEY,
            IdUsuario           INT NOT NULL,
            IdEmpresa           INT NOT NULL,
            IdSucursal          INT NOT NULL,
            FechaAsignacion     DATETIME2 NOT NULL CONSTRAINT DF_UXES_FechaAsignacion DEFAULT(SYSDATETIME()),
            Activo              BIT NOT NULL CONSTRAINT DF_UXES_Activo DEFAULT(1),
            CreadoPor           INT NULL
        );

        ALTER TABLE dbo.USUARIOS_X_EMPRESA_SUCURSAL
            ADD CONSTRAINT FK_UXES_USUARIOS FOREIGN KEY (IdUsuario) REFERENCES dbo.USUARIOS(ID);
        ALTER TABLE dbo.USUARIOS_X_EMPRESA_SUCURSAL
            ADD CONSTRAINT FK_UXES_EMPRESA FOREIGN KEY (IdEmpresa) REFERENCES dbo.EMPRESA(ID);
        ALTER TABLE dbo.USUARIOS_X_EMPRESA_SUCURSAL
            ADD CONSTRAINT FK_UXES_SUCURSALES FOREIGN KEY (IdSucursal) REFERENCES dbo.SUCURSALES(ID);

        CREATE NONCLUSTERED INDEX IX_UXES_Usuario_Activo
            ON dbo.USUARIOS_X_EMPRESA_SUCURSAL (IdUsuario, Activo);
    END;

    IF COL_LENGTH('dbo.USUARIOS_X_EMPRESA_SUCURSAL', 'CreadoPor') IS NULL
        ALTER TABLE dbo.USUARIOS_X_EMPRESA_SUCURSAL ADD CreadoPor INT NULL;

    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE name = 'UQ_UXES_ACTIVO'
          AND object_id = OBJECT_ID('dbo.USUARIOS_X_EMPRESA_SUCURSAL')
    )
    BEGIN
        CREATE UNIQUE NONCLUSTERED INDEX UQ_UXES_ACTIVO
            ON dbo.USUARIOS_X_EMPRESA_SUCURSAL (IdUsuario, IdEmpresa, IdSucursal)
            WHERE Activo = 1;
    END;

    /* =========================================================
       4) HARDENING EN USUARIOS (compatibilidad legacy)
       ========================================================= */
    IF COL_LENGTH('dbo.USUARIOS', 'TELEFONO') IS NULL
        ALTER TABLE dbo.USUARIOS ADD TELEFONO VARCHAR(40) NULL;

    IF COL_LENGTH('dbo.USUARIOS', 'PASSWORD_HASH_V2') IS NULL
        ALTER TABLE dbo.USUARIOS ADD PASSWORD_HASH_V2 VARBINARY(256) NULL;

    IF COL_LENGTH('dbo.USUARIOS', 'PASSWORD_SALT') IS NULL
        ALTER TABLE dbo.USUARIOS ADD PASSWORD_SALT VARBINARY(128) NULL;

    IF COL_LENGTH('dbo.USUARIOS', 'PASSWORD_ALGO') IS NULL
        ALTER TABLE dbo.USUARIOS ADD PASSWORD_ALGO VARCHAR(30) NOT NULL CONSTRAINT DF_USUARIOS_PASSWORD_ALGO DEFAULT('MD5');

    IF COL_LENGTH('dbo.USUARIOS', 'FORZAR_CAMBIO_CLAVE') IS NULL
        ALTER TABLE dbo.USUARIOS ADD FORZAR_CAMBIO_CLAVE BIT NOT NULL CONSTRAINT DF_USUARIOS_FORZAR_CAMBIO DEFAULT(0);

    IF COL_LENGTH('dbo.USUARIOS', 'INTENTOS_FALLIDOS') IS NULL
        ALTER TABLE dbo.USUARIOS ADD INTENTOS_FALLIDOS INT NOT NULL CONSTRAINT DF_USUARIOS_INTENTOS DEFAULT(0);

    IF COL_LENGTH('dbo.USUARIOS', 'BLOQUEADO_HASTA') IS NULL
        ALTER TABLE dbo.USUARIOS ADD BLOQUEADO_HASTA DATETIME2 NULL;

    IF COL_LENGTH('dbo.USUARIOS', 'ULTIMO_LOGIN_AT') IS NULL
        ALTER TABLE dbo.USUARIOS ADD ULTIMO_LOGIN_AT DATETIME2 NULL;

    IF COL_LENGTH('dbo.USUARIOS', 'EMAIL_VERIFICADO') IS NULL
        ALTER TABLE dbo.USUARIOS ADD EMAIL_VERIFICADO BIT NOT NULL CONSTRAINT DF_USUARIOS_EMAIL_VER DEFAULT(0);

    IF COL_LENGTH('dbo.USUARIOS', 'WHATSAPP_VERIFICADO') IS NULL
        ALTER TABLE dbo.USUARIOS ADD WHATSAPP_VERIFICADO BIT NOT NULL CONSTRAINT DF_USUARIOS_WSP_VER DEFAULT(0);

    /* =========================================================
       5) RECUPERO DE CLAVE (OTP)
       ========================================================= */
    IF OBJECT_ID('dbo.PASSWORD_RECOVERY_CODES', 'U') IS NULL
    BEGIN
        CREATE TABLE dbo.PASSWORD_RECOVERY_CODES (
            IdRecovery           BIGINT IDENTITY(1,1) PRIMARY KEY,
            IdUsuario            INT NOT NULL,
            Canal                VARCHAR(20) NOT NULL,   -- EMAIL | WHATSAPP
            Destino              VARCHAR(200) NOT NULL,  -- mail o teléfono destino
            CodigoHash           VARBINARY(64) NOT NULL, -- hash SHA2_256 del OTP
            ExpiraAt             DATETIME2 NOT NULL,
            UsadoAt              DATETIME2 NULL,
            Intentos             INT NOT NULL CONSTRAINT DF_RECOVERY_INTENTOS DEFAULT(0),
            MaxIntentos          INT NOT NULL CONSTRAINT DF_RECOVERY_MAXINT DEFAULT(5),
            IpSolicitante        VARCHAR(50) NULL,
            UserAgent            VARCHAR(300) NULL,
            FechaAlta            DATETIME2 NOT NULL CONSTRAINT DF_RECOVERY_FECHA DEFAULT(SYSDATETIME())
        );

        ALTER TABLE dbo.PASSWORD_RECOVERY_CODES
            ADD CONSTRAINT FK_RECOVERY_USUARIO FOREIGN KEY (IdUsuario) REFERENCES dbo.USUARIOS(ID);

        CREATE NONCLUSTERED INDEX IX_RECOVERY_USUARIO_FECHA
            ON dbo.PASSWORD_RECOVERY_CODES (IdUsuario, FechaAlta DESC);
    END;

    /* =========================================================
       6) AUDITORÍA BÁSICA DE USUARIOS
       ========================================================= */
    IF OBJECT_ID('dbo.AUDIT_USUARIOS', 'U') IS NULL
    BEGIN
        CREATE TABLE dbo.AUDIT_USUARIOS (
            IdAudit              BIGINT IDENTITY(1,1) PRIMARY KEY,
            IdUsuarioAfectado    INT NOT NULL,
            Accion               VARCHAR(50) NOT NULL,  -- CREATE, UPDATE, DISABLE, RESET_PASSWORD, ASSIGN_ROLE...
            Detalle              NVARCHAR(MAX) NULL,
            IdUsuarioActor       INT NULL,
            IdEmpresa            INT NULL,
            IdSucursal           INT NULL,
            FechaAlta            DATETIME2 NOT NULL CONSTRAINT DF_AUDIT_USUARIOS_FECHA DEFAULT(SYSDATETIME())
        );

        CREATE NONCLUSTERED INDEX IX_AUDIT_USUARIOS_AFECTADO
            ON dbo.AUDIT_USUARIOS (IdUsuarioAfectado, FechaAlta DESC);
    END;

    /* =========================================================
       7) SEED DE ROLES
       ========================================================= */
    MERGE dbo.ROLES_SISTEMA AS T
    USING (VALUES
        ('SUPERADMIN_SISTEMA', 'SuperAdmin Sistema', 'Administrador global de la plataforma', 1),
        ('ADMIN_EMPRESA',      'Admin Empresa',      'Administra usuarios y datos de su empresa', 0),
        ('ADMIN_SUCURSAL',     'Admin Sucursal',     'Administra usuarios y datos de su sucursal', 0),
        ('CAJA',               'Caja',               'Operación de facturación y cobro', 0),
        ('MOZO',               'Mozo',               'Operación de mesas y comandas', 0),
        ('COCINA',             'Cocina',             'Operación de preparación/pedidos', 0),
        ('CONSULTA',           'Consulta',           'Solo lectura', 0)
    ) AS S(Codigo, Nombre, Descripcion, EsGlobal)
    ON T.Codigo = S.Codigo
    WHEN MATCHED THEN
        UPDATE SET Nombre = S.Nombre, Descripcion = S.Descripcion, EsGlobal = S.EsGlobal, Activo = 1
    WHEN NOT MATCHED THEN
        INSERT (Codigo, Nombre, Descripcion, EsGlobal, Activo)
        VALUES (S.Codigo, S.Nombre, S.Descripcion, S.EsGlobal, 1);

    /* =========================================================
       8) MIGRACIÓN INICIAL: ROL INT legacy -> USUARIOS_ROLES
       ========================================================= */
    ;WITH RolesLegacy AS (
        SELECT
            u.ID AS IdUsuario,
            u.ID_EMPRESA AS IdEmpresa,
            u.ID_SUCURSAL AS IdSucursal,
            CASE u.ROL
                WHEN 1 THEN 'ADMIN_EMPRESA'
                WHEN 2 THEN 'CAJA'
                WHEN 3 THEN 'MOZO'
                WHEN 4 THEN 'COCINA'
                ELSE 'CONSULTA'
            END AS CodigoRol
        FROM dbo.USUARIOS u
        WHERE u.ACTIVO = 1
    )
    INSERT INTO dbo.USUARIOS_ROLES (IdUsuario, IdRol, IdEmpresa, IdSucursal, Activo)
    SELECT rl.IdUsuario, r.IdRol, rl.IdEmpresa, rl.IdSucursal, 1
    FROM RolesLegacy rl
    INNER JOIN dbo.ROLES_SISTEMA r ON r.Codigo = rl.CodigoRol
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.USUARIOS_ROLES ur
        WHERE ur.IdUsuario = rl.IdUsuario
          AND ur.IdRol = r.IdRol
          AND ISNULL(ur.IdEmpresa, -1) = ISNULL(rl.IdEmpresa, -1)
          AND ISNULL(ur.IdSucursal, -1) = ISNULL(rl.IdSucursal, -1)
          AND ur.Activo = 1
    );

    COMMIT TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRAN;

    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
    DECLARE @ErrLine INT = ERROR_LINE();
    RAISERROR('Error en script de gestión usuarios (línea %d): %s', 16, 1, @ErrLine, @ErrMsg);
END CATCH;
GO

/* =========================================================
   9) PROCEDIMIENTOS
   ========================================================= */

/* ---------- SP: Alta Empresa + Sucursal + Admin ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_seg_alta_empresa_sucursal_admin
    @Cuit               VARCHAR(20),
    @RazonSocial        VARCHAR(200),
    @NombreFantasia     VARCHAR(200),
    @DireccionEmpresa   VARCHAR(250) = NULL,
    @TelefonoEmpresa    VARCHAR(50) = NULL,
    @EmailEmpresa       VARCHAR(120) = NULL,

    @NombreSucursal     VARCHAR(150),
    @DireccionSucursal  VARCHAR(250) = NULL,
    @TelefonoSucursal   VARCHAR(50) = NULL,

    @UsuarioAdmin       VARCHAR(80),
    @PasswordPlano      VARCHAR(120),
    @ApellidoAdmin      VARCHAR(80),
    @NombreAdmin        VARCHAR(80),
    @EmailAdmin         VARCHAR(120) = NULL,
    @TelefonoAdmin      VARCHAR(40) = NULL,

    @IdUsuarioActor     INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @IdEmpresa INT, @IdSucursal INT, @IdUsuario INT, @IdRolAdminEmpresa INT;
    DECLARE @sqlEmpresa NVARCHAR(MAX), @sqlSucursal NVARCHAR(MAX);

    BEGIN TRY
        BEGIN TRAN;

        IF EXISTS (SELECT 1 FROM dbo.EMPRESA WHERE CUIT = @Cuit)
            THROW 50001, 'Ya existe una empresa con ese CUIT.', 1;

        SET @sqlEmpresa = N'INSERT INTO dbo.EMPRESA (CUIT, RAZON_SOCIAL, NOMBRE_FANTASIA';
        SET @sqlEmpresa += CASE WHEN COL_LENGTH('dbo.EMPRESA', 'DIRECCION') IS NOT NULL THEN N', DIRECCION' ELSE N'' END;
        SET @sqlEmpresa += CASE WHEN COL_LENGTH('dbo.EMPRESA', 'TELEFONO') IS NOT NULL THEN N', TELEFONO' ELSE N'' END;
        SET @sqlEmpresa += CASE WHEN COL_LENGTH('dbo.EMPRESA', 'EMAIL') IS NOT NULL THEN N', EMAIL' ELSE N'' END;
        SET @sqlEmpresa += CASE WHEN COL_LENGTH('dbo.EMPRESA', 'ACTIVO') IS NOT NULL THEN N', ACTIVO' ELSE N'' END;
        SET @sqlEmpresa += N') VALUES (@Cuit, @RazonSocial, @NombreFantasia';
        SET @sqlEmpresa += CASE WHEN COL_LENGTH('dbo.EMPRESA', 'DIRECCION') IS NOT NULL THEN N', @DireccionEmpresa' ELSE N'' END;
        SET @sqlEmpresa += CASE WHEN COL_LENGTH('dbo.EMPRESA', 'TELEFONO') IS NOT NULL THEN N', @TelefonoEmpresa' ELSE N'' END;
        SET @sqlEmpresa += CASE WHEN COL_LENGTH('dbo.EMPRESA', 'EMAIL') IS NOT NULL THEN N', @EmailEmpresa' ELSE N'' END;
        SET @sqlEmpresa += CASE WHEN COL_LENGTH('dbo.EMPRESA', 'ACTIVO') IS NOT NULL THEN N', 1' ELSE N'' END;
        SET @sqlEmpresa += N'); SELECT CAST(SCOPE_IDENTITY() AS INT);';

        EXEC sp_executesql
            @sqlEmpresa,
            N'@Cuit VARCHAR(20), @RazonSocial VARCHAR(200), @NombreFantasia VARCHAR(200), @DireccionEmpresa VARCHAR(250), @TelefonoEmpresa VARCHAR(50), @EmailEmpresa VARCHAR(120)',
            @Cuit = @Cuit,
            @RazonSocial = @RazonSocial,
            @NombreFantasia = @NombreFantasia,
            @DireccionEmpresa = @DireccionEmpresa,
            @TelefonoEmpresa = @TelefonoEmpresa,
            @EmailEmpresa = @EmailEmpresa;

        SET @IdEmpresa = SCOPE_IDENTITY();
        IF @IdEmpresa IS NULL
        BEGIN
            SELECT TOP 1 @IdEmpresa = ID
            FROM dbo.EMPRESA
            WHERE CUIT = @Cuit
            ORDER BY ID DESC;
        END

        SET @sqlSucursal = N'INSERT INTO dbo.SUCURSALES (ID_EMPRESA, NOMBRE';
        SET @sqlSucursal += CASE WHEN COL_LENGTH('dbo.SUCURSALES', 'DIRECCION') IS NOT NULL THEN N', DIRECCION' ELSE N'' END;
        SET @sqlSucursal += CASE WHEN COL_LENGTH('dbo.SUCURSALES', 'TELEFONO') IS NOT NULL THEN N', TELEFONO' ELSE N'' END;
        SET @sqlSucursal += CASE WHEN COL_LENGTH('dbo.SUCURSALES', 'ACTIVO') IS NOT NULL THEN N', ACTIVO' ELSE N'' END;
        SET @sqlSucursal += N') VALUES (@IdEmpresa, @NombreSucursal';
        SET @sqlSucursal += CASE WHEN COL_LENGTH('dbo.SUCURSALES', 'DIRECCION') IS NOT NULL THEN N', @DireccionSucursal' ELSE N'' END;
        SET @sqlSucursal += CASE WHEN COL_LENGTH('dbo.SUCURSALES', 'TELEFONO') IS NOT NULL THEN N', @TelefonoSucursal' ELSE N'' END;
        SET @sqlSucursal += CASE WHEN COL_LENGTH('dbo.SUCURSALES', 'ACTIVO') IS NOT NULL THEN N', 1' ELSE N'' END;
        SET @sqlSucursal += N'); SELECT CAST(SCOPE_IDENTITY() AS INT);';

        EXEC sp_executesql
            @sqlSucursal,
            N'@IdEmpresa INT, @NombreSucursal VARCHAR(150), @DireccionSucursal VARCHAR(250), @TelefonoSucursal VARCHAR(50)',
            @IdEmpresa = @IdEmpresa,
            @NombreSucursal = @NombreSucursal,
            @DireccionSucursal = @DireccionSucursal,
            @TelefonoSucursal = @TelefonoSucursal;

        SET @IdSucursal = SCOPE_IDENTITY();
        IF @IdSucursal IS NULL
        BEGIN
            SELECT TOP 1 @IdSucursal = ID
            FROM dbo.SUCURSALES
            WHERE ID_EMPRESA = @IdEmpresa
              AND NOMBRE = @NombreSucursal
            ORDER BY ID DESC;
        END

        INSERT INTO dbo.USUARIOS (ID_EMPRESA, ID_SUCURSAL, USUARIO, PASS, APELLIDO, NOMBRE, MAIL, ROL, ACTIVO, FECHA_ALTA, TELEFONO, PASSWORD_ALGO)
        VALUES (
            @IdEmpresa,
            @IdSucursal,
            @UsuarioAdmin,
            LOWER(CONVERT(VARCHAR(32), HASHBYTES('MD5', @PasswordPlano), 2)),
            @ApellidoAdmin,
            @NombreAdmin,
            @EmailAdmin,
            1,  -- compat legacy
            1,
            GETDATE(),
            @TelefonoAdmin,
            'MD5'
        );

        SET @IdUsuario = SCOPE_IDENTITY();

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.USUARIOS_X_EMPRESA_SUCURSAL
            WHERE IdUsuario = @IdUsuario AND IdEmpresa = @IdEmpresa AND IdSucursal = @IdSucursal AND Activo = 1
        )
        BEGIN
            IF COL_LENGTH('dbo.USUARIOS_X_EMPRESA_SUCURSAL', 'CreadoPor') IS NOT NULL
                INSERT INTO dbo.USUARIOS_X_EMPRESA_SUCURSAL (IdUsuario, IdEmpresa, IdSucursal, Activo, CreadoPor)
                VALUES (@IdUsuario, @IdEmpresa, @IdSucursal, 1, @IdUsuarioActor);
            ELSE
                INSERT INTO dbo.USUARIOS_X_EMPRESA_SUCURSAL (IdUsuario, IdEmpresa, IdSucursal, Activo)
                VALUES (@IdUsuario, @IdEmpresa, @IdSucursal, 1);
        END

        SELECT @IdRolAdminEmpresa = IdRol
        FROM dbo.ROLES_SISTEMA
        WHERE Codigo = 'ADMIN_EMPRESA';

        IF @IdRolAdminEmpresa IS NOT NULL
        BEGIN
            IF NOT EXISTS (
                SELECT 1
                FROM dbo.USUARIOS_ROLES
                WHERE IdUsuario = @IdUsuario
                  AND IdRol = @IdRolAdminEmpresa
                  AND IdEmpresa = @IdEmpresa
                  AND IdSucursal = @IdSucursal
                  AND Activo = 1
            )
            BEGIN
                IF COL_LENGTH('dbo.USUARIOS_ROLES', 'CreadoPor') IS NOT NULL
                    INSERT INTO dbo.USUARIOS_ROLES (IdUsuario, IdRol, IdEmpresa, IdSucursal, Activo, CreadoPor)
                    VALUES (@IdUsuario, @IdRolAdminEmpresa, @IdEmpresa, @IdSucursal, 1, @IdUsuarioActor);
                ELSE
                    INSERT INTO dbo.USUARIOS_ROLES (IdUsuario, IdRol, IdEmpresa, IdSucursal, Activo)
                    VALUES (@IdUsuario, @IdRolAdminEmpresa, @IdEmpresa, @IdSucursal, 1);
            END
        END

        INSERT INTO dbo.AUDIT_USUARIOS (IdUsuarioAfectado, Accion, Detalle, IdUsuarioActor, IdEmpresa, IdSucursal)
        VALUES (
            @IdUsuario,
            'CREATE_ADMIN_EMPRESA',
            CONCAT('Alta empresa/sucursal/admin. CUIT=', @Cuit),
            @IdUsuarioActor,
            @IdEmpresa,
            @IdSucursal
        );

        COMMIT TRAN;

        SELECT
            @IdEmpresa AS IdEmpresa,
            @IdSucursal AS IdSucursal,
            @IdUsuario AS IdUsuarioAdmin;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO

/* ---------- SP: Upsert Usuario + Scope + Rol ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_seg_upsert_usuario
    @IdUsuario           INT = NULL,      -- NULL = alta
    @IdEmpresa           INT,
    @IdSucursal          INT,
    @Usuario             VARCHAR(80),
    @Apellido            VARCHAR(80),
    @Nombre              VARCHAR(80),
    @Email               VARCHAR(120) = NULL,
    @Telefono            VARCHAR(40) = NULL,
    @RolCodigo           VARCHAR(60) = 'CONSULTA',
    @Activo              BIT = 1,
    @IdUsuarioActor      INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @IdRol INT, @RolLegacy INT;

    SELECT @IdRol = IdRol FROM dbo.ROLES_SISTEMA WHERE Codigo = @RolCodigo AND Activo = 1;
    IF @IdRol IS NULL
        THROW 50002, 'Rol inválido o inactivo.', 1;

    SET @RolLegacy =
        CASE @RolCodigo
            WHEN 'ADMIN_EMPRESA' THEN 1
            WHEN 'ADMIN_SUCURSAL' THEN 1
            WHEN 'CAJA' THEN 2
            WHEN 'MOZO' THEN 3
            WHEN 'COCINA' THEN 4
            ELSE 5
        END;

    BEGIN TRY
        BEGIN TRAN;

        IF @IdUsuario IS NULL
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.USUARIOS WHERE USUARIO = @Usuario AND ID_EMPRESA = @IdEmpresa)
                THROW 50003, 'Usuario ya existe en la empresa.', 1;

            INSERT INTO dbo.USUARIOS
            (
                ID_EMPRESA, ID_SUCURSAL, USUARIO, PASS, APELLIDO, NOMBRE, MAIL,
                ROL, ACTIVO, FECHA_ALTA, TELEFONO, FORZAR_CAMBIO_CLAVE
            )
            VALUES
            (
                @IdEmpresa, @IdSucursal, @Usuario, LOWER(CONVERT(VARCHAR(32), HASHBYTES('MD5', '123456'), 2)),
                @Apellido, @Nombre, @Email, @RolLegacy, @Activo, GETDATE(), @Telefono, 1
            );

            SET @IdUsuario = SCOPE_IDENTITY();
        END
        ELSE
        BEGIN
            UPDATE dbo.USUARIOS
            SET
                ID_SUCURSAL = @IdSucursal,
                USUARIO = @Usuario,
                APELLIDO = @Apellido,
                NOMBRE = @Nombre,
                MAIL = @Email,
                TELEFONO = @Telefono,
                ROL = @RolLegacy,
                ACTIVO = @Activo
            WHERE ID = @IdUsuario
              AND ID_EMPRESA = @IdEmpresa;
        END

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.USUARIOS_X_EMPRESA_SUCURSAL
            WHERE IdUsuario = @IdUsuario AND IdEmpresa = @IdEmpresa AND IdSucursal = @IdSucursal AND Activo = 1
        )
        BEGIN
            IF COL_LENGTH('dbo.USUARIOS_X_EMPRESA_SUCURSAL', 'CreadoPor') IS NOT NULL
                INSERT INTO dbo.USUARIOS_X_EMPRESA_SUCURSAL (IdUsuario, IdEmpresa, IdSucursal, Activo, CreadoPor)
                VALUES (@IdUsuario, @IdEmpresa, @IdSucursal, 1, @IdUsuarioActor);
            ELSE
                INSERT INTO dbo.USUARIOS_X_EMPRESA_SUCURSAL (IdUsuario, IdEmpresa, IdSucursal, Activo)
                VALUES (@IdUsuario, @IdEmpresa, @IdSucursal, 1);
        END

        UPDATE dbo.USUARIOS_ROLES
        SET Activo = 0, FechaBaja = SYSDATETIME()
        WHERE IdUsuario = @IdUsuario
          AND IdEmpresa = @IdEmpresa
          AND IdSucursal = @IdSucursal
          AND Activo = 1;

        IF COL_LENGTH('dbo.USUARIOS_ROLES', 'CreadoPor') IS NOT NULL
            INSERT INTO dbo.USUARIOS_ROLES (IdUsuario, IdRol, IdEmpresa, IdSucursal, Activo, CreadoPor)
            VALUES (@IdUsuario, @IdRol, @IdEmpresa, @IdSucursal, 1, @IdUsuarioActor);
        ELSE
            INSERT INTO dbo.USUARIOS_ROLES (IdUsuario, IdRol, IdEmpresa, IdSucursal, Activo)
            VALUES (@IdUsuario, @IdRol, @IdEmpresa, @IdSucursal, 1);

        INSERT INTO dbo.AUDIT_USUARIOS (IdUsuarioAfectado, Accion, Detalle, IdUsuarioActor, IdEmpresa, IdSucursal)
        VALUES (
            @IdUsuario,
            CASE WHEN @IdUsuario IS NULL THEN 'CREATE_USER' ELSE 'UPSERT_USER' END,
            CONCAT('Rol=', @RolCodigo, '; Usuario=', @Usuario),
            @IdUsuarioActor,
            @IdEmpresa,
            @IdSucursal
        );

        COMMIT TRAN;

        SELECT @IdUsuario AS IdUsuario;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO

/* ---------- SP: Baja lógica usuario ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_seg_baja_usuario
    @IdUsuario           INT,
    @IdEmpresa           INT,
    @IdUsuarioActor      INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRAN;

        UPDATE dbo.USUARIOS
        SET ACTIVO = 0
        WHERE ID = @IdUsuario
          AND ID_EMPRESA = @IdEmpresa;

        UPDATE dbo.USUARIOS_X_EMPRESA_SUCURSAL
        SET Activo = 0
        WHERE IdUsuario = @IdUsuario
          AND IdEmpresa = @IdEmpresa;

        UPDATE dbo.USUARIOS_ROLES
        SET Activo = 0, FechaBaja = SYSDATETIME()
        WHERE IdUsuario = @IdUsuario
          AND IdEmpresa = @IdEmpresa
          AND Activo = 1;

        INSERT INTO dbo.AUDIT_USUARIOS (IdUsuarioAfectado, Accion, Detalle, IdUsuarioActor, IdEmpresa)
        VALUES (@IdUsuario, 'DISABLE_USER', 'Baja lógica de usuario', @IdUsuarioActor, @IdEmpresa);

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO

/* ---------- SP: Reset password ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_seg_reset_password
    @IdUsuario           INT,
    @IdEmpresa           INT,
    @NuevaPasswordPlano  VARCHAR(120),
    @ForzarCambio        BIT = 1,
    @IdUsuarioActor      INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.USUARIOS
    SET
        PASS = LOWER(CONVERT(VARCHAR(32), HASHBYTES('MD5', @NuevaPasswordPlano), 2)),
        PASSWORD_ALGO = 'MD5',
        FORZAR_CAMBIO_CLAVE = @ForzarCambio,
        INTENTOS_FALLIDOS = 0,
        BLOQUEADO_HASTA = NULL
    WHERE ID = @IdUsuario
      AND ID_EMPRESA = @IdEmpresa;

    INSERT INTO dbo.AUDIT_USUARIOS (IdUsuarioAfectado, Accion, Detalle, IdUsuarioActor, IdEmpresa)
    VALUES (@IdUsuario, 'RESET_PASSWORD', 'Reset de contraseña por administrador', @IdUsuarioActor, @IdEmpresa);
END;
GO
