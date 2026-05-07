# Login Multi-Tenant - Guía de Prueba

## ✅ Implementación Completada

### Backend (ASP.NET Core 8.0)
- ✅ `POST /api/auth/login-initial` - Validar credenciales
- ✅ `POST /api/auth/login-complete` - Completar login con tenant
- ✅ UsuariosEmpresaSucursalDAL implementado
- ✅ AuthService con métodos ValidateCredentials y GenerateToken
- ✅ JWT con claims: IdUsuario, IdEmpresa, IdSucursal
- ✅ Backend corriendo en http://localhost:5000

### Frontend (React + TypeScript + Vite)
- ✅ LoginPage refactorizado para 2 pasos
- ✅ authService con loginInitial y loginComplete
- ✅ Auto-login si usuario tiene 1 sola empresa/sucursal
- ✅ Frontend corriendo en http://localhost:3000

### Base de Datos
- ✅ Tabla SUCURSALES creada (2 sucursales)
- ✅ Tabla USUARIOS_X_EMPRESA_SUCURSAL creada
- ✅ 33 relaciones migradas desde USUARIOS
- ✅ Usuario 'admin' asignado a 2 sucursales
- ✅ 13 usuarios adicionales con 1 sucursal cada uno

---

## 🧪 Casos de Prueba

### Caso 1: Usuario con Múltiples Sucursales (admin)
**Credenciales:**
- Usuario: `admin`
- Password: `admin` (hash MD5: 21232f297a57a5a743894a0e4a801fc3)

**Flujo Esperado:**
1. Ingresar usuario: `admin` y contraseña: `admin`
2. Click en "Continuar"
3. Ver mensaje: "Bienvenido, admin GONZALEZ"
4. Seleccionar empresa: "Bodegon Mendoza"
5. Seleccionar sucursal: "Sucursal Principal" o "Sucursal Norte"
6. Click en "Ingresar"
7. Redirección a Dashboard

**Notas:**
- Las contraseñas están hasheadas con MD5 en la base de datos
- Si `admin` no funciona, probar con el username en mayúsculas

---

### Caso 2: Usuario con 1 Sucursal (auto-login)
**Credenciales de Prueba:**
- Usuario: `AGUSTIN` / Password: `agustin` (hash: b264a778290f10772efc95d93562a8c5)
- Usuario: `DEBORA` / Password: `debora` (hash: 8cd76b2615a3c5f364cbbc0e78852efe)

**Flujo Esperado:**
1. Ingresar usuario y contraseña
2. Click en "Continuar"
3. ⚡ Auto-login directo (sin pantalla de selección)
4. Redirección inmediata a Dashboard

**Notas:**
- Probar con username en minúsculas como password (ej: usuario=AGUSTIN, pass=agustin)
- Si no funciona, puede que las passwords sean diferentes

---

### Caso 3: Credenciales Inválidas
**Credenciales:**
- Usuario: `invalid_user`
- Password: `wrong_password`

**Flujo Esperado:**
1. Ingresar credenciales incorrectas
2. Click en "Continuar"
3. Ver mensaje de error: "Usuario o contraseña incorrectos"
4. Permanecer en pantalla de credenciales

---

### Caso 4: Botón "Volver" en Selección de Tenant
**Flujo:**
1. Ingresar como `admin`
2. Llegar a pantalla de selección de empresa/sucursal
3. Click en "Volver"
4. Regresar a pantalla de credenciales
5. Campos borrados, sin error

---

## 🔍 Verificación de JWT Token

### Endpoint de Validación
```bash
# Después de hacer login, copiar el token y ejecutar:
curl -H "Authorization: Bearer <TOKEN>" http://localhost:5000/api/auth/validate
```

### Claims Esperados en el Token
```json
{
  "IdUsuario": "1",
  "Name": "admin",
  "Role": "Administrador",
  "IdEmpresa": "1",
  "IdSucursal": "1",
  "NombreCompleto": "admin GONZALEZ",
  "NombreEmpresa": "Bodegon Mendoza"
}
```

---

## 📊 Queries SQL de Verificación

### Ver todas las asignaciones
```sql
SELECT 
    u.USUARIO,
    u.NOMBRE + ' ' + u.APELLIDO as NombreCompleto,
    COUNT(*) as CantidadAsignaciones,
    STRING_AGG(CAST(e.NOMBRE_FANTASIA + ' - ' + s.NOMBRE AS VARCHAR(MAX)), ', ') as Asignaciones
FROM USUARIOS u
INNER JOIN USUARIOS_X_EMPRESA_SUCURSAL ues ON u.ID = ues.IdUsuario
INNER JOIN EMPRESA e ON ues.IdEmpresa = e.ID
INNER JOIN SUCURSALES s ON ues.IdSucursal = s.ID
WHERE ues.Activo = 1
GROUP BY u.USUARIO, u.NOMBRE, u.APELLIDO
ORDER BY CantidadAsignaciones DESC;
```

### Ver sucursales disponibles
```sql
SELECT ID, NOMBRE, id_empresa, ACTIVO 
FROM SUCURSALES
ORDER BY id_empresa, ID;
```

### Ver datos de un usuario específico
```sql
SELECT 
    u.ID,
    u.USUARIO,
    u.NOMBRE + ' ' + u.APELLIDO as NombreCompleto,
    u.ROL,
    u.ACTIVO,
    e.NOMBRE_FANTASIA as Empresa,
    s.NOMBRE as Sucursal
FROM USUARIOS u
LEFT JOIN EMPRESA e ON u.id_empresa = e.ID
LEFT JOIN SUCURSALES s ON u.id_sucursal = s.ID
WHERE u.USUARIO = 'admin';
```

---

## 🐛 Troubleshooting

### Error: "No se encontraron empresas o sucursales asignadas"
**Causa:** Usuario no tiene registros en USUARIOS_X_EMPRESA_SUCURSAL  
**Solución:**
```sql
-- Asignar usuario a sucursal
INSERT INTO USUARIOS_X_EMPRESA_SUCURSAL (IdUsuario, IdEmpresa, IdSucursal, Activo)
VALUES (
    (SELECT ID FROM USUARIOS WHERE USUARIO = 'nombre_usuario'),
    1, -- IdEmpresa
    1, -- IdSucursal
    1  -- Activo
);
```

### Error: "Error al completar el login"
**Causa:** Usuario no tiene acceso a la empresa/sucursal seleccionada  
**Verificar:**
```sql
SELECT * FROM USUARIOS_X_EMPRESA_SUCURSAL
WHERE IdUsuario = <ID_USUARIO>
  AND IdEmpresa = <ID_EMPRESA>
  AND IdSucursal = <ID_SUCURSAL>
  AND Activo = 1;
```

### Error CORS en Frontend
**Solución:** Verificar que backend tenga configurado CORS para http://localhost:3000

### Warning: CS8605 en UsuariosEmpresaSucursalDAL
**Causa:** Conversión unboxing a valor nullable  
**Impacto:** ⚠️ Warning solamente, no afecta funcionalidad  
**Fix (opcional):**
```csharp
IdRelacion = reader["IdRelacion"] != DBNull.Value ? (int)reader["IdRelacion"] : 0,
```

---

## 📈 Próximos Pasos

1. ✅ **Implementación completada**
2. 🔄 **Testing manual** (EN PROCESO)
   - Probar login multi-sucursal
   - Probar auto-login
   - Validar JWT token
3. ⏳ **Testing automatizado**
   - Tests unitarios para AuthController
   - Tests de integración para endpoints
4. ⏳ **Mejoras UI**
   - Animaciones entre pasos
   - Loading states mejorados
   - Iconos para empresas/sucursales

---

## 📝 Notas Técnicas

### Arquitectura de Seguridad
- **Paso 1:** Validación de credenciales sin filtro de empresa (búsqueda global)
- **Paso 2:** Validación de acceso específico a tenant seleccionado
- **JWT:** Token contiene IdEmpresa e IdSucursal como claims
- **Validación:** Todos los endpoints validan que el usuario tenga acceso al tenant del token

### Auto-Login
Cuando un usuario tiene exactamente 1 empresa con 1 sucursal:
- Se omite la pantalla de selección
- Se ejecuta automáticamente loginComplete
- Experiencia de login tradicional (1 solo paso desde UI)

### Base de Datos
- `USUARIOS` mantiene id_empresa e id_sucursal (legacy, no usado en nuevo flujo)
- `USUARIOS_X_EMPRESA_SUCURSAL` es la fuente de verdad para accesos multi-tenant
- Relación many-to-many: 1 usuario puede acceder a N empresas/sucursales
