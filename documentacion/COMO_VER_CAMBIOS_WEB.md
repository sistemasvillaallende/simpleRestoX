# 🚀 PASOS PARA VER LOS CAMBIOS EN LA WEB

## ⚠️ Estado Actual
- ✅ Frontend corriendo (npm run dev)
- ⚠️ Backend: necesita verificación
- ❌ Base de datos: **FALTA EJECUTAR MIGRACIÓN**

## 📝 Pasos a Seguir

### OPCIÓN 1: Ejecutar Migración con SQL Server Management Studio (RECOMENDADO)

1. **Abrir SQL Server Management Studio (SSMS)**
   - Conectar al servidor: `10.0.0.23`
   - Base de datos: `simpleresto`

2. **Ejecutar script de migración**
   - Abrir archivo: `backend/SimpleResto.API/Migrations/002_AgregarCamposJerarquiaCategorias.sql`
   - Presionar F5 para ejecutar
   - Verificar que aparezcan los mensajes "✓ Columna ... agregada"

3. **[OPCIONAL] Crear datos de ejemplo**
   - Abrir archivo: `backend/SimpleResto.API/Migrations/003_ProductosEjemplo.sql`
   - Presionar F5 para ejecutar
   - Esto creará ~60 productos de ejemplo organizados en categorías

### OPCIÓN 2: Ejecutar desde Línea de Comandos

```bash
# En el directorio: backend/SimpleResto.API/Migrations

# Ejecutar migración (reemplaza PASSWORD con tu contraseña real)
sqlcmd -S 10.0.0.23 -d simpleresto -U general -P "TU_PASSWORD_AQUI" -i "002_AgregarCamposJerarquiaCategorias.sql"

# [Opcional] Crear productos ejemplo
sqlcmd -S 10.0.0.23 -d simpleresto -U general -P "TU_PASSWORD_AQUI" -i "003_ProductosEjemplo.sql"

# Verificar que funcionó
sqlcmd -S 10.0.0.23 -d simpleresto -U general -P "TU_PASSWORD_AQUI" -Q "SELECT IdCategoria, Nombre, SUBCATEGORIAS, ID_CATEGORIA_PADRE FROM CATEGORIA_PRODUCTOS WHERE IdEmpresa=1"
```

### OPCIÓN 3: Copiar y Pegar el SQL

Si no tienes sqlcmd instalado, copia el contenido del archivo `002_AgregarCamposJerarquiaCategorias.sql` y pégalo directo en cualquier herramienta de SQL que uses.

---

## 🔄 Después de la Migración

### 1. Verificar el Backend

```bash
# Navegar al backend
cd D:/Copilot/simpleRestoX/backend/SimpleResto.API

# Compilar y ejecutar
dotnet run
```

Si ya está corriendo, reinícialo para que tome los cambios.

### 2. Refrescar el Frontend

En tu navegador:
- Presiona **Ctrl + Shift + R** (o Cmd + Shift + R en Mac) para forzar recarga
- O presiona **F12** → Pestaña Network → Check "Disable cache"

### 3. Probar el Filtro Mejorado

1. Ve a **Gestión de Mesas**
2. Abre una mesa
3. Click en **"Tomar Pedido"**
4. Deberías ver:
   - ✅ Botones grandes de categorías (Bebidas, Comidas, Postres)
   - ✅ Al hacer click en "Bebidas", aparecen subcategorías (Gaseosas, Cervezas, etc.)
   - ✅ Contador de productos en cada botón
   - ✅ Colores distintos (azul para categorías, verde para subcategorías)

---

## 🔍 Verificar que Todo Funciona

### En la Base de Datos:
```sql
-- Verificar que las columnas existen
SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'CATEGORIA_PRODUCTOS'
-- Debe mostrar: SUBCATEGORIAS, ID_CATEGORIA_PADRE, ORDEN, IMAGEN

-- Ver las categorías creadas
SELECT IdCategoria, Nombre, SUBCATEGORIAS, ID_CATEGORIA_PADRE 
FROM CATEGORIA_PRODUCTOS 
WHERE IdEmpresa = 1
ORDER BY SUBCATEGORIAS DESC, ORDEN
```

### En el Backend (Logs):
Busca mensajes como:
```
📂 Consultando categorías - Empresa: 1
📂 Obtenidas X categorías
```

### En el Frontend (Console F12):
Verifica que la llamada a `/api/categorias` devuelva datos con:
- `esCategoriaPrincipal: true/false`
- `idCategoriaPadre: null o número`
- `subcategorias: [...]` (array de subcategorías)

---

## ❓ Troubleshooting

### No veo las categorías en el frontend
1. Verifica que el backend esté corriendo
2. Abre F12 → Network → Busca llamada a `/api/categorias`
3. Si da error 500, revisa los logs del backend

### Error "Invalid column name SUBCATEGORIAS"
- La migración no se ejecutó. Ejecuta el script SQL.

### Las categorías no tienen subcategorías
- Verifica que los datos tengan `SUBCATEGORIAS = 1` para principales
- Verifica que las subcategorías tengan `ID_CATEGORIA_PADRE` con el ID correcto

---

## 📧 ¿Necesitas la contraseña de la BD?

Si no tienes la contraseña, búscala en:
- `backend/SimpleResto.API/appsettings.json` (ConnectionString)
- O pregunta al administrador del sistema

---

**Una vez ejecutada la migración, los cambios serán visibles inmediatamente en la web.**
