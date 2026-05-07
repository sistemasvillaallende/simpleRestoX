# Mejoras en Filtrado de Categorías - SimpleRestoX

## 📋 Resumen de Cambios

Se ha implementado un sistema de **categorías jerárquicas** para mejorar la experiencia de usuario al tomar pedidos. Ahora las categorías pueden tener subcategorías, facilitando la organización y búsqueda de productos.

## 🔄 Cambios Realizados

### 1. Base de Datos

#### Tabla: `CATEGORIA_PRODUCTOS`
Se agregaron los siguientes campos:

- **`SUBCATEGORIAS`** (bit): Indica si es una categoría principal (1) o subcategoría (0)
- **`ID_CATEGORIA_PADRE`** (int, nullable): Referencia a la categoría padre (NULL = categoría principal)
- **`ORDEN`** (int): Orden de visualización
- **`IMAGEN`** (nvarchar): URL o path de icono/imagen de la categoría

### 2. Backend (API)

#### Archivos modificados:
- **`Database_Setup.sql`**: Definición actualizada de la tabla con campos de jerarquía
- **`Migrations/002_AgregarCamposJerarquiaCategorias.sql`**: Script de migración seguro
- **`Entities/Producto.cs`**: Agregada entidad `CategoriaProducto` con nuevos campos
- **`Controllers/CategoriasController.cs`**: Query actualizado con nombres de columna correctos
- **`DAL/CategoriasDAL.cs`**: Consultas actualizadas para incluir campos de jerarquía

### 3. Frontend

#### Archivo modificado:
- **`components/mesas/TomarPedidoModal.tsx`**:
  - ✅ Filtro mejorado: Al seleccionar una categoría principal, también muestra productos de subcategorías
  - ✅ Diseño renovado: Botones más grandes y claros con mejor jerarquía visual
  - ✅ Subcategorías contextuales: Se muestran solo cuando se selecciona la categoría padre
  - ✅ Indicadores visuales: Contadores de productos por categoría

## 🚀 Instrucciones de Migración

### Paso 1: Ejecutar Script de Migración

Ejecuta el siguiente script en tu base de datos SQL Server:

```bash
# Ubicación del script
backend/SimpleResto.API/Migrations/002_AgregarCamposJerarquiaCategorias.sql
```

Este script:
- ✓ Verifica si las columnas ya existen (seguro para re-ejecución)
- ✓ Agrega los campos necesarios
- ✓ Crea foreign key de auto-referencia
- ✓ Inserta categorías de ejemplo con datos realistas

### Paso 2: Verificar la Migración

Ejecuta esta consulta para verificar:

```sql
SELECT 
    IdCategoria,
    Nombre,
    SUBCATEGORIAS as EsCategoriaPrincipal,
    ID_CATEGORIA_PADRE as IdPadre,
    ORDEN
FROM CATEGORIA_PRODUCTOS
WHERE IdEmpresa = 1
ORDER BY SUBCATEGORIAS DESC, ORDEN
```

Deberías ver algo como:
```
IdCategoria | Nombre      | EsCategoriaPrincipal | IdPadre | ORDEN
------------|-------------|---------------------|---------|-------
1           | Bebidas     | 1                   | NULL    | 1
2           | Comidas     | 1                   | NULL    | 2
3           | Postres     | 1                   | NULL    | 3
5           | Gaseosas    | 0                   | 1       | 1
6           | Cervezas    | 0                   | 1       | 2
7           | Vinos       | 0                   | 1       | 3
```

### Paso 3: Asignar Productos a Categorías

Actualiza tus productos para que pertenezcan a las subcategorías:

```sql
-- Ejemplo: Actualizar productos de bebidas
UPDATE PRODUCTOS 
SET IdCategoria = 5  -- Gaseosas
WHERE Nombre LIKE '%Coca%' OR Nombre LIKE '%Sprite%'

UPDATE PRODUCTOS 
SET IdCategoria = 6  -- Cervezas
WHERE Nombre LIKE '%Cerveza%' OR Nombre LIKE '%Beer%'

UPDATE PRODUCTOS 
SET IdCategoria = 8  -- Pizzas
WHERE Nombre LIKE '%Pizza%'
```

### Paso 4: Reiniciar Backend

```bash
cd backend/SimpleResto.API
dotnet run
```

### Paso 5: Verificar Frontend

El frontend ya está actualizado. Solo necesitas recargar la aplicación:

```bash
cd frontend/simpleresto-app
npm run dev
```

## ✨ Mejoras de UX

### Antes:
```
❌ Filtros en grid pequeño y difícil de leer
❌ Al seleccionar categoría principal, no mostraba subcategorías
❌ Todas las categorías visibles siempre (sobrecarga visual)
```

### Ahora:
```
✅ Botones grandes y claros con etiquetas legibles
✅ Al seleccionar categoría principal, incluye productos de subcategorías
✅ Subcategorías se muestran contextualmente solo cuando se selecciona padre
✅ Indicadores de cantidad de productos por categoría
✅ Colores distintos para categorías (azul) y subcategorías (verde)
```

## 🎯 Ejemplo de Uso

1. **Ver todos los productos**: Click en "Todas" → Muestra todos los productos activos

2. **Filtrar por categoría principal**: 
   - Click en "Bebidas" → Muestra todos los productos de Gaseosas, Cervezas, Vinos, etc.
   - Aparecen botones de subcategorías debajo

3. **Filtrar por subcategoría**:
   - Click en "Gaseosas" → Muestra solo productos de esa subcategoría
   - El botón se resalta en verde

4. **Búsqueda combinada**:
   - Filtrar por "Bebidas" + escribir "Coca" → Muestra solo Coca-Cola y variantes

## 📊 Estructura de Categorías Sugerida

```
📂 Bebidas
  ├─ 🥤 Gaseosas
  ├─ 🍺 Cervezas
  ├─ 🍷 Vinos
  ├─ ☕ Cafetería
  └─ 🧃 Jugos

📂 Comidas
  ├─ 🍽️ Entradas
  ├─ 🍕 Pizzas
  ├─ 🍝 Pastas
  ├─ 🥩 Carnes
  ├─ 🐟 Pescados
  └─ 🥗 Ensaladas

📂 Postres
  ├─ 🍦 Helados
  ├─ 🍰 Tortas
  └─ 🍓 Frutas

📂 Extras
  └─ + Adicionales y guarniciones
```

## 🔍 Troubleshooting

### Error: "Column SUBCATEGORIAS does not exist"
**Solución**: Ejecuta el script de migración `002_AgregarCamposJerarquiaCategorias.sql`

### No se muestran las subcategorías
**Solución**: Verifica que:
1. Las categorías principales tengan `SUBCATEGORIAS = 1`
2. Las subcategorías tengan `ID_CATEGORIA_PADRE` con el ID de la categoría padre
3. Los productos tengan `IdCategoria` asignado a una subcategoría

### Productos no aparecen al seleccionar categoría principal
**Solución**: Verifica que el frontend esté actualizado con la lógica de filtrado mejorada

## 📝 Notas Adicionales

- El script de migración es **idempotente** (se puede ejecutar varias veces sin problemas)
- Las categorías de ejemplo solo se crean si no existen categorías previas
- Puedes personalizar las categorías según tu negocio
- Se recomienda no tener más de 3 niveles de jerarquía (categoría → subcategoría)

## 🎨 Personalización

Para agregar iconos/imágenes a las categorías:

```sql
UPDATE CATEGORIA_PRODUCTOS
SET IMAGEN = 'https://example.com/icons/bebidas.png'
WHERE Nombre = 'Bebidas'
```

O usar emojis directamente en el nombre:
```sql
UPDATE CATEGORIA_PRODUCTOS
SET Nombre = '🍕 Pizzas'
WHERE IdCategoria = 8
```

## 📧 Soporte

Si tienes problemas con la migración, revisa:
1. Los logs del backend para errores de SQL
2. La consola del navegador para errores del frontend
3. Que la base de datos tenga permisos para ALTER TABLE

---

**Fecha de actualización**: 2026-02-10  
**Versión**: 1.0.0
