# Funcionalidad CERRAR MESA - Implementación Completa

## Resumen

Se ha implementado la funcionalidad completa para **cerrar mesa** en el sistema SimpleRestoX. Esta acción permite que una mesa ocupada pase al estado "Espera Facturación", preparándola para el proceso de cobro.

---

## Flujo de Trabajo

```
Mesa OCUPADA 
    ↓
[Cerrar Mesa] (Click derecho o botón)
    ↓
Modal de Confirmación
    ↓
Actualizar estado → ESPERA_FACTURACION (estado 2)
    ↓
Liberar mesa para facturación
    ↓
Mesa visible en módulo de facturación
```

---

## Componentes Implementados

### 1. **CerrarMesaModal.tsx** ✅ NUEVO
**Ubicación:** `frontend/simpleresto-app/src/components/mesas/CerrarMesaModal.tsx`

**Funcionalidad:**
- Modal de confirmación para cerrar mesa
- Muestra información completa de la mesa:
  - Número de mesa / descripción
  - Cantidad de comensales
  - ID de comanda
  - Nombre del mozo
  - Fecha de apertura
  - Importe total
- Advertencia sobre el cambio de estado
- Botones: Cancelar / Cerrar Mesa
- Loading state durante la operación

**Props:**
```typescript
interface CerrarMesaModalProps {
  isOpen: boolean
  onClose: () => void
  onConfirm: () => void
  mesa?: Mesa
}
```

---

### 2. **mesasService.ts** ✅ ACTUALIZADO
**Ubicación:** `frontend/simpleresto-app/src/services/mesasService.ts`

**Método agregado:**
```typescript
cerrarMesa: async (idMesa: number): Promise<{ mensaje: string }> => {
  const response = await api.patch(`/mesas/${idMesa}/estado`, {
    estado: 2 // MesaEstado.EsperaFacturacion
  })
  return response.data
}
```

**Endpoint usado:** `PATCH /api/mesas/{idMesa}/estado`

---

### 3. **MesasPage.tsx** ✅ ACTUALIZADO
**Ubicación:** `frontend/simpleresto-app/src/pages/MesasPage.tsx`

**Cambios realizados:**

#### A) Imports
```typescript
import { CerrarMesaModal } from '../components/mesas/CerrarMesaModal'
```

#### B) State Management
```typescript
const [cerrarMesaModal, setCerrarMesaModal] = useState<{
  isOpen: boolean
  mesa?: Mesa
}>({ isOpen: false })
```

#### C) Handler
```typescript
const handleCerrarMesa = async () => {
  if (!cerrarMesaModal.mesa) return

  try {
    await mesasService.cerrarMesa(cerrarMesaModal.mesa.idMesa)
    await loadMesas()
    setCerrarMesaModal({ isOpen: false })
    setSuccessModal({
      isOpen: true,
      message: `Mesa ${cerrarMesaModal.mesa.descripcionMesa || cerrarMesaModal.mesa.numeroMesa} cerrada. Lista para facturar.`
    })
  } catch (err: any) {
    console.error('Error al cerrar mesa:', err)
    alert(err.response?.data?.mensaje || 'Error al cerrar mesa')
  }
}
```

#### D) Renderizado del Modal
```typescript
{cerrarMesaModal.mesa && (
  <CerrarMesaModal
    isOpen={cerrarMesaModal.isOpen}
    onClose={() => setCerrarMesaModal({ isOpen: false })}
    onConfirm={handleCerrarMesa}
    mesa={cerrarMesaModal.mesa}
  />
)}
```

---

### 4. **MesasPlanoOperacional.tsx** ✅ ACTUALIZADO
**Ubicación:** `frontend/simpleresto-app/src/components/mesas/MesasPlanoOperacional.tsx`

**Cambios:**

#### A) Nueva prop
```typescript
interface MesasPlanoOperacionalProps {
  mesas: Mesa[]
  onMesaClick: (mesa: Mesa) => void
  onCerrarMesa?: (mesa: Mesa) => void  // ← NUEVO
}
```

#### B) Click derecho para cerrar
```typescript
const handleRightClick = (e: React.MouseEvent) => {
  e.preventDefault()
  if (mesa.idEstado === MesaEstado.Ocupada && onCerrarMesa) {
    const confirmar = window.confirm(
      `¿Cerrar mesa ${mesa.descripcionMesa || mesa.numeroMesa}?\n\nLa mesa pasará a estado "Espera Facturación".`
    )
    if (confirmar) {
      onCerrarMesa(mesa)
    }
  }
}
```

#### C) Uso en MesasPage
```typescript
<MesasPlanoOperacional 
  mesas={mesasFiltradas} 
  onMesaClick={handleMesaClick}
  onCerrarMesa={(mesa) => setCerrarMesaModal({ isOpen: true, mesa })} 
/>
```

---

### 5. **MesaCard.tsx** ✅ ACTUALIZADO
**Ubicación:** `frontend/simpleresto-app/src/components/mesas/MesaCard.tsx`

**Cambios:**

#### A) Nueva prop
```typescript
interface MesaCardProps {
  mesa: Mesa
  onClick: () => void
  onCerrarMesa?: (mesa: Mesa) => void  // ← NUEVO
}
```

#### B) Botón flotante para cerrar
```typescript
{mesa.idEstado === MesaEstado.Ocupada && onCerrarMesa && (
  <button
    onClick={handleCerrarClick}
    className="absolute -top-2 -right-2 bg-yellow-500 hover:bg-yellow-600 text-white rounded-full p-1.5 shadow-lg transition-colors z-10"
    title="Cerrar mesa"
  >
    <DollarSign size={14} />
  </button>
)}
```

#### C) Handler
```typescript
const handleCerrarClick = (e: React.MouseEvent) => {
  e.stopPropagation() // Evitar que se dispare el onClick del card
  if (onCerrarMesa) {
    onCerrarMesa(mesa)
  }
}
```

#### D) Uso en MesasPage
```typescript
<MesaCard 
  key={mesa.idMesa} 
  mesa={mesa} 
  onClick={() => handleMesaClick(mesa)}
  onCerrarMesa={(mesa) => setCerrarMesaModal({ isOpen: true, mesa })}
/>
```

---

## Backend (Ya existente)

### Endpoint utilizado
```
PATCH /api/mesas/{idMesa}/estado
```

**Request Body:**
```json
{
  "estado": 2,        // MesaEstado.EsperaFacturacion
  "idComanda": null   // Opcional
}
```

**Response:**
```json
{
  "mensaje": "Estado actualizado exitosamente"
}
```

**Controller:** `MesasController.cs`  
**Service:** `MesasProductosService.cs` → `IMesasService.ActualizarEstado()`  
**DAL:** `MesasDAL.cs` → `UpdateEstado()`

---

## Formas de Cerrar Mesa

### 1. **Vista de Plano** (Recomendado)
- **Click derecho** sobre una mesa ocupada
- Aparece confirmación nativa del navegador
- Al confirmar, abre el modal de cerrar mesa

### 2. **Vista de Tarjetas** (Grid)
- **Botón flotante** (icono de dólar amarillo) en la esquina superior derecha
- Solo visible en mesas ocupadas
- Click directo abre el modal de cerrar mesa

### 3. **Modal de Confirmación**
- Muestra toda la información de la mesa
- Advertencia sobre el cambio de estado
- Botones de Cancelar / Cerrar Mesa
- Feedback visual durante el proceso

---

## Estados de Mesa

```typescript
export enum MesaEstado {
  Libre = 0,
  Ocupada = 1,
  EsperaFacturacion = 2,  // ← Estado objetivo al cerrar
  Deshabilitada = -1,
}
```

### Flujo de Estados
```
Libre (0) → Abrir Mesa → Ocupada (1) → Cerrar Mesa → Espera Facturación (2)
                                                            ↓
                                                      [Facturar] → Libre (0)
```

---

## Validaciones y Reglas de Negocio

### ✅ Validaciones Implementadas

1. **Solo mesas ocupadas pueden cerrarse**
   - Las mesas libres no muestran la opción de cerrar
   - Las mesas deshabilitadas no permiten acciones

2. **Confirmación obligatoria**
   - Modal con información detallada
   - Usuario debe confirmar explícitamente

3. **Estado actualizado automáticamente**
   - Después de cerrar, la mesa aparece en "Espera Facturación"
   - El color cambia a amarillo
   - Aparece en el filtro "Por Facturar"

4. **Feedback al usuario**
   - Mensaje de éxito al completar
   - Manejo de errores con alertas
   - Loading state durante la operación

### 🔒 Seguridad Backend (Multi-Tenant)

```csharp
// El endpoint valida automáticamente empresa y sucursal
var idEmpresa = HttpContext.GetEmpresaId();
var idSucursal = HttpContext.GetSucursalId();

await _mesasService.ActualizarEstado(
    idMesa, 
    request.Estado, 
    request.IdComanda, 
    idEmpresa,    // ← Filtro multi-tenant
    idSucursal    // ← Filtro multi-tenant
);
```

---

## Integración con Otros Módulos

### 📊 Módulo de Facturación (Futuro)
- Las mesas en "Espera Facturación" estarán disponibles
- Endpoint: `GET /api/mesas/espera-facturacion`
- Filtro: `filtroEstado === 'por-facturar'`

### 📝 Módulo de Comandas
- La comanda queda vinculada a la mesa
- Al facturar, se cierra la comanda
- La mesa vuelve a estado "Libre"

---

## Testing Manual

### Pasos para probar:

1. **Abrir mesa**
   - Click en mesa libre
   - Ingresar cantidad de comensales
   - Confirmar apertura

2. **Cerrar mesa - Plano**
   - Click derecho sobre mesa ocupada
   - Confirmar en el diálogo nativo
   - Confirmar en el modal
   - Verificar que pasa a amarillo

3. **Cerrar mesa - Tarjeta**
   - Click en el botón amarillo con icono $
   - Confirmar en el modal
   - Verificar cambio de estado

4. **Verificar filtros**
   - Click en "Por Facturar"
   - Ver las mesas cerradas
   - Verificar estadísticas actualizadas

---

## Mejoras Futuras

### 🎯 Sugerencias de Mejora

1. **Historial de mesas**
   - Registrar fecha/hora de cierre
   - Mostrar tiempo de ocupación

2. **Prevención de cierres accidentales**
   - Validar que la comanda tenga productos
   - Advertir si hay productos pendientes

3. **Permisos por rol**
   - Solo mozos y cajeros pueden cerrar
   - Administradores pueden reabrir

4. **Notificaciones**
   - Toast en lugar de alert() para errores
   - Animación al cambiar de estado

5. **Estadísticas**
   - Tiempo promedio de ocupación
   - Mesas más utilizadas
   - Rotación de mesas por día

---

## Archivos Modificados

✅ **Creados:**
- `frontend/simpleresto-app/src/components/mesas/CerrarMesaModal.tsx`

✅ **Modificados:**
- `frontend/simpleresto-app/src/services/mesasService.ts`
- `frontend/simpleresto-app/src/pages/MesasPage.tsx`
- `frontend/simpleresto-app/src/components/mesas/MesasPlanoOperacional.tsx`
- `frontend/simpleresto-app/src/components/mesas/MesaCard.tsx`

✅ **Backend (sin cambios):**
- Ya existían los endpoints necesarios
- `backend/SimpleResto.API/Controllers/MesasController.cs`
- `backend/SimpleResto.API/Services/MesasProductosService.cs`

---

## Conclusión

La funcionalidad de **cerrar mesa** está completamente implementada y lista para usar. Se integra perfectamente con el flujo existente de gestión de mesas, respetando la arquitectura multi-tenant y proporcionando una excelente experiencia de usuario.

**Próximo paso sugerido:** Implementar el módulo de facturación que consumirá las mesas en estado "Espera Facturación".
