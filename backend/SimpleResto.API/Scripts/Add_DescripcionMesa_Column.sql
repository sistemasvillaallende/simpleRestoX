-- Script para agregar columna DESCRIPCION_MESA a la tabla MESAS
-- Permite identificadores alfanuméricos como "A1", "VIP1", etc.
-- mientras NUMERO_MESA mantiene el valor numérico interno

-- Verificar si la columna ya existe antes de agregarla
IF NOT EXISTS (SELECT * FROM sys.columns 
               WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') 
               AND name = 'DESCRIPCION_MESA')
BEGIN
    ALTER TABLE MESAS 
    ADD DESCRIPCION_MESA VARCHAR(50) NULL;
    
    PRINT 'Columna DESCRIPCION_MESA agregada exitosamente';
END
ELSE
BEGIN
    PRINT 'La columna DESCRIPCION_MESA ya existe';
END
GO

-- Actualizar registros existentes: si DESCRIPCION_MESA es NULL, usar el NUMERO_MESA
UPDATE MESAS 
SET DESCRIPCION_MESA = CAST(NUMERO_MESA AS VARCHAR(50))
WHERE DESCRIPCION_MESA IS NULL;

PRINT 'Datos existentes actualizados con DESCRIPCION_MESA';
GO
