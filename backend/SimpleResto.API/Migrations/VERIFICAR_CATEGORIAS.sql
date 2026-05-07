-- =====================================================
-- Script de verificación de categorías jerárquicas
-- Ejecuta este script después de la migración para verificar
-- =====================================================

USE SimpleRestoDB;
GO

PRINT '=================================================';
PRINT '  VERIFICACIÓN DE CATEGORÍAS JERÁRQUICAS';
PRINT '=================================================';
PRINT '';

-- 1. Verificar estructura de tabla
PRINT '1️⃣ ESTRUCTURA DE LA TABLA:';
PRINT '----------------------------------------';

SELECT 
    COLUMN_NAME as Columna,
    DATA_TYPE as Tipo,
    IS_NULLABLE as Nullable,
    COLUMN_DEFAULT as ValorPorDefecto
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'CATEGORIA_PRODUCTOS'
    AND COLUMN_NAME IN ('IdCategoria', 'Nombre', 'SUBCATEGORIAS', 'ID_CATEGORIA_PADRE', 'ORDEN', 'IMAGEN')
ORDER BY ORDINAL_POSITION;

PRINT '';
PRINT '2️⃣ CATEGORÍAS PRINCIPALES:';
PRINT '----------------------------------------';

SELECT 
    IdCategoria,
    Nombre,
    ORDEN as Orden,
    COUNT(*) OVER() as TotalCatPrincipales
FROM CATEGORIA_PRODUCTOS
WHERE IdEmpresa = 1 
    AND SUBCATEGORIAS = 1 
    AND Activo = 1
ORDER BY ORDEN, Nombre;

PRINT '';
PRINT '3️⃣ ESTRUCTURA JERÁRQUICA COMPLETA:';
PRINT '----------------------------------------';

WITH Jerarquia AS (
    -- Categorías principales
    SELECT 
        c.IdCategoria,
        c.Nombre,
        c.SUBCATEGORIAS as EsCategoriaPrincipal,
        c.ID_CATEGORIA_PADRE,
        c.ORDEN,
        CAST(c.Nombre AS nvarchar(200)) as Jerarquia,
        0 as Nivel,
        (SELECT COUNT(*) FROM PRODUCTOS p WHERE p.IdCategoria = c.IdCategoria AND p.Activo = 1) as CantProductos
    FROM CATEGORIA_PRODUCTOS c
    WHERE c.IdEmpresa = 1 
        AND c.SUBCATEGORIAS = 1 
        AND c.Activo = 1
    
    UNION ALL
    
    -- Subcategorías
    SELECT 
        c.IdCategoria,
        c.Nombre,
        c.SUBCATEGORIAS,
        c.ID_CATEGORIA_PADRE,
        c.ORDEN,
        CAST(h.Jerarquia + ' > ' + c.Nombre AS nvarchar(200)),
        h.Nivel + 1,
        (SELECT COUNT(*) FROM PRODUCTOS p WHERE p.IdCategoria = c.IdCategoria AND p.Activo = 1)
    FROM CATEGORIA_PRODUCTOS c
    INNER JOIN Jerarquia h ON c.ID_CATEGORIA_PADRE = h.IdCategoria
    WHERE c.IdEmpresa = 1 AND c.Activo = 1
)
SELECT 
    IdCategoria as ID,
    REPLICATE('  ', Nivel) + Nombre as Categoria,
    CASE WHEN EsCategoriaPrincipal = 1 THEN 'Principal' ELSE 'Subcategoría' END as Tipo,
    CantProductos as Productos,
    ORDEN as Orden
FROM Jerarquia
ORDER BY Jerarquia;

PRINT '';
PRINT '4️⃣ PRODUCTOS POR CATEGORÍA:';
PRINT '----------------------------------------';

SELECT 
    c.Nombre as Categoria,
    CASE WHEN c.SUBCATEGORIAS = 1 THEN 'Principal' ELSE 'Subcategoría' END as Tipo,
    COUNT(p.IdProducto) as CantidadProductos,
    MIN(p.Precio) as PrecioMin,
    MAX(p.Precio) as PrecioMax,
    AVG(p.Precio) as PrecioPromedio
FROM CATEGORIA_PRODUCTOS c
LEFT JOIN PRODUCTOS p ON c.IdCategoria = p.IdCategoria AND p.Activo = 1
WHERE c.IdEmpresa = 1 AND c.Activo = 1
GROUP BY c.IdCategoria, c.Nombre, c.SUBCATEGORIAS, c.ORDEN
ORDER BY c.SUBCATEGORIAS DESC, c.ORDEN;

PRINT '';
PRINT '5️⃣ RESUMEN GENERAL:';
PRINT '----------------------------------------';

SELECT 
    'Total Categorías Principales' as Metrica,
    COUNT(*) as Valor
FROM CATEGORIA_PRODUCTOS
WHERE IdEmpresa = 1 AND SUBCATEGORIAS = 1 AND Activo = 1

UNION ALL

SELECT 
    'Total Subcategorías' as Metrica,
    COUNT(*) as Valor
FROM CATEGORIA_PRODUCTOS
WHERE IdEmpresa = 1 AND SUBCATEGORIAS = 0 AND Activo = 1

UNION ALL

SELECT 
    'Total Productos Activos' as Metrica,
    COUNT(*) as Valor
FROM PRODUCTOS
WHERE IdEmpresa = 1 AND Activo = 1

UNION ALL

SELECT 
    'Productos con Categoría Asignada' as Metrica,
    COUNT(*) as Valor
FROM PRODUCTOS
WHERE IdEmpresa = 1 AND Activo = 1 AND IdCategoria IS NOT NULL

UNION ALL

SELECT 
    'Productos SIN Categoría' as Metrica,
    COUNT(*) as Valor
FROM PRODUCTOS
WHERE IdEmpresa = 1 AND Activo = 1 AND IdCategoria IS NULL;

PRINT '';
PRINT '6️⃣ PRODUCTOS SIN CATEGORÍA (si hay):';
PRINT '----------------------------------------';

IF EXISTS (SELECT 1 FROM PRODUCTOS WHERE IdEmpresa = 1 AND Activo = 1 AND IdCategoria IS NULL)
BEGIN
    SELECT 
        IdProducto,
        Nombre,
        Precio
    FROM PRODUCTOS
    WHERE IdEmpresa = 1 AND Activo = 1 AND IdCategoria IS NULL
    ORDER BY Nombre;
    
    PRINT '❌ HAY PRODUCTOS SIN CATEGORÍA - Deben asignarse manualmente';
END
ELSE
BEGIN
    PRINT '✅ Todos los productos tienen categoría asignada';
END

PRINT '';
PRINT '7️⃣ FOREIGN KEY CONSTRAINTS:';
PRINT '----------------------------------------';

SELECT 
    fk.name as NombreConstraint,
    OBJECT_NAME(fk.parent_object_id) as TablaHijo,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) as ColumnaHijo,
    OBJECT_NAME(fk.referenced_object_id) as TablaPadre,
    COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) as ColumnaPadre
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc 
    ON fk.object_id = fkc.constraint_object_id
WHERE fk.name LIKE '%CATEGORIA%'
ORDER BY fk.name;

PRINT '';
PRINT '=================================================';
PRINT '  ✅ VERIFICACIÓN COMPLETADA';
PRINT '=================================================';
GO
