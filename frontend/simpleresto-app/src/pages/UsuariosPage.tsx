import { useEffect, useMemo, useState } from 'react'
import { KeyRound, Plus, RefreshCw, Search, Shield, Trash2, UserCog, X } from 'lucide-react'
import { seguridadService } from '../services/seguridadService'
import { useAuthStore } from '../stores/authStore'
import { ConfirmModal } from '../components/common/ConfirmModal'
import type { RolSistema, UsuarioGestion, UpsertUsuarioGestionRequest } from '../types'

type UsuarioFormState = {
  idUsuario?: number
  usuario: string
  cuit: string
  apellido: string
  nombre: string
  email: string
  telefono: string
  idSucursal: number
  rolCodigo: string
  activo: boolean
}

const defaultForm = (idSucursal: number): UsuarioFormState => ({
  usuario: '',
  cuit: '',
  apellido: '',
  nombre: '',
  email: '',
  telefono: '',
  idSucursal,
  rolCodigo: 'CONSULTA',
  activo: true
})

export default function UsuariosPage() {
  const user = useAuthStore((s) => s.user)
  const [usuarios, setUsuarios] = useState<UsuarioGestion[]>([])
  const [roles, setRoles] = useState<RolSistema[]>([])
  const [loading, setLoading] = useState(false)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const [filtroSucursal, setFiltroSucursal] = useState<number | undefined>(user?.idSucursal)
  const [incluirInactivos, setIncluirInactivos] = useState(false)
  const [busqueda, setBusqueda] = useState('')
  const [paginaActual, setPaginaActual] = useState(1)
  const pageSize = 10
  const [modalOpen, setModalOpen] = useState(false)
  const [form, setForm] = useState<UsuarioFormState>(defaultForm(user?.idSucursal ?? 1))
  const [usuarioBaja, setUsuarioBaja] = useState<UsuarioGestion | null>(null)
  const [usuarioReset, setUsuarioReset] = useState<UsuarioGestion | null>(null)
  const [nuevaPassword, setNuevaPassword] = useState('')

  const sucursales = useMemo(() => {
    const map = new Map<number, string>()
    usuarios.forEach((u) => map.set(u.idSucursal, u.nombreSucursal || `Sucursal ${u.idSucursal}`))
    if (user?.idSucursal && !map.has(user.idSucursal)) {
      map.set(user.idSucursal, user.nombreSucursal || `Sucursal ${user.idSucursal}`)
    }
    return Array.from(map.entries()).map(([id, nombre]) => ({ id, nombre }))
  }, [usuarios, user])

  const usuariosFiltrados = useMemo(() => {
    const q = busqueda.trim().toLowerCase()
    if (!q) return usuarios
    return usuarios.filter((u) =>
      u.usuario.toLowerCase().includes(q) ||
      `${u.apellido} ${u.nombre}`.toLowerCase().includes(q) ||
      (u.cuit || '').toLowerCase().includes(q) ||
      (u.nombreSucursal || '').toLowerCase().includes(q) ||
      (u.rolNombre || '').toLowerCase().includes(q)
    )
  }, [usuarios, busqueda])

  const totalPaginas = Math.max(1, Math.ceil(usuariosFiltrados.length / pageSize))
  const usuariosPagina = useMemo(() => {
    const start = (paginaActual - 1) * pageSize
    return usuariosFiltrados.slice(start, start + pageSize)
  }, [usuariosFiltrados, paginaActual])
  const cargar = async () => {
    setLoading(true)
    setError('')
    try {
      const [listaUsuarios, listaRoles] = await Promise.all([
        seguridadService.getUsuarios(filtroSucursal, incluirInactivos),
        seguridadService.getRoles()
      ])
      setUsuarios(listaUsuarios)
      setRoles(listaRoles)
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudieron cargar los datos de usuarios')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    setPaginaActual(1)
    cargar()
  }, [filtroSucursal, incluirInactivos])

  useEffect(() => {
    setPaginaActual(1)
  }, [busqueda])

  useEffect(() => {
    if (paginaActual > totalPaginas) {
      setPaginaActual(totalPaginas)
    }
  }, [paginaActual, totalPaginas])

  const abrirAlta = () => {
    setForm(defaultForm(filtroSucursal || user?.idSucursal || 1))
    setModalOpen(true)
  }

  const abrirEdicion = (u: UsuarioGestion) => {
    setForm({
      idUsuario: u.idUsuario,
      usuario: u.usuario,
      cuit: u.cuit || '',
      apellido: u.apellido,
      nombre: u.nombre,
      email: u.email || '',
      telefono: u.telefono || '',
      idSucursal: u.idSucursal,
      rolCodigo: u.rolCodigo,
      activo: u.activo
    })
    setModalOpen(true)
  }

  const guardar = async () => {
    if (!form.usuario.trim() || !form.apellido.trim() || !form.nombre.trim()) {
      setError('Usuario, apellido y nombre son obligatorios')
      return
    }
    setSaving(true)
    setError('')
    try {
      const payload: UpsertUsuarioGestionRequest = {
        idUsuario: form.idUsuario,
        idEmpresa: user?.idEmpresa || 0,
        idSucursal: form.idSucursal,
        usuario: form.usuario.trim(),
        cuit: form.cuit.trim() || undefined,
        apellido: form.apellido.trim(),
        nombre: form.nombre.trim(),
        email: form.email.trim() || undefined,
        telefono: form.telefono.trim() || undefined,
        rolCodigo: form.rolCodigo,
        activo: form.activo
      }

      if (form.idUsuario) {
        await seguridadService.actualizarUsuario(form.idUsuario, payload)
      } else {
        await seguridadService.crearUsuario(payload)
      }

      setModalOpen(false)
      await cargar()
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudo guardar el usuario')
    } finally {
      setSaving(false)
    }
  }

  const confirmarBaja = async () => {
    if (!usuarioBaja) return
    try {
      await seguridadService.bajaUsuario(usuarioBaja.idUsuario)
      setUsuarioBaja(null)
      await cargar()
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudo desactivar el usuario')
    }
  }

  const confirmarReset = async () => {
    if (!usuarioReset || !nuevaPassword.trim()) return
    try {
      await seguridadService.resetPassword(usuarioReset.idUsuario, nuevaPassword.trim(), true)
      setUsuarioReset(null)
      setNuevaPassword('')
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudo resetear la contraseña')
    }
  }

  return (
    <div>
      <div className="flex flex-wrap items-center justify-between gap-3 mb-6">
        <div className="flex items-center gap-3">
          <div className="w-10 h-10 bg-indigo-100 rounded-xl flex items-center justify-center">
            <UserCog className="w-6 h-6 text-indigo-600" />
          </div>
          <div>
            <h1 className="text-2xl font-bold text-gray-900">Usuarios</h1>
            <p className="text-sm text-gray-500">Gestion de usuarios, roles y accesos por sucursal</p>
          </div>
        </div>

        <div className="flex items-center gap-2">
          <button
            onClick={() => cargar()}
            disabled={loading}
            className="px-3 py-2 bg-white border border-gray-300 rounded-lg text-sm text-gray-700 hover:bg-gray-50 flex items-center gap-2"
          >
            <RefreshCw size={14} className={loading ? 'animate-spin' : ''} />
            Actualizar
          </button>
          <button
            onClick={abrirAlta}
            className="px-3 py-2 bg-indigo-600 text-white rounded-lg text-sm font-semibold hover:bg-indigo-700 flex items-center gap-2"
          >
            <Plus size={14} />
            Nuevo usuario
          </button>
        </div>
      </div>

      {error && (
        <div className="mb-4 p-3 bg-red-50 border border-red-200 rounded-lg text-red-700 text-sm">
          {error}
        </div>
      )}

      <div className="bg-white border border-gray-200 rounded-xl p-4 mb-4 flex flex-wrap items-center gap-4">
        <div>
          <label className="text-xs text-gray-500 block mb-1">Sucursal</label>
          <select
            value={filtroSucursal ?? ''}
            onChange={(e) => setFiltroSucursal(e.target.value ? Number(e.target.value) : undefined)}
            className="px-3 py-2 border border-gray-300 rounded-lg text-sm min-w-[220px]"
          >
            <option value="">Todas</option>
            {sucursales.map((s) => (
              <option key={s.id} value={s.id}>{s.nombre}</option>
            ))}
          </select>
        </div>
        <label className="flex items-center gap-2 text-sm text-gray-700 mt-5">
          <input
            type="checkbox"
            checked={incluirInactivos}
            onChange={(e) => setIncluirInactivos(e.target.checked)}
          />
          Incluir inactivos
        </label>
        <div className="flex-1 min-w-[260px]">
          <label className="text-xs text-gray-500 block mb-1">Buscar</label>
          <div className="relative">
            <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
            <input
              value={busqueda}
              onChange={(e) => setBusqueda(e.target.value)}
              placeholder="Usuario, nombre, sucursal o rol..."
              className="w-full pl-9 pr-3 py-2 border border-gray-300 rounded-lg text-sm"
            />
          </div>
        </div>
      </div>

      <div className="bg-white border border-gray-200 rounded-xl overflow-hidden">
        <div className="overflow-x-auto">
          <table className="min-w-full text-sm">
            <thead className="bg-gray-50 border-b border-gray-200">
              <tr className="text-left text-gray-600">
                <th className="px-4 py-3">Usuario</th>
                <th className="px-4 py-3">Nombre</th>
                <th className="px-4 py-3">CUIT</th>
                <th className="px-4 py-3">Sucursal</th>
                <th className="px-4 py-3">Rol</th>
                <th className="px-4 py-3">Estado</th>
                <th className="px-4 py-3 text-right">Acciones</th>
              </tr>
            </thead>
            <tbody>
              {loading ? (
                <tr>
                  <td className="px-4 py-6 text-gray-500" colSpan={7}>Cargando...</td>
                </tr>
              ) : usuariosFiltrados.length === 0 ? (
                <tr>
                  <td className="px-4 py-6 text-gray-500" colSpan={7}>No hay usuarios para mostrar.</td>
                </tr>
              ) : (
                usuariosPagina.map((u) => (
                  <tr key={u.idUsuario} className="border-b border-gray-100 last:border-0">
                    <td className="px-4 py-3 font-semibold text-gray-900">{u.usuario}</td>
                    <td className="px-4 py-3 text-gray-700">{u.apellido}, {u.nombre}</td>
                    <td className="px-4 py-3 text-gray-700">{u.cuit || '-'}</td>
                    <td className="px-4 py-3 text-gray-700">{u.nombreSucursal || `Sucursal ${u.idSucursal}`}</td>
                    <td className="px-4 py-3">
                      <span className="inline-flex items-center gap-1 text-xs px-2 py-1 rounded-full bg-indigo-50 text-indigo-700">
                        <Shield size={12} />
                        {u.rolNombre}
                      </span>
                    </td>
                    <td className="px-4 py-3">
                      <span className={`text-xs px-2 py-1 rounded-full ${u.activo ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-600'}`}>
                        {u.activo ? 'Activo' : 'Inactivo'}
                      </span>
                    </td>
                    <td className="px-4 py-3">
                      <div className="flex justify-end gap-2">
                        <button
                          onClick={() => abrirEdicion(u)}
                          className="px-2.5 py-1.5 border border-gray-300 rounded-md text-xs hover:bg-gray-50"
                        >
                          Editar
                        </button>
                        <button
                          onClick={() => setUsuarioReset(u)}
                          className="px-2.5 py-1.5 border border-amber-300 text-amber-700 rounded-md text-xs hover:bg-amber-50 flex items-center gap-1"
                        >
                          <KeyRound size={12} />
                          Password
                        </button>
                        {u.activo && (
                          <button
                            onClick={() => setUsuarioBaja(u)}
                            className="px-2.5 py-1.5 border border-red-300 text-red-700 rounded-md text-xs hover:bg-red-50 flex items-center gap-1"
                          >
                            <Trash2 size={12} />
                            Baja
                          </button>
                        )}
                      </div>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
        {!loading && usuariosFiltrados.length > 0 && (
          <div className="px-4 py-3 border-t border-gray-200 flex flex-wrap items-center justify-between gap-3">
            <p className="text-xs text-gray-500">
              Mostrando {(paginaActual - 1) * pageSize + 1}
              {' - '}
              {Math.min(paginaActual * pageSize, usuariosFiltrados.length)}
              {' de '}
              {usuariosFiltrados.length}
            </p>
            <div className="flex items-center gap-2">
              <button
                onClick={() => setPaginaActual((p) => Math.max(1, p - 1))}
                disabled={paginaActual === 1}
                className="px-3 py-1.5 border border-gray-300 rounded-md text-xs disabled:opacity-50"
              >
                Anterior
              </button>
              <span className="text-xs text-gray-600">
                Pagina {paginaActual} de {totalPaginas}
              </span>
              <button
                onClick={() => setPaginaActual((p) => Math.min(totalPaginas, p + 1))}
                disabled={paginaActual === totalPaginas}
                className="px-3 py-1.5 border border-gray-300 rounded-md text-xs disabled:opacity-50"
              >
                Siguiente
              </button>
            </div>
          </div>
        )}
      </div>

      {modalOpen && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-xl shadow-xl w-full max-w-2xl">
            <div className="px-5 py-4 border-b border-gray-200 flex items-center justify-between">
              <h3 className="text-lg font-semibold text-gray-900">
                {form.idUsuario ? 'Editar usuario' : 'Nuevo usuario'}
              </h3>
              <button onClick={() => setModalOpen(false)} className="text-gray-500 hover:text-gray-700">
                <X size={18} />
              </button>
            </div>

            <div className="p-5 grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="text-xs text-gray-500 block mb-1">Usuario</label>
                <input
                  value={form.usuario}
                  onChange={(e) => setForm((f) => ({ ...f, usuario: e.target.value }))}
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm"
                  autoFocus
                />
              </div>
              <div>
                <label className="text-xs text-gray-500 block mb-1">CUIT</label>
                <input
                  value={form.cuit}
                  onChange={(e) => setForm((f) => ({ ...f, cuit: e.target.value }))}
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm"
                />
              </div>
              <div>
                <label className="text-xs text-gray-500 block mb-1">Sucursal</label>
                <select
                  value={form.idSucursal}
                  onChange={(e) => setForm((f) => ({ ...f, idSucursal: Number(e.target.value) }))}
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm"
                >
                  {sucursales.map((s) => (
                    <option key={s.id} value={s.id}>{s.nombre}</option>
                  ))}
                </select>
              </div>
              <div>
                <label className="text-xs text-gray-500 block mb-1">Apellido</label>
                <input
                  value={form.apellido}
                  onChange={(e) => setForm((f) => ({ ...f, apellido: e.target.value }))}
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm"
                />
              </div>
              <div>
                <label className="text-xs text-gray-500 block mb-1">Nombre</label>
                <input
                  value={form.nombre}
                  onChange={(e) => setForm((f) => ({ ...f, nombre: e.target.value }))}
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm"
                />
              </div>
              <div>
                <label className="text-xs text-gray-500 block mb-1">Email</label>
                <input
                  value={form.email}
                  onChange={(e) => setForm((f) => ({ ...f, email: e.target.value }))}
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm"
                />
              </div>
              <div>
                <label className="text-xs text-gray-500 block mb-1">Telefono</label>
                <input
                  value={form.telefono}
                  onChange={(e) => setForm((f) => ({ ...f, telefono: e.target.value }))}
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm"
                />
              </div>
              <div>
                <label className="text-xs text-gray-500 block mb-1">Rol</label>
                <select
                  value={form.rolCodigo}
                  onChange={(e) => setForm((f) => ({ ...f, rolCodigo: e.target.value }))}
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm"
                >
                  {roles.map((r) => (
                    <option key={r.idRol} value={r.codigo}>{r.nombre}</option>
                  ))}
                </select>
              </div>
              <div className="flex items-center pt-6">
                <label className="flex items-center gap-2 text-sm text-gray-700">
                  <input
                    type="checkbox"
                    checked={form.activo}
                    onChange={(e) => setForm((f) => ({ ...f, activo: e.target.checked }))}
                  />
                  Usuario activo
                </label>
              </div>
            </div>

            <div className="px-5 py-4 border-t border-gray-200 flex justify-end gap-2">
              <button
                onClick={() => setModalOpen(false)}
                className="px-4 py-2 border border-gray-300 rounded-lg text-sm text-gray-700 hover:bg-gray-50"
              >
                Cancelar
              </button>
              <button
                onClick={guardar}
                disabled={saving}
                className="px-4 py-2 bg-indigo-600 text-white rounded-lg text-sm font-semibold hover:bg-indigo-700 disabled:opacity-60"
              >
                {saving ? 'Guardando...' : 'Guardar'}
              </button>
            </div>
          </div>
        </div>
      )}

      <ConfirmModal
        isOpen={!!usuarioBaja}
        type="danger"
        title="Desactivar usuario"
        message={usuarioBaja ? `Se desactivara el usuario ${usuarioBaja.usuario}.` : ''}
        confirmText="Confirmar baja"
        cancelText="Cancelar"
        onCancel={() => setUsuarioBaja(null)}
        onConfirm={confirmarBaja}
      />

      {usuarioReset && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-xl shadow-xl w-full max-w-md">
            <div className="px-5 py-4 border-b border-gray-200">
              <h3 className="text-lg font-semibold text-gray-900">Reset password</h3>
            </div>
            <div className="p-5">
              <p className="text-sm text-gray-600 mb-3">
                Usuario: <span className="font-semibold">{usuarioReset.usuario}</span>
              </p>
              <label className="text-xs text-gray-500 block mb-1">Nueva password</label>
              <input
                type="password"
                value={nuevaPassword}
                onChange={(e) => setNuevaPassword(e.target.value)}
                className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm"
              />
            </div>
            <div className="px-5 py-4 border-t border-gray-200 flex justify-end gap-2">
              <button
                onClick={() => {
                  setUsuarioReset(null)
                  setNuevaPassword('')
                }}
                className="px-4 py-2 border border-gray-300 rounded-lg text-sm text-gray-700 hover:bg-gray-50"
              >
                Cancelar
              </button>
              <button
                onClick={confirmarReset}
                className="px-4 py-2 bg-amber-600 text-white rounded-lg text-sm font-semibold hover:bg-amber-700"
              >
                Confirmar reset
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}
