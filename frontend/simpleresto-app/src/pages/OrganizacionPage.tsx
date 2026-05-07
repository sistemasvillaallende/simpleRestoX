import { useEffect, useMemo, useState } from 'react'
import { Building2, Plus, RefreshCw, Search, Shield, X } from 'lucide-react'
import { ConfirmModal } from '../components/common/ConfirmModal'
import { seguridadService } from '../services/seguridadService'
import { useAuthStore } from '../stores/authStore'
import type {
  EmpresaGestion,
  RolSistema,
  SucursalGestion,
  UpsertEmpresaRequest,
  UpsertRolSistemaRequest,
  UpsertSucursalRequest
} from '../types'

type Tab = 'empresas' | 'sucursales' | 'roles'

const empresaDefault: UpsertEmpresaRequest = {
  cuit: '',
  razonSocial: '',
  nombreFantasia: '',
  direccion: '',
  localidad: '',
  provincia: '',
  ingBrutos: '',
  inicioActividades: '',
  condicionIva: '',
  impresora: '',
  activo: true
}

const sucursalDefault: UpsertSucursalRequest = {
  idEmpresa: 0,
  nombre: '',
  direccion: '',
  localidad: '',
  provincia: '',
  telefono: '',
  cuit: '',
  activo: true
}

const rolDefault: UpsertRolSistemaRequest = {
  codigo: '',
  nombre: '',
  descripcion: '',
  esGlobal: false,
  activo: true
}

export default function OrganizacionPage() {
  const user = useAuthStore((s) => s.user)
  const [tab, setTab] = useState<Tab>('empresas')
  const [loading, setLoading] = useState(false)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const [search, setSearch] = useState('')
  const [incluirInactivos, setIncluirInactivos] = useState(false)
  const [pagina, setPagina] = useState({ empresas: 1, sucursales: 1, roles: 1 })
  const [pageSize, setPageSize] = useState(10)

  const [empresas, setEmpresas] = useState<EmpresaGestion[]>([])
  const [sucursales, setSucursales] = useState<SucursalGestion[]>([])
  const [roles, setRoles] = useState<RolSistema[]>([])

  const [empresaModal, setEmpresaModal] = useState<{ open: boolean; id?: number; data: UpsertEmpresaRequest }>({
    open: false,
    data: empresaDefault
  })
  const [sucursalModal, setSucursalModal] = useState<{ open: boolean; id?: number; data: UpsertSucursalRequest }>({
    open: false,
    data: { ...sucursalDefault, idEmpresa: user?.idEmpresa || 0 }
  })
  const [rolModal, setRolModal] = useState<{ open: boolean; id?: number; data: UpsertRolSistemaRequest }>({
    open: false,
    data: rolDefault
  })

  const [confirm, setConfirm] = useState<{ open: boolean; type: Tab; id: number; name: string }>({
    open: false,
    type: 'empresas',
    id: 0,
    name: ''
  })

  const cargar = async () => {
    setLoading(true)
    setError('')
    try {
      const [dataEmpresas, dataSucursales, dataRoles] = await Promise.all([
        seguridadService.getEmpresas(incluirInactivos),
        seguridadService.getSucursales(incluirInactivos),
        seguridadService.getRoles(incluirInactivos)
      ])
      setEmpresas(dataEmpresas)
      setSucursales(dataSucursales)
      setRoles(dataRoles)
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudo cargar organización')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    cargar()
  }, [incluirInactivos])

  const empresasFiltradas = useMemo(() => {
    const q = search.trim().toLowerCase()
    if (!q) return empresas
    return empresas.filter((e) =>
      e.cuit.toLowerCase().includes(q) ||
      e.razonSocial.toLowerCase().includes(q) ||
      e.nombreFantasia.toLowerCase().includes(q)
    )
  }, [empresas, search])

  const sucursalesFiltradas = useMemo(() => {
    const q = search.trim().toLowerCase()
    if (!q) return sucursales
    return sucursales.filter((s) =>
      (s.nombreEmpresa || '').toLowerCase().includes(q) ||
      s.nombre.toLowerCase().includes(q) ||
      (s.direccion || '').toLowerCase().includes(q) ||
      (s.telefono || '').toLowerCase().includes(q)
    )
  }, [sucursales, search])

  const rolesFiltrados = useMemo(() => {
    const q = search.trim().toLowerCase()
    if (!q) return roles
    return roles.filter((r) =>
      r.codigo.toLowerCase().includes(q) ||
      r.nombre.toLowerCase().includes(q) ||
      (r.descripcion || '').toLowerCase().includes(q)
    )
  }, [roles, search])

  const totalPaginasEmpresas = Math.max(1, Math.ceil(empresasFiltradas.length / pageSize))
  const totalPaginasSucursales = Math.max(1, Math.ceil(sucursalesFiltradas.length / pageSize))
  const totalPaginasRoles = Math.max(1, Math.ceil(rolesFiltrados.length / pageSize))

  const empresasPagina = useMemo(() => {
    const start = (pagina.empresas - 1) * pageSize
    return empresasFiltradas.slice(start, start + pageSize)
  }, [empresasFiltradas, pagina.empresas])

  const sucursalesPagina = useMemo(() => {
    const start = (pagina.sucursales - 1) * pageSize
    return sucursalesFiltradas.slice(start, start + pageSize)
  }, [sucursalesFiltradas, pagina.sucursales])

  const rolesPagina = useMemo(() => {
    const start = (pagina.roles - 1) * pageSize
    return rolesFiltrados.slice(start, start + pageSize)
  }, [rolesFiltrados, pagina.roles])

  useEffect(() => {
    setPagina({ empresas: 1, sucursales: 1, roles: 1 })
  }, [search, incluirInactivos, pageSize])

  useEffect(() => {
    if (pagina.empresas > totalPaginasEmpresas) {
      setPagina((p) => ({ ...p, empresas: totalPaginasEmpresas }))
    }
  }, [pagina.empresas, totalPaginasEmpresas])

  useEffect(() => {
    if (pagina.sucursales > totalPaginasSucursales) {
      setPagina((p) => ({ ...p, sucursales: totalPaginasSucursales }))
    }
  }, [pagina.sucursales, totalPaginasSucursales])

  useEffect(() => {
    if (pagina.roles > totalPaginasRoles) {
      setPagina((p) => ({ ...p, roles: totalPaginasRoles }))
    }
  }, [pagina.roles, totalPaginasRoles])

  const guardarEmpresa = async () => {
    if (!empresaModal.data.cuit.trim() || !empresaModal.data.razonSocial.trim() || !empresaModal.data.nombreFantasia.trim()) {
      setError('CUIT, Razón social y Nombre fantasía son obligatorios')
      return
    }
    setSaving(true)
    try {
      if (empresaModal.id) {
        await seguridadService.actualizarEmpresa(empresaModal.id, empresaModal.data)
      } else {
        await seguridadService.crearEmpresa(empresaModal.data)
      }
      setEmpresaModal({ open: false, data: empresaDefault })
      await cargar()
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudo guardar empresa')
    } finally {
      setSaving(false)
    }
  }

  const guardarSucursal = async () => {
    if (!sucursalModal.data.nombre.trim()) {
      setError('Nombre de sucursal es obligatorio')
      return
    }
    setSaving(true)
    try {
      if (sucursalModal.id) {
        await seguridadService.actualizarSucursal(sucursalModal.id, sucursalModal.data)
      } else {
        await seguridadService.crearSucursal(sucursalModal.data)
      }
      setSucursalModal({ open: false, data: { ...sucursalDefault, idEmpresa: user?.idEmpresa || 0 } })
      await cargar()
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudo guardar sucursal')
    } finally {
      setSaving(false)
    }
  }

  const guardarRol = async () => {
    if (!rolModal.data.codigo.trim() || !rolModal.data.nombre.trim()) {
      setError('Código y nombre de rol son obligatorios')
      return
    }
    setSaving(true)
    try {
      if (rolModal.id) {
        await seguridadService.actualizarRol(rolModal.id, rolModal.data)
      } else {
        await seguridadService.crearRol(rolModal.data)
      }
      setRolModal({ open: false, data: rolDefault })
      await cargar()
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudo guardar rol')
    } finally {
      setSaving(false)
    }
  }

  const confirmarBaja = async () => {
    try {
      if (confirm.type === 'empresas') await seguridadService.bajaEmpresa(confirm.id)
      if (confirm.type === 'sucursales') await seguridadService.bajaSucursal(confirm.id)
      if (confirm.type === 'roles') await seguridadService.bajaRol(confirm.id)
      setConfirm({ open: false, type: 'empresas', id: 0, name: '' })
      await cargar()
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudo desactivar')
    }
  }

  return (
    <div>
      <div className="flex flex-wrap items-center justify-between gap-3 mb-6">
        <div className="flex items-center gap-3">
          <div className="w-10 h-10 bg-indigo-100 rounded-xl flex items-center justify-center">
            <Building2 className="w-6 h-6 text-indigo-600" />
          </div>
          <div>
            <h1 className="text-2xl font-bold text-gray-900">Organización</h1>
            <p className="text-sm text-gray-500">CRUD de empresas, sucursales y roles</p>
          </div>
        </div>
        <button
          onClick={cargar}
          disabled={loading}
          className="px-3 py-2 bg-white border border-gray-300 rounded-lg text-sm text-gray-700 hover:bg-gray-50 flex items-center gap-2"
        >
          <RefreshCw size={14} className={loading ? 'animate-spin' : ''} />
          Actualizar
        </button>
      </div>

      {error && <div className="mb-4 p-3 bg-red-50 border border-red-200 rounded-lg text-red-700 text-sm">{error}</div>}

      <div className="bg-white border border-gray-200 rounded-xl p-4 mb-4 flex flex-wrap items-center gap-3">
        <div className="flex gap-2">
          <button
            onClick={() => setTab('empresas')}
            className={`px-3 py-2 rounded-lg text-sm font-medium ${tab === 'empresas' ? 'bg-indigo-600 text-white' : 'bg-gray-100 text-gray-700'}`}
          >
            Empresas
          </button>
          <button
            onClick={() => setTab('sucursales')}
            className={`px-3 py-2 rounded-lg text-sm font-medium ${tab === 'sucursales' ? 'bg-indigo-600 text-white' : 'bg-gray-100 text-gray-700'}`}
          >
            Sucursales
          </button>
          <button
            onClick={() => setTab('roles')}
            className={`px-3 py-2 rounded-lg text-sm font-medium ${tab === 'roles' ? 'bg-indigo-600 text-white' : 'bg-gray-100 text-gray-700'}`}
          >
            Roles
          </button>
        </div>

        <div className="flex-1 min-w-[220px]">
          <div className="relative">
            <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
            <input
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Buscar..."
              className="w-full pl-9 pr-3 py-2 border border-gray-300 rounded-lg text-sm"
            />
          </div>
        </div>

        <label className="flex items-center gap-2 text-sm text-gray-700">
          <input type="checkbox" checked={incluirInactivos} onChange={(e) => setIncluirInactivos(e.target.checked)} />
          Incluir inactivos
        </label>
        <div className="flex items-center gap-2 text-sm text-gray-700">
          <span>Filas</span>
          <select
            value={pageSize}
            onChange={(e) => setPageSize(Number(e.target.value))}
            className="px-2 py-1 border border-gray-300 rounded-md text-sm bg-white"
          >
            <option value={10}>10</option>
            <option value={20}>20</option>
            <option value={50}>50</option>
          </select>
        </div>

        {tab === 'empresas' && (
          <button
            onClick={() => setEmpresaModal({ open: true, data: empresaDefault })}
            className="px-3 py-2 bg-indigo-600 text-white rounded-lg text-sm font-semibold hover:bg-indigo-700 flex items-center gap-2"
          >
            <Plus size={14} /> Nueva empresa
          </button>
        )}
        {tab === 'sucursales' && (
          <button
            onClick={() => setSucursalModal({ open: true, data: { ...sucursalDefault, idEmpresa: user?.idEmpresa || 0 } })}
            className="px-3 py-2 bg-indigo-600 text-white rounded-lg text-sm font-semibold hover:bg-indigo-700 flex items-center gap-2"
          >
            <Plus size={14} /> Nueva sucursal
          </button>
        )}
        {tab === 'roles' && (
          <button
            onClick={() => setRolModal({ open: true, data: rolDefault })}
            className="px-3 py-2 bg-indigo-600 text-white rounded-lg text-sm font-semibold hover:bg-indigo-700 flex items-center gap-2"
          >
            <Plus size={14} /> Nuevo rol
          </button>
        )}
      </div>

      <div className="bg-white border border-gray-200 rounded-xl overflow-hidden">
        <div className="overflow-x-auto">
          {tab === 'empresas' && (
            <table className="min-w-full text-sm">
              <thead className="bg-gray-50 border-b border-gray-200">
                <tr className="text-left text-gray-600">
                  <th className="px-4 py-3">CUIT</th>
                  <th className="px-4 py-3">Razón social</th>
                  <th className="px-4 py-3">Fantasia</th>
                  <th className="px-4 py-3">Estado</th>
                  <th className="px-4 py-3 text-right">Acciones</th>
                </tr>
              </thead>
              <tbody>
                {empresasPagina.map((e) => (
                  <tr key={e.idEmpresa} className="border-b border-gray-100 last:border-0">
                    <td className="px-4 py-3 font-semibold">{e.cuit}</td>
                    <td className="px-4 py-3">{e.razonSocial}</td>
                    <td className="px-4 py-3">{e.nombreFantasia}</td>
                    <td className="px-4 py-3">{e.activo ? 'Activa' : 'Inactiva'}</td>
                    <td className="px-4 py-3 text-right">
                      <button onClick={() => setEmpresaModal({ open: true, id: e.idEmpresa, data: { ...e } })} className="px-2.5 py-1.5 border border-gray-300 rounded-md text-xs hover:bg-gray-50 mr-2">Editar</button>
                      {e.activo && <button onClick={() => setConfirm({ open: true, type: 'empresas', id: e.idEmpresa, name: e.nombreFantasia })} className="px-2.5 py-1.5 border border-red-300 text-red-700 rounded-md text-xs hover:bg-red-50">Baja</button>}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}

          {tab === 'sucursales' && (
            <table className="min-w-full text-sm">
              <thead className="bg-gray-50 border-b border-gray-200">
                <tr className="text-left text-gray-600">
                  <th className="px-4 py-3">Empresa</th>
                  <th className="px-4 py-3">Nombre</th>
                  <th className="px-4 py-3">Dirección</th>
                  <th className="px-4 py-3">Teléfono</th>
                  <th className="px-4 py-3">Estado</th>
                  <th className="px-4 py-3 text-right">Acciones</th>
                </tr>
              </thead>
              <tbody>
                {sucursalesPagina.map((s) => (
                  <tr key={s.idSucursal} className="border-b border-gray-100 last:border-0">
                    <td className="px-4 py-3">{s.nombreEmpresa || `Empresa #${s.idEmpresa}`}</td>
                    <td className="px-4 py-3 font-semibold">{s.nombre}</td>
                    <td className="px-4 py-3">{s.direccion || '-'}</td>
                    <td className="px-4 py-3">{s.telefono || '-'}</td>
                    <td className="px-4 py-3">{s.activo ? 'Activa' : 'Inactiva'}</td>
                    <td className="px-4 py-3 text-right">
                      <button onClick={() => setSucursalModal({ open: true, id: s.idSucursal, data: { ...s } })} className="px-2.5 py-1.5 border border-gray-300 rounded-md text-xs hover:bg-gray-50 mr-2">Editar</button>
                      {s.activo && <button onClick={() => setConfirm({ open: true, type: 'sucursales', id: s.idSucursal, name: s.nombre })} className="px-2.5 py-1.5 border border-red-300 text-red-700 rounded-md text-xs hover:bg-red-50">Baja</button>}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}

          {tab === 'roles' && (
            <table className="min-w-full text-sm">
              <thead className="bg-gray-50 border-b border-gray-200">
                <tr className="text-left text-gray-600">
                  <th className="px-4 py-3">Código</th>
                  <th className="px-4 py-3">Nombre</th>
                  <th className="px-4 py-3">Descripción</th>
                  <th className="px-4 py-3">Global</th>
                  <th className="px-4 py-3">Estado</th>
                  <th className="px-4 py-3 text-right">Acciones</th>
                </tr>
              </thead>
              <tbody>
                {rolesPagina.map((r) => (
                  <tr key={r.idRol} className="border-b border-gray-100 last:border-0">
                    <td className="px-4 py-3 font-semibold">{r.codigo}</td>
                    <td className="px-4 py-3"><span className="inline-flex items-center gap-1"><Shield size={12} />{r.nombre}</span></td>
                    <td className="px-4 py-3 text-gray-600">{r.descripcion || '-'}</td>
                    <td className="px-4 py-3">{r.esGlobal ? 'Si' : 'No'}</td>
                    <td className="px-4 py-3">{r.activo ? 'Activo' : 'Inactivo'}</td>
                    <td className="px-4 py-3 text-right">
                      <button onClick={() => setRolModal({ open: true, id: r.idRol, data: { codigo: r.codigo, nombre: r.nombre, descripcion: r.descripcion || '', esGlobal: r.esGlobal, activo: r.activo } })} className="px-2.5 py-1.5 border border-gray-300 rounded-md text-xs hover:bg-gray-50 mr-2">Editar</button>
                      {r.activo && <button onClick={() => setConfirm({ open: true, type: 'roles', id: r.idRol, name: r.nombre })} className="px-2.5 py-1.5 border border-red-300 text-red-700 rounded-md text-xs hover:bg-red-50">Baja</button>}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>

        {tab === 'empresas' && empresasFiltradas.length > 0 && (
          <div className="px-4 py-3 border-t border-gray-200 flex flex-wrap items-center justify-between gap-3">
            <p className="text-xs text-gray-500">
              Mostrando {(pagina.empresas - 1) * pageSize + 1}
              {' - '}
              {Math.min(pagina.empresas * pageSize, empresasFiltradas.length)}
              {' de '}
              {empresasFiltradas.length}
            </p>
            <div className="flex items-center gap-2">
              <button
                onClick={() => setPagina((p) => ({ ...p, empresas: Math.max(1, p.empresas - 1) }))}
                disabled={pagina.empresas === 1}
                className="px-3 py-1.5 border border-gray-300 rounded-md text-xs disabled:opacity-50"
              >
                Anterior
              </button>
              <span className="text-xs text-gray-600">Página {pagina.empresas} de {totalPaginasEmpresas}</span>
              <button
                onClick={() => setPagina((p) => ({ ...p, empresas: Math.min(totalPaginasEmpresas, p.empresas + 1) }))}
                disabled={pagina.empresas === totalPaginasEmpresas}
                className="px-3 py-1.5 border border-gray-300 rounded-md text-xs disabled:opacity-50"
              >
                Siguiente
              </button>
            </div>
          </div>
        )}

        {tab === 'sucursales' && sucursalesFiltradas.length > 0 && (
          <div className="px-4 py-3 border-t border-gray-200 flex flex-wrap items-center justify-between gap-3">
            <p className="text-xs text-gray-500">
              Mostrando {(pagina.sucursales - 1) * pageSize + 1}
              {' - '}
              {Math.min(pagina.sucursales * pageSize, sucursalesFiltradas.length)}
              {' de '}
              {sucursalesFiltradas.length}
            </p>
            <div className="flex items-center gap-2">
              <button
                onClick={() => setPagina((p) => ({ ...p, sucursales: Math.max(1, p.sucursales - 1) }))}
                disabled={pagina.sucursales === 1}
                className="px-3 py-1.5 border border-gray-300 rounded-md text-xs disabled:opacity-50"
              >
                Anterior
              </button>
              <span className="text-xs text-gray-600">Página {pagina.sucursales} de {totalPaginasSucursales}</span>
              <button
                onClick={() => setPagina((p) => ({ ...p, sucursales: Math.min(totalPaginasSucursales, p.sucursales + 1) }))}
                disabled={pagina.sucursales === totalPaginasSucursales}
                className="px-3 py-1.5 border border-gray-300 rounded-md text-xs disabled:opacity-50"
              >
                Siguiente
              </button>
            </div>
          </div>
        )}

        {tab === 'roles' && rolesFiltrados.length > 0 && (
          <div className="px-4 py-3 border-t border-gray-200 flex flex-wrap items-center justify-between gap-3">
            <p className="text-xs text-gray-500">
              Mostrando {(pagina.roles - 1) * pageSize + 1}
              {' - '}
              {Math.min(pagina.roles * pageSize, rolesFiltrados.length)}
              {' de '}
              {rolesFiltrados.length}
            </p>
            <div className="flex items-center gap-2">
              <button
                onClick={() => setPagina((p) => ({ ...p, roles: Math.max(1, p.roles - 1) }))}
                disabled={pagina.roles === 1}
                className="px-3 py-1.5 border border-gray-300 rounded-md text-xs disabled:opacity-50"
              >
                Anterior
              </button>
              <span className="text-xs text-gray-600">Página {pagina.roles} de {totalPaginasRoles}</span>
              <button
                onClick={() => setPagina((p) => ({ ...p, roles: Math.min(totalPaginasRoles, p.roles + 1) }))}
                disabled={pagina.roles === totalPaginasRoles}
                className="px-3 py-1.5 border border-gray-300 rounded-md text-xs disabled:opacity-50"
              >
                Siguiente
              </button>
            </div>
          </div>
        )}
      </div>

      {empresaModal.open && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-xl shadow-xl w-full max-w-2xl">
            <div className="px-5 py-4 border-b flex items-center justify-between">
              <h3 className="text-lg font-semibold">{empresaModal.id ? 'Editar empresa' : 'Nueva empresa'}</h3>
              <button onClick={() => setEmpresaModal({ open: false, data: empresaDefault })}><X size={18} /></button>
            </div>
            <div className="p-5 grid grid-cols-1 md:grid-cols-2 gap-4">
              <input placeholder="CUIT" value={empresaModal.data.cuit} onChange={(e) => setEmpresaModal((m) => ({ ...m, data: { ...m.data, cuit: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" autoFocus />
              <input placeholder="Nombre fantasia" value={empresaModal.data.nombreFantasia} onChange={(e) => setEmpresaModal((m) => ({ ...m, data: { ...m.data, nombreFantasia: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <input placeholder="Razon social" value={empresaModal.data.razonSocial} onChange={(e) => setEmpresaModal((m) => ({ ...m, data: { ...m.data, razonSocial: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm md:col-span-2" />
              <input placeholder="Direccion" value={empresaModal.data.direccion || ''} onChange={(e) => setEmpresaModal((m) => ({ ...m, data: { ...m.data, direccion: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm md:col-span-2" />
              <input placeholder="Localidad" value={empresaModal.data.localidad || ''} onChange={(e) => setEmpresaModal((m) => ({ ...m, data: { ...m.data, localidad: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <input placeholder="Provincia" value={empresaModal.data.provincia || ''} onChange={(e) => setEmpresaModal((m) => ({ ...m, data: { ...m.data, provincia: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <input placeholder="Ing. brutos" value={empresaModal.data.ingBrutos || ''} onChange={(e) => setEmpresaModal((m) => ({ ...m, data: { ...m.data, ingBrutos: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <input placeholder="Condicion IVA" value={empresaModal.data.condicionIva || ''} onChange={(e) => setEmpresaModal((m) => ({ ...m, data: { ...m.data, condicionIva: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <input placeholder="Inicio actividades (dd/MM/yyyy)" value={empresaModal.data.inicioActividades || ''} onChange={(e) => setEmpresaModal((m) => ({ ...m, data: { ...m.data, inicioActividades: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <input placeholder="Impresora" value={empresaModal.data.impresora || ''} onChange={(e) => setEmpresaModal((m) => ({ ...m, data: { ...m.data, impresora: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <label className="flex items-center gap-2 text-sm text-gray-700"><input type="checkbox" checked={empresaModal.data.activo} onChange={(e) => setEmpresaModal((m) => ({ ...m, data: { ...m.data, activo: e.target.checked } }))} />Activa</label>
            </div>
            <div className="px-5 py-4 border-t flex justify-end gap-2">
              <button onClick={() => setEmpresaModal({ open: false, data: empresaDefault })} className="px-4 py-2 border rounded-lg text-sm">Cancelar</button>
              <button disabled={saving} onClick={guardarEmpresa} className="px-4 py-2 bg-indigo-600 text-white rounded-lg text-sm">{saving ? 'Guardando...' : 'Guardar'}</button>
            </div>
          </div>
        </div>
      )}

      {sucursalModal.open && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-xl shadow-xl w-full max-w-2xl">
            <div className="px-5 py-4 border-b flex items-center justify-between">
              <h3 className="text-lg font-semibold">{sucursalModal.id ? 'Editar sucursal' : 'Nueva sucursal'}</h3>
              <button onClick={() => setSucursalModal({ open: false, data: { ...sucursalDefault, idEmpresa: user?.idEmpresa || 0 } })}><X size={18} /></button>
            </div>
            <div className="p-5 grid grid-cols-1 md:grid-cols-2 gap-4">
              <input placeholder="Nombre" value={sucursalModal.data.nombre} onChange={(e) => setSucursalModal((m) => ({ ...m, data: { ...m.data, nombre: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm md:col-span-2" autoFocus />
              <input placeholder="Dirección" value={sucursalModal.data.direccion || ''} onChange={(e) => setSucursalModal((m) => ({ ...m, data: { ...m.data, direccion: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm md:col-span-2" />
              <input placeholder="Localidad" value={sucursalModal.data.localidad || ''} onChange={(e) => setSucursalModal((m) => ({ ...m, data: { ...m.data, localidad: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <input placeholder="Provincia" value={sucursalModal.data.provincia || ''} onChange={(e) => setSucursalModal((m) => ({ ...m, data: { ...m.data, provincia: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <input placeholder="Teléfono" value={sucursalModal.data.telefono || ''} onChange={(e) => setSucursalModal((m) => ({ ...m, data: { ...m.data, telefono: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <input placeholder="CUIT" value={sucursalModal.data.cuit || ''} onChange={(e) => setSucursalModal((m) => ({ ...m, data: { ...m.data, cuit: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <label className="flex items-center gap-2 text-sm text-gray-700"><input type="checkbox" checked={sucursalModal.data.activo} onChange={(e) => setSucursalModal((m) => ({ ...m, data: { ...m.data, activo: e.target.checked } }))} />Activa</label>
            </div>
            <div className="px-5 py-4 border-t flex justify-end gap-2">
              <button onClick={() => setSucursalModal({ open: false, data: { ...sucursalDefault, idEmpresa: user?.idEmpresa || 0 } })} className="px-4 py-2 border rounded-lg text-sm">Cancelar</button>
              <button disabled={saving} onClick={guardarSucursal} className="px-4 py-2 bg-indigo-600 text-white rounded-lg text-sm">{saving ? 'Guardando...' : 'Guardar'}</button>
            </div>
          </div>
        </div>
      )}

      {rolModal.open && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-xl shadow-xl w-full max-w-lg">
            <div className="px-5 py-4 border-b flex items-center justify-between">
              <h3 className="text-lg font-semibold">{rolModal.id ? 'Editar rol' : 'Nuevo rol'}</h3>
              <button onClick={() => setRolModal({ open: false, data: rolDefault })}><X size={18} /></button>
            </div>
            <div className="p-5 grid gap-4">
              <input placeholder="Codigo" value={rolModal.data.codigo} onChange={(e) => setRolModal((m) => ({ ...m, data: { ...m.data, codigo: e.target.value.toUpperCase() } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <input placeholder="Nombre" value={rolModal.data.nombre} onChange={(e) => setRolModal((m) => ({ ...m, data: { ...m.data, nombre: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <textarea placeholder="Descripcion" value={rolModal.data.descripcion || ''} onChange={(e) => setRolModal((m) => ({ ...m, data: { ...m.data, descripcion: e.target.value } }))} className="px-3 py-2 border rounded-lg text-sm" />
              <label className="flex items-center gap-2 text-sm text-gray-700"><input type="checkbox" checked={rolModal.data.esGlobal} onChange={(e) => setRolModal((m) => ({ ...m, data: { ...m.data, esGlobal: e.target.checked } }))} />Global</label>
              <label className="flex items-center gap-2 text-sm text-gray-700"><input type="checkbox" checked={rolModal.data.activo} onChange={(e) => setRolModal((m) => ({ ...m, data: { ...m.data, activo: e.target.checked } }))} />Activo</label>
            </div>
            <div className="px-5 py-4 border-t flex justify-end gap-2">
              <button onClick={() => setRolModal({ open: false, data: rolDefault })} className="px-4 py-2 border rounded-lg text-sm">Cancelar</button>
              <button disabled={saving} onClick={guardarRol} className="px-4 py-2 bg-indigo-600 text-white rounded-lg text-sm">{saving ? 'Guardando...' : 'Guardar'}</button>
            </div>
          </div>
        </div>
      )}

      <ConfirmModal
        isOpen={confirm.open}
        title="Confirmar baja"
        message={`Se desactivará: ${confirm.name}`}
        confirmText="Desactivar"
        type="danger"
        onCancel={() => setConfirm({ open: false, type: 'empresas', id: 0, name: '' })}
        onConfirm={confirmarBaja}
      />
    </div>
  )
}
