# Deploy - SuperAdmin Acceso Global

Scripts para validar y asignar rol `SUPERADMIN_SISTEMA` en producción.

## Orden sugerido

1. `01_Verificar_Rol_SuperAdmin.sql`
2. `02_Verificar_Usuario_y_Roles.sql`
3. `03_Asignar_Rol_SuperAdmin.sql` (solo si falta asignación)
4. `04_Verificar_Post_Asignacion.sql`

## Notas

- Ejecutar en la base de datos de destino.
- En `02` y `03` reemplazar `admin` por el usuario real.
- Después de asignar rol, el usuario debe volver a iniciar sesión para renovar JWT.
