--=====================================================
-- Script de Diagnóstico: Abrir Mesa
-- Ejecuta este script para diagnosticar problemas al abrir mesas
-- =====================================================

USE simpleresto;
GO

PRINT '================================================='
PRINT '  DIAGNOSTICO: ABRIR MESA'
PRINT '================================================='
PRINT ''

-- 1. Verificar estructura de tabla COMANDA
PRINT '1️⃣ ESTRUCTURA TABLA COMANDA:'
PRINT '-------------------------------------------------'

SELECT 
    COLUMN_NAME as Columna,
    DATA_TYPE as Tipo,
    IS_NULLABLE as Nullable
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'COMANDA'
    AND COLUMN_NAME IN ('ID', 'ID_MESA', 'ID_EMPRESA', 'ID_SUCURSAL', 'ESTADO', 'USUARIO_APERTURA', 'FECHA_APERTURA', 'CANT_PERSONAS')
ORDER BY ORDINAL_POSITION
GO

-- 2. Verificar estructura de tabla MESAS
PRINT ''
PRINT '2️⃣ ESTRUCTURA TABLA MESAS:'
PRINT '-------------------------------------------------'

SELECT 
    COLUMN_NAME as Columna,
    DATA_TYPE as Tipo,
    IS_NULLABLE as Nullable
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'MESAS'
    AND COLUMN_NAME IN ('ID_MESA', 'id_empresa', 'id_sucursal', 'NUMERO_MESA', 'DESCRIPCION_MESA', 'ESTADO')
ORDER BY ORDINAL_POSITION
GO

-- 3. Ver estado actual de todas las mesas
PRINT ''
PRINT '3️⃣ ESTADO ACTUAL DE MESAS (con JOIN a COMANDA):'
PRINT '-------------------------------------------------'

SELECT 
    m.ID_MESA,
    m.NUMERO_MESA,
    m.DESCRIPCION_MESA,
    m.id_empresa as IdEmpresa,
    m.id_sucursal as IdSucursal,
    m.ESTADO as EstadoFisico,
    c.ID as IdComanda,
    c.ESTADO as EstadoComanda,
    CASE 
        WHEN c.ESTADO IS NULL THEN 'Libre (sin comanda)'
        WHEN c.ESTADO = 1 THEN 'Ocupada (comanda abierta)'
        WHEN c.ESTADO = 2 THEN 'Por Facturar (comanda cerrada)'
        ELSE 'Estado Desconocido: ' + CAST(c.ESTADO AS varchar)
    END as EstadoOperacional,
    c.USUARIO_APERTURA as IdUsuario,
    c.FECHA_APERTURA,
    c.CANT_PERSONAS
FROM MESAS m
LEFT JOIN COMANDA c ON m.ID_MESA = c.ID_MESA 
    AND m.id_empresa = c.ID_EMPRESA 
    AND m.id_sucursal = c.ID_SUCURSAL
    AND c.ESTADO IN (1, 2)  -- Excluir comandas cerradas
WHERE m.id_empresa = 1  -- Cambiar por tu empresa
ORDER BY m.NUMERO_MESA
GO

-- 4. Ver comandas activas
PRINT ''
PRINT '4️⃣ COMANDAS ACTIVAS:'
PRINT '-------------------------------------------------'

SELECT 
    c.ID as IdComanda,
    c.ID_MESA as IdMesa,
    m.NUMERO_MESA,
    c.ESTADO,
    CASE c.ESTADO
        WHEN 1 THEN 'Abierta'
        WHEN 2 THEN 'Cerrada/Por Facturar'
        ELSE 'Otro: ' + CAST(c.ESTADO AS varchar)
    END as EstadoDesc,
    c.FECHA_APERTURA,
    c.CANT_PERSONAS,
    c.USUARIO_APERTURA
FROM COMANDA c
INNER JOIN MESAS m ON c.ID_MESA = m.ID_MESA
WHERE c.ID_EMPRESA = 1  -- Cambiar por tu empresa
    AND c.ESTADO IN (1, 2)
ORDER BY c.FECHA_APERTURA DESC
GO

-- 5. Detectar problemas comunes
PRINT ''
PRINT '5️⃣ DIAGNÓSTICO DE PROBLEMAS:'
PRINT '-------------------------------------------------'

-- Problema 1: Mesas sin salón asignado
IF EXISTS (SELECT 1 FROM MESAS m WHERE m.id_empresa = 1 AND NOT EXISTS (SELECT 1 FROM SALONES s WHERE s.ID = m.ID_SALON))
BEGIN
    PRINT '❌ ERROR: Hay mesas sin salón válido'
    SELECT m.ID_MESA, m.NUMERO_MESA, m.ID_SALON
    FROM MESAS m 
    WHERE m.id_empresa = 1 
        AND NOT EXISTS (SELECT 1 FROM SALONES s WHERE s.ID = m.ID_SALON AND s.ID_EMPRESA = m.id_empresa)
END
ELSE
BEGIN
    PRINT '✓ Todas las mesas tienen salón válido'
END

-- Problema 2: Comandas huérfanas (sin mesa)
IF EXISTS (SELECT 1 FROM COMANDA c WHERE c.ID_EMPRESA = 1 AND NOT EXISTS (SELECT 1 FROM MESAS m WHERE m.ID_MESA = c.ID_MESA))
BEGIN
    PRINT '❌ ERROR: Hay comandas sin mesa válida'
    SELECT c.ID, c.ID_MESA, c.ESTADO
    FROM COMANDA c
    WHERE c.ID_EMPRESA = 1
        AND NOT EXISTS (SELECT 1 FROM MESAS m WHERE m.ID_MESA = c.ID_MESA AND m.id_empresa = c.ID_EMPRESA)
END
ELSE
BEGIN
    PRINT '✓ Todas las comandas tienen mesa válida'
END

-- Problema 3: Múltiples comandas activas para una misma mesa
PRINT ''
IF EXISTS (
    SELECT c.ID_MESA, COUNT(*) as Cantidad
    FROM COMANDA c
    WHERE c.ID_EMPRESA = 1 AND c.ESTADO IN (1, 2)
    GROUP BY c.ID_MESA, c.ID_EMPRESA, c.ID_SUCURSAL
    HAVING COUNT(*) > 1
)
BEGIN
    PRINT '❌ ERROR: Hay mesas con múltiples comandas activas'
    SELECT 
        c.ID_MESA,
        m.NUMERO_MESA,
        COUNT(*) as ComandassActivas,
        STRING_AGG(CAST(c.ID AS varchar), ', ') as IdsComanda
    FROM COMANDA c
    INNER JOIN MESAS m ON c.ID_MESA = m.ID_MESA
    WHERE c.ID_EMPRESA = 1 AND c.ESTADO IN (1, 2)
    GROUP BY c.ID_MESA, m.NUMERO_MESA, c.ID_EMPRESA, c.ID_SUCURSAL
    HAVING COUNT(*) > 1
END
ELSE
BEGIN
    PRINT '✓ Cada mesa tiene máximo una comanda activa'
END

-- 6. Estadísticas
PRINT ''
PRINT '6️⃣ ESTADÍSTICAS:'
PRINT '-------------------------------------------------'

SELECT 
    'Total Mesas Activas' as Metrica,
    COUNT(*) as Valor
FROM MESAS
WHERE id_empresa = 1 AND ESTADO = 1

UNION ALL

SELECT 
    'Mesas Libres' as Metrica,
    COUNT(*) as Valor
FROM MESAS m
WHERE m.id_empresa = 1 
    AND m.ESTADO = 1
    AND NOT EXISTS (
        SELECT 1 FROM COMANDA c 
        WHERE c.ID_MESA = m.ID_MESA 
            AND c.ID_EMPRESA = m.id_empresa 
            AND c.ID_SUCURSAL = m.id_sucursal
            AND c.ESTADO IN (1, 2)
    )

UNION ALL

SELECT 
    'Mesas Ocupadas' as Metrica,
    COUNT(*) as Valor
FROM COMANDA c
WHERE c.ID_EMPRESA = 1 AND c.ESTADO = 1

UNION ALL

SELECT 
    'Mesas Por Facturar' as Metrica,
    COUNT(*) as Valor
FROM COMANDA c
WHERE c.ID_EMPRESA = 1 AND c.ESTADO = 2

GO

PRINT ''
PRINT '================================================='
PRINT '  ✓ DIAGNOSTICO COMPLETADO'
PRINT '================================================='
PRINT ''
PRINT 'Si hay errores arriba, contacta al administrador.'
PRINT 'Si NO hay errores, el problema puede estar en:'
PRINT '  - Permisos de usuario en la base de datos'
PRINT '  - Backend no conectado o con errores'
PRINT '  - Frontend no enviando datos correctos'
PRINT ''
GO
