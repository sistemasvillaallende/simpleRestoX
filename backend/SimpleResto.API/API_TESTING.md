# Testing SimpleResto.API - Ejemplos HTTP

## 🔧 Requisitos
- Base de datos creada con el script `Database_Setup.sql`
- API corriendo en `https://localhost:7001`

## 📝 Usar con REST Client (VS Code Extension) o Postman

---

## 1️⃣ Obtener Lista de Empresas (Sin autenticación)

```http
GET https://localhost:7001/api/auth/empresas
Content-Type: application/json
```

**Response esperado:**
```json
[
  {
    "idEmpresa": 1,
    "nombreFantasia": "La Parrilla Feliz",
    "razonSocial": "La Parrilla Feliz S.A."
  },
  {
    "idEmpresa": 2,
    "nombreFantasia": "Sushi Express",
    "razonSocial": "Sushi Express S.R.L."
  }
]
```

---

## 2️⃣ Login Multi-Tenant

### Login Empresa 1 - La Parrilla Feliz
```http
POST https://localhost:7001/api/auth/login
Content-Type: application/json

{
  "idEmpresa": 1,
  "usuario": "admin",
  "password": "admin123"
}
```

**Response esperado:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "idUsuario": 1,
  "nombreCompleto": "Juan Pérez",
  "idEmpresa": 1,
  "nombreEmpresa": "La Parrilla Feliz",
  "idSucursal": 1,
  "nombreSucursal": "Sucursal Centro",
  "rol": 1
}
```

### Login Empresa 2 - Sushi Express
```http
POST https://localhost:7001/api/auth/login
Content-Type: application/json

{
  "idEmpresa": 2,
  "usuario": "admin",
  "password": "admin123"
}
```

---

## 3️⃣ Verificar Token (Requiere autenticación)

```http
GET https://localhost:7001/api/auth/verify
Authorization: Bearer <TU_TOKEN_AQUÍ>
```

---

## 4️⃣ Obtener Mesas de un Salón

**IMPORTANTE**: Reemplazar `<TOKEN>` con el token obtenido en el login

```http
GET https://localhost:7001/api/mesas/salon/1
Authorization: Bearer <TOKEN>
```

**Response esperado:**
```json
[
  {
    "idMesa": 1,
    "numeroMesa": "1",
    "cantidadPersonas": 4,
    "idEstado": 0,
    "nombreEstado": "Libre",
    "idComanda": null,
    "importeTotal": 0
  },
  {
    "idMesa": 2,
    "numeroMesa": "2",
    "cantidadPersonas": 4,
    "idEstado": 0,
    "nombreEstado": "Libre",
    "idComanda": null,
    "importeTotal": 0
  }
  // ... más mesas
]
```

---

## 5️⃣ Obtener Productos

```http
GET https://localhost:7001/api/productos
Authorization: Bearer <TOKEN>
```

**Response esperado:**
```json
[
  {
    "idProducto": 1,
    "codigo": "CARN001",
    "nombre": "Bife de Chorizo",
    "descripcion": "Bife de chorizo 400g",
    "nombreCategoria": "Carnes",
    "precio": 8500.00
  },
  {
    "idProducto": 2,
    "codigo": "CARN002",
    "nombre": "Asado de Tira",
    "descripcion": "Asado de tira 500g",
    "nombreCategoria": "Carnes",
    "precio": 7500.00
  }
  // ... más productos
]
```

---

## 6️⃣ Abrir Mesa (Crear Comanda)

```http
POST https://localhost:7001/api/comandas/abrir-mesa
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "idMesa": 1,
  "idCliente": 1,
  "cantidadPersonas": 4,
  "observaciones": "Cliente habitual"
}
```

**Response esperado:**
```json
{
  "idComanda": 1,
  "numeroMesa": "1",
  "fechaApertura": "2024-01-15T14:30:00",
  "nombreUsuarioApertura": "",
  "nombreCliente": null,
  "cantidadPersonas": 4,
  "observaciones": "Cliente habitual",
  "idEstado": 1,
  "importeTotal": 0.00,
  "detalles": []
}
```

---

## 7️⃣ Agregar Item a Comanda

```http
POST https://localhost:7001/api/comandas/1/items
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "idComanda": 1,
  "idProducto": 1,
  "cantidad": 2,
  "observaciones": "Término medio"
}
```

**Response esperado:**
```json
{
  "idComanda": 1,
  "numeroMesa": "1",
  "fechaApertura": "2024-01-15T14:30:00",
  "nombreUsuarioApertura": "Juan Pérez",
  "nombreCliente": "CONSUMIDOR FINAL",
  "cantidadPersonas": 4,
  "observaciones": "Cliente habitual",
  "idEstado": 1,
  "importeTotal": 17000.00,
  "detalles": [
    {
      "idDetalleComanda": 1,
      "idProducto": 1,
      "nombreProducto": "Bife de Chorizo",
      "cantidad": 2,
      "precio": 8500.00,
      "importe": 17000.00,
      "observaciones": "Término medio",
      "fechaHora": "2024-01-15T14:31:00"
    }
  ]
}
```

---

## 8️⃣ Obtener Comanda con Detalles

```http
GET https://localhost:7001/api/comandas/1
Authorization: Bearer <TOKEN>
```

---

## 🧪 Flujo Completo de Prueba

### 1. Login
```http
POST https://localhost:7001/api/auth/login
Content-Type: application/json

{
  "idEmpresa": 1,
  "usuario": "admin",
  "password": "admin123"
}
```

**Copiar el `token` del response**

---

### 2. Ver Mesas Disponibles
```http
GET https://localhost:7001/api/mesas/salon/1
Authorization: Bearer <TOKEN>
```

---

### 3. Abrir Mesa 1
```http
POST https://localhost:7001/api/comandas/abrir-mesa
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "idMesa": 1,
  "idCliente": 1,
  "cantidadPersonas": 4,
  "observaciones": "Mesa VIP"
}
```

**Obtener el `idComanda` del response (ej: 1)**

---

### 4. Ver Productos
```http
GET https://localhost:7001/api/productos
Authorization: Bearer <TOKEN>
```

---

### 5. Agregar Items a la Comanda
```http
POST https://localhost:7001/api/comandas/1/items
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "idComanda": 1,
  "idProducto": 1,
  "cantidad": 2,
  "observaciones": "Término medio"
}
```

```http
POST https://localhost:7001/api/comandas/1/items
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "idComanda": 1,
  "idProducto": 4,
  "cantidad": 2,
  "observaciones": "Con hielo"
}
```

```http
POST https://localhost:7001/api/comandas/1/items
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "idComanda": 1,
  "idProducto": 7,
  "cantidad": 1,
  "observaciones": null
}
```

---

### 6. Ver Estado de la Comanda
```http
GET https://localhost:7001/api/comandas/1
Authorization: Bearer <TOKEN>
```

---

### 7. Verificar que la Mesa ahora está Ocupada
```http
GET https://localhost:7001/api/mesas/salon/1
Authorization: Bearer <TOKEN>
```

**Verificar que la mesa 1 tiene `idEstado: 1` (Ocupada)**

---

## 🔐 Multi-Tenant Testing

### Test 1: Login con Empresa 1
```http
POST https://localhost:7001/api/auth/login
Content-Type: application/json

{
  "idEmpresa": 1,
  "usuario": "admin",
  "password": "admin123"
}
```

**Copiar TOKEN_EMPRESA_1**

### Test 2: Login con Empresa 2
```http
POST https://localhost:7001/api/auth/login
Content-Type: application/json

{
  "idEmpresa": 2,
  "usuario": "admin",
  "password": "admin123"
}
```

**Copiar TOKEN_EMPRESA_2**

### Test 3: Verificar que cada token solo ve sus datos
```http
# Empresa 1 no debe ver datos de Empresa 2
GET https://localhost:7001/api/productos
Authorization: Bearer <TOKEN_EMPRESA_1>

# Empresa 2 no debe ver datos de Empresa 1
GET https://localhost:7001/api/productos
Authorization: Bearer <TOKEN_EMPRESA_2>
```

---

## ❌ Casos de Error

### Error 401: Token inválido o faltante
```http
GET https://localhost:7001/api/productos
# SIN Authorization header
```

### Error 401: Token sin claims de tenant
```http
GET https://localhost:7001/api/productos
Authorization: Bearer token_invalido_sin_claims
```

### Error 400: Mesa no libre
```http
POST https://localhost:7001/api/comandas/abrir-mesa
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "idMesa": 1,
  "idCliente": 1,
  "cantidadPersonas": 4
}
```
**Si la mesa ya está ocupada:**
```json
{
  "error": "La mesa no está libre"
}
```

### Error 400: Producto inexistente
```http
POST https://localhost:7001/api/comandas/1/items
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "idComanda": 1,
  "idProducto": 99999,
  "cantidad": 1
}
```

---

## 📊 Swagger UI

También puedes probar la API usando Swagger:

1. Ir a: https://localhost:7001/swagger
2. Ejecutar `POST /api/auth/login`
3. Copiar el `token` del response
4. Hacer clic en el botón **Authorize** (🔓)
5. Ingresar: `Bearer <TOKEN>`
6. Ahora puedes probar todos los endpoints protegidos

---

## 🐛 Troubleshooting

### Error: "Cannot connect to SQL Server"
- Verificar que SQL Server esté corriendo
- Verificar el connection string en `appsettings.json`
- Ejecutar el script `Database_Setup.sql`

### Error: "JWT Key no configurada"
- Verificar `appsettings.json` → `Jwt:Key`
- El key debe tener al menos 32 caracteres

### Error: "CORS policy"
- Verificar `appsettings.json` → `Cors:AllowedOrigins`
- Agregar el origen de tu frontend

### Error: "Mesa no encontrada o no pertenece a esta empresa/sucursal"
- ✅ Esto es correcto: validación multi-tenant funcionando
- Verificar que estés usando el token de la empresa correcta

---

## 💡 Tips

1. **VS Code REST Client Extension**
   - Instalar: `humao.rest-client`
   - Guardar estos ejemplos en un archivo `.http`
   - Ejecutar con `Ctrl + Alt + R`

2. **Variables en REST Client**
   ```http
   @baseUrl = https://localhost:7001
   @token = eyJhbGciOiJIUzI1NiIs...

   GET {{baseUrl}}/api/productos
   Authorization: Bearer {{token}}
   ```

3. **Postman**
   - Importar estos ejemplos como Collection
   - Usar variables de entorno para `baseUrl` y `token`

4. **Logs**
   - Ver logs en la consola de la API
   - Ver logs en `backend/SimpleResto.API/logs/simpleresto-YYYYMMDD.log`
