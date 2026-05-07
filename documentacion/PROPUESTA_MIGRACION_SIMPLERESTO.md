# PROPUESTA DE MIGRACIÓN TECNOLÓGICA
## SISTEMA SIMPLERESTO - ASP.NET 4.6.1 → ASP.NET CORE + REACT

---

## RESUMEN EJECUTIVO

### Situación Actual

SimpleRestoX es un **sistema crítico de gestión gastronómica SaaS multi-tenant** desarrollado en **ASP.NET 4.6.1 WebForms**, actualmente en producción, estable y con reglas de negocio validadas durante años de operación. El sistema está diseñado para servir a **múltiples empresas/bares/restaurantes** con datos aislados por tenant.

**Arquitectura Actual:**
- **Frontend:** ASP.NET WebForms (.aspx) con postbacks servidor
- **Backend:** Arquitectura en capas (UIWeb, BLL, DAL, Entity, AFIP)
- **Base de Datos:** SQL Server con **arquitectura multi-tenant** (ID_EMPRESA, ID_SUCURSAL en todas las tablas)
- **Acceso a datos:** ADO.NET directo (SqlConnection, SqlCommand, SqlDataReader)
- **Integración:** AFIP (Facturación Electrónica), impresión local/remota
- **Modelo SaaS:** Múltiples empresas utilizan la misma instancia con aislamiento de datos

### Problemas Identificados

#### Limitaciones Tecnológicas Críticas

1. **Obsolescencia del Framework**
   - ASP.NET 4.6.1 sin soporte LTS extendido
   - WebForms descontinuado por Microsoft
   - Dependencia de IIS en Windows Server

2. **Experiencia de Usuario Degradada**
   - Postbacks completos de página (lentitud)
   - UI no responsive (incompatible con dispositivos móviles)
   - Interfaz desactualizada
   - Navegación no fluida

3. **Limitaciones Operativas**
   - Imposibilidad de migrar a la nube (Azure App Service, AWS)
   - Dificultad para escalar horizontalmente
   - Alto costo de infraestructura Windows/IIS
   - Mantenimiento costoso

4. **Riesgos de Negocio**
   - Dificultad para contratar desarrolladores WebForms
   - Pérdida de competitividad frente a soluciones modernas
   - Vulnerabilidades de seguridad en frameworks legacy
   - Imposibilidad de innovar (PWA, offline, notificaciones)

### Propuesta de Solución

**Migración conservadora y fiel** del sistema actual hacia una arquitectura web moderna, **sin modificar la lógica funcional existente**, utilizando:

- **Frontend:** React (SPA responsive y moderna)
- **Backend:** ASP.NET Core 8.0 (Web API REST)
- **Acceso a datos:** DAL personalizada con ADO.NET (sin ORM)
- **Base de datos:** SQL Server (sin cambios)

---

## 1. ANÁLISIS DEL SISTEMA ACTUAL

### 1.1 Arquitectura Técnica

#### Estructura del Proyecto

```
simpleRestoX/
├── UIWeb/                    # Capa de presentación (WebForms)
│   ├── admin/                # Módulo administrativo
│   ├── Back/                 # Módulo de gestión operativa
│   ├── Secure/               # Módulo de atención (mozos/cajeros)
│   ├── MP/                   # Integración Mercado Pago
│   ├── WSPrint/              # Web Service de impresión
│   └── Web.config
├── BLL/                      # Capa de lógica de negocio
├── DAL/                      # Capa de acceso a datos
├── Entity/                   # Entidades de dominio
├── AFIP/                     # Integración AFIP (WebService)
└── Secure/                   # Helpers de seguridad
```

#### Componentes Principales

**1. UIWeb (Presentación)**
- **48 páginas .aspx** (WebForms)
- Uso intensivo de controles server-side (GridView, UpdatePanel, AjaxToolkit)
- Lógica de presentación mezclada con lógica de negocio
- Dependencia de ViewState y postbacks

**2. BLL (Lógica de Negocio)**
- 27 clases de negocio
- Gestión de transacciones con `TransactionScope`
- Validaciones de reglas de negocio
- Orquestación de operaciones DAL

**3. DAL (Acceso a Datos)**
- 40+ clases de acceso a datos
- Uso directo de ADO.NET (SqlConnection, SqlCommand)
- Queries SQL inline y algunos stored procedures
- Clase base `DALBase` con método `GetConnection()`
- Gestión manual de transacciones

**4. AFIP (Integración)**
- Web Service AFIP (Facturación Electrónica)
- Autorización CAE (Código de Autorización Electrónica)
- Manejo de certificados digitales
- Tipos de comprobantes (A, B, C, etc.)

### 1.2 Módulos Funcionales Identificados

#### Módulo 1: Gestión de Mesas y Comandas ⭐ CRÍTICO
**Archivos clave:**
- UIWeb/Secure/Mesas.aspx
- UIWeb/Secure/Comanda.aspx
- BLL/COMANDA.cs, BLL/MESAS.cs
- DAL/COMANDA.cs, DAL/DETALLE_COMANDA.cs, DAL/MESAS.cs

**Funcionalidad:**
- Apertura/cierre de mesas
- Gestión de comandas (pedidos)
- Asignación de mozos
- Control de estados (libre, ocupada, esperando factura)
- Detalle de productos por comanda
- Cálculo de totales

**Reglas de negocio críticas:**
- Transaccionalidad al abrir comanda (actualiza estado mesa)
- Validación de mesa disponible antes de asignar
- Control de usuario/rol para operaciones
- Actualización de estados sincronizada

**Complejidad:** ALTA - Módulo central del sistema

---

#### Módulo 2: Punto de Venta y Facturación ⭐ CRÍTICO
**Archivos clave:**
- UIWeb/Secure/Facturacion_cobranza.aspx
- UIWeb/Back/Factura.aspx
- BLL/VENTAS.cs, BLL/LOTE_FACTURA.cs
- DAL/VENTAS.cs, DAL/DETALLE_VTAS.cs
- AFIP/FE_AFIP.cs

**Funcionalidad:**
- Generación de ventas desde comandas
- Facturación electrónica AFIP
- Impresión de comprobantes
- Registro de medios de pago
- Anulación de facturas

**Reglas de negocio críticas:**
- Transacción compleja: venta + cierre comanda + cambio estado mesa + pago
- Validación de caja abierta antes de facturar
- Solicitud de CAE a AFIP (sincrónico)
- Cálculo de IVA según tipo de comprobante (A, B, C)
- Registro de pagos múltiples (efectivo, tarjeta, etc.)
- Generación de código de barras para factura

**Integraciones:**
- AFIP Web Service (autorización comprobantes)
- Impresión local/remota (WSPrint)

**Complejidad:** ALTA - Proceso sensible con implicancias legales/fiscales

---

#### Módulo 3: Caja y Planillas ⭐ CRÍTICO
**Archivos clave:**
- UIWeb/Back/apertura_caja.aspx
- UIWeb/Back/caja.aspx
- UIWeb/Back/resumen_caja.aspx
- BLL/PLANILLA_CAJA.cs
- DAL/PLANILLA_CAJA.cs

**Funcionalidad:**
- Apertura de caja (turno)
- Cierre de caja
- Cálculo de ingresos/egresos
- Conciliación de medios de pago
- Resumen de caja por turno

**Reglas de negocio críticas:**
- Solo puede haber UNA caja abierta a la vez por sucursal
- Validación de caja abierta para permitir facturación
- Cálculo automático de totales por medio de pago
- Cierre de caja con conciliación (diferencias)
- Movimientos de efectivo/banco

**Complejidad:** ALTA - Control financiero crítico

---

#### Módulo 4: Productos y Categorías
**Archivos clave:**
- UIWeb/Back/Productos.aspx
- UIWeb/Back/CategoriaProductos.aspx
- BLL/PRODUCTOS.cs, BLL/CATEGORIA_PRODUCTOS.cs
- DAL/PRODUCTOS.cs, DAL/CATEGORIA_PRODUCTOS.cs

**Funcionalidad:**
- ABM de productos
- ABM de categorías
- Tags de productos
- Configuración de precios
- Control de stock básico

**Reglas de negocio:**
- Validación de código único
- Productos asociados a categorías
- Sistema de tags para filtrado

**Complejidad:** MEDIA

---

#### Módulo 5: Configuración y Administración
**Archivos clave:**
- UIWeb/admin/Empresa.aspx
- UIWeb/admin/Sucursales.aspx
- UIWeb/admin/Usuarios.aspx
- UIWeb/Back/MesasConfig.aspx
- UIWeb/Back/Medios_de_pago.aspx
- UIWeb/Back/Tipos_Movimientos.aspx

**Funcionalidad:**
- Configuración de empresa/sucursales
- Gestión de usuarios y roles
- Configuración de mesas/salones
- Medios de pago
- Plan de cuentas
- Tipos de movimientos

**Complejidad:** MEDIA

---

#### Módulo 6: Informes y Reportes
**Archivos clave:**
- UIWeb/Back/ventas.aspx
- UIWeb/Back/informeproductos.aspx
- UIWeb/Back/Informecomandas.aspx
- UIWeb/Back/Iva_ventas.aspx
- DAL/Informes.cs

**Funcionalidad:**
- Informe de ventas por período
- Informe de productos vendidos
- Informe de comandas
- Libro IVA ventas
- Estadísticas de cajeros/mozos

**Complejidad:** MEDIA

---

#### Módulo 7: Gestión de Clientes y Proveedores
**Archivos clave:**
- UIWeb/Back/Clientes.aspx
- UIWeb/Back/Proveedores.aspx
- BLL/CLIENTES.cs
- DAL/CLIENTES.cs

**Funcionalidad:**
- ABM de clientes
- ABM de proveedores
- Condiciones IVA

**Complejidad:** BAJA

---

### 1.3 Reglas de Negocio Críticas Consolidadas

#### Transacciones Complejas Identificadas

**1. Apertura de Comanda**
```csharp
// BLL/COMANDA.cs - Líneas 12-27
TransactionScope:
- INSERT COMANDA
- UPDATE MESAS (estado = ocupada, id_comanda)
```

**2. Venta y Facturación**
```csharp
// BLL/VENTAS.cs - Líneas 12-31
SqlTransaction:
- INSERT VENTAS
- INSERT DETALLE_VTAS (múltiples)
- UPDATE MESAS (estado = esperando factura)
- UPDATE COMANDA (estado = cerrada)
- Autorización AFIP (CAE)
- INSERT PAGOS_X_FACTURA (múltiples)
```

**3. Cierre de Caja**
```csharp
// BLL/PLANILLA_CAJA.cs
SqlTransaction:
- Cálculo de totales por medio de pago
- UPDATE PLANILLA_CAJA (montos, estado = cerrada)
- Conciliación (diferencias)
```

#### Cálculos Financieros Sensibles

**Cálculo de IVA**
```csharp
// UIWeb/Back/Factura.aspx.cs - Línea 97
decimal total = lstDetalle.Sum(d => d.IMPORTE * d.CANTIDAD);
decimal iva = total * 21 / 100;
decimal subTotal = total - iva;
```

**Totales de Caja**
```csharp
// DAL/PLANILLA_CAJA.cs
- EFECTIVO (suma de pagos en efectivo)
- BANCO (suma de transferencias)
- DEBITOS (suma tarjetas débito)
- CREDITOS (suma tarjetas crédito)
- INGRESOS/EGRESOS
```

#### Validaciones de Estado

1. **Validación Caja Abierta**
   - Requerida antes de permitir facturación
   - Solo puede haber una caja abierta por sucursal

2. **Control de Estado de Mesa**
   - Libre (0)
   - Ocupada (1)
   - Esperando factura (2)

3. **Control de Roles**
   - ROL 1-2: Cajero/Admin (acceso completo)
   - ROL 3: Mozo (restringido)

---

### 1.4 Integraciones Externas

#### AFIP - Facturación Electrónica
- **Tecnología:** Web Service SOAP
- **Certificados:** Manejo de .pfx/.p12
- **Operaciones:**
  - Login/autenticación
  - Solicitud CAE
  - Consulta último comprobante
  - Obtención parámetros (tipos comp., IVA, etc.)

#### Impresión
- **Local:** Impresión directa desde navegador
- **Remota:** Web Service (WSPrint.asmx)
- **Formato:** Tickets POS, facturas A4

#### Mercado Pago
- **API REST:** Integración pagos QR
- **Archivos:** UIWeb/MP/

---

### 1.5 Base de Datos

#### Tablas Principales Identificadas

**Operativas:**
- COMANDA
- DETALLE_COMANDA
- VENTAS
- DETALLE_VTAS
- MESAS
- PAGOS_X_FACTURA
- PLANILLA_CAJA

**Maestros:**
- PRODUCTOS
- CATEGORIA_PRODUCTOS
- CAMAREROS
- CLIENTES
- USUARIOS
- EMPRESA
- SUCURSALES
- SALONES
- MEDIOS_PAGO

**Control:**
- LOTE_FACTURA
- TIPOS_COMPROBANTES
- CONDICION_IVA
- TURNOS

#### Características
- **Motor:** SQL Server
- **Enfoque:** Queries SQL inline en DAL
- **Transacciones:** Manejadas desde ADO.NET
- **Sin ORM:** Acceso directo

---

## 2. ARQUITECTURA PROPUESTA

### 2.1 Visión General

```
┌─────────────────────────────────────────────────────────────┐
│                      REACT SPA                               │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  🔐 Login Multi-Tenant (Selección Empresa)           │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐   │
│  │  Mesas   │  │  Ventas  │  │  Caja    │  │  Admin   │   │
│  └──────────┘  └──────────┘  └──────────┘  └──────────┘   │
│                                                              │
│  ┌───────────────────────────────────────────────────────┐ │
│  │   React Router + Redux/Context API + Tenant Context   │ │
│  └───────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────┘
                            │ HTTP/JSON + JWT (IdEmpresa, IdSucursal)
                            ▼
┌─────────────────────────────────────────────────────────────┐
│         ASP.NET CORE 8.0 WEB API (MULTI-TENANT)             │
│  ┌──────────────────────────────────────────────────────┐  │
│  │               MIDDLEWARE TENANT                       │  │
│  │    Extrae IdEmpresa/IdSucursal del JWT Claims        │  │
│  └──────────────────────────────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────────┐  │
│  │                   CONTROLLERS                         │  │
│  │  AuthController │ MesasController │ VentasController │  │
│  │  (Pasan IdEmpresa/IdSucursal a Services)             │  │
│  └──────────────────────────────────────────────────────┘  │
│                            │                                 │
│  ┌──────────────────────────────────────────────────────┐  │
│  │                    SERVICES                           │  │
│  │  AuthService │ MesasService │ VentasService          │  │
│  │  (Validan tenant, filtran datos por empresa)         │  │
│  └──────────────────────────────────────────────────────┘  │
│                            │                                 │
│  ┌──────────────────────────────────────────────────────┐  │
│  │                 DAL (ADO.NET + TENANT)                │  │
│  │  EmpresasDAL │ MesasDAL │ VentasDAL                  │  │
│  │  Todas las queries: WHERE ID_EMPRESA=@IdEmpresa       │  │
│  │                     AND ID_SUCURSAL=@IdSucursal       │  │
│  └──────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
                   ┌────────────────────┐
                   │  SQL SERVER        │
                   │  (MULTI-TENANT)    │
                   │  Todas las tablas: │
                   │  - ID_EMPRESA      │
                   │  - ID_SUCURSAL     │
                   └────────────────────┘
```

### 2.2 Arquitectura Multi-Tenant (Multiempresa)

**🎯 CRÍTICO: SimpleResto es un SaaS multi-tenant**

#### Características del Multi-Tenancy:

1. **Tenant = Empresa/Bar/Restaurante**
   - Cada empresa tiene datos completamente aislados
   - Una instancia del sistema sirve a múltiples empresas
   - Aislamiento a nivel de base de datos: todas las tablas tienen `ID_EMPRESA` y `ID_SUCURSAL`

2. **Flujo de Autenticación Multi-Tenant:**
   ```
   1. Usuario accede al sistema
   2. Selecciona EMPRESA/BAR del dropdown
   3. Ingresa usuario y contraseña
   4. Sistema valida credenciales dentro del contexto de la empresa
   5. JWT incluye: userId + empresaId + sucursalId + rol
   6. Todas las peticiones subsiguientes incluyen empresaId/sucursalId
   ```

3. **Seguridad de Datos:**
   - **Aislamiento obligatorio:** TODAS las queries deben filtrar por `ID_EMPRESA` y `ID_SUCURSAL`
   - JWT contiene claims: `IdEmpresa`, `IdSucursal`
   - Controllers extraen estos valores del JWT
   - Services reciben empresaId/sucursalId como parámetros
   - DAL ejecuta queries con WHERE clause mandatory

4. **Ejemplo de Query Multi-Tenant:**
   ```sql
   -- ❌ PROHIBIDO (sin filtro de tenant)
   SELECT * FROM MESAS WHERE ID_MESA = @IdMesa
   
   -- ✅ CORRECTO (con filtro de tenant)
   SELECT * FROM MESAS 
   WHERE ID_MESA = @IdMesa 
     AND ID_EMPRESA = @IdEmpresa 
     AND ID_SUCURSAL = @IdSucursal
   ```

5. **Gestión de Empresas:**
   - Tabla `EMPRESA`: registro de empresas activas
   - Tabla `SUCURSALES`: cada empresa puede tener múltiples sucursales
   - Endpoint `GET /api/auth/empresas`: retorna empresas disponibles para login
   - Usuarios pueden estar asignados a una o más empresas/sucursales

### 2.3 Descripción de Capas

#### Frontend - React SPA

**Tecnologías:**
- React 18+
- React Router (navegación)
- Axios (HTTP client)
- Material-UI o Ant Design (componentes UI)
- Redux Toolkit o Context API (estado global)
- React Hook Form (formularios)
- React Query (caché de datos)

**Estructura:**
```
frontend-react/
├── src/
│   ├── components/         # Componentes reutilizables
│   │   ├── common/         # Botones, inputs, modals
│   │   ├── layout/         # Header, sidebar, footer
│   │   └── forms/          # Formularios complejos
│   ├── pages/              # Vistas principales
│   │   ├── Mesas/
│   │   ├── Ventas/
│   │   ├── Caja/
│   │   ├── Productos/
│   │   ├── Admin/
│   │   └── Informes/
│   ├── services/           # API clients
│   │   ├── api.js
│   │   ├── mesasService.js
│   │   ├── ventasService.js
│   │   └── cajaService.js
│   ├── hooks/              # Custom hooks
│   ├── context/            # Context providers
│   ├── utils/              # Helpers
│   └── App.jsx
```

**Características:**
- SPA responsive (mobile-first)
- Navegación sin recargas
- Actualizaciones en tiempo real (SignalR opcional)
- PWA (Progressive Web App) - capacidad offline
- Optimización de performance (lazy loading, code splitting)

---

#### Backend - ASP.NET Core Web API

**Estructura:**
```
SimpleRestoAPI/
├── SimpleResto.API/              # Proyecto Web API
│   ├── Controllers/
│   │   ├── MesasController.cs
│   │   ├── ComandasController.cs
│   │   ├── VentasController.cs
│   │   ├── CajaController.cs
│   │   ├── ProductosController.cs
│   │   ├── UsuariosController.cs
│   │   └── InformesController.cs
│   ├── Middleware/
│   │   ├── ErrorHandlingMiddleware.cs
│   │   └── AuthenticationMiddleware.cs
│   ├── Program.cs
│   └── appsettings.json
│
├── SimpleResto.Core/             # Lógica de negocio
│   ├── Services/
│   │   ├── MesasService.cs       # Migración desde BLL.MESAS
│   │   ├── ComandasService.cs    # Migración desde BLL.COMANDA
│   │   ├── VentasService.cs      # Migración desde BLL.VENTAS
│   │   ├── CajaService.cs        # Migración desde BLL.PLANILLA_CAJA
│   │   └── ...
│   ├── DTOs/                     # Data Transfer Objects
│   │   ├── MesaDTO.cs
│   │   ├── ComandaDTO.cs
│   │   ├── VentaDTO.cs
│   │   └── ...
│   └── Interfaces/
│       ├── IMesasService.cs
│       └── ...
│
├── SimpleResto.DAL/              # Acceso a datos (ADO.NET)
│   ├── Base/
│   │   ├── DALBase.cs            # Migración desde DAL.DALBase
│   │   └── TransactionHelper.cs
│   ├── Repositories/
│   │   ├── MesasDAL.cs           # Migración desde DAL.MESAS
│   │   ├── ComandasDAL.cs        # Migración desde DAL.COMANDA
│   │   ├── VentasDAL.cs          # Migración desde DAL.VENTAS
│   │   └── ...
│   └── Interfaces/
│       ├── IMesasDAL.cs
│       └── ...
│
├── SimpleResto.Entities/         # Entidades de dominio
│   ├── Mesa.cs
│   ├── Comanda.cs
│   ├── Venta.cs
│   ├── Producto.cs
│   └── ...
│
└── SimpleResto.Integrations/     # Integraciones externas
    ├── AFIP/
    │   ├── AFIPService.cs
    │   └── AFIPModels.cs
    ├── Print/
    │   └── PrintService.cs
    └── MercadoPago/
        └── MPService.cs
```

---

### 2.3 Principios de Migración de Código

#### Controller → API Controller

**ANTES (WebForms):**
```csharp
// UIWeb/Secure/Mesas.aspx.cs
protected void btnAbrirMesa_Click(object sender, EventArgs e)
{
    int idMesa = Convert.ToInt32(hIdMesa.Value);
    int idUsuario = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
    
    DAL.COMANDA obj = new DAL.COMANDA();
    obj.ID_MESA = idMesa;
    obj.USUARIO_APERTURA = idUsuario;
    obj.CANT_PERSONAS = Convert.ToInt32(txtCantPersonas.Text);
    
    int idComanda = BLL.COMANDA.insert(obj);
    
    Response.Redirect("Mesas.aspx");
}
```

**DESPUÉS (ASP.NET Core):**
```csharp
// SimpleResto.API/Controllers/ComandasController.cs
[HttpPost]
[Route("api/comandas")]
public async Task<ActionResult<ComandaDTO>> AbrirComanda([FromBody] AbrirComandaRequest request)
{
    try
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        var comanda = new Comanda
        {
            IdMesa = request.IdMesa,
            UsuarioApertura = int.Parse(userId),
            CantPersonas = request.CantPersonas,
            IdEmpresa = request.IdEmpresa,
            IdSucursal = request.IdSucursal
        };
        
        var result = await _comandasService.AbrirComanda(comanda);
        
        return CreatedAtAction(nameof(ObtenerComanda), 
            new { id = result.Id }, 
            result);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error al abrir comanda");
        return StatusCode(500, new { message = "Error al abrir comanda" });
    }
}
```

---

#### BLL → Service

**ANTES (BLL):**
```csharp
// BLL/COMANDA.cs
public static int insert(DAL.COMANDA obj)
{
    try
    {
        using (TransactionScope scope = new TransactionScope())
        {
            int idComanda = DAL.COMANDA.insert(obj);
            BLL.MESAS.updateEstado(obj.ID_MESA, 1, idComanda, 
                obj.ID_EMPRESA, obj.ID_SUCURSAL);
            scope.Complete();
            return idComanda;
        }
    }
    catch (Exception ex)
    {
        throw ex;
    }
}
```

**DESPUÉS (Service):**
```csharp
// SimpleResto.Core/Services/ComandasService.cs
public async Task<ComandaDTO> AbrirComanda(Comanda comanda)
{
    using var connection = _dalBase.GetConnection();
    await connection.OpenAsync();
    
    using var transaction = connection.BeginTransaction();
    
    try
    {
        // INSERT COMANDA
        var idComanda = await _comandasDAL.Insert(comanda, connection, transaction);
        
        // UPDATE MESAS
        await _mesasDAL.UpdateEstado(
            comanda.IdMesa, 
            EstadoMesa.Ocupada, 
            idComanda, 
            comanda.IdEmpresa, 
            comanda.IdSucursal, 
            connection, 
            transaction
        );
        
        await transaction.CommitAsync();
        
        // Obtener comanda completa
        var result = await _comandasDAL.GetByPk(idComanda, 
            comanda.IdEmpresa, comanda.IdSucursal);
            
        return _mapper.Map<ComandaDTO>(result);
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}
```

---

#### DAL → DAL (sin cambios conceptuales)

**ANTES (DAL actual):**
```csharp
// DAL/COMANDA.cs
public static int insert(COMANDA obj)
{
    StringBuilder SQL = new StringBuilder();
    SQL.AppendLine("INSERT INTO COMANDA");
    SQL.AppendLine("(FECHA_APERTURA,USUARIO_APERTURA,ID_MESA,ID_CLIENTE,ESTADO,CANT_PERSONAS,OBS,ID_EMPRESA, ID_SUCURSAL)");
    SQL.AppendLine("VALUES");
    SQL.AppendLine("(@FECHA_APERTURA,@USUARIO_APERTURA,@ID_MESA,@ID_CLIENTE,1,@CANT_PERSONAS,@OBS,@ID_EMPRESA, @ID_SUCURSAL)");
    SQL.AppendLine(";SELECT SCOPE_IDENTITY();");

    using (SqlConnection con = GetConnection())
    {
        SqlCommand cmd = con.CreateCommand();
        cmd.CommandType = CommandType.Text;
        cmd.CommandText = SQL.ToString();
        cmd.Parameters.AddWithValue("@FECHA_APERTURA", obj.FECHA_APERTURA);
        cmd.Parameters.AddWithValue("@USUARIO_APERTURA", obj.USUARIO_APERTURA);
        // ... resto de parámetros
        
        cmd.Connection.Open();
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
```

**DESPUÉS (DAL migrada):**
```csharp
// SimpleResto.DAL/Repositories/ComandasDAL.cs
public async Task<int> Insert(Comanda obj, SqlConnection connection, SqlTransaction transaction)
{
    var sql = @"
        INSERT INTO COMANDA 
        (FECHA_APERTURA, USUARIO_APERTURA, ID_MESA, ID_CLIENTE, 
         ESTADO, CANT_PERSONAS, OBS, ID_EMPRESA, ID_SUCURSAL)
        VALUES 
        (@FechaApertura, @UsuarioApertura, @IdMesa, @IdCliente, 
         1, @CantPersonas, @Obs, @IdEmpresa, @IdSucursal);
        SELECT CAST(SCOPE_IDENTITY() as int);";
    
    using var cmd = new SqlCommand(sql, connection, transaction);
    cmd.Parameters.AddWithValue("@FechaApertura", obj.FechaApertura);
    cmd.Parameters.AddWithValue("@UsuarioApertura", obj.UsuarioApertura);
    cmd.Parameters.AddWithValue("@IdMesa", obj.IdMesa);
    cmd.Parameters.AddWithValue("@IdCliente", obj.IdCliente);
    cmd.Parameters.AddWithValue("@CantPersonas", obj.CantPersonas);
    cmd.Parameters.AddWithValue("@Obs", obj.Obs ?? string.Empty);
    cmd.Parameters.AddWithValue("@IdEmpresa", obj.IdEmpresa);
    cmd.Parameters.AddWithValue("@IdSucursal", obj.IdSucursal);
    
    return (int)await cmd.ExecuteScalarAsync();
}
```

**CAMBIOS CLAVE:**
- Uso de `async/await`
- Transacción pasada como parámetro (control explícito)
- Nomenclatura PascalCase (.NET Core)
- Queries parametrizadas (seguridad)

---

### 2.4 Manejo de Transacciones

**Patrón de transacción replicado:**

```csharp
// SimpleResto.Core/Services/VentasService.cs
public async Task<VentaDTO> GenerarVenta(GenerarVentaRequest request)
{
    using var connection = _dalBase.GetConnection();
    await connection.OpenAsync();
    using var transaction = connection.BeginTransaction();
    
    try
    {
        // 1. INSERT VENTAS
        var venta = _mapper.Map<Venta>(request);
        var idVenta = await _ventasDAL.Insert(venta, connection, transaction);
        
        // 2. INSERT DETALLE_VTAS (múltiples)
        foreach (var detalle in request.Detalles)
        {
            detalle.IdVenta = idVenta;
            await _detalleVtasDAL.Insert(detalle, connection, transaction);
        }
        
        // 3. UPDATE MESAS (estado = esperando factura)
        await _mesasDAL.UpdateEstado(
            venta.IdMesa, 
            EstadoMesa.EsperandoFactura, 
            idVenta,
            venta.IdEmpresa,
            venta.IdSucursal,
            connection, 
            transaction
        );
        
        // 4. UPDATE COMANDA (estado = cerrada)
        await _comandasDAL.UpdateEstado(
            venta.IdComanda, 
            venta.IdCamarero, 
            EstadoComanda.Cerrada,
            venta.IdEmpresa,
            venta.IdSucursal,
            connection,
            transaction
        );
        
        // 5. Si factura AFIP, solicitar CAE
        if (request.FacturarAFIP)
        {
            var cae = await _afipService.SolicitarCAE(venta);
            await _ventasDAL.UpdateCAE(idVenta, cae, connection, transaction);
        }
        
        // 6. COMMIT
        await transaction.CommitAsync();
        
        return await ObtenerVenta(idVenta);
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}
```

---

### 2.5 API REST - Endpoints Principales

#### Mesas y Comandas

```
GET    /api/mesas                              # Listar mesas por salón
GET    /api/mesas/{id}                         # Obtener mesa
PUT    /api/mesas/{id}/estado                  # Cambiar estado

GET    /api/salones                            # Listar salones

POST   /api/comandas                           # Abrir comanda
GET    /api/comandas/{id}                      # Obtener comanda
DELETE /api/comandas/{id}                      # Cancelar comanda
PUT    /api/comandas/{id}/detalle              # Agregar productos

GET    /api/comandas/{id}/cuenta               # Ver cuenta
```

#### Ventas y Facturación

```
POST   /api/ventas                             # Crear venta desde comanda
GET    /api/ventas/{id}                        # Obtener venta
GET    /api/ventas                             # Listar ventas (filtros)
POST   /api/ventas/{id}/anular                 # Anular venta

POST   /api/ventas/{id}/facturar               # Facturar AFIP
GET    /api/ventas/{id}/comprobante            # Obtener comprobante
POST   /api/ventas/{id}/imprimir               # Imprimir ticket
```

#### Caja

```
GET    /api/caja/estado                        # Verificar si hay caja abierta
POST   /api/caja/apertura                      # Abrir caja
POST   /api/caja/cierre                        # Cerrar caja
GET    /api/caja/{idPlanilla}                  # Obtener planilla
GET    /api/caja/{idPlanilla}/resumen          # Resumen de caja
```

#### Productos

```
GET    /api/productos                          # Listar productos
GET    /api/productos/{id}                     # Obtener producto
POST   /api/productos                          # Crear producto
PUT    /api/productos/{id}                     # Actualizar producto
DELETE /api/productos/{id}                     # Eliminar producto

GET    /api/categorias                         # Listar categorías
```

#### Usuarios y Autenticación

```
POST   /api/auth/login                         # Login
POST   /api/auth/logout                        # Logout
GET    /api/auth/me                            # Usuario actual

GET    /api/usuarios                           # Listar usuarios
POST   /api/usuarios                           # Crear usuario
PUT    /api/usuarios/{id}                      # Actualizar usuario
```

#### Informes

```
GET    /api/informes/ventas                    # Informe de ventas
GET    /api/informes/productos                 # Productos vendidos
GET    /api/informes/comandas                  # Informe comandas
GET    /api/informes/iva                       # Libro IVA
GET    /api/informes/caja                      # Resumen de caja
```

---

## 3. ESTRATEGIA DE MIGRACIÓN POR FASES

### 3.1 Enfoque de Migración

**Estrategia:** Migración incremental por módulos con **CONVIVENCIA** de ambos sistemas durante el proceso.

**Principios:**
1. **Bajo riesgo:** Un módulo a la vez, con rollback posible
2. **Testing exhaustivo:** Comparación funcional Actual vs Nuevo
3. **Misma base de datos:** Ambos sistemas trabajan sobre la misma BD
4. **Sin BigBang:** Despliegue gradual en producción

### 3.2 Priorización de Módulos

| Prioridad | Módulo | Justificación |
|-----------|--------|---------------|
| 1 | Autenticación y Usuarios | Base para todo el sistema |
| 2 | Maestros (Productos, Categorías, Clientes) | Menor complejidad, valida infraestructura |
| 3 | Informes y Reportes | Solo lectura, sin riesgo transaccional |
| 4 | Configuración (Empresa, Sucursales, Mesas) | Operaciones poco frecuentes |
| 5 | **Mesas y Comandas** | **CRÍTICO** - Operación del día a día |
| 6 | **Punto de Venta (sin AFIP)** | **CRÍTICO** - Permite validar cálculos |
| 7 | **Integración AFIP** | **MÁS CRÍTICO** - Implicancia fiscal |
| 8 | **Caja y Planillas** | **CRÍTICO** - Control financiero |
| 9 | Integraciones adicionales (Mercado Pago, Print) | Opcional |

---

### 3.3 Fases Detalladas

#### FASE 0: Preparación (2 semanas)

**Actividades:**
- Configuración de entorno de desarrollo
- Setup de repositorios Git
- Configuración CI/CD (Azure DevOps / GitHub Actions)
- Instalación de herramientas (Visual Studio 2022, Node.js, SQL Server)
- Creación de base de datos de desarrollo (copia producción)
- Análisis detallado de código legacy
- Documentación de reglas de negocio

**Entregables:**
- Infraestructura lista
- Documento de arquitectura técnica
- Backlog detallado

---

#### FASE 1: Autenticación y Base (3 semanas)

**Backend:**
- Proyecto ASP.NET Core Web API inicial
- SimpleResto.DAL con DALBase migrado
- Middleware de autenticación (JWT)
- UsuariosController + UsuariosService + UsuariosDAL
- Manejo de cookies/tokens
- Control de roles

**Frontend:**
- Setup proyecto React
- Componentes de layout (Header, Sidebar, Footer)
- Página de login
- Manejo de autenticación (Context API)
- Routing básico
- Interceptor Axios

**Testing:**
- Login funcional
- Validación de roles
- Persistencia de sesión

---

#### FASE 2: Maestros (4 semanas)

**Módulos:**
- Productos
- Categorías de Productos
- Clientes
- Proveedores

**Backend:**
- Controllers + Services + DAL
- ABM completo por entidad
- Validaciones de negocio

**Frontend:**
- Listados con paginación
- Formularios de alta/modificación
- Búsqueda y filtros
- Validaciones de formularios

**Testing:**
- Comparación funcional con sistema actual
- Validación de datos insertados/modificados

---

#### FASE 3: Informes (3 semanas)

**Módulos:**
- Informe de ventas
- Informe de productos
- Informe de comandas
- Libro IVA

**Backend:**
- InformesController
- Migración de queries complejas desde DAL/Informes.cs
- Exportación a Excel/PDF (opcional)

**Frontend:**
- Filtros por fecha, turno, cajero, etc.
- Tablas con datos
- Gráficos básicos (Chart.js)

**Testing:**
- Validación de cálculos vs sistema actual
- Performance de queries

---

#### FASE 4: Configuración (3 semanas)

**Módulos:**
- Empresa/Sucursales
- Mesas/Salones
- Medios de pago
- Tipos de movimientos
- Turnos

**Backend:**
- Controllers + Services + DAL
- ABM de cada entidad

**Frontend:**
- Pantallas administrativas
- Configuración de mesas (drag & drop opcional)

**Testing:**
- Funcionalidad completa
- Validaciones de integridad

---

#### FASE 5: Mesas y Comandas ⭐ CRÍTICO (6 semanas)

**Módulo más importante del sistema**

**Backend:**
- MesasController + MesasService + MesasDAL
- ComandasController + ComandasService + ComandasDAL
- DetalleComandaDAL
- Gestión de transacciones complejas
- Control de estados (libre/ocupada/esperando)
- Validaciones de negocio

**Frontend:**
- Vista de salones y mesas
- Apertura de comanda (modal)
- Vista de comanda (agregar/quitar productos)
- Cambio de mesa
- Cierre de comanda
- Visualización de cuenta

**Testing:**
- Test de transaccionalidad
- Validación de estados
- Comparación funcional exhaustiva
- Test de carga (múltiples usuarios simultáneos)
- Test de rollback

**Criterios de aceptación:**
- 100% de funcionalidad replicada
- Sin pérdida de datos
- Performance comparable
- Aprobación de usuarios clave

---

#### FASE 6: Punto de Venta (sin AFIP) (5 semanas)

**Backend:**
- VentasController + VentasService + VentasDAL
- DetalleVtasDAL
- PagosXFacturaDAL
- Transacción compleja (venta + cierre comanda + pago)
- Cálculo de totales e IVA
- Generación de comprobantes internos

**Frontend:**
- Pantalla de facturación/cobranza
- Selección de medios de pago
- Cálculo de vuelto
- Impresión de ticket (local)
- Visualización de comprobante

**Testing:**
- Validación de cálculos (totales, IVA, descuentos)
- Integridad transaccional
- Generación correcta de comprobantes
- Test con múltiples medios de pago
- Comparación con sistema actual

**SIN AFIP en esta fase** (permite validar lógica sin riesgo fiscal)

---

#### FASE 7: Integración AFIP ⭐ CRÍTICO FISCAL (4 semanas)

**Backend:**
- AFIPService (migración desde AFIP/FE_AFIP.cs)
- Autorización de CAE
- Manejo de certificados
- Tipos de comprobantes (A, B, C)
- Anulación de facturas
- Consulta de comprobantes

**Frontend:**
- Pantalla de facturación AFIP
- Selección tipo de comprobante
- Datos del cliente (CUIT para Fact. A)
- Visualización de CAE
- Impresión con código de barras

**Testing:**
- Homologación AFIP (ambiente de prueba)
- Validación de CAE
- Comprobación de datos en AFIP
- Test de anulaciones
- Test de contingencia (AFIP caído)

**Criterios de aceptación:**
- Homologación AFIP exitosa
- Facturas generadas válidas
- Código de barras correcto
- Auditoría contable aprobada

---

#### FASE 8: Caja y Planillas ⭐ CRÍTICO FINANCIERO (5 semanas)

**Backend:**
- CajaController + CajaService + PlanillaCajaDAL
- Apertura de caja
- Cierre de caja
- Cálculo de totales por medio de pago
- Conciliación
- Validación "una caja abierta a la vez"

**Frontend:**
- Apertura de caja (turno, monto inicial)
- Resumen de caja en tiempo real
- Cierre de caja (totales calculados vs contados)
- Historial de planillas

**Testing:**
- Validación de cálculos de totales
- Conciliación con ventas
- Control de unicidad de caja abierta
- Comparación con sistema actual

---

#### FASE 9: Integraciones Adicionales (3 semanas)

**Módulos opcionales:**
- Mercado Pago (pagos QR)
- Impresión remota (Web Service)
- Google Cloud Print (si aplica)

**Testing:**
- Validación de cada integración

---

#### FASE 10: Despliegue y Estabilización (4 semanas)

**Actividades:**
- Migración completa a producción
- Capacitación usuarios finales
- Monitoreo intensivo
- Ajustes de performance
- Corrección de bugs menores
- Desactivación del sistema legacy

---

## 4. ESTIMACIÓN DE TIEMPOS

### 4.1 Desglose por Fase

| Fase | Descripción | Análisis | Backend | Frontend | Testing | Total | Buffer | **TOTAL REAL** |
|------|-------------|----------|---------|----------|---------|-------|--------|----------------|
| 0 | Preparación | 40h | 40h | 20h | - | 100h | 20h | **120h (3 sem)** |
| 1 | Autenticación | 20h | 60h | 60h | 20h | 160h | 30h | **190h (4.7 sem)** |
| 2 | Maestros | 30h | 80h | 80h | 30h | 220h | 40h | **260h (6.5 sem)** |
| 3 | Informes | 20h | 60h | 60h | 20h | 160h | 30h | **190h (4.7 sem)** |
| 4 | Configuración | 20h | 60h | 60h | 20h | 160h | 30h | **190h (4.7 sem)** |
| 5 | Mesas/Comandas ⭐ | 60h | 120h | 120h | 80h | 380h | 80h | **460h (11.5 sem)** |
| 6 | Venta (sin AFIP) ⭐ | 50h | 100h | 100h | 60h | 310h | 70h | **380h (9.5 sem)** |
| 7 | AFIP ⭐ | 40h | 80h | 60h | 60h | 240h | 60h | **300h (7.5 sem)** |
| 8 | Caja ⭐ | 50h | 100h | 100h | 60h | 310h | 70h | **380h (9.5 sem)** |
| 9 | Integraciones | 20h | 60h | 40h | 20h | 140h | 30h | **170h (4.2 sem)** |
| 10 | Despliegue | 20h | 40h | 40h | 60h | 160h | 40h | **200h (5 sem)** |
| **TOTAL** | | **370h** | **800h** | **740h** | **430h** | **2340h** | **500h** | **2840h (71 sem)** |

### 4.2 Interpretación

**Equipo sugerido:**
- 2 desarrolladores Backend .NET
- 2 desarrolladores Frontend React
- 1 QA/Tester
- 1 Líder técnico (part-time)

**Duración estimada:** 
- **Con equipo completo (5 personas):** ~14-16 meses
- **Con equipo reducido (3 personas):** ~20-24 meses

**Buffer de riesgo:** 21% adicional (conservador)

---

### 4.3 Cronograma Tentativo (Equipo de 5 personas)

```
Mes 1-2:   FASE 0, 1 (Preparación + Autenticación)
Mes 3-4:   FASE 2 (Maestros)
Mes 5-6:   FASE 3, 4 (Informes + Configuración)
Mes 7-9:   FASE 5 (Mesas y Comandas) ⭐
Mes 10-11: FASE 6 (PV sin AFIP) ⭐
Mes 12:    FASE 7 (AFIP) ⭐
Mes 13-14: FASE 8 (Caja) ⭐
Mes 15:    FASE 9 (Integraciones)
Mes 16:    FASE 10 (Despliegue final)
```

---

## 5. BENEFICIOS DE LA MIGRACIÓN

### 5.1 Beneficios Técnicos

#### Arquitectura Moderna
- **Separación Frontend/Backend:** Permite desarrollo independiente
- **API REST reutilizable:** Puede consumirse desde múltiples clientes (web, móvil)
- **SPA responsive:** Experiencia fluida en todos los dispositivos
- **Escalabilidad horizontal:** Múltiples instancias de API balanceadas

#### Tecnología Actualizada
- **.NET 8:** Soporte LTS hasta 2026, actualizaciones de seguridad
- **React 18:** Ecosystem maduro, comunidad activa
- **Cross-platform:** Linux, Docker, Kubernetes

#### Performance
- **Sin postbacks:** Navegación instantánea
- **Carga parcial de datos:** Solo lo necesario (lazy loading)
- **Caché inteligente:** React Query reduce llamadas al servidor
- **Optimización de queries:** Índices y queries optimizadas

---

### 5.2 Beneficios Operativos

#### Cloud-Ready
- **Despliegue en Azure/AWS:** App Service, EC2, contenedores
- **Reducción de costos:** Sin necesidad de Windows Server/IIS
- **Backup automatizado:** Estrategias de disaster recovery
- **Escalado elástico:** Aumenta recursos en horarios pico

#### Mantenibilidad
- **Código moderno y estructurado:** Más fácil de mantener
- **Testing automatizado:** Unit tests, integration tests
- **CI/CD:** Despliegue automatizado, menos errores humanos
- **Logs centralizados:** Application Insights, ELK Stack

#### Desarrollo
- **Atracción de talento:** Tecnologías demandadas en el mercado
- **Productividad:** Herramientas modernas, hot reload
- **Separación de responsabilidades:** Frontend/Backend independientes
- **Reutilización de componentes:** React components

---

### 5.3 Beneficios de Negocio

#### Experiencia de Usuario
- **Interfaz moderna y atractiva:** Más agradable para los usuarios
- **Responsive:** Funciona en tablets y smartphones
- **Flujo sin interrupciones:** Sin recargas de página
- **PWA:** Capacidad offline (comandas sin internet temporal)

#### Innovación Habilitada
- **App móvil nativa:** Reutilización de la API
- **Integraciones:** Fácil integración con sistemas externos
- **Dashboard en tiempo real:** SignalR para actualizaciones live
- **Notificaciones push:** Para cocina, mozos, cajeros

#### Competitividad
- **Imagen profesional:** Sistema moderno vs competencia
- **Preparado para el futuro:** Bases sólidas para innovar
- **Velocidad de adaptación:** Más fácil agregar funcionalidades

---

### 5.4 Beneficios de Seguridad

#### Actualizaciones
- **.NET 8:** Parches de seguridad regulares
- **Dependencias actualizadas:** Menos vulnerabilidades conocidas

#### Mejores Prácticas
- **Autenticación JWT:** Stateless, escalable
- **CORS configurado:** Control de origen de peticiones
- **Validación de entrada:** Data annotations, fluent validation
- **HTTPS obligatorio:** Tráfico cifrado

---

## 6. RIESGOS Y MITIGACIÓN

### 6.1 Riesgos Identificados

| Riesgo | Impacto | Probabilidad | Mitigación |
|--------|---------|--------------|------------|
| Pérdida de funcionalidad crítica | ALTO | MEDIA | Testing exhaustivo, validación con usuarios |
| Bug en cálculo fiscal (AFIP) | CRÍTICO | BAJA | Doble validación, testing en homologación |
| Performance degradada | MEDIO | MEDIA | Profiling, optimización queries, índices |
| Resistencia al cambio (usuarios) | MEDIO | ALTA | Capacitación, UI intuitiva, soporte |
| Falla en transacciones complejas | ALTO | BAJA | Transacciones explícitas, rollback, logs |
| Desborde de tiempos | MEDIO | ALTA | Buffer 21%, planificación conservadora |
| Falla en integración AFIP | CRÍTICO | BAJA | Testing en homologación, contingencia |

---

### 6.2 Plan de Contingencia

#### Durante Desarrollo
- **Rollback posible:** Sistema actual sigue funcionando
- **Validación continua:** Comparación funcional por módulo
- **Testing en paralelo:** Usuarios prueban antes de go-live

#### En Producción
- **Despliegue gradual:** Por módulo, no todo a la vez
- **Monitoreo intensivo:** Primeras 2 semanas críticas
- **Soporte 24/7:** Durante transición
- **Backup del sistema anterior:** Por 6 meses mínimo

---

## 7. RECOMENDACIONES FINALES

### 7.1 Decisiones Clave

1. **NO modificar reglas de negocio:** Replicar fielmente el comportamiento actual
2. **NO usar ORM:** Mantener ADO.NET directo para control total
3. **Migración por fases:** Reduce riesgo, permite validación incremental
4. **Testing exhaustivo:** Comparación funcional obligatoria
5. **Capacitación usuarios:** Esencial para adopción exitosa

---

### 7.2 Criterios de Éxito

✅ **Funcionalidad:** 100% de características replicadas  
✅ **Performance:** Igual o superior al sistema actual  
✅ **Estabilidad:** Sin errores críticos en producción  
✅ **Adopción:** Usuarios conformes con nuevo sistema  
✅ **Fiscal:** AFIP funcionando correctamente, facturas válidas  
✅ **Financiero:** Caja cuadrando correctamente  

---

### 7.3 Próximos Pasos

1. **Aprobación de propuesta** por dirección
2. **Asignación de presupuesto** y equipo
3. **Kick-off del proyecto** (FASE 0)
4. **Inicio de desarrollo** (FASE 1)

---

## 8. CONCLUSIÓN

La migración de SimpleRestoX desde ASP.NET 4.6.1 WebForms hacia **React + ASP.NET Core** es una inversión estratégica que:

✅ **Moderniza** la plataforma tecnológica  
✅ **Mejora** significativamente la experiencia de usuario  
✅ **Habilita** innovación futura  
✅ **Reduce** costos operativos a mediano plazo  
✅ **Prepara** el sistema para la nube  
✅ **Mantiene** la estabilidad y confiabilidad actual  

El enfoque **conservador y por fases** minimiza riesgos, mientras que la **replicación fiel de la lógica de negocio** garantiza que no se pierda la experiencia acumulada durante años de operación.

**La migración NO es un gasto, es una inversión en el futuro del sistema.**

---

## ANEXOS

### Anexo A: Stack Tecnológico Completo

**Frontend:**
- React 18+
- TypeScript 5+
- React Router 6
- Material-UI / Ant Design
- Axios
- React Query
- Redux Toolkit (opcional)
- Vite (bundler)

**Backend:**
- ASP.NET Core 8.0
- C# 12
- ADO.NET (System.Data.SqlClient)
- Serilog (logging)
- FluentValidation
- AutoMapper
- Swashbuckle (Swagger/OpenAPI)

**Base de Datos:**
- SQL Server 2019+

**DevOps:**
- Git (Azure DevOps / GitHub)
- Docker
- Azure App Service / IIS
- Azure Application Insights
- CI/CD Pipelines

---

### Anexo B: Ejemplo de Transacción Completa (Venta con AFIP)

Ver código detallado en sección 2.4.

---

### Anexo C: Mockup UX/UI

Ver archivo adjunto: `mockup-simpleresto.html`

---

**Documento elaborado:** Febrero 2026  
**Versión:** 1.0  
**Confidencialidad:** INTERNO  
