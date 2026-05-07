# SimpleResto - Frontend

Sistema de gestión gastronómica multi-tenant con arquitectura moderna.

## 🚀 Tecnologías

- **React 18** - UI Library
- **TypeScript** - Type Safety
- **Vite** - Build Tool
- **Tailwind CSS** - Styling
- **React Router** - Routing
- **Zustand** - State Management
- **Axios** - HTTP Client
- **Lucide React** - Icons

## 📦 Instalación

```bash
npm install
```

## 🔧 Configuración

Crea un archivo `.env` basado en `.env.example`:

```bash
cp .env.example .env
```

Configura la URL del backend:

```env
VITE_API_URL=http://localhost:5000/api
```

## 🏃 Desarrollo

```bash
npm run dev
```

La aplicación estará disponible en `http://localhost:3000`

## 🏗️ Build

```bash
npm run build
```

## 📁 Estructura del Proyecto

```
src/
├── components/      # Componentes reutilizables
├── layouts/         # Layouts de páginas
├── pages/           # Páginas de la aplicación
├── services/        # Servicios API
├── stores/          # Estado global (Zustand)
├── lib/             # Utilidades y configuración
├── App.tsx          # Componente principal
└── main.tsx         # Entry point
```

## 🔐 Autenticación

El sistema usa JWT Bearer Token con multi-tenant (empresa/sucursal).

Credenciales de prueba:
- Usuario: `admin`
- Contraseña: `admin123`
- Empresa: `1`
- Sucursal: `1`

## 🎨 Características

- ✅ Autenticación JWT
- ✅ Multi-tenant (Empresa/Sucursal)
- ✅ Diseño responsive
- ✅ Estado persistente
- ✅ Manejo de errores
- ✅ Interceptores HTTP
- 🚧 Gestión de Mesas
- 🚧 Gestión de Comandas
- 🚧 Gestión de Productos
- 🚧 Gestión de Ventas
