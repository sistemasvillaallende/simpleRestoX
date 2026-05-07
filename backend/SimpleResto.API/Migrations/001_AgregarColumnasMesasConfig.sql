-- =====================================================
-- MIGRACIÓN: Agregar columnas de configuración a MESAS
-- Fecha: 2026-02-04
-- Descripción: Añade columnas necesarias para la configuración visual de mesas
-- =====================================================

-- Verificar si las columnas ya existen antes de agregarlas
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'CodigoMesa')
BEGIN
    ALTER TABLE [dbo].[MESAS]
    ADD [CodigoMesa] [nvarchar](50) NULL;
    
    PRINT '✓ Columna CodigoMesa agregada';
END
ELSE
BEGIN
    PRINT '✓ Columna CodigoMesa ya existe';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'CantSillas')
BEGIN
    ALTER TABLE [dbo].[MESAS]
    ADD [CantSillas] [int] NOT NULL DEFAULT 4;
    
    PRINT '✓ Columna CantSillas agregada';
END
ELSE
BEGIN
    PRINT '✓ Columna CantSillas ya existe';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'Forma')
BEGIN
    ALTER TABLE [dbo].[MESAS]
    ADD [Forma] [int] NOT NULL DEFAULT 0; -- 0=Cuadrada, 1=Rectangular, 2=Redonda
    
    PRINT '✓ Columna Forma agregada';
END
ELSE
BEGIN
    PRINT '✓ Columna Forma ya existe';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'Posicion')
BEGIN
    ALTER TABLE [dbo].[MESAS]
    ADD [Posicion] [int] NOT NULL DEFAULT 0; -- Posición en la grilla (ej: 00, 01, 23)
    
    PRINT '✓ Columna Posicion agregada';
END
ELSE
BEGIN
    PRINT '✓ Columna Posicion ya existe';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'Estado')
BEGIN
    ALTER TABLE [dbo].[MESAS]
    ADD [Estado] [int] NOT NULL DEFAULT 1; -- 1=Activa, -1=Deshabilitada
    
    PRINT '✓ Columna Estado agregada';
END
ELSE
BEGIN
    PRINT '✓ Columna Estado ya existe';
END
GO

-- Actualizar valores por defecto en mesas existentes (si hay registros)
IF EXISTS (SELECT 1 FROM [dbo].[MESAS])
BEGIN
    WITH MesasConPosicion AS (
        SELECT 
            ID_MESA,
            ROW_NUMBER() OVER (PARTITION BY ID_SALON ORDER BY ID_MESA) - 1 AS NuevaPosicion
        FROM [dbo].[MESAS]
    )
    UPDATE m
    SET 
        m.[FORMA] = ISNULL(m.[FORMA], 0),
        m.[POSICION] = ISNULL(mcp.NuevaPosicion, 0),
        m.[ESTADO] = ISNULL(m.[ESTADO], 1)
    FROM [dbo].[MESAS] m
    INNER JOIN MesasConPosicion mcp ON m.ID_MESA = mcp.ID_MESA
    WHERE m.[POSICION] IS NULL OR m.[POSICION] = 0;

    PRINT '✓ Valores por defecto actualizados en mesas existentes';
END
ELSE
BEGIN
    PRINT '✓ No hay mesas existentes para actualizar';
END
GO

-- Crear índice para optimizar búsquedas por salón y posición
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND name = 'IX_MESAS_Salon_Posicion')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_MESAS_Salon_Posicion]
    ON [dbo].[MESAS] ([ID_SALON], [Posicion])
    INCLUDE ([ID_MESA], [CantSillas], [Forma], [Estado]);
    
    PRINT '✓ Índice IX_MESAS_Salon_Posicion creado';
END
ELSE
BEGIN
    PRINT '✓ Índice IX_MESAS_Salon_Posicion ya existe';
END
GO

PRINT '========================================';
PRINT 'MIGRACIÓN COMPLETADA EXITOSAMENTE';
PRINT '========================================';
GO
