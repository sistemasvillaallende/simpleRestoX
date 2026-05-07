-- =====================================================
-- SCRIPT DE VERIFICACIÓN: Estructura de tabla SALONES
-- =====================================================

SELECT 
    c.COLUMN_NAME AS NombreColumna,
    c.DATA_TYPE AS TipoDato,
    c.CHARACTER_MAXIMUM_LENGTH AS LongitudMaxima,
    c.IS_NULLABLE AS Nullable,
    c.COLUMN_DEFAULT AS ValorPorDefecto
FROM INFORMATION_SCHEMA.COLUMNS c
WHERE c.TABLE_NAME = 'SALONES'
ORDER BY c.ORDINAL_POSITION;
