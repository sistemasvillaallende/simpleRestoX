# RESUMEN EJECUTIVO - MIGRACIÓN SIMPLERESTO

**Proyecto:** Modernización Sistema SimpleRestoX  
**Tecnología Actual:** ASP.NET 4.6.1 WebForms  
**Tecnología Propuesta:** React + ASP.NET Core 8.0  
**Fecha:** Febrero 2026

---

## 1. SITUACIÓN ACTUAL

SimpleRestoX es un **sistema crítico de gestión gastronómica** en producción, estable y con reglas de negocio validadas. Sin embargo, presenta limitaciones tecnológicas significativas:

### Problemas Clave

❌ **Tecnología obsoleta:** ASP.NET 4.6.1 sin soporte LTS, WebForms descontinuado  
❌ **Experiencia degradada:** Interfaz no responsive, postbacks lentos  
❌ **Imposibilidad de innovar:** No puede migrar a cloud, no soporta móviles  
❌ **Riesgo operativo:** Dificultad para contratar talento, costos de infraestructura elevados  

### Arquitectura Actual

```
UIWeb (WebForms) → BLL (Lógica Negocio) → DAL (ADO.NET) → SQL Server
                  ↓
           Integraciones (AFIP, Impresión)
```

**48 páginas .aspx** | **27 clases BLL** | **40+ clases DAL** | **ADO.NET directo**

---

## 2. PROPUESTA DE SOLUCIÓN

### Migración Conservadora y Fiel

**Objetivo:** Modernizar la plataforma **SIN modificar la lógica funcional**.

### Stack Tecnológico

| Capa | Actual | Propuesto |
|------|--------|-----------|
| **Frontend** | ASP.NET WebForms | **React 18 SPA** |
| **Backend** | ASP.NET 4.6.1 | **ASP.NET Core 8.0 Web API** |
| **Acceso a Datos** | ADO.NET directo | **ADO.NET directo (sin ORM)** |
| **Base de Datos** | SQL Server | **SQL Server (sin cambios)** |

### Arquitectura Propuesta

```
React SPA (responsive, moderna)
    ↓ HTTP/JSON (REST API)
ASP.NET Core 8.0 Web API
    ├─ Controllers (endpoints)
    ├─ Services (lógica negocio - migrada desde BLL)
    ├─ DAL (ADO.NET - migrada desde DAL actual)
    └─ Integrations (AFIP, Print, MP)
    ↓
SQL Server (SIN CAMBIOS)
```

---

## 3. MÓDULOS DEL SISTEMA

### Módulos Identificados

| Módulo | Criticidad | Complejidad | Pantallas |
|--------|------------|-------------|-----------|
| 🔴 **Mesas y Comandas** | CRÍTICA | ALTA | 5 |
| 🔴 **Punto de Venta / Facturación** | CRÍTICA | ALTA | 4 |
| 🔴 **AFIP (Facturación Electrónica)** | CRÍTICA FISCAL | ALTA | 2 |
| 🔴 **Caja y Planillas** | CRÍTICA FINANCIERA | ALTA | 3 |
| 🟡 Productos y Categorías | MEDIA | MEDIA | 3 |
| 🟡 Informes y Reportes | MEDIA | MEDIA | 5 |
| 🟢 Clientes y Proveedores | BAJA | BAJA | 2 |
| 🟢 Configuración / Admin | MEDIA | MEDIA | 7 |

**Total:** 8 módulos | **48 pantallas** | **100+ funcionalidades**

### Reglas de Negocio Críticas

✅ **Transaccionalidad:** Apertura comanda → actualiza mesa (atomicidad)  
✅ **Validación de Caja:** Solo puede haber UNA caja abierta  
✅ **Facturación AFIP:** Solicitud de CAE sincrónica, validación fiscal  
✅ **Cálculos financieros:** IVA, totales, conciliación de caja  
✅ **Control de estados:** Mesas (libre/ocupada/esperando), comandas, ventas  

---

## 4. ESTRATEGIA DE MIGRACIÓN

### Enfoque: Migración Incremental por Módulos

**Principio:** Un módulo a la vez, con **convivencia** de ambos sistemas.

### Secuencia de Fases (10 fases)

| Fase | Módulo | Duración | Riesgo |
|------|--------|----------|--------|
| 0 | **Preparación** | 3 sem | BAJO |
| 1 | Autenticación y Usuarios | 4 sem | BAJO |
| 2 | Maestros (Productos, Categorías) | 6 sem | BAJO |
| 3 | Informes (solo lectura) | 5 sem | BAJO |
| 4 | Configuración | 5 sem | BAJO |
| 5 | 🔴 **Mesas y Comandas** | 11 sem | **ALTO** |
| 6 | 🔴 **PV sin AFIP** | 9 sem | **ALTO** |
| 7 | 🔴 **Integración AFIP** | 7 sem | **CRÍTICO** |
| 8 | 🔴 **Caja y Planillas** | 9 sem | **ALTO** |
| 9 | Integraciones adicionales | 4 sem | MEDIO |
| 10 | **Despliegue Final** | 5 sem | MEDIO |

**TOTAL:** ~71 semanas (~16 meses con equipo completo)

---

## 5. ESTIMACIÓN DE RECURSOS

### Equipo Sugerido

- **2 Desarrolladores Backend** (.NET Core)
- **2 Desarrolladores Frontend** (React)
- **1 QA/Tester**
- **1 Líder Técnico** (part-time)

**Total:** 5 personas

### Desglose de Horas

| Actividad | Horas | Porcentaje |
|-----------|-------|------------|
| Análisis | 370h | 13% |
| Desarrollo Backend | 800h | 28% |
| Desarrollo Frontend | 740h | 26% |
| Testing/QA | 430h | 15% |
| **Subtotal** | **2,340h** | **82%** |
| **Buffer de Riesgo (21%)** | **500h** | **18%** |
| **TOTAL** | **2,840h** | **100%** |

### Cronograma

```
Mes 1-2:   Preparación + Autenticación
Mes 3-4:   Maestros
Mes 5-6:   Informes + Configuración
Mes 7-9:   🔴 Mesas y Comandas (CRÍTICO)
Mes 10-11: 🔴 PV sin AFIP (CRÍTICO)
Mes 12:    🔴 AFIP (CRÍTICO FISCAL)
Mes 13-14: 🔴 Caja (CRÍTICO FINANCIERO)
Mes 15:    Integraciones
Mes 16:    Despliegue Final + Estabilización
```

**Duración:** 14-16 meses (equipo completo) | 20-24 meses (equipo reducido)

---

## 6. BENEFICIOS ESPERADOS

### Técnicos

✅ **Arquitectura moderna:** Separación Frontend/Backend, SPA responsive  
✅ **Tecnología actualizada:** .NET 8 LTS (soporte hasta 2026+), React 18  
✅ **Cloud-ready:** Despliegue en Azure/AWS, reducción de costos  
✅ **Performance:** Sin postbacks, navegación fluida, carga optimizada  

### Operativos

✅ **Escalabilidad:** Horizontal, elástica, múltiples instancias  
✅ **Mantenibilidad:** Código estructurado, testing automatizado  
✅ **DevOps:** CI/CD, despliegue automatizado  
✅ **Seguridad:** Actualizaciones regulares, prácticas modernas  

### Negocio

✅ **Experiencia de usuario:** UI moderna, responsive, rápida  
✅ **Innovación habilitada:** PWA offline, app móvil, integraciones  
✅ **Competitividad:** Imagen profesional, preparado para el futuro  
✅ **Talento:** Fácil contratación, tecnologías demandadas  

---

## 7. RIESGOS Y MITIGACIÓN

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| Pérdida de funcionalidad | ALTO | Testing exhaustivo, validación usuarios |
| Bug en cálculo fiscal (AFIP) | CRÍTICO | Homologación AFIP, doble validación |
| Performance degradada | MEDIO | Profiling, optimización queries |
| Resistencia al cambio | MEDIO | Capacitación, UI intuitiva |
| Desborde de tiempos | MEDIO | Buffer 21%, planificación conservadora |

### Plan de Contingencia

✅ **Rollback posible:** Sistema actual funcional durante migración  
✅ **Despliegue gradual:** Por módulo, no todo a la vez  
✅ **Backup del sistema anterior:** Por 6 meses mínimo  
✅ **Soporte 24/7:** Durante transición  

---

## 8. COSTOS ESTIMADOS

### Inversión en Desarrollo

**Opción 1: Equipo In-House**
- 2,840 horas × costo hora promedio
- + Infraestructura (dev/test)
- + Licencias (si aplica)

**Opción 2: Outsourcing**
- Cotización por proyecto completo
- Incluye garantía y mantenimiento

### Retorno de Inversión (ROI)

**Ahorros Proyectados:**
- ⬇️ Reducción costos infraestructura (IIS/Windows → Linux/Cloud)
- ⬇️ Menor mantenimiento (código moderno)
- ⬇️ Reducción de bugs (testing automatizado)
- ⬆️ Mayor productividad usuarios (UX mejorada)
- ⬆️ Capacidad de innovar (nuevas funcionalidades)

**ROI esperado:** 18-24 meses post-implementación

---

## 9. CRITERIOS DE ÉXITO

### Técnicos
✅ 100% de funcionalidades replicadas  
✅ Performance igual o superior  
✅ Sin errores críticos en producción  
✅ Cobertura de testing > 80%  

### Funcionales
✅ AFIP funcionando correctamente, facturas válidas  
✅ Caja cuadrando correctamente  
✅ Todos los reportes disponibles  
✅ Integraciones operativas  

### Adopción
✅ Usuarios capacitados  
✅ Conformidad de usuarios (encuesta > 80%)  
✅ Sin rollback al sistema anterior  

---

## 10. RECOMENDACIONES

### Decisión Clave

🎯 **La migración es una INVERSIÓN ESTRATÉGICA, no un gasto.**

El sistema actual funciona, pero está en **riesgo tecnológico creciente**. La migración propuesta:

✅ **Preserva** toda la lógica de negocio validada  
✅ **Moderniza** la plataforma tecnológica  
✅ **Habilita** innovación futura  
✅ **Reduce** riesgos operativos  
✅ **Prepara** el sistema para los próximos 10 años  

### Próximos Pasos

1. ✅ **Aprobación de propuesta** por dirección
2. 📋 **Asignación de presupuesto** y equipo
3. 🚀 **Kick-off del proyecto** (FASE 0)
4. 💻 **Inicio de desarrollo** (FASE 1)

---

## 11. MOCKUP UX/UI

Se adjunta **mockup HTML navegable** que representa la propuesta visual del nuevo sistema:

📄 **Archivo:** `mockup-simpleresto.html`

**Características del mockup:**
- ✅ Interfaz moderna y limpia
- ✅ Responsive (desktop, tablet, mobile)
- ✅ Navegación entre módulos principales
- ✅ Modales interactivos (abrir mesa, comanda, facturación)
- ✅ Visualización de estados de mesas
- ✅ Dashboard con estadísticas
- ✅ HTML/CSS/JavaScript vanilla (sin frameworks)

**Para visualizar:** Abrir el archivo en cualquier navegador moderno.

---

## 12. DOCUMENTACIÓN COMPLETA

📚 **Documento técnico detallado:** `PROPUESTA_MIGRACION_SIMPLERESTO.md`

Incluye:
- Análisis exhaustivo del sistema actual
- Arquitectura propuesta detallada
- Mapeo código actual → nuevo
- Ejemplos de transacciones complejas
- Listado completo de endpoints API
- Estrategia de migración por fases
- Estimaciones detalladas
- Stack tecnológico completo

---

## CONCLUSIÓN

La migración de SimpleRestoX hacia **React + ASP.NET Core** es técnicamente viable, financieramente justificable y estratégicamente necesaria.

**El enfoque conservador propuesto minimiza riesgos mientras maximiza beneficios.**

### La decisión NO es SI migrar, sino CUÁNDO comenzar.

**Cuanto antes se inicie, menor será el riesgo tecnológico acumulado.**

---

**Elaborado por:** Equipo de Análisis Técnico  
**Fecha:** Febrero 2026  
**Versión:** 1.0  
**Confidencialidad:** INTERNO  
