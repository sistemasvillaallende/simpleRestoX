-- =============================================
-- SimpleResto - Login Multi-Tenant en 2 Pasos
-- Script de Migración
-- =============================================

USE simpleresto;
GO

-- =============================================
-- 0. Crear tabla SUCURSALES (si no existe)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SUCURSALES')
BEGIN
    CREATE TABLE SUCURSALES (
        ID INT IDENTITY(1,1) PRIMARY KEY,
        id_empresa INT NOT NULL,
        NOMBRE VARCHAR(100) NOT NULL,
        DIRECCION VARCHAR(200) NULL,
        ACTIVO BIT NOT NULL DEFAULT 1,
        
        CONSTRAINT FK_Sucursales_Empresa FOREIGN KEY (id_empresa) 
            REFERENCES EMPRESA(ID)
    );
    
    -- Insertar sucursales por defecto
    SET IDENTITY_INSERT SUCURSALES ON;
    
    INSERT INTO SUCURSALES (ID, id_empresa, NOMBRE, ACTIVO)
    VALUES 
        (1, 1, 'Sucursal Principal', 1),
        (2, 1, 'Sucursal Norte', 1);
    
    SET IDENTITY_INSERT SUCURSALES OFF;
    
    PRINT '✅ Tabla SUCURSALES creada con sucursales por defecto';
END
ELSE
BEGIN
    PRINT '⚠️ Tabla SUCURSALES ya existe';
END
GO

-- =============================================
-- 1. Crear tabla de relación Usuarios x Empresa x Sucursal
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'USUARIOS_X_EMPRESA_SUCURSAL')
BEGIN
    CREATE TABLE USUARIOS_X_EMPRESA_SUCURSAL (
        IdRelacion INT IDENTITY(1,1) PRIMARY KEY,
        IdUsuario INT NOT NULL,
        IdEmpresa INT NOT NULL,
        IdSucursal INT NOT NULL,
        FechaAsignacion DATETIME NOT NULL DEFAULT GETDATE(),
        Activo BIT NOT NULL DEFAULT 1,
        
        -- Foreign Keys
        CONSTRAINT FK_UsuariosEmpSuc_Usuario FOREIGN KEY (IdUsuario) 
            REFERENCES USUARIOS(ID),
        CONSTRAINT FK_UsuariosEmpSuc_Empresa FOREIGN KEY (IdEmpresa) 
            REFERENCES EMPRESA(ID),
        CONSTRAINT FK_UsuariosEmpSuc_Sucursal FOREIGN KEY (IdSucursal) 
            REFERENCES SUCURSALES(ID),
        
        -- Constraint único: Un usuario no puede estar asignado 2 veces a la misma empresa/sucursal
        CONSTRAINT UQ_UsuarioEmpresaSucursal UNIQUE (IdUsuario, IdEmpresa, IdSucursal)
    );
    
    PRINT '✅ Tabla USUARIOS_X_EMPRESA_SUCURSAL creada correctamente';
END
ELSE
BEGIN
    PRINT '⚠️ Tabla USUARIOS_X_EMPRESA_SUCURSAL ya existe';
END
GO

-- =============================================
-- 2. Crear índices para optimizar queries
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_UsuariosEmpSuc_Usuario')
BEGIN
    CREATE INDEX IX_UsuariosEmpSuc_Usuario 
        ON USUARIOS_X_EMPRESA_SUCURSAL(IdUsuario, Activo);
    PRINT '✅ Índice IX_UsuariosEmpSuc_Usuario creado';
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_UsuariosEmpSuc_Empresa')
BEGIN
    CREATE INDEX IX_UsuariosEmpSuc_Empresa 
        ON USUARIOS_X_EMPRESA_SUCURSAL(IdEmpresa, IdSucursal);
    PRINT '✅ Índice IX_UsuariosEmpSuc_Empresa creado';
END
GO

-- =============================================
-- 3. Migrar datos existentes de USUARIOS
-- =============================================
-- Crear relaciones basadas en id_empresa e id_sucursal actuales
IF EXISTS (SELECT * FROM USUARIOS WHERE id_empresa IS NOT NULL)
BEGIN
    INSERT INTO USUARIOS_X_EMPRESA_SUCURSAL (IdUsuario, IdEmpresa, IdSucursal, FechaAsignacion, Activo)
    SELECT 
        ID as IdUsuario,
        id_empresa as IdEmpresa,
        id_sucursal as IdSucursal,
        GETDATE(),
        ACTIVO
    FROM USUARIOS
    WHERE id_empresa IS NOT NULL 
      AND id_sucursal IS NOT NULL
      AND NOT EXISTS (
          SELECT 1 FROM USUARIOS_X_EMPRESA_SUCURSAL ues
          WHERE ues.IdUsuario = USUARIOS.ID
            AND ues.IdEmpresa = USUARIOS.id_empresa
            AND ues.IdSucursal = USUARIOS.id_sucursal
      );
    
    PRINT '✅ Relaciones migradas desde tabla USUARIOS: ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' registros';
END
GO

-- =============================================
-- 4. Crear datos de prueba (opcional)
-- =============================================
-- Usuario admin con acceso a múltiples sucursales (1 y 2)
IF EXISTS (SELECT * FROM USUARIOS WHERE USUARIO = 'admin')
BEGIN
    DECLARE @AdminId INT = (SELECT ID FROM USUARIOS WHERE USUARIO = 'admin');
    DECLARE @IdEmpresa INT = 1;
    
    -- Asignar admin a sucursales 1 y 2 (ejemplo de multi-sucursal)
    IF NOT EXISTS (SELECT 1 FROM USUARIOS_X_EMPRESA_SUCURSAL WHERE IdUsuario = @AdminId AND IdEmpresa = @IdEmpresa AND IdSucursal = 1)
    BEGIN
        INSERT INTO USUARIOS_X_EMPRESA_SUCURSAL (IdUsuario, IdEmpresa, IdSucursal)
        VALUES (@AdminId, @IdEmpresa, 1);
    END
    
    IF NOT EXISTS (SELECT 1 FROM USUARIOS_X_EMPRESA_SUCURSAL WHERE IdUsuario = @AdminId AND IdEmpresa = @IdEmpresa AND IdSucursal = 2)
    BEGIN
        INSERT INTO USUARIOS_X_EMPRESA_SUCURSAL (IdUsuario, IdEmpresa, IdSucursal)
        VALUES (@AdminId, @IdEmpresa, 2);
    END
    
    PRINT '✅ Usuario admin asignado a múltiples sucursales';
END
GO

-- =============================================
-- 5. Query de verificación
-- =============================================
PRINT '📊 Reporte de asignaciones:';
SELECT 
    u.USUARIO,
    u.NOMBRE + ' ' + u.APELLIDO as NombreCompleto,
    COUNT(*) as CantidadAsignaciones,
    STRING_AGG(CAST(e.NOMBRE_FANTASIA + ' - ' + s.NOMBRE AS VARCHAR(MAX)), ', ') as Asignaciones
FROM USUARIOS u
INNER JOIN USUARIOS_X_EMPRESA_SUCURSAL ues ON u.ID = ues.IdUsuario
INNER JOIN EMPRESA e ON ues.IdEmpresa = e.ID
INNER JOIN SUCURSALES s ON ues.IdSucursal = s.ID
WHERE ues.Activo = 1
GROUP BY u.USUARIO, u.NOMBRE, u.APELLIDO
ORDER BY CantidadAsignaciones DESC;
GO

PRINT '✅ Migración completada exitosamente!';
