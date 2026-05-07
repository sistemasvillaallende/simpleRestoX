# Gestión de Mesas - Análisis del Sistema Legacy

## 📋 Resumen Ejecutivo

El módulo de **Gestión de Mesas** permite configurar y administrar mesas en un plano visual drag-and-drop, organizadas por salones. Es el núcleo operativo del restaurante para gestionar la ocupación y asignación de mesas.

---

## 🗂️ Estructura de Archivos Legacy

### 1. Frontend (ASP.NET WebForms)
- **`/Back/MesasConfig.aspx`** - Configuración y diseño del plano de mesas (drag-and-drop)
- **`/Secure/Mesas.aspx`** - Vista operativa para camareros/cajeros (abrir/ocupar mesas)

### 2. Capa de Negocio (BLL)
- **`BLL/MESAS.cs`** - Lógica de negocio para mesas
- **`BLL/SALONES.cs`** - Lógica de negocio para salones
- **`BLL/MESAS_CAJERO.cs`** - Operaciones de cajero

### 3. Capa de Datos (DAL)
- **`DAL/MESAS.cs`** - 670 líneas, acceso a datos con ADO.NET directo
- **`DAL/SALONES.cs`** - 183 líneas, CRUD de salones
- **`DAL/MESAS_CAJERO.cs`** - Consultas específicas para cajeros

### 4. Entidades
- **`Entity/Mesas.cs`** - Modelo simplificado

---

## 🗄️ Estructura de Base de Datos

### Tabla: **MESAS**

```sql
CREATE TABLE MESAS (
    ID_MESA INT PRIMARY KEY IDENTITY(1,1),
    NUMERO_MESA INT NOT NULL,           -- Número visible de la mesa (ej: 1, 2, 3)
    CANT_SILLAS INT NOT NULL,           -- Capacidad de personas
    FORMA INT NOT NULL,                 -- 0=Cuadrada, 1=Rectangular, 2=Redonda
    ID_SALON INT NOT NULL,              -- FK a SALONES
    POSICION INT NOT NULL,              -- Posición en la grilla 10x10 (ej: 34 = fila 3, col 4)
    ESTADO INT DEFAULT 0,               -- 0=Libre, 1=Ocupada, 2=Esperando Facturación, -1=Deshabilitada
    ID_VTA INT DEFAULT 0,               -- FK a COMANDA/VENTA cuando está ocupada
    id_empresa INT NOT NULL,            -- Multi-tenant
    id_sucursal INT NOT NULL            -- Multi-sucursal
);
```

### Tabla: **SALONES**

```sql
CREATE TABLE SALONES (
    ID INT PRIMARY KEY IDENTITY(1,1),
    NOMBRE VARCHAR(100) NOT NULL,       -- Nombre del salón (ej: "Salón Principal", "Terraza")
    ID_EMPRESA INT NOT NULL,
    ID_SUCURSAL INT NOT NULL
);
```

### Estados de Mesa
| Estado | Significado | Color Visual |
|--------|-------------|--------------|
| `0` | **Libre** | Disponible para asignar |
| `1` | **Ocupada** | Tiene comanda activa |
| `2` | **Espera Facturación** | Comanda cerrada, pendiente de cobro |
| `-1` | **Deshabilitada** | No visible en operación |

---

## 🎨 Sistema de Posicionamiento en Plano

### Grilla 10x10
El sistema usa una **tabla de 10 filas x 10 columnas** para posicionar mesas visualmente:

```javascript
// La posición se calcula como: Fila + Columna (concatenados)
// Ejemplos:
// Fila 0, Columna 0 = Posición 00
// Fila 3, Columna 4 = Posición 34
// Fila 9, Columna 9 = Posición 99

for (int fila = 0; fila < 10; fila++) {
    for (int columna = 0; columna < 10; columna++) {
        int posicion = int.Parse(fila.ToString() + columna.ToString());
        // Se crea una celda de 80px x 80px
    }
}
```

### Drag & Drop (Biblioteca Redips)
- Usa la librería **Redips Drag** para arrastrar y soltar mesas
- Cada mesa es un `<Panel>` con clase CSS `redips-drag`
- Al soltar una mesa, ejecuta AJAX `ActualizaPosicion(idMesa, posicionNueva)`

```javascript
// Script en MesasConfig.aspx
function noAnonima(num1, num2) {
    $.ajax({
        async: true,
        type: "POST",
        url: "MesasConfig.aspx/ActualizaPosicion",
        data: '{idMesa: ' + num1 + ', posicionNueva: ' + num2 + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: resultado,
        error: errores
    });
};
```

---

## 🎯 Funcionalidades Principales

### 1️⃣ Gestión de Salones (`MesasConfig.aspx`)

#### **a) Crear Salón**
```csharp
// BLL/SALONES.cs
public static int insert(string nombre, int id_empresa, int id_sucursal)
{
    return DAL.SALONES.insert(nombre, id_empresa, id_sucursal);
}

// DAL/SALONES.cs
INSERT INTO SALONES(NOMBRE, ID_EMPRESA, ID_SUCURSAL) 
VALUES (@NOMBRE, @ID_EMPRESA, @ID_SUCURSAL); 
SELECT SCOPE_IDENTITY();
```

#### **b) Editar Salón**
```csharp
public static void update(SALONES obj)
{
    UPDATE SALONES 
    SET NOMBRE = @NOMBRE 
    WHERE ID = @ID AND ID_EMPRESA = @ID_EMPRESA AND ID_SUCURSAL = @ID_SUCURSAL
}
```

#### **c) Eliminar Salón**
⚠️ **IMPORTANTE:** Al eliminar un salón, se eliminan TODAS las mesas que contiene.

```csharp
// BLL/SALONES.cs
public static void delete(int id, int id_empresa, int id_sucursal)
{
    using (TransactionScope scope = new TransactionScope())
    {
        // 1. Eliminar todas las mesas del salón
        DAL.MESAS.deleteAll(id, id_empresa, id_sucursal);
        
        // 2. Eliminar el salón
        DAL.SALONES.delete(id, id_empresa, id_sucursal);
        
        scope.Complete();
    }
}
```

---

### 2️⃣ Gestión de Mesas (`MesasConfig.aspx`)

#### **a) Agregar Mesa**
Usuario arrastra el botón `+` desde la barra lateral a una celda vacía de la grilla.

**Flujo:**
1. Usuario hace clic en el `<div class="redips-drag redips-clone orange">`
2. Lo arrastra a una celda (posición)
3. Sistema abre modal con formulario:

```html
<div id="modalAgregar">
    <input type="number" id="txtNroMesa" placeholder="Nro. de Mesa" />
    <input type="number" id="txtSillas" placeholder="Cant. de Sillas" />
    <select id="DDLForma">
        <option value="0">Cuadrada</option>
        <option value="1">Rectangular</option>
        <option value="2">Redonda</option>
    </select>
</div>
```

4. Al guardar, se valida disponibilidad:

```javascript
$('#txtNroMesa').change(function () {
    $.ajax({
        url: "MesasConfig.aspx/validaDisponibilidad",
        data: '{idMesa: ' + nroMesa + ', idSalon: ' + idSalon + '}',
        success: function(msg) {
            if (msg.d == 'NO') {
                alert('Nro de Mesa no disponible');
            }
        }
    });
});
```

5. Inserción en BD:

```csharp
protected void btnAceptarMesa_Click(object sender, EventArgs e)
{
    DAL.MESAS obj = new DAL.MESAS();
    obj.NUMERO_MESA = Convert.ToInt32(txtNroMesa.Text);
    obj.CANT_SILLAS = Convert.ToInt32(txtSillas.Text);
    obj.FORMA = DDLForma.SelectedIndex;  // 0, 1 o 2
    obj.ID_SALON = Convert.ToInt32(hIdSalon.Value);
    obj.POSICION = int.Parse(hPos.Value);  // Posición en grilla
    
    BLL.MESAS.insert(obj);
}

// DAL/MESAS.cs
INSERT INTO MESAS
(NUMERO_MESA, CANT_SILLAS, FORMA, ID_SALON, POSICION)
VALUES
(@NUMERO_MESA, @CANT_SILLAS, @FORMA, @ID_SALON, @POSICION)
```

#### **b) Editar Mesa**
Clic en icono `<span class="fa fa-edit">` de la mesa.

```javascript
function edit(id, _nroMesa, sillas, forma) {
    $('#hId').val(id);
    $('#txtNroMesa').val(_nroMesa);
    $('#txtSillas').val(sillas);
    document.getElementById("DDLForma").selectedIndex = forma;
    $('#modalAgregar').modal();
}
```

```csharp
// En btnAceptarMesa_Click, si hId.Value != string.Empty:
obj = BLL.MESAS.getByPk(int.Parse(hId.Value));
obj.CANT_SILLAS = Convert.ToInt32(txtSillas.Text);
obj.FORMA = DDLForma.SelectedIndex;
obj.NUMERO_MESA = Convert.ToInt32(txtNroMesa.Text);

BLL.MESAS.update(obj);

// DAL
UPDATE MESAS 
SET NUMERO_MESA = @NUMERO_MESA, 
    CANT_SILLAS = @CANT_SILLAS, 
    FORMA = @FORMA, 
    Estado = 0 
WHERE ID_MESA = @ID 
AND id_empresa = @id_empresa 
AND id_sucursal = @id_sucursal
```

#### **c) Mover Mesa (Drag & Drop)**
Usuario arrastra una mesa existente a otra posición.

```csharp
[WebMethod]
public static string ActualizaPosicion(string idMesa, string posicionNueva, 
                                        int id_empresa, int id_sucursal)
{
    BLL.MESAS.updatePosicion(int.Parse(idMesa), int.Parse(posicionNueva), 
                             id_empresa, id_sucursal);
    return "OK";
}

// DAL
UPDATE MESAS 
SET POSICION = @POS 
WHERE ID_MESA = @ID 
AND id_empresa = @id_empresa 
AND id_sucursal = @id_sucursal
```

#### **d) Deshabilitar Mesa**
Clic en icono `<span class="fa fa-lock">`.

```csharp
public static void Ocultar(int id, int id_empresa, int id_sucursal)
{
    UPDATE MESAS 
    SET ESTADO = -1 
    WHERE ID_MESA = @ID 
    AND id_empresa = @id_empresa 
    AND id_sucursal = @id_sucursal
}
```

#### **e) Eliminar Mesa**
Clic en icono `<span class="fa fa-remove">`.

```csharp
DELETE FROM MESAS  
WHERE ID_MESA = @ID 
AND id_empresa = @id_empresa 
AND id_sucursal = @id_sucursal
```

---

### 3️⃣ Visualización de Mesas

#### **Forma Visual**
Las mesas se renderizan con estilos según su forma:

```csharp
switch (obj.FORMA)
{
    case 0: // Cuadrada
        ocupada.Style.Add("width", "80px");
        ocupada.Style.Add("height", "75px");
        ocupada.Style.Add("background-color", "#d4edda");  // Verde
        ocupada.Style.Add("color", "#155724");
        break;
        
    case 1: // Rectangular
        ocupada.Style.Add("width", "80px");
        ocupada.Style.Add("height", "65px");
        ocupada.Style.Add("background-color", "#cce5ff");  // Azul
        ocupada.Style.Add("color", "#004085");
        break;
        
    case 2: // Redonda
        ocupada.Style.Add("width", "80px");
        ocupada.Style.Add("height", "75px");
        ocupada.Style.Add("border-radius", "50%");
        ocupada.Style.Add("background-color", "#fff3cd");  // Amarillo
        ocupada.Style.Add("color", "#856404");
        break;
}
```

#### **Tooltip Estado**
```csharp
if (obj.ESTADO == -1)
    ocupada.ToolTip = "Mesa deshabilitada.";
else 
    ocupada.ToolTip = "Mesa activa.";
```

---

## 🔄 Operaciones con Mesas en Uso

### 1. Abrir Mesa (`Mesas.aspx`)

```csharp
protected void btnAceptar_ServerClick(object sender, EventArgs e)
{
    int idMesa = Convert.ToInt32(hIdMesa.Value);
    
    // Crear comanda
    DAL.COMANDA objComanda = new DAL.COMANDA();
    objComanda.ID_MESA = idMesa;
    objComanda.CANT_PERSONAS = Convert.ToInt32(txtCantPersonas.Text);
    objComanda.ID_CLIENTE = Convert.ToInt32(DDLCliente.SelectedValue);
    objComanda.ID_USUARIO = usuarioActual.ID;
    objComanda.OBSERVACIONES = txtObs.Text;
    objComanda.FECHA = DateTime.Now;
    objComanda.ESTADO = 1;  // Abierta
    
    int idComanda = BLL.COMANDA.insert(objComanda);
    
    // Actualizar estado de mesa
    BLL.MESAS.updateEstado(idMesa, estado: 1, idVta: idComanda);
    
    Response.Redirect($"Comanda.aspx?id={idComanda}");
}

// DAL
UPDATE MESAS 
SET ESTADO = 1, ID_VTA = @ID_VTA 
WHERE ID_MESA = @ID
```

### 2. Cambio de Mesa

```csharp
public static void cambioMesa(int idComanda, int idMesaLiberar, 
                              int idMesaOcupar, int id_empresa, int id_sucursal)
{
    using (TransactionScope scope = new TransactionScope())
    {
        // 1. Liberar mesa original
        UPDATE MESAS 
        SET ESTADO = 0, ID_VTA = 0 
        WHERE ID_MESA = @idLiberar
        
        // 2. Ocupar nueva mesa
        UPDATE MESAS 
        SET ESTADO = 1, ID_VTA = @ID_VTA 
        WHERE ID_MESA = @idOcupar
        
        // 3. Actualizar comanda
        UPDATE COMANDA 
        SET ID_MESA = @idOcupar 
        WHERE ID = @ID
        
        scope.Complete();
    }
}
```

### 3. Cerrar Mesa (Facturación)

```csharp
// Cuando se factura, la mesa queda en estado "Espera Facturación"
BLL.MESAS.updateEstado(idMesa, estado: 2, idVta);

// Después del cobro, se libera:
BLL.MESAS.updateEstado(idMesa, estado: 0, idVta: 0);
```

---

## 📊 Consultas Principales

### 1. Obtener Mesas de un Salón

```csharp
public static List<MESAS> read(int idSalon, int id_empresa, int id_sucursal)
{
    SELECT * FROM MESAS 
    WHERE ID_SALON = @ID 
    AND id_empresa = @id_empresa 
    AND id_sucursal = @id_sucursal
}
```

### 2. Obtener Mesas Libres

```csharp
public static List<MESAS> readLibre(int idSalon, int id_empresa, int id_sucursal)
{
    SELECT * FROM MESAS 
    WHERE ID_SALON = @ID 
    AND (ESTADO IS NULL OR ESTADO = 0) 
    AND id_empresa = @id_empresa 
    AND id_sucursal = @id_sucursal 
    ORDER BY NUMERO_MESA
}
```

### 3. Obtener Mesas Ocupadas (Todas las Sucursales)

```csharp
public static List<MESAS> readOcupadas(int id_empresa, int id_sucursal)
{
    SELECT * FROM MESAS A
    INNER JOIN SALONES B ON A.ID_SALON = B.ID
    WHERE (ESTADO > 0)
    AND A.id_empresa = @id_empresa 
    AND A.id_sucursal = @id_sucursal
    ORDER BY NUMERO_MESA
}
```

### 4. Validar Disponibilidad de Número

```csharp
[WebMethod]
public static string validaDisponibilidad(string idMesa, string idSalon)
{
    SELECT * FROM MESAS 
    WHERE NUMERO_MESA = @ID 
    AND ID_SALON = @ID_SALON
    
    // Si existe: return "NO"
    // Si no existe: return "OK"
}
```

---

## 🎨 Interfaz de Usuario

### MesasConfig.aspx (Configuración)

**Pestañas de Salones:**
```html
<ul class="nav nav-tabs">
    <li class="active"><a>Salón Principal</a></li>
    <li><a href="MesasConfig.aspx?id=2">Terraza</a></li>
    <li class="dropdown pull-right">
        <a class="dropdown-toggle">
            <span class="fa fa-bars"></span>
        </a>
        <ul class="dropdown-menu">
            <li><a onclick="agregarSalon();">Agregar Salon</a></li>
            <li><a onclick="editSalon(1, 'Salón Principal');">Editar</a></li>
            <li><a onclick="eliminaSalon();">Eliminar</a></li>
        </ul>
    </li>
</ul>
```

**Botón Agregar Mesa:**
```html
<div class="redips-drag redips-clone orange">
    <span class="fa fa-plus-circle" style="font-size: 30px;"></span>
</div>
```

**Grilla 10x10:**
```csharp
for (int fila = 0; fila < 10; fila++)
{
    for (int col = 0; col < 10; col++)
    {
        TableCell celda = new TableCell();
        celda.Height = 80px;
        celda.Width = 80px;
        celda.BackColor = #e4e4e4;
        
        // Si hay mesa en esta posición, renderizarla
        // Si no, celda vacía
    }
}
```

### Mesas.aspx (Vista Operativa)

**Dos modos de visualización:**

1. **Modo Plano (hIdPress=1):** Igual que MesasConfig pero sin drag-and-drop
2. **Modo Lista (hIdPress=2):** GridView con todas las mesas

```html
<!-- Botones para cambiar modo -->
<li><a href="Mesas.aspx?id=1&hIdPress=1">
    <span class="fa fa-th"></span> <!-- Vista Plano -->
</a></li>
<li><a href="Mesas.aspx?id=1&hIdPress=2">
    <span class="fa fa-bars"></span> <!-- Vista Lista -->
</a></li>
```

**GridView de Mesas:**
```csharp
<asp:GridView ID="gvMesas">
    <Columns>
        <asp:BoundField DataField="NUMERO_MESA" HeaderText="MESA" />
        <asp:BoundField DataField="USUARIO" HeaderText="CAMARERO" />
        <asp:TemplateField HeaderText="ESTADO">
            <asp:Label ID="lblEstado" runat="server"></asp:Label>
        </asp:TemplateField>
        <asp:BoundField DataField="TOTAL" HeaderText="TOTAL" DataFormatString="{0:c}" />
        <asp:TemplateField>
            <span class="fa fa-hand-o-right"></span> <!-- Clic para abrir -->
        </asp:TemplateField>
    </Columns>
</asp:GridView>
```

---

## ⚠️ Reglas de Negocio Críticas

### 1. Números de Mesa Únicos por Salón
❌ No se puede tener dos mesas con el mismo número en un salón.
✅ Sí se puede tener Mesa 1 en "Salón Principal" y Mesa 1 en "Terraza".

```csharp
// Validación antes de insertar/actualizar
DAL.MESAS obj = BLL.MESAS.getByNroMesa(nroMesa, idSalon);
if (obj != null)
    throw new Exception("Número de mesa no disponible");
```

### 2. Posición Única
❌ No se puede tener dos mesas en la misma posición de la grilla.

```csharp
DAL.MESAS obj = DAL.MESAS.getByPosicion(posicion, idSalon);
if (obj != null)
    // Reemplazar o rechazar
```

### 3. Mesas Deshabilitadas
- Estado = -1: La mesa existe pero no es visible en operación.
- No se puede abrir una mesa deshabilitada.
- Sigue apareciendo en MesasConfig.aspx para poder rehabilitarla.

### 4. Eliminar Salón
⚠️ **TRANSACCIÓN CRÍTICA:** Se eliminan primero todas las mesas, luego el salón.

```csharp
using (TransactionScope scope = new TransactionScope())
{
    DAL.MESAS.deleteAll(idSalon, id_empresa, id_sucursal);
    DAL.SALONES.delete(idSalon, id_empresa, id_sucursal);
    scope.Complete();
}
```

### 5. Multi-tenant/Multi-sucursal
✅ Todos los queries incluyen filtros por `id_empresa` y `id_sucursal`.

```sql
WHERE id_empresa = @id_empresa 
AND id_sucursal = @id_sucursal
```

---

## 🔗 Integración con Otros Módulos

### 1. Módulo de Comandas
```csharp
// Al abrir mesa, se crea una COMANDA
DAL.COMANDA objComanda = new DAL.COMANDA();
objComanda.ID_MESA = idMesa;
objComanda.ID_USUARIO = idCamarero;
objComanda.FECHA = DateTime.Now;
objComanda.ESTADO = 1;  // Abierta

int idComanda = BLL.COMANDA.insert(objComanda);

// Se actualiza estado de mesa
BLL.MESAS.updateEstado(idMesa, estado: 1, idVta: idComanda);
```

### 2. Módulo de Facturación
```csharp
// Desde Mesas.aspx, clic en mesa con estado 2 (Espera Facturación)
Response.Redirect($"Facturacion_cobranza.aspx?id={idVenta}");

// Después de facturar, se libera:
BLL.MESAS.updateEstado(idMesa, estado: 0, idVta: 0);
```

### 3. Módulo de Impresión
```csharp
// En tickets se imprime el número de mesa
ticket.AddSubHeaderLine($"Mesa: {objFactura.NUMERO_MESA}");
ticket.AddHeaderLine($"SALON: {obj.NOMBRE_SALON}");
```

---

## 📱 Consideraciones para Migración a React

### 1. Reemplazar Drag & Drop
**Opción recomendada:** `react-dnd` o `@dnd-kit/core`

```tsx
import { DndContext, DragEndEvent } from '@dnd-kit/core';
import { Droppable } from '@dnd-kit/core';
import { Draggable } from '@dnd-kit/core';

function MesasPlano() {
    const handleDragEnd = (event: DragEndEvent) => {
        const { active, over } = event;
        
        // active.id = idMesa
        // over.id = posicion
        
        await mesasService.updatePosicion(active.id, over.id);
    };
    
    return (
        <DndContext onDragEnd={handleDragEnd}>
            {/* Renderizar grilla 10x10 */}
        </DndContext>
    );
}
```

### 2. API REST Endpoints Necesarios

```typescript
// Salones
GET    /api/salones?id_empresa=1&id_sucursal=1
POST   /api/salones
PUT    /api/salones/{id}
DELETE /api/salones/{id}

// Mesas
GET    /api/mesas?id_salon=1
GET    /api/mesas/{id}
POST   /api/mesas
PUT    /api/mesas/{id}
DELETE /api/mesas/{id}
PATCH  /api/mesas/{id}/posicion    { posicion: 34 }
PATCH  /api/mesas/{id}/estado      { estado: 1, id_vta: 123 }
POST   /api/mesas/{id}/ocultar
POST   /api/mesas/cambio-mesa      { idComanda, idMesaLiberar, idMesaOcupar }
GET    /api/mesas/validar-numero?numero=5&id_salon=1

// Operaciones
GET    /api/mesas/ocupadas
GET    /api/mesas/libres?id_salon=1
GET    /api/mesas/espera-facturacion
```

### 3. Componentes React Sugeridos

```
src/
  components/
    Mesas/
      MesasPlano.tsx           # Grilla drag-and-drop
      MesaItem.tsx             # Componente individual de mesa
      MesaModal.tsx            # Modal para crear/editar mesa
      SalonTabs.tsx            # Pestañas de salones
      SalonModal.tsx           # Modal para crear/editar salón
      MesasLista.tsx           # Vista en lista (grid)
      AbrirMesaModal.tsx       # Modal para abrir mesa
      MesaDetalle.tsx          # Vista de comanda de mesa
  services/
    mesasService.ts            # Llamadas API
    salonesService.ts
  types/
    Mesa.ts
    Salon.ts
```

### 4. Modelo de Datos TypeScript

```typescript
// types/Mesa.ts
export interface Mesa {
    id_mesa: number;
    numero_mesa: number;
    cant_sillas: number;
    forma: MesaForma;  // 0 | 1 | 2
    id_salon: number;
    posicion: number;
    estado: MesaEstado;  // 0 | 1 | 2 | -1
    id_vta?: number;
    id_empresa: number;
    id_sucursal: number;
}

export enum MesaForma {
    Cuadrada = 0,
    Rectangular = 1,
    Redonda = 2
}

export enum MesaEstado {
    Libre = 0,
    Ocupada = 1,
    EsperaFacturacion = 2,
    Deshabilitada = -1
}

// types/Salon.ts
export interface Salon {
    id: number;
    nombre: string;
    id_empresa: number;
    id_sucursal: number;
}
```

### 5. Servicios API

```typescript
// services/mesasService.ts
import api from './api';
import { Mesa } from '../types/Mesa';

export const mesasService = {
    // CRUD
    getAll: (idSalon: number) => 
        api.get<Mesa[]>(`/mesas?id_salon=${idSalon}`),
    
    getById: (id: number) => 
        api.get<Mesa>(`/mesas/${id}`),
    
    create: (mesa: Omit<Mesa, 'id_mesa'>) => 
        api.post<Mesa>('/mesas', mesa),
    
    update: (id: number, mesa: Partial<Mesa>) => 
        api.put<Mesa>(`/mesas/${id}`, mesa),
    
    delete: (id: number) => 
        api.delete(`/mesas/${id}`),
    
    // Operaciones especiales
    updatePosicion: (id: number, posicion: number) =>
        api.patch(`/mesas/${id}/posicion`, { posicion }),
    
    updateEstado: (id: number, estado: number, idVta?: number) =>
        api.patch(`/mesas/${id}/estado`, { estado, id_vta: idVta }),
    
    ocultar: (id: number) =>
        api.post(`/mesas/${id}/ocultar`),
    
    cambioMesa: (idComanda: number, idMesaLiberar: number, idMesaOcupar: number) =>
        api.post('/mesas/cambio-mesa', { idComanda, idMesaLiberar, idMesaOcupar }),
    
    // Consultas
    validarNumero: (numero: number, idSalon: number) =>
        api.get<{disponible: boolean}>(`/mesas/validar-numero?numero=${numero}&id_salon=${idSalon}`),
    
    getOcupadas: () =>
        api.get<Mesa[]>('/mesas/ocupadas'),
    
    getLibres: (idSalon: number) =>
        api.get<Mesa[]>(`/mesas/libres?id_salon=${idSalon}`),
    
    getEsperaFacturacion: () =>
        api.get<Mesa[]>('/mesas/espera-facturacion')
};
```

### 6. Componente MesaItem

```tsx
// components/Mesas/MesaItem.tsx
import React from 'react';
import { useDraggable } from '@dnd-kit/core';
import { Mesa, MesaForma, MesaEstado } from '../../types/Mesa';

interface MesaItemProps {
    mesa: Mesa;
    onEdit: (mesa: Mesa) => void;
    onDelete: (id: number) => void;
    onOcultar: (id: number) => void;
}

export const MesaItem: React.FC<MesaItemProps> = ({ 
    mesa, onEdit, onDelete, onOcultar 
}) => {
    const { attributes, listeners, setNodeRef, transform } = useDraggable({
        id: mesa.id_mesa,
    });

    const style = {
        transform: transform ? 
            `translate3d(${transform.x}px, ${transform.y}px, 0)` : undefined,
        width: '80px',
        height: mesa.forma === MesaForma.Rectangular ? '65px' : '75px',
        borderRadius: mesa.forma === MesaForma.Redonda ? '50%' : '0',
        backgroundColor: getBackgroundColor(mesa.forma, mesa.estado),
        color: getTextColor(mesa.forma, mesa.estado),
        display: 'flex',
        flexDirection: 'column',
        alignItems: 'center',
        justifyContent: 'center',
        cursor: 'grab',
        position: 'relative',
        opacity: mesa.estado === MesaEstado.Deshabilitada ? 0.5 : 1
    };

    return (
        <div ref={setNodeRef} style={style} {...listeners} {...attributes}>
            <div style={{ fontSize: '20px', fontWeight: 'bold' }}>
                {mesa.numero_mesa}
            </div>
            <hr style={{ width: '100%', margin: '2px 0' }} />
            <div style={{ display: 'flex', gap: '5px' }}>
                <button onClick={(e) => { e.stopPropagation(); onEdit(mesa); }}>
                    ✏️
                </button>
                <button onClick={(e) => { e.stopPropagation(); onDelete(mesa.id_mesa); }}>
                    ❌
                </button>
                <button onClick={(e) => { e.stopPropagation(); onOcultar(mesa.id_mesa); }}>
                    🔒
                </button>
            </div>
        </div>
    );
};

function getBackgroundColor(forma: MesaForma, estado: MesaEstado): string {
    if (estado === MesaEstado.Deshabilitada) return '#cccccc';
    
    switch (forma) {
        case MesaForma.Cuadrada: return '#d4edda';
        case MesaForma.Rectangular: return '#cce5ff';
        case MesaForma.Redonda: return '#fff3cd';
        default: return '#ffffff';
    }
}

function getTextColor(forma: MesaForma, estado: MesaEstado): string {
    if (estado === MesaEstado.Deshabilitada) return '#666666';
    
    switch (forma) {
        case MesaForma.Cuadrada: return '#155724';
        case MesaForma.Rectangular: return '#004085';
        case MesaForma.Redonda: return '#856404';
        default: return '#000000';
    }
}
```

### 7. Componente MesasPlano

```tsx
// components/Mesas/MesasPlano.tsx
import React, { useState, useEffect } from 'react';
import { DndContext, DragEndEvent, useDroppable } from '@dnd-kit/core';
import { MesaItem } from './MesaItem';
import { Mesa } from '../../types/Mesa';
import { mesasService } from '../../services/mesasService';

interface MesasPlanoProps {
    idSalon: number;
}

export const MesasPlano: React.FC<MesasPlanoProps> = ({ idSalon }) => {
    const [mesas, setMesas] = useState<Mesa[]>([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        loadMesas();
    }, [idSalon]);

    const loadMesas = async () => {
        try {
            const data = await mesasService.getAll(idSalon);
            setMesas(data);
        } finally {
            setLoading(false);
        }
    };

    const handleDragEnd = async (event: DragEndEvent) => {
        const { active, over } = event;
        
        if (!over) return;
        
        const idMesa = Number(active.id);
        const posicionNueva = Number(over.id);
        
        try {
            await mesasService.updatePosicion(idMesa, posicionNueva);
            await loadMesas();
        } catch (error) {
            console.error('Error al mover mesa:', error);
        }
    };

    const handleEdit = (mesa: Mesa) => {
        // Abrir modal de edición
    };

    const handleDelete = async (id: number) => {
        if (!confirm('¿Está seguro de eliminar la mesa?')) return;
        
        try {
            await mesasService.delete(id);
            await loadMesas();
        } catch (error) {
            console.error('Error al eliminar mesa:', error);
        }
    };

    const handleOcultar = async (id: number) => {
        if (!confirm('¿Está seguro de deshabilitar la mesa?')) return;
        
        try {
            await mesasService.ocultar(id);
            await loadMesas();
        } catch (error) {
            console.error('Error al ocultar mesa:', error);
        }
    };

    if (loading) return <div>Cargando...</div>;

    return (
        <DndContext onDragEnd={handleDragEnd}>
            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(10, 80px)', gap: '5px' }}>
                {Array.from({ length: 100 }, (_, i) => {
                    const fila = Math.floor(i / 10);
                    const col = i % 10;
                    const posicion = Number(`${fila}${col}`);
                    const mesa = mesas.find(m => m.posicion === posicion);
                    
                    return (
                        <Celda key={i} posicion={posicion}>
                            {mesa && (
                                <MesaItem 
                                    mesa={mesa}
                                    onEdit={handleEdit}
                                    onDelete={handleDelete}
                                    onOcultar={handleOcultar}
                                />
                            )}
                        </Celda>
                    );
                })}
            </div>
        </DndContext>
    );
};

interface CeldaProps {
    posicion: number;
    children?: React.ReactNode;
}

const Celda: React.FC<CeldaProps> = ({ posicion, children }) => {
    const { setNodeRef } = useDroppable({
        id: posicion,
    });

    return (
        <div
            ref={setNodeRef}
            style={{
                width: '80px',
                height: '80px',
                backgroundColor: '#e4e4e4',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                border: '1px solid #ccc'
            }}
        >
            {children}
        </div>
    );
};
```

---

## 🚀 Pasos de Migración Recomendados

### Fase 1: Backend API (ASP.NET Core)

**1.1 Crear Modelos**
```csharp
// Models/Mesa.cs
public class Mesa
{
    public int IdMesa { get; set; }
    public int NumeroMesa { get; set; }
    public int CantSillas { get; set; }
    public int Forma { get; set; }
    public int IdSalon { get; set; }
    public int Posicion { get; set; }
    public int Estado { get; set; }
    public int? IdVta { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
}

// Models/Salon.cs
public class Salon
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
}
```

**1.2 Crear DAL (reutilizar código legacy)**
```csharp
// Data/MesasDAL.cs
public class MesasDAL
{
    private readonly string _connectionString;
    
    public MesasDAL(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }
    
    // Copiar métodos del DAL legacy adaptados
    public List<Mesa> Read(int idSalon, int idEmpresa, int idSucursal) { }
    public Mesa GetByPk(int id) { }
    public void Insert(Mesa mesa) { }
    public void Update(Mesa mesa) { }
    public void Delete(int id, int idEmpresa, int idSucursal) { }
    // ... etc
}
```

**1.3 Crear Services**
```csharp
// Services/MesasService.cs
public class MesasService
{
    private readonly MesasDAL _mesasDAL;
    
    public MesasService(MesasDAL mesasDAL)
    {
        _mesasDAL = mesasDAL;
    }
    
    public async Task<List<Mesa>> GetMesasBySalon(int idSalon, int idEmpresa, int idSucursal)
    {
        return await Task.Run(() => _mesasDAL.Read(idSalon, idEmpresa, idSucursal));
    }
    
    // ... más métodos
}
```

**1.4 Crear Controllers**
```csharp
// Controllers/MesasController.cs
[ApiController]
[Route("api/[controller]")]
public class MesasController : ControllerBase
{
    private readonly MesasService _mesasService;
    
    [HttpGet]
    public async Task<ActionResult<List<Mesa>>> GetMesas([FromQuery] int idSalon)
    {
        var claims = GetClaimsFromToken();
        var mesas = await _mesasService.GetMesasBySalon(idSalon, claims.IdEmpresa, claims.IdSucursal);
        return Ok(mesas);
    }
    
    [HttpPost]
    public async Task<ActionResult<Mesa>> CreateMesa([FromBody] CreateMesaDto dto)
    {
        // Validar
        // Insertar
        // Retornar
    }
    
    [HttpPatch("{id}/posicion")]
    public async Task<ActionResult> UpdatePosicion(int id, [FromBody] UpdatePosicionDto dto)
    {
        var claims = GetClaimsFromToken();
        await _mesasService.UpdatePosicion(id, dto.Posicion, claims.IdEmpresa, claims.IdSucursal);
        return NoContent();
    }
    
    // ... más endpoints
}
```

### Fase 2: Frontend React

**2.1 Instalar dependencias**
```bash
npm install @dnd-kit/core @dnd-kit/sortable
npm install axios react-query
npm install @mui/material @emotion/react @emotion/styled
```

**2.2 Crear componentes (ver ejemplos arriba)**

**2.3 Integrar con backend**
```typescript
// services/api.ts
import axios from 'axios';

const api = axios.create({
    baseURL: 'http://localhost:5000/api',
    headers: {
        'Content-Type': 'application/json'
    }
});

// Interceptor para agregar JWT
api.interceptors.request.use((config) => {
    const token = localStorage.getItem('token');
    if (token) {
        config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
});

export default api;
```

### Fase 3: Testing

**3.1 Tests unitarios (backend)**
```csharp
[Fact]
public async Task GetMesas_RetornaMesasDelSalon()
{
    // Arrange
    var service = new MesasService(mockDAL);
    
    // Act
    var result = await service.GetMesasBySalon(1, 1, 1);
    
    // Assert
    Assert.NotEmpty(result);
}
```

**3.2 Tests integración (React)**
```tsx
import { render, screen } from '@testing-library/react';
import { MesasPlano } from './MesasPlano';

test('renderiza grilla 10x10', () => {
    render(<MesasPlano idSalon={1} />);
    const celdas = screen.getAllByRole('cell');
    expect(celdas).toHaveLength(100);
});
```

---

## 📝 Checklist de Migración

- [ ] **Backend API**
  - [ ] Crear modelos Mesa y Salon
  - [ ] Migrar DAL/MESAS.cs
  - [ ] Migrar DAL/SALONES.cs
  - [ ] Crear MesasController
  - [ ] Crear SalonesController
  - [ ] Implementar endpoints de validación
  - [ ] Implementar cambio de mesa con transacción

- [ ] **Frontend React**
  - [ ] Componente MesasPlano (drag-and-drop)
  - [ ] Componente MesaItem
  - [ ] Componente SalonTabs
  - [ ] Modal crear/editar mesa
  - [ ] Modal crear/editar salón
  - [ ] Modal abrir mesa
  - [ ] Vista lista de mesas
  - [ ] Integración con API

- [ ] **Testing**
  - [ ] Tests unitarios backend
  - [ ] Tests integración API
  - [ ] Tests componentes React
  - [ ] Tests E2E (Playwright/Cypress)

- [ ] **Documentación**
  - [ ] Swagger API
  - [ ] README frontend
  - [ ] Guía de usuario

---

## 🎯 Próximos Pasos

1. ✅ **Análisis completo** (HECHO)
2. ⏭️ **Crear controllers ASP.NET Core**
3. ⏭️ **Implementar componentes React**
4. ⏭️ **Testing integral**
5. ⏭️ **Deploy y pruebas de usuario**

---

## 📌 Notas Importantes

- **Conservar ADO.NET directo:** No usar ORM, mantener misma lógica de acceso a datos.
- **Multi-tenant crítico:** Todos los queries deben filtrar por empresa y sucursal.
- **Transacciones:** El cambio de mesa y eliminación de salón requieren TransactionScope.
- **Drag & Drop:** La biblioteca Redips está obsoleta, migrar a @dnd-kit/core.
- **Estados de mesa:** 0=Libre, 1=Ocupada, 2=Espera Facturación, -1=Deshabilitada.

---

**Documentación generada:** Febrero 2026  
**Sistema Legacy:** ASP.NET 4.6.1 WebForms  
**Target:** React 18 + ASP.NET Core 8.0
