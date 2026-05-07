-- =====================================================
-- MIGRATION: Agregar columnas de configuración a MESAS
-- =====================================================

USE simpleresto;
GO

-- Verificar si las columnas ya existen
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'DESCRIPCION_MESA')
BEGIN
    ALTER TABLE [dbo].[MESAS] ADD [DESCRIPCION_MESA] [nvarchar](100) NULL;
    PRINT '✓ Columna DESCRIPCION_MESA agregada';
END
ELSE
BEGIN
    PRINT '✓ Columna DESCRIPCION_MESA ya existe';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'CANT_SILLAS')
BEGIN
    ALTER TABLE [dbo].[MESAS] ADD [CANT_SILLAS] [int] NOT NULL DEFAULT 4;
    PRINT '✓ Columna CANT_SILLAS agregada';
END
ELSE
BEGIN
    PRINT '✓ Columna CANT_SILLAS ya existe';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'FORMA')
BEGIN
    ALTER TABLE [dbo].[MESAS] ADD [FORMA] [int] NOT NULL DEFAULT 0; -- 0=Cuadrada, 1=Rectangular, 2=Redonda
    PRINT '✓ Columna FORMA agregada';
END
ELSE
BEGIN
    PRINT '✓ Columna FORMA ya existe';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'POSICION')
BEGIN
    ALTER TABLE [dbo].[MESAS] ADD [POSICION] [int] NOT NULL DEFAULT 0; -- Posición en grilla 10x10
    PRINT '✓ Columna POSICION agregada';
END
ELSE
BEGIN
    PRINT '✓ Columna POSICION ya existe';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'ESTADO')
BEGIN
    ALTER TABLE [dbo].[MESAS] ADD [ESTADO] [int] NOT NULL DEFAULT 1; -- 1=Activa, -1=Deshabilitada
    PRINT '✓ Columna ESTADO agregada';
END
ELSE
BEGIN
    PRINT '✓ Columna ESTADO ya existe';
END
GO

-- Renombrar columnas si es necesario
IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'IdMesa')
BEGIN
    EXEC sp_rename 'MESAS.IdMesa', 'ID_MESA', 'COLUMN';
    PRINT '✓ Columna IdMesa renombrada a ID_MESA';
END
GO

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'IdEmpresa')
BEGIN
    EXEC sp_rename 'MESAS.IdEmpresa', 'id_empresa', 'COLUMN';
    PRINT '✓ Columna IdEmpresa renombrada a id_empresa';
END
GO

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'IdSucursal')
BEGIN
    EXEC sp_rename 'MESAS.IdSucursal', 'id_sucursal', 'COLUMN';
    PRINT '✓ Columna IdSucursal renombrada a id_sucursal';
END
GO

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'IdSalon')
BEGIN
    EXEC sp_rename 'MESAS.IdSalon', 'ID_SALON', 'COLUMN';
    PRINT '✓ Columna IdSalon renombrada a ID_SALON';
END
GO

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'NumeroMesa')
BEGIN
    -- Primero, necesitamos convertir los datos existentes
    -- Si NumeroMesa es VARCHAR, intentamos convertir a INT
    ALTER TABLE [dbo].[MESAS] ADD [NUMERO_MESA_TEMP] [int] NULL;
    
    UPDATE [dbo].[MESAS] 
    SET [NUMERO_MESA_TEMP] = TRY_CAST([NumeroMesa] AS INT);
    
    -- Eliminar columna vieja
    ALTER TABLE [dbo].[MESAS] DROP COLUMN [NumeroMesa];
    
    -- Renombrar temp
    EXEC sp_rename 'MESAS.NUMERO_MESA_TEMP', 'NUMERO_MESA', 'COLUMN';
    
    -- Hacer NOT NULL
    ALTER TABLE [dbo].[MESAS] ALTER COLUMN [NUMERO_MESA] [int] NOT NULL;
    
    PRINT '✓ Columna NumeroMesa convertida a NUMERO_MESA (int)';
END
GO

PRINT '✅ Migración completada exitosamente';
PRINT '';
PRINT 'IMPORTANTE: Ahora puedes crear mesas desde la interfaz de configuración.';
GO
