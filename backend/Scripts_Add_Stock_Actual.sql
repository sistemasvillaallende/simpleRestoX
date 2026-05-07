-- =============================================
-- Agregar columna STOCK_ACTUAL a tabla PRODUCTOS
-- =============================================

USE simpleresto;
GO

-- Verificar si la columna ya existe
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[PRODUCTOS]') 
    AND name = 'STOCK_ACTUAL'
)
BEGIN
    ALTER TABLE PRODUCTOS
    ADD STOCK_ACTUAL INT NULL DEFAULT 0;
    
    PRINT '✅ Columna STOCK_ACTUAL agregada a tabla PRODUCTOS';
    
    -- Opcional: Actualizar stock inicial basado en STOCK_MINIMO
    UPDATE PRODUCTOS 
    SET STOCK_ACTUAL = STOCK_MINIMO * 10
    WHERE STOCK_ACTUAL IS NULL AND GESTIONA_STOCK = 1;
    
    PRINT '✅ Stock inicial actualizado para productos con control de stock';
END
ELSE
BEGIN
    PRINT '⚠️ La columna STOCK_ACTUAL ya existe en la tabla PRODUCTOS';
END
GO
