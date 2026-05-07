-- =====================================================
-- Datos de ejemplo: Productos por categorías
-- Este script crea productos de ejemplo para cada subcategoría
-- =====================================================

USE SimpleRestoDB;
GO

PRINT '🍽️ Insertando productos de ejemplo...';

-- Verificar que existen las categorías
IF EXISTS (SELECT 1 FROM CATEGORIA_PRODUCTOS WHERE IdEmpresa = 1)
BEGIN
    -- Variables para IDs de subcategorías
    DECLARE @idGaseosas int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Gaseosas' AND IdEmpresa = 1);
    DECLARE @idCervezas int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Cervezas' AND IdEmpresa = 1);
    DECLARE @idVinos int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Vinos' AND IdEmpresa = 1);
    DECLARE @idCafeteria int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Cafetería' AND IdEmpresa = 1);
    DECLARE @idJugos int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Jugos' AND IdEmpresa = 1);
    
    DECLARE @idEntradas int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Entradas' AND IdEmpresa = 1);
    DECLARE @idPizzas int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Pizzas' AND IdEmpresa = 1);
    DECLARE @idPastas int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Pastas' AND IdEmpresa = 1);
    DECLARE @idCarnes int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Carnes' AND IdEmpresa = 1);
    DECLARE @idPescados int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Pescados' AND IdEmpresa = 1);
    DECLARE @idEnsaladas int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Ensaladas' AND IdEmpresa = 1);
    
    DECLARE @idHelados int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Helados' AND IdEmpresa = 1);
    DECLARE @idTortas int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Tortas' AND IdEmpresa = 1);
    DECLARE @idFrutas int = (SELECT IdCategoria FROM CATEGORIA_PRODUCTOS WHERE Nombre = 'Frutas' AND IdEmpresa = 1);

    -- Solo crear si no hay productos (para evitar duplicados)
    IF NOT EXISTS (SELECT 1 FROM PRODUCTOS WHERE IdEmpresa = 1)
    BEGIN
        -- ==================== BEBIDAS ====================
        
        -- GASEOSAS
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'BEB001', 'Coca Cola 500ml', 'Gaseosa cola 500ml', @idGaseosas, 350.00, 200.00, 0, NULL, 1),
            (1, 'BEB002', 'Coca Cola 1.5L', 'Gaseosa cola 1.5 litros', @idGaseosas, 650.00, 400.00, 0, NULL, 1),
            (1, 'BEB003', 'Sprite 500ml', 'Gaseosa lima-limón 500ml', @idGaseosas, 350.00, 200.00, 0, NULL, 1),
            (1, 'BEB004', 'Fanta 500ml', 'Gaseosa naranja 500ml', @idGaseosas, 350.00, 200.00, 0, NULL, 1),
            (1, 'BEB005', 'Agua Mineral 500ml', 'Agua sin gas 500ml', @idGaseosas, 250.00, 150.00, 0, NULL, 1),
            (1, 'BEB006', 'Agua con Gas 500ml', 'Agua con gas 500ml', @idGaseosas, 250.00, 150.00, 0, NULL, 1);

        -- CERVEZAS
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'BEB010', 'Quilmes Clásica 1L', 'Cerveza rubia 1 litro', @idCervezas, 850.00, 500.00, 1, 50, 1),
            (1, 'BEB011', 'Quilmes Stout 1L', 'Cerveza negra 1 litro', @idCervezas, 900.00, 550.00, 1, 30, 1),
            (1, 'BEB012', 'Stella Artois 330ml', 'Cerveza Premium botella', @idCervezas, 700.00, 450.00, 1, 60, 1),
            (1, 'BEB013', 'Corona Extra 355ml', 'Cerveza importada', @idCervezas, 950.00, 600.00, 1, 24, 1),
            (1, 'BEB014', 'Andes IPA 1L', 'Cerveza artesanal IPA', @idCervezas, 1200.00, 700.00, 1, 20, 1);

        -- VINOS
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'BEB020', 'Vino Tinto Malbec Copa', 'Copa de vino tinto', @idVinos, 800.00, 400.00, 0, NULL, 1),
            (1, 'BEB021', 'Vino Blanco Copa', 'Copa de vino blanco', @idVinos, 750.00, 380.00, 0, NULL, 1),
            (1, 'BEB022', 'Vino Rosado Copa', 'Copa de vino rosado', @idVinos, 750.00, 380.00, 0, NULL, 1),
            (1, 'BEB023', 'Vino Tinto Botella', 'Botella 750ml', @idVinos, 3500.00, 2000.00, 1, 15, 1),
            (1, 'BEB024', 'Champagne Mumm', 'Espumante premium', @idVinos, 8500.00, 5000.00, 1, 8, 1);

        -- CAFETERÍA
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'BEB030', 'Café Espresso', 'Café expreso simple', @idCafeteria, 450.00, 150.00, 0, NULL, 1),
            (1, 'BEB031', 'Café Doble', 'Café expreso doble', @idCafeteria, 550.00, 200.00, 0, NULL, 1),
            (1, 'BEB032', 'Café con Leche', 'Café con leche grande', @idCafeteria, 500.00, 180.00, 0, NULL, 1),
            (1, 'BEB033', 'Cappuccino', 'Cappuccino con espuma', @idCafeteria, 650.00, 250.00, 0, NULL, 1),
            (1, 'BEB034', 'Latte', 'Café latte con arte', @idCafeteria, 700.00, 280.00, 0, NULL, 1),
            (1, 'BEB035', 'Té Negro', 'Té negro en hebras', @idCafeteria, 450.00, 150.00, 0, NULL, 1),
            (1, 'BEB036', 'Té Verde', 'Té verde en hebras', @idCafeteria, 450.00, 150.00, 0, NULL, 1);

        -- JUGOS
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'BEB040', 'Jugo de Naranja Natural', 'Exprimido del día', @idJugos, 650.00, 300.00, 0, NULL, 1),
            (1, 'BEB041', 'Licuado de Frutilla', 'Con leche y azúcar', @idJugos, 750.00, 350.00, 0, NULL, 1),
            (1, 'BEB042', 'Licuado de Banana', 'Con leche y miel', @idJugos, 700.00, 320.00, 0, NULL, 1),
            (1, 'BEB043', 'Smoothie Tropical', 'Mango, ananá y coco', @idJugos, 950.00, 450.00, 0, NULL, 1);

        -- ==================== COMIDAS ====================
        
        -- ENTRADAS
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'COM001', 'Rabas', 'Anillos de calamar fritos', @idEntradas, 1800.00, 800.00, 0, NULL, 1),
            (1, 'COM002', 'Empanadas de Carne', 'Docena de empanadas', @idEntradas, 2400.00, 1200.00, 0, NULL, 1),
            (1, 'COM003', 'Tabla de Fiambres', 'Quesos y embutidos', @idEntradas, 3200.00, 1500.00, 0, NULL, 1),
            (1, 'COM004', 'Provoleta', 'Queso provolone a la parrilla', @idEntradas, 1400.00, 600.00, 0, NULL, 1),
            (1, 'COM005', 'Papas Fritas', 'Papas fritas caseras', @idEntradas, 1200.00, 400.00, 0, NULL, 1);

        -- PIZZAS
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'COM010', 'Pizza Muzzarella', 'Grande con muzza', @idPizzas, 3800.00, 1500.00, 0, NULL, 1),
            (1, 'COM011', 'Pizza Napolitana', 'Tomate, ajo y muzza', @idPizzas, 4200.00, 1700.00, 0, NULL, 1),
            (1, 'COM012', 'Pizza Especial', 'Jamón, morrones y huevo', @idPizzas, 4800.00, 2000.00, 0, NULL, 1),
            (1, 'COM013', 'Pizza Fugazzeta', 'Cebolla y muzza', @idPizzas, 4500.00, 1800.00, 0, NULL, 1),
            (1, 'COM014', 'Pizza 4 Quesos', 'Muzza, roquefort, fontina y parmesano', @idPizzas, 5200.00, 2400.00, 0, NULL, 1);

        -- PASTAS
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'COM020', 'Ravioles de Ricota', 'Con salsa a elección', @idPastas, 3500.00, 1500.00, 0, NULL, 1),
            (1, 'COM021', 'Sorrentinos', 'De jamón y queso', @idPastas, 3800.00, 1600.00, 0, NULL, 1),
            (1, 'COM022', 'Ñoquis de Papa', 'Con tuco o manteca', @idPastas, 3200.00, 1300.00, 0, NULL, 1),
            (1, 'COM023', 'Tallarines', 'Pasta fresca casera', @idPastas, 3000.00, 1200.00, 0, NULL, 1),
            (1, 'COM024', 'Lasagna', 'Carne con salsa blanca', @idPastas, 4500.00, 2000.00, 0, NULL, 1);

        -- CARNES
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'COM030', 'Bife de Chorizo', '350g a la parrilla', @idCarnes, 6800.00, 3500.00, 0, NULL, 1),
            (1, 'COM031', 'Ojo de Bife', '400g a punto', @idCarnes, 7200.00, 3800.00, 0, NULL, 1),
            (1, 'COM032', 'Entraña', '300g jugosa', @idCarnes, 6500.00, 3200.00, 0, NULL, 1),
            (1, 'COM033', 'Milanesa Napolitana', 'Con papas fritas', @idCarnes, 5800.00, 2500.00, 0, NULL, 1),
            (1, 'COM034', 'Pollo al Horno', 'Media presa con guarnición', @idCarnes, 4500.00, 2000.00, 0, NULL, 1);

        -- PESCADOS
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'COM040', 'Salmón Grillado', 'Con vegetales', @idPescados, 7500.00, 4000.00, 0, NULL, 1),
            (1, 'COM041', 'Merluza a la Romana', 'Rebozada con limón', @idPescados, 5200.00, 2500.00, 0, NULL, 1),
            (1, 'COM042', 'Rabas Gigantes', 'Anillos de calamar XL', @idPescados, 6800.00, 3200.00, 0, NULL, 1);

        -- ENSALADAS
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'COM050', 'Ensalada César', 'Pollo, lechuga, croutones', @idEnsaladas, 3800.00, 1500.00, 0, NULL, 1),
            (1, 'COM051', 'Ensalada Mixta', 'Lechuga, tomate, cebolla', @idEnsaladas, 2200.00, 800.00, 0, NULL, 1),
            (1, 'COM052', 'Ensalada Caprese', 'Tomate, muzza, albahaca', @idEnsaladas, 3200.00, 1200.00, 0, NULL, 1);

        -- ==================== POSTRES ====================
        
        -- HELADOS
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'POS001', 'Helado 2 Bochas', 'Sabor a elección', @idHelados, 1200.00, 400.00, 0, NULL, 1),
            (1, 'POS002', 'Helado 3 Bochas', 'Sabores varios', @idHelados, 1600.00, 550.00, 0, NULL, 1),
            (1, 'POS003', 'Copa Helada', 'Con salsa y crema', @idHelados, 2200.00, 800.00, 0, NULL, 1);

        -- TORTAS
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'POS010', 'Torta de Chocolate', 'Porción casera', @idTortas, 1800.00, 600.00, 0, NULL, 1),
            (1, 'POS011', 'Cheesecake', 'Con frutos rojos', @idTortas, 2200.00, 800.00, 0, NULL, 1),
            (1, 'POS012', 'Tiramisú', 'Receta italiana', @idTortas, 2400.00, 900.00, 0, NULL, 1),
            (1, 'POS013', 'Lemon Pie', 'Con merengue', @idTortas, 2000.00, 700.00, 0, NULL, 1);

        -- FRUTAS
        INSERT INTO PRODUCTOS (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, ControlaStock, Stock, Activo)
        VALUES
            (1, 'POS020', 'Macedonia', 'Ensalada de frutas frescas', @idFrutas, 1400.00, 500.00, 0, NULL, 1),
            (1, 'POS021', 'Frutas con Crema', 'Mix de frutas con crema', @idFrutas, 1600.00, 600.00, 0, NULL, 1);

        PRINT '✓ Productos de ejemplo creados exitosamente';
        PRINT '';
        PRINT '📊 Resumen:';
        PRINT '   - Bebidas: ' + CAST((SELECT COUNT(*) FROM PRODUCTOS WHERE IdCategoria IN (@idGaseosas, @idCervezas, @idVinos, @idCafeteria, @idJugos)) AS varchar);
        PRINT '   - Comidas: ' + CAST((SELECT COUNT(*) FROM PRODUCTOS WHERE IdCategoria IN (@idEntradas, @idPizzas, @idPastas, @idCarnes, @idPescados, @idEnsaladas)) AS varchar);
        PRINT '   - Postres: ' + CAST((SELECT COUNT(*) FROM PRODUCTOS WHERE IdCategoria IN (@idHelados, @idTortas, @idFrutas)) AS varchar);
        PRINT '   - Total: ' + CAST((SELECT COUNT(*) FROM PRODUCTOS WHERE IdEmpresa = 1) AS varchar);
    END
    ELSE
    BEGIN
        PRINT '⚠ Ya existen productos, no se crean ejemplos';
    END
END
ELSE
BEGIN
    PRINT '❌ No se encontraron categorías. Ejecute primero el script 002_AgregarCamposJerarquiaCategorias.sql';
END
GO
