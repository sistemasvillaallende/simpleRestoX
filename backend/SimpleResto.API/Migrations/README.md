# 🔧 Instrucciones para Ejecutar la Migración

## Problema Identificado
La tabla `MESAS` no tiene las columnas necesarias para la configuración visual de mesas (arrastrar/soltar, formas, posiciones).

## Solución
Ejecutar el script de migración que agrega las columnas faltantes.

## Pasos para Ejecutar la Migración

### Opción 1: SQL Server Management Studio (SSMS)
1. Abre SQL Server Management Studio
2. Conéctate a tu servidor de base de datos
3. Selecciona la base de datos `SimpleResto`
4. Abre el archivo `Migrations/001_AgregarColumnasMesasConfig.sql`
5. Ejecuta el script (F5)
6. Verifica que veas los mensajes de confirmación

### Opción 2: Azure Data Studio
1. Abre Azure Data Studio
2. Conéctate a tu servidor
3. Selecciona la base de datos `SimpleResto`
4. Abre el archivo `Migrations/001_AgregarColumnasMesasConfig.sql`
5. Ejecuta el script
6. Verifica que veas los mensajes de confirmación

### Opción 3: Línea de comandos (sqlcmd)
```bash
sqlcmd -S localhost -d SimpleResto -E -i "Migrations/001_AgregarColumnasMesasConfig.sql"
```

## Columnas que se Agregan

- `CodigoMesa` (nvarchar(50), NULL): Código/descripción de la mesa
- `CantSillas` (int, NOT NULL, DEFAULT 4): Cantidad de sillas
- `Forma` (int, NOT NULL, DEFAULT 0): Forma de la mesa (0=Cuadrada, 1=Rectangular, 2=Redonda)
- `Posicion` (int, NOT NULL, DEFAULT 0): Posición en la grilla 10x10
- `Estado` (int, NOT NULL, DEFAULT 1): Estado de configuración (1=Activa, -1=Deshabilitada)

## Verificación Post-Migración

Ejecuta esta consulta para verificar que las columnas se agregaron correctamente:

```sql
SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    IS_NULLABLE, 
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'MESAS'
ORDER BY ORDINAL_POSITION;
```

## Después de la Migración

1. Reinicia el backend de la API (Ctrl+C y `dotnet run`)
2. Recarga el frontend en el navegador
3. Ve a la configuración de mesas
4. Deberías poder crear y arrastrar mesas sin errores

## Troubleshooting

Si ves errores:
- Verifica que la conexión a la base de datos sea correcta
- Asegúrate de tener permisos para modificar la estructura de la base de datos
- Revisa los logs del backend en la terminal donde ejecutaste `dotnet run`
