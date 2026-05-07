-- =====================================================
-- SimpleResto - Script de Base de Datos
-- MULTI-TENANT (IdEmpresa, IdSucursal en todas las tablas)
-- =====================================================

USE master;
GO

-- Crear base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SimpleRestoDB')
BEGIN
    CREATE DATABASE SimpleRestoDB;
END
GO

USE SimpleRestoDB;
GO

-- =====================================================
-- TABLA: EMPRESA (Tenant Root)
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EMPRESA]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[EMPRESA](
        [IdEmpresa] [int] IDENTITY(1,1) NOT NULL,
        [RazonSocial] [nvarchar](200) NOT NULL,
        [NombreFantasia] [nvarchar](200) NULL,
        [CUIT] [nvarchar](20) NULL,
        [Direccion] [nvarchar](300) NULL,
        [Localidad] [nvarchar](100) NULL,
        [Provincia] [nvarchar](100) NULL,
        [Telefono] [nvarchar](50) NULL,
        [Email] [nvarchar](100) NULL,
        [Logo] [nvarchar](500) NULL,
        [Activo] [bit] NOT NULL DEFAULT 1,
        [FechaAlta] [datetime] NOT NULL DEFAULT GETDATE(),
        [FechaBaja] [datetime] NULL,
        CONSTRAINT [PK_EMPRESA] PRIMARY KEY CLUSTERED ([IdEmpresa] ASC)
    );
END
GO

-- =====================================================
-- TABLA: SUCURSALES
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SUCURSALES]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SUCURSALES](
        [IdSucursal] [int] IDENTITY(1,1) NOT NULL,
        [IdEmpresa] [int] NOT NULL,
        [Nombre] [nvarchar](200) NOT NULL,
        [Direccion] [nvarchar](300) NULL,
        [Telefono] [nvarchar](50) NULL,
        [Activo] [bit] NOT NULL DEFAULT 1,
        [FechaAlta] [datetime] NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_SUCURSALES] PRIMARY KEY CLUSTERED ([IdSucursal] ASC),
        CONSTRAINT [FK_SUCURSALES_EMPRESA] FOREIGN KEY([IdEmpresa]) 
            REFERENCES [dbo].[EMPRESA] ([IdEmpresa])
    );
END
GO

-- =====================================================
-- TABLA: USUARIOS (MULTI-TENANT)
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[USUARIOS]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[USUARIOS](
        [IdUsuario] [int] IDENTITY(1,1) NOT NULL,
        [IdEmpresa] [int] NOT NULL,
        [IdSucursal] [int] NOT NULL,
        [NombreUsuario] [nvarchar](100) NOT NULL,
        [Password] [nvarchar](500) NOT NULL, -- En producción usar BCrypt
        [NombreCompleto] [nvarchar](200) NOT NULL,
        [Email] [nvarchar](100) NULL,
        [Rol] [int] NOT NULL, -- 1=Admin, 2=Cajero, 3=Mozo, 4=Cocina
        [Activo] [bit] NOT NULL DEFAULT 1,
        [FechaAlta] [datetime] NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [PK_USUARIOS] PRIMARY KEY CLUSTERED ([IdUsuario] ASC),
        CONSTRAINT [FK_USUARIOS_EMPRESA] FOREIGN KEY([IdEmpresa]) 
            REFERENCES [dbo].[EMPRESA] ([IdEmpresa]),
        CONSTRAINT [FK_USUARIOS_SUCURSAL] FOREIGN KEY([IdSucursal]) 
            REFERENCES [dbo].[SUCURSALES] ([IdSucursal])
    );

    CREATE UNIQUE NONCLUSTERED INDEX [UQ_USUARIOS_NOMBREUSUARIO_EMPRESA] 
        ON [dbo].[USUARIOS] ([NombreUsuario] ASC, [IdEmpresa] ASC);
END
GO

-- =====================================================
-- TABLA: CATEGORIA_PRODUCTOS (MULTI-TENANT con jerarquía)
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CATEGORIA_PRODUCTOS]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[CATEGORIA_PRODUCTOS](
        [IdCategoria] [int] IDENTITY(1,1) NOT NULL,
        [IdEmpresa] [int] NOT NULL,
        [Nombre] [nvarchar](100) NOT NULL,
        [Descripcion] [nvarchar](300) NULL,
        [SUBCATEGORIAS] [bit] NOT NULL DEFAULT 0, -- 1 = categoría principal, 0 = subcategoría
        [ID_CATEGORIA_PADRE] [int] NULL, -- NULL = categoría principal
        [ORDEN] [int] NULL DEFAULT 0,
        [IMAGEN] [nvarchar](500) NULL, -- URL o path de icono
        [Activo] [bit] NOT NULL DEFAULT 1,
        CONSTRAINT [PK_CATEGORIA_PRODUCTOS] PRIMARY KEY CLUSTERED ([IdCategoria] ASC),
        CONSTRAINT [FK_CATEGORIA_PRODUCTOS_EMPRESA] FOREIGN KEY([IdEmpresa]) 
            REFERENCES [dbo].[EMPRESA] ([IdEmpresa]),
        CONSTRAINT [FK_CATEGORIA_PRODUCTOS_PADRE] FOREIGN KEY([ID_CATEGORIA_PADRE])
            REFERENCES [dbo].[CATEGORIA_PRODUCTOS] ([IdCategoria])
    );
    
    -- Alias de columna para compatibilidad
    -- SQL Server: IdCategoria = ID_CATE_PRODUCTO (mismo campo)
END
GO

-- =====================================================
-- TABLA: PRODUCTOS (MULTI-TENANT por Empresa)
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[PRODUCTOS]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[PRODUCTOS](
        [IdProducto] [int] IDENTITY(1,1) NOT NULL,
        [IdEmpresa] [int] NOT NULL,
        [Codigo] [nvarchar](50) NULL,
        [Nombre] [nvarchar](200) NOT NULL,
        [Descripcion] [nvarchar](500) NULL,
        [IdCategoria] [int] NULL,
        [Precio] [decimal](18, 2) NOT NULL,
        [Costo] [decimal](18, 2) NULL,
        [ControlaStock] [bit] NOT NULL DEFAULT 0,
        [Stock] [decimal](18, 3) NULL,
        [Activo] [bit] NOT NULL DEFAULT 1,
        CONSTRAINT [PK_PRODUCTOS] PRIMARY KEY CLUSTERED ([IdProducto] ASC),
        CONSTRAINT [FK_PRODUCTOS_EMPRESA] FOREIGN KEY([IdEmpresa]) 
            REFERENCES [dbo].[EMPRESA] ([IdEmpresa]),
        CONSTRAINT [FK_PRODUCTOS_CATEGORIA] FOREIGN KEY([IdCategoria]) 
            REFERENCES [dbo].[CATEGORIA_PRODUCTOS] ([IdCategoria])
    );
END
GO

-- =====================================================
-- TABLA: SALONES (MULTI-TENANT)
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SALONES]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SALONES](
        [IdSalon] [int] IDENTITY(1,1) NOT NULL,
        [IdEmpresa] [int] NOT NULL,
        [IdSucursal] [int] NOT NULL,
        [Nombre] [nvarchar](100) NOT NULL,
        [Descripcion] [nvarchar](300) NULL,
        [Activo] [bit] NOT NULL DEFAULT 1,
        CONSTRAINT [PK_SALONES] PRIMARY KEY CLUSTERED ([IdSalon] ASC),
        CONSTRAINT [FK_SALONES_EMPRESA] FOREIGN KEY([IdEmpresa]) 
            REFERENCES [dbo].[EMPRESA] ([IdEmpresa]),
        CONSTRAINT [FK_SALONES_SUCURSAL] FOREIGN KEY([IdSucursal]) 
            REFERENCES [dbo].[SUCURSALES] ([IdSucursal])
    );
END
GO

-- =====================================================
-- TABLA: MESAS (MULTI-TENANT)
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MESAS]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[MESAS](
        [ID_MESA] [int] IDENTITY(1,1) NOT NULL,
        [id_empresa] [int] NOT NULL,
        [id_sucursal] [int] NOT NULL,
        [ID_SALON] [int] NOT NULL,
        [NUMERO_MESA] [int] NOT NULL,
        [DESCRIPCION_MESA] [nvarchar](100) NULL,
        [CANT_SILLAS] [int] NOT NULL DEFAULT 4,
        [FORMA] [int] NOT NULL DEFAULT 0, -- 0=Cuadrada, 1=Rectangular, 2=Redonda
        [POSICION] [int] NOT NULL, -- Posición en grilla 10x10 (ej: 12 = fila 1, col 2)
        [ESTADO] [int] NOT NULL DEFAULT 1, -- 1=Activa, -1=Deshabilitada
        CONSTRAINT [PK_MESAS] PRIMARY KEY CLUSTERED ([ID_MESA] ASC),
        CONSTRAINT [FK_MESAS_EMPRESA] FOREIGN KEY([id_empresa]) 
            REFERENCES [dbo].[EMPRESA] ([IdEmpresa]),
        CONSTRAINT [FK_MESAS_SUCURSAL] FOREIGN KEY([id_sucursal]) 
            REFERENCES [dbo].[SUCURSALES] ([IdSucursal]),
        CONSTRAINT [FK_MESAS_SALON] FOREIGN KEY([ID_SALON]) 
            REFERENCES [dbo].[SALONES] ([IdSalon])
    );

    CREATE UNIQUE NONCLUSTERED INDEX [UQ_MESAS_NUMERO_SALON] 
        ON [dbo].[MESAS] ([NUMERO_MESA] ASC, [ID_SALON] ASC, [id_empresa] ASC, [id_sucursal] ASC);
END
GO

-- =====================================================
-- TABLA: CLIENTES (MULTI-TENANT)
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CLIENTES]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[CLIENTES](
        [IdCliente] [int] IDENTITY(1,1) NOT NULL,
        [IdEmpresa] [int] NOT NULL,
        [RazonSocial] [nvarchar](200) NOT NULL,
        [NombreFantasia] [nvarchar](200) NULL,
        [CUIT] [nvarchar](20) NULL,
        [Telefono] [nvarchar](50) NULL,
        [Email] [nvarchar](100) NULL,
        [Activo] [bit] NOT NULL DEFAULT 1,
        CONSTRAINT [PK_CLIENTES] PRIMARY KEY CLUSTERED ([IdCliente] ASC),
        CONSTRAINT [FK_CLIENTES_EMPRESA] FOREIGN KEY([IdEmpresa]) 
            REFERENCES [dbo].[EMPRESA] ([IdEmpresa])
    );
END
GO

-- =====================================================
-- TABLA: COMANDA (MULTI-TENANT)
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMANDA]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[COMANDA](
        [IdComanda] [int] IDENTITY(1,1) NOT NULL,
        [IdEmpresa] [int] NOT NULL,
        [IdSucursal] [int] NOT NULL,
        [IdMesa] [int] NOT NULL,
        [IdUsuarioApertura] [int] NOT NULL,
        [FechaApertura] [datetime] NOT NULL DEFAULT GETDATE(),
        [IdCliente] [int] NULL,
        [CantidadPersonas] [int] NULL,
        [Observaciones] [nvarchar](500) NULL,
        [IdEstado] [int] NOT NULL DEFAULT 1, -- 1=Abierta, 2=Cerrada, 3=Cancelada
        [ImporteTotal] [decimal](18, 2) NOT NULL DEFAULT 0,
        [FechaCierre] [datetime] NULL,
        [IdUsuarioCierre] [int] NULL,
        CONSTRAINT [PK_COMANDA] PRIMARY KEY CLUSTERED ([IdComanda] ASC),
        CONSTRAINT [FK_COMANDA_EMPRESA] FOREIGN KEY([IdEmpresa]) 
            REFERENCES [dbo].[EMPRESA] ([IdEmpresa]),
        CONSTRAINT [FK_COMANDA_SUCURSAL] FOREIGN KEY([IdSucursal]) 
            REFERENCES [dbo].[SUCURSALES] ([IdSucursal]),
        CONSTRAINT [FK_COMANDA_MESA] FOREIGN KEY([IdMesa]) 
            REFERENCES [dbo].[MESAS] ([IdMesa]),
        CONSTRAINT [FK_COMANDA_USUARIO_APERTURA] FOREIGN KEY([IdUsuarioApertura]) 
            REFERENCES [dbo].[USUARIOS] ([IdUsuario]),
        CONSTRAINT [FK_COMANDA_CLIENTE] FOREIGN KEY([IdCliente]) 
            REFERENCES [dbo].[CLIENTES] ([IdCliente])
    );
END
GO

-- =====================================================
-- TABLA: DETALLE_COMANDA
-- =====================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DETALLE_COMANDA]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DETALLE_COMANDA](
        [IdDetalleComanda] [int] IDENTITY(1,1) NOT NULL,
        [IdComanda] [int] NOT NULL,
        [IdProducto] [int] NOT NULL,
        [Cantidad] [decimal](18, 3) NOT NULL,
        [Precio] [decimal](18, 2) NOT NULL,
        [Importe] [decimal](18, 2) NOT NULL,
        [Observaciones] [nvarchar](300) NULL,
        [FechaHora] [datetime] NOT NULL DEFAULT GETDATE(),
        [IdUsuario] [int] NOT NULL,
        [Impreso] [bit] NOT NULL DEFAULT 0,
        CONSTRAINT [PK_DETALLE_COMANDA] PRIMARY KEY CLUSTERED ([IdDetalleComanda] ASC),
        CONSTRAINT [FK_DETALLE_COMANDA_COMANDA] FOREIGN KEY([IdComanda]) 
            REFERENCES [dbo].[COMANDA] ([IdComanda]),
        CONSTRAINT [FK_DETALLE_COMANDA_PRODUCTO] FOREIGN KEY([IdProducto]) 
            REFERENCES [dbo].[PRODUCTOS] ([IdProducto]),
        CONSTRAINT [FK_DETALLE_COMANDA_USUARIO] FOREIGN KEY([IdUsuario]) 
            REFERENCES [dbo].[USUARIOS] ([IdUsuario])
    );
END
GO

-- =====================================================
-- DATOS DE PRUEBA
-- =====================================================

-- Limpiar datos de prueba si existen
DELETE FROM [dbo].[DETALLE_COMANDA];
DELETE FROM [dbo].[COMANDA];
DELETE FROM [dbo].[MESAS];
DELETE FROM [dbo].[SALONES];
DELETE FROM [dbo].[PRODUCTOS];
DELETE FROM [dbo].[CATEGORIA_PRODUCTOS];
DELETE FROM [dbo].[CLIENTES];
DELETE FROM [dbo].[USUARIOS];
DELETE FROM [dbo].[SUCURSALES];
DELETE FROM [dbo].[EMPRESA];
GO

-- Resetear identities
DBCC CHECKIDENT ('[dbo].[EMPRESA]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[SUCURSALES]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[USUARIOS]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[CATEGORIA_PRODUCTOS]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[PRODUCTOS]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[SALONES]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[MESAS]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[CLIENTES]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[COMANDA]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[DETALLE_COMANDA]', RESEED, 0);
GO

-- =====================================================
-- Empresa 1: "La Parrilla Feliz"
-- =====================================================
INSERT INTO [dbo].[EMPRESA] (RazonSocial, NombreFantasia, CUIT, Direccion, Telefono, Email, Activo)
VALUES ('La Parrilla Feliz S.A.', 'La Parrilla Feliz', '20-12345678-9', 'Av. Corrientes 1234', '011-4444-5555', 'info@parrillafeliz.com', 1);

-- Sucursal 1: Centro
INSERT INTO [dbo].[SUCURSALES] (IdEmpresa, Nombre, Direccion, Telefono, Activo)
VALUES (1, 'Sucursal Centro', 'Av. Corrientes 1234', '011-4444-5555', 1);

-- Sucursal 2: Palermo
INSERT INTO [dbo].[SUCURSALES] (IdEmpresa, Nombre, Direccion, Telefono, Activo)
VALUES (1, 'Sucursal Palermo', 'Av. Santa Fe 5678', '011-4777-8888', 1);

-- Usuarios Empresa 1
INSERT INTO [dbo].[USUARIOS] (IdEmpresa, IdSucursal, NombreUsuario, Password, NombreCompleto, Email, Rol, Activo)
VALUES 
    (1, 1, 'admin', 'admin123', 'Juan Pérez', 'juan@parrillafeliz.com', 1, 1),
    (1, 1, 'mozo1', 'mozo123', 'Carlos García', 'carlos@parrillafeliz.com', 3, 1),
    (1, 2, 'admin2', 'admin123', 'María López', 'maria@parrillafeliz.com', 1, 1);

-- =====================================================
-- Empresa 2: "Sushi Express"
-- =====================================================
INSERT INTO [dbo].[EMPRESA] (RazonSocial, NombreFantasia, CUIT, Direccion, Telefono, Email, Activo)
VALUES ('Sushi Express S.R.L.', 'Sushi Express', '20-98765432-1', 'Calle Japón 456', '011-5555-6666', 'info@sushiexpress.com', 1);

-- Sucursal 1: Belgrano
INSERT INTO [dbo].[SUCURSALES] (IdEmpresa, Nombre, Direccion, Telefono, Activo)
VALUES (2, 'Sucursal Belgrano', 'Calle Japón 456', '011-5555-6666', 1);

-- Usuarios Empresa 2
INSERT INTO [dbo].[USUARIOS] (IdEmpresa, IdSucursal, NombreUsuario, Password, NombreCompleto, Email, Rol, Activo)
VALUES 
    (2, 3, 'admin', 'admin123', 'Takeshi Yamamoto', 'takeshi@sushiexpress.com', 1, 1);

-- =====================================================
-- CATEGORÍAS Y PRODUCTOS - Empresa 1
-- =====================================================
INSERT INTO [dbo].[CATEGORIA_PRODUCTOS] (IdEmpresa, Nombre)
VALUES 
    (1, 'Carnes'),
    (1, 'Bebidas'),
    (1, 'Guarniciones'),
    (1, 'Postres');

INSERT INTO [dbo].[PRODUCTOS] (IdEmpresa, Codigo, Nombre, Descripcion, IdCategoria, Precio, Costo, Activo)
VALUES 
    (1, 'CARN001', 'Bife de Chorizo', 'Bife de chorizo 400g', 1, 8500.00, 4000.00, 1),
    (1, 'CARN002', 'Asado de Tira', 'Asado de tira 500g', 1, 7500.00, 3500.00, 1),
    (1, 'CARN003', 'Entraña', 'Entraña 350g', 1, 9500.00, 4500.00, 1),
    (1, 'BEB001', 'Coca Cola 500ml', 'Coca Cola 500ml', 2, 1200.00, 500.00, 1),
    (1, 'BEB002', 'Agua Mineral 500ml', 'Agua mineral sin gas', 2, 800.00, 300.00, 1),
    (1, 'BEB003', 'Cerveza Quilmes 1L', 'Cerveza Quilmes 1 litro', 2, 2500.00, 1200.00, 1),
    (1, 'GUAR001', 'Papas Fritas', 'Porción de papas fritas', 3, 2800.00, 1000.00, 1),
    (1, 'GUAR002', 'Ensalada Mixta', 'Ensalada mixta', 3, 2500.00, 800.00, 1),
    (1, 'POST001', 'Flan con Dulce de Leche', 'Flan casero con dulce de leche', 4, 2200.00, 800.00, 1);

-- =====================================================
-- SALONES Y MESAS - Empresa 1, Sucursal Centro
-- =====================================================
INSERT INTO [dbo].[SALONES] (IdEmpresa, IdSucursal, Nombre, Descripcion, Activo)
VALUES 
    (1, 1, 'Salón Principal', 'Salón principal con 10 mesas', 1),
    (1, 1, 'Terraza', 'Terraza con 6 mesas', 1);

-- Mesas del Salón Principal
INSERT INTO [dbo].[MESAS] (IdEmpresa, IdSucursal, IdSalon, NumeroMesa, CantidadPersonas, IdEstado, Activo)
VALUES 
    (1, 1, 1, '1', 4, 0, 1),
    (1, 1, 1, '2', 4, 0, 1),
    (1, 1, 1, '3', 6, 0, 1),
    (1, 1, 1, '4', 2, 0, 1),
    (1, 1, 1, '5', 4, 0, 1),
    (1, 1, 1, '6', 4, 0, 1),
    (1, 1, 1, '7', 8, 0, 1),
    (1, 1, 1, '8', 2, 0, 1),
    (1, 1, 1, '9', 4, 0, 1),
    (1, 1, 1, '10', 6, 0, 1);

-- Mesas de la Terraza
INSERT INTO [dbo].[MESAS] (IdEmpresa, IdSucursal, IdSalon, NumeroMesa, CantidadPersonas, IdEstado, Activo)
VALUES 
    (1, 1, 2, 'T1', 4, 0, 1),
    (1, 1, 2, 'T2', 4, 0, 1),
    (1, 1, 2, 'T3', 2, 0, 1),
    (1, 1, 2, 'T4', 2, 0, 1),
    (1, 1, 2, 'T5', 6, 0, 1),
    (1, 1, 2, 'T6', 8, 0, 1);

-- =====================================================
-- CLIENTES - Empresa 1
-- =====================================================
INSERT INTO [dbo].[CLIENTES] (IdEmpresa, RazonSocial, NombreFantasia, CUIT, Telefono, Activo)
VALUES 
    (1, 'CONSUMIDOR FINAL', 'CONSUMIDOR FINAL', NULL, NULL, 1),
    (1, 'Empresa ABC S.A.', 'ABC', '20-11111111-1', '011-1234-5678', 1);

-- =====================================================
-- Índices para optimización MULTI-TENANT
-- =====================================================
CREATE NONCLUSTERED INDEX [IX_USUARIOS_EMPRESA_SUCURSAL] 
    ON [dbo].[USUARIOS] ([IdEmpresa] ASC, [IdSucursal] ASC);

CREATE NONCLUSTERED INDEX [IX_MESAS_EMPRESA_SUCURSAL_SALON] 
    ON [dbo].[MESAS] ([IdEmpresa] ASC, [IdSucursal] ASC, [IdSalon] ASC);

CREATE NONCLUSTERED INDEX [IX_COMANDA_EMPRESA_SUCURSAL] 
    ON [dbo].[COMANDA] ([IdEmpresa] ASC, [IdSucursal] ASC);

CREATE NONCLUSTERED INDEX [IX_PRODUCTOS_EMPRESA] 
    ON [dbo].[PRODUCTOS] ([IdEmpresa] ASC, [Activo] ASC);
GO

-- =====================================================
-- SCRIPT COMPLETADO
-- =====================================================
PRINT '✅ Base de datos SimpleRestoDB creada exitosamente';
PRINT '📊 Datos de prueba insertados:';
PRINT '   - 2 Empresas';
PRINT '   - 3 Sucursales';
PRINT '   - 4 Usuarios';
PRINT '   - 9 Productos (Empresa 1)';
PRINT '   - 2 Salones (Empresa 1, Sucursal Centro)';
PRINT '   - 16 Mesas';
PRINT '';
PRINT '🔐 Credenciales de prueba:';
PRINT '   Empresa 1 (La Parrilla Feliz):';
PRINT '     - admin / admin123 (Sucursal Centro)';
PRINT '     - mozo1 / mozo123 (Sucursal Centro)';
PRINT '   Empresa 2 (Sushi Express):';
PRINT '     - admin / admin123 (Sucursal Belgrano)';
GO
