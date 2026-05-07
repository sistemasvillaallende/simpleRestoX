import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom'
import { useAuthStore } from './stores/authStore'
import LoginPage from './pages/LoginPage'
import DashboardLayout from './layouts/DashboardLayout'
import DashboardPage from './pages/DashboardPage'
import MesasPage from './pages/MesasPage'
import MesasConfigPage from './pages/MesasConfigPage'
import DiagnosticoMesasPage from './pages/DiagnosticoMesasPage'
import ComandasPage from './pages/ComandasPage'
import ProductosPage from './pages/ProductosPage'
import VentasPage from './pages/VentasPage'
import UsuariosPage from './pages/UsuariosPage'
import OrganizacionPage from './pages/OrganizacionPage'
import { canAccessPath } from './lib/permissions'

function App() {
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated)
  const user = useAuthStore((state) => state.user)
  const roleId = user?.idPerfil

  return (
    <Router>
      <Routes>
        <Route path="/login" element={!isAuthenticated ? <LoginPage /> : <Navigate to="/" />} />
        
        <Route path="/" element={isAuthenticated ? <DashboardLayout /> : <Navigate to="/login" />}>
          <Route index element={<DashboardPage />} />
          <Route path="mesas" element={canAccessPath(roleId, '/mesas') ? <MesasPage /> : <Navigate to="/" />} />
          <Route path="mesas/configuracion" element={canAccessPath(roleId, '/mesas/configuracion') ? <MesasConfigPage /> : <Navigate to="/" />} />
          <Route path="diagnostico-mesas" element={canAccessPath(roleId, '/diagnostico-mesas') ? <DiagnosticoMesasPage /> : <Navigate to="/" />} />
          <Route path="comandas" element={canAccessPath(roleId, '/comandas') ? <ComandasPage /> : <Navigate to="/" />} />
          <Route path="productos" element={canAccessPath(roleId, '/productos') ? <ProductosPage /> : <Navigate to="/" />} />
          <Route path="ventas" element={canAccessPath(roleId, '/ventas') ? <VentasPage /> : <Navigate to="/" />} />
          <Route path="usuarios" element={canAccessPath(roleId, '/usuarios') ? <UsuariosPage /> : <Navigate to="/" />} />
          <Route path="organizacion" element={canAccessPath(roleId, '/organizacion') ? <OrganizacionPage /> : <Navigate to="/" />} />
        </Route>
      </Routes>
    </Router>
  )
}

export default App
