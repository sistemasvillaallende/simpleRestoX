-- =====================================================
-- Migration: Agregar campos para jerarquía de categorías
-- Fecha: 2026-02-10
-- Descripción: Agrega campos para soportar categorías y subcategorías
-- =====================================================

USE SimpleRestoDB;
GO

-- Verificar si la columna SUBCATEGORIAS ya existe
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[CATEGORIA_PRODUCTOS]') 
    AND name = 'SUBCATEGORIAS'
)
BEGIN
    ALTER TABLE [dbo].[CATEGORIA_PRODUCTOS]
    ADD [SUBCATEGORIAS] [bit] NOT NULL DEFAULT 0;
    
    PRINT '✓ Columna SUBCATEGORIAS agregada';
END
ELSE
BEGIN
    PRINT '✓ Columna SUBCATEGORIAS ya existe';
END
GO

-- Verificar si la columna ID_CATEGORIA_PADRE ya existe
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[CATEGORIA_PRODUCTOS]') 
    AND name = 'ID_CATEGORIA_PADRE'
)
BEGIN
    ALTER TABLE [dbo].[CATEGORIA_PRODUCTOS]
    ADD [ID_CATEGORIA_PADRE] [int] NULL;
    
    -- Agregar foreign key a sí misma (auto-referencia)
    ALTER TABLE [dbo].[CATEGORIA_PRODUCTOS]
    ADD CONSTRAINT [FK_CATEGORIA_PRODUCTOS_PADRE]
        FOREIGN KEY ([ID_CATEGORIA_PADRE])
        REFERENCES [dbo].[CATEGORIA_PRODUCTOS] ([IdCategoria]);
    
    PRINT '✓ Columna ID_CATEGORIA_PADRE agregada con foreign key';
END
ELSE
BEGIN
    PRINT '✓ Columna ID_CATEGORIA_PADRE ya existe';
END
GO

-- Verificar si la columna ORDEN ya existe
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[CATEGORIA_PRODUCTOS]') 
    AND name = 'ORDEN'
)
BEGIN
    ALTER TABLE [dbo].[CATEGORIA_PRODUCTOS]
    ADD [ORDEN] [int] NULL DEFAULT 0;
    
    PRINT '✓ Columna ORDEN agregada';
END
ELSE
BEGIN
    PRINT '✓ Columna ORDEN ya existe';
END
GO

-- Verificar si la columna IMAGEN ya existe (para iconos/imágenes de categorías)
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[CATEGORIA_PRODUCTOS]') 
    AND name = 'IMAGEN'
)
BEGIN
    ALTER TABLE [dbo].[CATEGORIA_PRODUCTOS]
    ADD [IMAGEN] [nvarchar](500) NULL;
    
    PRINT '✓ Columna IMAGEN agregada';
END
ELSE
BEGIN
    PRINT '✓ Columna IMAGEN ya existe';
END
GO

-- Verificar si existe el alias de columna para ID_CATE_PRODUCTO
-- (El código usa ambos nombres: IdCategoria y ID_CATE_PRODUCTO)
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[CATEGORIA_PRODUCTOS]') 
    AND name = 'ID_CATE_PRODUCTO'
)
BEGIN
    -- Si solo existe IdCategoria, crear un alias o asegurarse de usar consistentemente
    -- En este caso, vamos a mantener IdCategoria como primaria
    PRINT '✓ Usando IdCategoria como columna principal';
END
GO

-- Verificar si existe el alias de columna para DESCRIPCION
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[CATEGORIA_PRODUCTOS]') 
    AND name = 'DESCRIPCION'
)
BEGIN
    -- Si no existe DESCRIPCION pero existe Descripcion, no hay problema
    -- SQL Server es case-insensitive por defecto
    PRINT '✓ Usando Nombre/Descripcion como columna de texto';
END
GO

-- =====================================================
-- Datos de ejemplo: Categorías principales y subcategorías
-- =====================================================

PRINT '📂 Creando categorías de ejemplo...';

-- Solo crear si no hay categorías (para evitar duplicados)
IF NOT EXISTS (SELECT 1 FROM CATEGORIA_PRODUCTOS WHERE IdEmpresa = 1)
BEGIN
    -- Categorías principales (SUBCATEGORIAS = 1, sin padre)
    INSERT INTO CATEGORIA_PRODUCTOS (IdEmpresa, Nombre, Descripcion, SUBCATEGORIAS, ID_CATEGORIA_PADRE, ORDEN, Activo)
    VALUES
        (1, 'Bebidas', 'Bebidas frías y calientes', 1, NULL, 1, 1),
        (1, 'Comidas', 'Platos principales y entradas', 1, NULL, 2, 1),
        (1, 'Postres', 'Postres y dulces', 1, NULL, 3, 1),
        (1, 'Extras', 'Adicionales y guarniciones', 1, NULL, 4, 1);

    -- Obtener IDs de categorías principales
    DECLARE @idBebidas int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Bebidas' AND IdEmpresa = 1);
    DECLARE @idComidas int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Comidas' AND IdEmpresa = 1);
    DECLARE @idPostres int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Postres' AND IdEmpresa = 1);

    -- Subcategorías de Bebidas (SUBCATEGORIAS = 0, con padre)
    INSERT INTO CATEGORIA_PRODUCTOS (IdEmpresa, Nombre, Descripcion, SUBCATEGORIAS, ID_CATEGORIA_PADRE, ORDEN, Activo)
    VALUES
        (1, 'Gaseosas', 'Refrescos y gaseosas', 0, @idBebidas, 1, 1),
        (1, 'Cervezas', 'Cervezas nacionales e importadas', 0, @idBebidas, 2, 1),
        (1, 'Vinos', 'Vinos tintos, blancos y rosados', 0, @idBebidas, 3, 1),
        (1, 'Cafetería', 'Café, té e infusiones', 0, @idBebidas, 4, 1),
        (1, 'Jugos', 'Jugos naturales y licuados', 0, @idBebidas, 5, 1);

    -- Subcategorías de Comidas
    INSERT INTO CATEGORIA_PRODUCTOS (IdEmpresa, Nombre, Descripcion, SUBCATEGORIAS, ID_CATEGORIA_PADRE, ORDEN, Activo)
    VALUES
        (1, 'Entradas', 'Entradas frías y calientes', 0, @idComidas, 1, 1),
        (1, 'Pizzas', 'Pizzas artesanales', 0, @idComidas, 2, 1),
        (1, 'Pastas', 'Pastas caseras', 0, @idComidas, 3, 1),
        (1, 'Carnes', 'Carnes rojas y blancas', 0, @idComidas, 4, 1),
        (1, 'Pescados', 'Pescados y mariscos', 0, @idComidas, 5, 1),
        (1, 'Ensaladas', 'Ensaladas variadas', 0, @idComidas, 6, 1);

    -- Subcategorías de Postres
    INSERT INTO CATEGORIA_PRODUCTOS (IdEmpresa, Nombre, Descripcion, SUBCATEGORIAS, ID_CATEGORIA_PADRE, ORDEN, Activo)
    VALUES
        (1, 'Helados', 'Helados artesanales', 0, @idPostres, 1, 1),
        (1, 'Tortas', 'Tortas caseras', 0, @idPostres, 2, 1),
        (1, 'Frutas', 'Ensaladas de frutas', 0, @idPostres, 3, 1);

    PRINT '✓ Categorías de ejemplo creadas';
END
ELSE
BEGIN
    PRINT '⚠ Ya existen categorías, no se crean ejemplos';
END
GO

PRINT '✓ Migración completada exitosamente';
PRINT '';
PRINT '📊 Resumen de la estructura:';
PRINT '   - SUBCATEGORIAS: bit (1 = es categoría principal, 0 = es subcategoría)';
PRINT '   - ID_CATEGORIA_PADRE: int nullable (NULL = categoría principal, valor = subcategoría)';
PRINT '   - ORDEN: int (orden de visualización)';
PRINT '   - IMAGEN: nvarchar(500) (URL o path de icono/imagen)';
GO
