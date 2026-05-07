-- =====================================================
-- Migration: Productos Fase 1 — Nuevas columnas y tablas
-- Fecha: 2026-02-28
-- Descripción: Agrega tablas PROVEEDORES y UNIDADES_MEDIDA,
--              y nuevas columnas a PRODUCTOS para gestión completa CRUD.
-- Patrón idempotente: usa COL_LENGTH + OBJECT_ID para verificar existencia.
-- =====================================================

USE SimpleResto;
GO

-- =====================================================
-- 1. TABLA UNIDADES_MEDIDA
-- =====================================================
IF OBJECT_ID(N'[dbo].[UNIDADES_MEDIDA]', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UNIDADES_MEDIDA] (
        [IdUnidadMedida] [int] IDENTITY(1,1) NOT NULL,
        [IdEmpresa]      [int] NOT NULL,
        [Nombre]         [nvarchar](50) NOT NULL,
        [Abreviatura]    [nvarchar](10) NOT NULL,
        [Activo]         [bit] NOT NULL CONSTRAINT [DF_UNIDADES_MEDIDA_Activo] DEFAULT (1),
        CONSTRAINT [PK_UNIDADES_MEDIDA] PRIMARY KEY CLUSTERED ([IdUnidadMedida])
    );
    PRINT '✓ Tabla UNIDADES_MEDIDA creada';
END
ELSE
    PRINT '✓ Tabla UNIDADES_MEDIDA ya existe';
GO

-- =====================================================
-- 2. TABLA PROVEEDORES
-- =====================================================
IF OBJECT_ID(N'[dbo].[PROVEEDORES]', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PROVEEDORES] (
        [IdProveedor]    [int] IDENTITY(1,1) NOT NULL,
        [IdEmpresa]      [int] NOT NULL,
        [RazonSocial]    [nvarchar](200) NOT NULL,
        [NombreFantasia] [nvarchar](200) NULL,
        [CUIT]           [nvarchar](20) NULL,
        [Email]          [nvarchar](200) NULL,
        [Telefono]       [nvarchar](50) NULL,
        [Localidad]      [nvarchar](100) NULL,
        [Activo]         [bit] NOT NULL CONSTRAINT [DF_PROVEEDORES_Activo] DEFAULT (1),
        [FechaAlta]      [datetime] NOT NULL CONSTRAINT [DF_PROVEEDORES_FechaAlta] DEFAULT (GETDATE()),
        CONSTRAINT [PK_PROVEEDORES] PRIMARY KEY CLUSTERED ([IdProveedor])
    );
    PRINT '✓ Tabla PROVEEDORES creada';
END
ELSE
    PRINT '✓ Tabla PROVEEDORES ya existe';
GO

-- =====================================================
-- 3. NUEVAS COLUMNAS EN PRODUCTOS
-- =====================================================

-- COSTO (comentario en DAL legacy: "No existe columna COSTO en tabla PRODUCTOS del legacy")
IF COL_LENGTH('PRODUCTOS', 'COSTO') IS NULL
BEGIN
    ALTER TABLE [dbo].[PRODUCTOS] ADD [COSTO] [decimal](18, 2) NULL;
    PRINT '✓ Columna COSTO agregada a PRODUCTOS';
END
ELSE
    PRINT '✓ Columna COSTO ya existe en PRODUCTOS';
GO

-- TIPO_PRODUCTO: 1=Elaborado, 2=Bebida, 3=Servicio, 4=Insumo
IF COL_LENGTH('PRODUCTOS', 'TIPO_PRODUCTO') IS NULL
BEGIN
    ALTER TABLE [dbo].[PRODUCTOS] ADD [TIPO_PRODUCTO] [tinyint] NOT NULL CONSTRAINT [DF_PRODUCTOS_TIPO_PRODUCTO] DEFAULT (1);
    PRINT '✓ Columna TIPO_PRODUCTO agregada a PRODUCTOS';
END
ELSE
    PRINT '✓ Columna TIPO_PRODUCTO ya existe en PRODUCTOS';
GO

-- ID_PROVEEDOR
IF COL_LENGTH('PRODUCTOS', 'ID_PROVEEDOR') IS NULL
BEGIN
    ALTER TABLE [dbo].[PRODUCTOS] ADD [ID_PROVEEDOR] [int] NULL;
    PRINT '✓ Columna ID_PROVEEDOR agregada a PRODUCTOS';
END
ELSE
    PRINT '✓ Columna ID_PROVEEDOR ya existe en PRODUCTOS';
GO

-- ID_UNIDAD_MEDIDA
IF COL_LENGTH('PRODUCTOS', 'ID_UNIDAD_MEDIDA') IS NULL
BEGIN
    ALTER TABLE [dbo].[PRODUCTOS] ADD [ID_UNIDAD_MEDIDA] [int] NULL;
    PRINT '✓ Columna ID_UNIDAD_MEDIDA agregada a PRODUCTOS';
END
ELSE
    PRINT '✓ Columna ID_UNIDAD_MEDIDA ya existe en PRODUCTOS';
GO

-- STOCK_MINIMO
IF COL_LENGTH('PRODUCTOS', 'STOCK_MINIMO') IS NULL
BEGIN
    ALTER TABLE [dbo].[PRODUCTOS] ADD [STOCK_MINIMO] [decimal](18, 2) NULL;
    PRINT '✓ Columna STOCK_MINIMO agregada a PRODUCTOS';
END
ELSE
    PRINT '✓ Columna STOCK_MINIMO ya existe en PRODUCTOS';
GO

-- =====================================================
-- 4. DATOS INICIALES — UNIDADES_MEDIDA para empresa 1
-- =====================================================
IF NOT EXISTS (SELECT 1 FROM UNIDADES_MEDIDA WHERE IdEmpresa = 1)
BEGIN
    INSERT INTO UNIDADES_MEDIDA (IdEmpresa, Nombre, Abreviatura, Activo) VALUES
        (1, 'Unidad',    'UN',  1),
        (1, 'Kilogramo', 'KG',  1),
        (1, 'Gramo',     'GR',  1),
        (1, 'Litro',     'LT',  1),
        (1, 'Mililitro', 'ML',  1),
        (1, 'Porción',   'POR', 1);
    PRINT '✓ Unidades de medida base creadas para empresa 1';
END
ELSE
    PRINT '✓ Ya existen unidades de medida para empresa 1';
GO

PRINT '';
PRINT '✅ Migración 20260228_Productos_Fase1 completada exitosamente';
PRINT '   Tablas nuevas:   UNIDADES_MEDIDA, PROVEEDORES';
PRINT '   Columnas nuevas: PRODUCTOS.COSTO, .TIPO_PRODUCTO, .ID_PROVEEDOR, .ID_UNIDAD_MEDIDA, .STOCK_MINIMO';
GO
