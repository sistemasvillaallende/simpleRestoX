import { useEffect, useMemo, useState } from 'react'
import { Package, Plus, RefreshCw, Search, X } from 'lucide-react'
import { ConfirmModal } from '../components/common/ConfirmModal'
import { productosService } from '../services/productosService'
import { categoriasService } from '../services/categoriasService'
import { proveedoresService } from '../services/proveedoresService'
import type {
  CategoriaGestion,
  ProductoGestion,
  ProveedorGestion,
  UnidadMedida,
  UpsertCategoriaRequest,
  UpsertProductoRequest,
  UpsertProveedorRequest,
} from '../types'

type Tab = 'productos' | 'categorias' | 'proveedores'

const TIPOS_PRODUCTO = [
  { value: 1, label: 'Elaborado' },
  { value: 2, label: 'Bebida' },
  { value: 3, label: 'Servicio' },
  { value: 4, label: 'Insumo' },
]

// ─────────────────────────────────────────────────────────────────────────────
// Defaults
// ─────────────────────────────────────────────────────────────────────────────
const prodDefault: UpsertProductoRequest = {
  nombre: '', codigo: '', descripcion: '', idCategoria: 0,
  tipoProducto: 1, precio: 0, costo: undefined,
  idProveedor: undefined, idUnidadMedida: undefined,
  gestionaStock: false, stockMinimo: undefined, activo: true,
}

const catDefault: UpsertCategoriaRequest = {
  nombre: '', descripcion: '', esSubcategoria: false,
  idCategoriaPadre: undefined, orden: 0, activo: true,
}

const provDefault: UpsertProveedorRequest = {
  razonSocial: '', nombreFantasia: '', cuit: '',
  email: '', telefono: '', localidad: '', activo: true,
}

// ─────────────────────────────────────────────────────────────────────────────
export default function ProductosPage() {
  const [tab, setTab] = useState<Tab>('productos')
  const [loading, setLoading] = useState(false)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const [search, setSearch] = useState('')
  const [incluirInactivos, setIncluirInactivos] = useState(false)
  const [pageSize, setPageSize] = useState(10)
  const [pagina, setPagina] = useState({ productos: 1, categorias: 1, proveedores: 1 })

  // Filtros extra para productos
  const [filtroCat, setFiltroCat] = useState<number | undefined>(undefined)
  const [filtroTipo, setFiltroTipo] = useState<number | undefined>(undefined)

  // Datos
  const [productos, setProductos] = useState<ProductoGestion[]>([])
  const [categorias, setCategorias] = useState<CategoriaGestion[]>([])
  const [proveedores, setProveedores] = useState<ProveedorGestion[]>([])
  const [unidades, setUnidades] = useState<UnidadMedida[]>([])

  // Modales
  const [prodModal, setProdModal] = useState<{ open: boolean; id?: number; data: UpsertProductoRequest }>({
    open: false, data: prodDefault,
  })
  const [catModal, setCatModal] = useState<{ open: boolean; id?: number; data: UpsertCategoriaRequest }>({
    open: false, data: catDefault,
  })
  const [provModal, setProvModal] = useState<{ open: boolean; id?: number; data: UpsertProveedorRequest }>({
    open: false, data: provDefault,
  })
  const [confirm, setConfirm] = useState<{ open: boolean; type: Tab; id: number; name: string }>({
    open: false, type: 'productos', id: 0, name: '',
  })

  // ─── Carga ───────────────────────────────────────────────────────────────
  const cargar = async () => {
    setLoading(true)
    setError('')
    try {
      const [dataProds, dataCats, dataProv, dataUnids] = await Promise.all([
        productosService.getGestion({
          categoriaId: filtroCat,
          tipo: filtroTipo,
          activo: incluirInactivos ? undefined : true,
          search: search.trim() || undefined,
        }),
        categoriasService.getAll(incluirInactivos),
        proveedoresService.getAll(incluirInactivos),
        productosService.getUnidadesMedida(),
      ])
      setProductos(dataProds)
      setCategorias(dataCats)
      setProveedores(dataProv)
      setUnidades(dataUnids)
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudieron cargar los datos')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { cargar() }, [incluirInactivos])

  // ─── Paginación ──────────────────────────────────────────────────────────
  const prodsFiltrados = useMemo(() => {
    const q = search.trim().toLowerCase()
    let list = productos
    if (filtroCat) list = list.filter(p => p.idCategoria === filtroCat)
    if (filtroTipo) list = list.filter(p => p.tipoProducto === filtroTipo)
    if (!incluirInactivos) list = list.filter(p => p.activo)
    if (q) list = list.filter(p =>
      p.nombre.toLowerCase().includes(q) ||
      p.codigo.toLowerCase().includes(q) ||
      (p.descripcion || '').toLowerCase().includes(q)
    )
    return list
  }, [productos, search, filtroCat, filtroTipo, incluirInactivos])

  const catsFiltradas = useMemo(() => {
    const q = search.trim().toLowerCase()
    let list = categorias
    if (!incluirInactivos) list = list.filter(c => c.activo)
    if (q) list = list.filter(c => c.nombre.toLowerCase().includes(q))
    return list
  }, [categorias, search, incluirInactivos])

  const provsFiltrados = useMemo(() => {
    const q = search.trim().toLowerCase()
    let list = proveedores
    if (!incluirInactivos) list = list.filter(p => p.activo)
    if (q) list = list.filter(p =>
      p.razonSocial.toLowerCase().includes(q) ||
      (p.cuit || '').toLowerCase().includes(q) ||
      (p.telefono || '').toLowerCase().includes(q)
    )
    return list
  }, [proveedores, search, incluirInactivos])

  const totalPagProds = Math.max(1, Math.ceil(prodsFiltrados.length / pageSize))
  const totalPagCats  = Math.max(1, Math.ceil(catsFiltradas.length / pageSize))
  const totalPagProvs = Math.max(1, Math.ceil(provsFiltrados.length / pageSize))

  const prodsPagina = useMemo(() => {
    const s = (pagina.productos - 1) * pageSize
    return prodsFiltrados.slice(s, s + pageSize)
  }, [prodsFiltrados, pagina.productos, pageSize])

  const catsPagina = useMemo(() => {
    const s = (pagina.categorias - 1) * pageSize
    return catsFiltradas.slice(s, s + pageSize)
  }, [catsFiltradas, pagina.categorias, pageSize])

  const provsPagina = useMemo(() => {
    const s = (pagina.proveedores - 1) * pageSize
    return provsFiltrados.slice(s, s + pageSize)
  }, [provsFiltrados, pagina.proveedores, pageSize])

  useEffect(() => {
    setPagina({ productos: 1, categorias: 1, proveedores: 1 })
  }, [search, incluirInactivos, filtroCat, filtroTipo, pageSize])

  // ─── Guardar producto ────────────────────────────────────────────────────
  const guardarProducto = async () => {
    const { data, id } = prodModal
    if (!data.nombre.trim()) { setError('Nombre es obligatorio'); return }
    if (!data.idCategoria)   { setError('Categoría es obligatoria'); return }
    if (data.precio < 0)     { setError('Precio no puede ser negativo'); return }
    setSaving(true); setError('')
    try {
      if (id) {
        await productosService.actualizar(id, data)
      } else {
        await productosService.crear(data)
      }
      setProdModal({ open: false, data: prodDefault })
      await cargar()
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudo guardar el producto')
    } finally { setSaving(false) }
  }

  // ─── Guardar categoría ───────────────────────────────────────────────────
  const guardarCategoria = async () => {
    const { data, id } = catModal
    if (!data.nombre.trim()) { setError('Nombre es obligatorio'); return }
    setSaving(true); setError('')
    try {
      if (id) {
        await categoriasService.actualizar(id, data)
      } else {
        await categoriasService.crear(data)
      }
      setCatModal({ open: false, data: catDefault })
      await cargar()
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudo guardar la categoría')
    } finally { setSaving(false) }
  }

  // ─── Guardar proveedor ───────────────────────────────────────────────────
  const guardarProveedor = async () => {
    const { data, id } = provModal
    if (!data.razonSocial.trim()) { setError('Razón social es obligatoria'); return }
    setSaving(true); setError('')
    try {
      if (id) {
        await proveedoresService.actualizar(id, data)
      } else {
        await proveedoresService.crear(data)
      }
      setProvModal({ open: false, data: provDefault })
      await cargar()
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudo guardar el proveedor')
    } finally { setSaving(false) }
  }

  // ─── Baja ─────────────────────────────────────────────────────────────────
  const confirmarBaja = async () => {
    try {
      if (confirm.type === 'productos')   await productosService.baja(confirm.id)
      if (confirm.type === 'categorias')  await categoriasService.baja(confirm.id)
      if (confirm.type === 'proveedores') await proveedoresService.baja(confirm.id)
      setConfirm({ open: false, type: 'productos', id: 0, name: '' })
      await cargar()
    } catch (e: any) {
      setError(e?.response?.data?.error || 'No se pudo desactivar')
    }
  }

  const tipoProd = (t: number) => TIPOS_PRODUCTO.find(x => x.value === t)?.label ?? `Tipo ${t}`

  // ─────────────────────────────────────────────────────────────────────────
  // RENDER
  // ─────────────────────────────────────────────────────────────────────────
  return (
    <div>
      {/* Header */}
      <div className="flex flex-wrap items-center justify-between gap-3 mb-6">
        <div className="flex items-center gap-3">
          <div className="w-10 h-10 bg-emerald-100 rounded-xl flex items-center justify-center">
            <Package className="w-6 h-6 text-emerald-600" />
          </div>
          <div>
            <h1 className="text-2xl font-bold text-gray-900">Productos</h1>
            <p className="text-sm text-gray-500">Gestión de productos, categorías y proveedores</p>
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

      {error && (
        <div className="mb-4 p-3 bg-red-50 border border-red-200 rounded-lg text-red-700 text-sm flex items-center justify-between">
          <span>{error}</span>
          <button onClick={() => setError('')}><X size={14} /></button>
        </div>
      )}

      {/* Toolbar */}
      <div className="bg-white border border-gray-200 rounded-xl p-4 mb-4 flex flex-wrap items-center gap-3">
        {/* Tabs */}
        <div className="flex gap-2">
          {(['productos', 'categorias', 'proveedores'] as Tab[]).map(t => (
            <button
              key={t}
              onClick={() => setTab(t)}
              className={`px-3 py-2 rounded-lg text-sm font-medium capitalize ${
                tab === t ? 'bg-emerald-600 text-white' : 'bg-gray-100 text-gray-700 hover:bg-gray-200'
              }`}
            >
              {t === 'categorias' ? 'Categorías' : t === 'proveedores' ? 'Proveedores' : 'Productos'}
            </button>
          ))}
        </div>

        {/* Search */}
        <div className="flex-1 min-w-[220px]">
          <div className="relative">
            <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
            <input
              value={search}
              onChange={e => setSearch(e.target.value)}
              placeholder="Buscar..."
              className="w-full pl-9 pr-3 py-2 border border-gray-300 rounded-lg text-sm"
            />
          </div>
        </div>

        {/* Filtros de productos */}
        {tab === 'productos' && (
          <>
            <select
              value={filtroCat ?? ''}
              onChange={e => setFiltroCat(e.target.value ? Number(e.target.value) : undefined)}
              className="px-2 py-2 border border-gray-300 rounded-lg text-sm bg-white"
            >
              <option value="">Todas las categorías</option>
              {categorias.filter(c => c.activo).map(c => (
                <option key={c.idCategoria} value={c.idCategoria}>{c.nombre}</option>
              ))}
            </select>
            <select
              value={filtroTipo ?? ''}
              onChange={e => setFiltroTipo(e.target.value ? Number(e.target.value) : undefined)}
              className="px-2 py-2 border border-gray-300 rounded-lg text-sm bg-white"
            >
              <option value="">Todos los tipos</option>
              {TIPOS_PRODUCTO.map(t => (
                <option key={t.value} value={t.value}>{t.label}</option>
              ))}
            </select>
          </>
        )}

        <label className="flex items-center gap-2 text-sm text-gray-700">
          <input type="checkbox" checked={incluirInactivos} onChange={e => setIncluirInactivos(e.target.checked)} />
          Incluir inactivos
        </label>
        <div className="flex items-center gap-2 text-sm text-gray-700">
          <span>Filas</span>
          <select value={pageSize} onChange={e => setPageSize(Number(e.target.value))}
            className="px-2 py-1 border border-gray-300 rounded-md text-sm bg-white">
            <option value={10}>10</option>
            <option value={20}>20</option>
            <option value={50}>50</option>
          </select>
        </div>

        {/* Botón nuevo */}
        {tab === 'productos' && (
          <button onClick={() => setProdModal({ open: true, data: prodDefault })}
            className="px-3 py-2 bg-emerald-600 text-white rounded-lg text-sm font-semibold hover:bg-emerald-700 flex items-center gap-2">
            <Plus size={14} /> Nuevo producto
          </button>
        )}
        {tab === 'categorias' && (
          <button onClick={() => setCatModal({ open: true, data: catDefault })}
            className="px-3 py-2 bg-emerald-600 text-white rounded-lg text-sm font-semibold hover:bg-emerald-700 flex items-center gap-2">
            <Plus size={14} /> Nueva categoría
          </button>
        )}
        {tab === 'proveedores' && (
          <button onClick={() => setProvModal({ open: true, data: provDefault })}
            className="px-3 py-2 bg-emerald-600 text-white rounded-lg text-sm font-semibold hover:bg-emerald-700 flex items-center gap-2">
            <Plus size={14} /> Nuevo proveedor
          </button>
        )}
      </div>

      {/* Tabla */}
      <div className="bg-white border border-gray-200 rounded-xl overflow-hidden">
        <div className="overflow-x-auto">
          {/* ── TAB PRODUCTOS ── */}
          {tab === 'productos' && (
            <table className="min-w-full text-sm">
              <thead className="bg-gray-50 border-b border-gray-200">
                <tr className="text-left text-gray-600">
                  <th className="px-4 py-3">Código</th>
                  <th className="px-4 py-3">Nombre</th>
                  <th className="px-4 py-3">Categoría</th>
                  <th className="px-4 py-3">Tipo</th>
                  <th className="px-4 py-3 text-right">Precio</th>
                  <th className="px-4 py-3 text-right">Costo</th>
                  <th className="px-4 py-3 text-right">Stock</th>
                  <th className="px-4 py-3">Estado</th>
                  <th className="px-4 py-3 text-right">Acciones</th>
                </tr>
              </thead>
              <tbody>
                {prodsPagina.length === 0 ? (
                  <tr><td colSpan={9} className="px-4 py-8 text-center text-gray-400">Sin productos</td></tr>
                ) : prodsPagina.map(p => (
                  <tr key={p.idProducto} className="border-b border-gray-100 last:border-0 hover:bg-gray-50">
                    <td className="px-4 py-3 font-mono text-xs text-gray-600">{p.codigo || '-'}</td>
                    <td className="px-4 py-3 font-medium">{p.nombre}</td>
                    <td className="px-4 py-3 text-gray-600">{p.nombreCategoria || '-'}</td>
                    <td className="px-4 py-3">
                      <span className="px-2 py-0.5 rounded-full text-xs bg-blue-50 text-blue-700">{tipoProd(p.tipoProducto)}</span>
                    </td>
                    <td className="px-4 py-3 text-right font-semibold">${p.precio.toLocaleString('es-AR')}</td>
                    <td className="px-4 py-3 text-right text-gray-600">{p.costo != null ? `$${p.costo.toLocaleString('es-AR')}` : '-'}</td>
                    <td className="px-4 py-3 text-right">
                      {p.gestionaStock ? (
                        <span className={`font-semibold ${(p.stockActual ?? 0) <= (p.stockMinimo ?? 0) ? 'text-red-600' : 'text-gray-700'}`}>
                          {p.stockActual ?? 0}
                        </span>
                      ) : <span className="text-gray-400 text-xs">N/A</span>}
                    </td>
                    <td className="px-4 py-3">
                      <span className={`px-2 py-0.5 rounded-full text-xs ${p.activo ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-500'}`}>
                        {p.activo ? 'Activo' : 'Inactivo'}
                      </span>
                    </td>
                    <td className="px-4 py-3 text-right whitespace-nowrap">
                      <button
                        onClick={() => setProdModal({
                          open: true, id: p.idProducto,
                          data: {
                            nombre: p.nombre, codigo: p.codigo, descripcion: p.descripcion,
                            idCategoria: p.idCategoria, tipoProducto: p.tipoProducto,
                            precio: p.precio, costo: p.costo,
                            idProveedor: p.idProveedor, idUnidadMedida: p.idUnidadMedida,
                            gestionaStock: p.gestionaStock, stockMinimo: p.stockMinimo,
                            activo: p.activo,
                          }
                        })}
                        className="px-2.5 py-1.5 border border-gray-300 rounded-md text-xs hover:bg-gray-50 mr-2"
                      >Editar</button>
                      {p.activo && (
                        <button
                          onClick={() => setConfirm({ open: true, type: 'productos', id: p.idProducto, name: p.nombre })}
                          className="px-2.5 py-1.5 border border-red-300 text-red-700 rounded-md text-xs hover:bg-red-50"
                        >Baja</button>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}

          {/* ── TAB CATEGORIAS ── */}
          {tab === 'categorias' && (
            <table className="min-w-full text-sm">
              <thead className="bg-gray-50 border-b border-gray-200">
                <tr className="text-left text-gray-600">
                  <th className="px-4 py-3">Nombre</th>
                  <th className="px-4 py-3">Categoría padre</th>
                  <th className="px-4 py-3 text-right">Orden</th>
                  <th className="px-4 py-3 text-right">Productos</th>
                  <th className="px-4 py-3">Estado</th>
                  <th className="px-4 py-3 text-right">Acciones</th>
                </tr>
              </thead>
              <tbody>
                {catsPagina.length === 0 ? (
                  <tr><td colSpan={6} className="px-4 py-8 text-center text-gray-400">Sin categorías</td></tr>
                ) : catsPagina.map(c => (
                  <tr key={c.idCategoria} className="border-b border-gray-100 last:border-0 hover:bg-gray-50">
                    <td className="px-4 py-3 font-medium">
                      {c.idCategoriaPadre && <span className="text-gray-400 mr-1">└</span>}
                      {c.nombre}
                    </td>
                    <td className="px-4 py-3 text-gray-600">{c.nombrePadre || <span className="text-gray-400 text-xs">Principal</span>}</td>
                    <td className="px-4 py-3 text-right">{c.orden}</td>
                    <td className="px-4 py-3 text-right">
                      <span className="px-2 py-0.5 bg-gray-100 text-gray-700 rounded-full text-xs">{c.cantidadProductos}</span>
                    </td>
                    <td className="px-4 py-3">
                      <span className={`px-2 py-0.5 rounded-full text-xs ${c.activo ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-500'}`}>
                        {c.activo ? 'Activa' : 'Inactiva'}
                      </span>
                    </td>
                    <td className="px-4 py-3 text-right whitespace-nowrap">
                      <button
                        onClick={() => setCatModal({
                          open: true, id: c.idCategoria,
                          data: {
                            nombre: c.nombre, descripcion: c.descripcion,
                            esSubcategoria: c.esSubcategoria,
                            idCategoriaPadre: c.idCategoriaPadre,
                            orden: c.orden, activo: c.activo,
                          }
                        })}
                        className="px-2.5 py-1.5 border border-gray-300 rounded-md text-xs hover:bg-gray-50 mr-2"
                      >Editar</button>
                      {c.activo && (
                        <button
                          onClick={() => setConfirm({ open: true, type: 'categorias', id: c.idCategoria, name: c.nombre })}
                          className="px-2.5 py-1.5 border border-red-300 text-red-700 rounded-md text-xs hover:bg-red-50"
                        >Baja</button>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}

          {/* ── TAB PROVEEDORES ── */}
          {tab === 'proveedores' && (
            <table className="min-w-full text-sm">
              <thead className="bg-gray-50 border-b border-gray-200">
                <tr className="text-left text-gray-600">
                  <th className="px-4 py-3">CUIT</th>
                  <th className="px-4 py-3">Razón social</th>
                  <th className="px-4 py-3">Nombre fantasía</th>
                  <th className="px-4 py-3">Teléfono</th>
                  <th className="px-4 py-3">Localidad</th>
                  <th className="px-4 py-3">Estado</th>
                  <th className="px-4 py-3 text-right">Acciones</th>
                </tr>
              </thead>
              <tbody>
                {provsPagina.length === 0 ? (
                  <tr><td colSpan={7} className="px-4 py-8 text-center text-gray-400">Sin proveedores</td></tr>
                ) : provsPagina.map(p => (
                  <tr key={p.idProveedor} className="border-b border-gray-100 last:border-0 hover:bg-gray-50">
                    <td className="px-4 py-3 font-mono text-xs">{p.cuit || '-'}</td>
                    <td className="px-4 py-3 font-medium">{p.razonSocial}</td>
                    <td className="px-4 py-3 text-gray-600">{p.nombreFantasia || '-'}</td>
                    <td className="px-4 py-3">{p.telefono || '-'}</td>
                    <td className="px-4 py-3">{p.localidad || '-'}</td>
                    <td className="px-4 py-3">
                      <span className={`px-2 py-0.5 rounded-full text-xs ${p.activo ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-500'}`}>
                        {p.activo ? 'Activo' : 'Inactivo'}
                      </span>
                    </td>
                    <td className="px-4 py-3 text-right whitespace-nowrap">
                      <button
                        onClick={() => setProvModal({
                          open: true, id: p.idProveedor,
                          data: {
                            razonSocial: p.razonSocial, nombreFantasia: p.nombreFantasia,
                            cuit: p.cuit, email: p.email, telefono: p.telefono,
                            localidad: p.localidad, activo: p.activo,
                          }
                        })}
                        className="px-2.5 py-1.5 border border-gray-300 rounded-md text-xs hover:bg-gray-50 mr-2"
                      >Editar</button>
                      {p.activo && (
                        <button
                          onClick={() => setConfirm({ open: true, type: 'proveedores', id: p.idProveedor, name: p.razonSocial })}
                          className="px-2.5 py-1.5 border border-red-300 text-red-700 rounded-md text-xs hover:bg-red-50"
                        >Baja</button>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>

        {/* Paginación productos */}
        {tab === 'productos' && prodsFiltrados.length > 0 && (
          <Paginacion
            total={prodsFiltrados.length}
            pagina={pagina.productos}
            totalPaginas={totalPagProds}
            pageSize={pageSize}
            onChange={n => setPagina(p => ({ ...p, productos: n }))}
          />
        )}
        {tab === 'categorias' && catsFiltradas.length > 0 && (
          <Paginacion
            total={catsFiltradas.length}
            pagina={pagina.categorias}
            totalPaginas={totalPagCats}
            pageSize={pageSize}
            onChange={n => setPagina(p => ({ ...p, categorias: n }))}
          />
        )}
        {tab === 'proveedores' && provsFiltrados.length > 0 && (
          <Paginacion
            total={provsFiltrados.length}
            pagina={pagina.proveedores}
            totalPaginas={totalPagProvs}
            pageSize={pageSize}
            onChange={n => setPagina(p => ({ ...p, proveedores: n }))}
          />
        )}
      </div>

      {/* ════════════════════════════════════════════════════════════════════
          MODAL PRODUCTO
          ════════════════════════════════════════════════════════════════ */}
      {prodModal.open && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-xl shadow-xl w-full max-w-2xl max-h-[90vh] overflow-y-auto">
            <div className="px-5 py-4 border-b flex items-center justify-between sticky top-0 bg-white">
              <h3 className="text-lg font-semibold">{prodModal.id ? 'Editar producto' : 'Nuevo producto'}</h3>
              <button onClick={() => setProdModal({ open: false, data: prodDefault })}><X size={18} /></button>
            </div>
            <div className="p-5 grid grid-cols-1 md:grid-cols-2 gap-4">
              <div className="md:col-span-2">
                <label className="block text-xs font-medium text-gray-700 mb-1">Nombre *</label>
                <input
                  value={prodModal.data.nombre}
                  onChange={e => setProdModal(m => ({ ...m, data: { ...m.data, nombre: e.target.value } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm" autoFocus placeholder="Nombre del producto"
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">Código / Cod. barras</label>
                <input
                  value={prodModal.data.codigo || ''}
                  onChange={e => setProdModal(m => ({ ...m, data: { ...m.data, codigo: e.target.value } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm" placeholder="Opcional"
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">Categoría *</label>
                <select
                  value={prodModal.data.idCategoria || ''}
                  onChange={e => setProdModal(m => ({ ...m, data: { ...m.data, idCategoria: Number(e.target.value) } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm bg-white"
                >
                  <option value="">Seleccionar categoría</option>
                  {categorias.filter(c => c.activo).map(c => (
                    <option key={c.idCategoria} value={c.idCategoria}>{c.nombre}</option>
                  ))}
                </select>
              </div>
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">Tipo producto</label>
                <select
                  value={prodModal.data.tipoProducto}
                  onChange={e => setProdModal(m => ({ ...m, data: { ...m.data, tipoProducto: Number(e.target.value) } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm bg-white"
                >
                  {TIPOS_PRODUCTO.map(t => <option key={t.value} value={t.value}>{t.label}</option>)}
                </select>
              </div>
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">Unidad de medida</label>
                <select
                  value={prodModal.data.idUnidadMedida ?? ''}
                  onChange={e => setProdModal(m => ({ ...m, data: { ...m.data, idUnidadMedida: e.target.value ? Number(e.target.value) : undefined } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm bg-white"
                >
                  <option value="">Sin unidad</option>
                  {unidades.map(u => <option key={u.idUnidadMedida} value={u.idUnidadMedida}>{u.nombre} ({u.abreviatura})</option>)}
                </select>
              </div>
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">Precio venta *</label>
                <input
                  type="number" min={0} step="0.01"
                  value={prodModal.data.precio}
                  onChange={e => setProdModal(m => ({ ...m, data: { ...m.data, precio: Number(e.target.value) } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">Costo</label>
                <input
                  type="number" min={0} step="0.01"
                  value={prodModal.data.costo ?? ''}
                  onChange={e => setProdModal(m => ({ ...m, data: { ...m.data, costo: e.target.value ? Number(e.target.value) : undefined } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm" placeholder="Opcional"
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">Proveedor</label>
                <select
                  value={prodModal.data.idProveedor ?? ''}
                  onChange={e => setProdModal(m => ({ ...m, data: { ...m.data, idProveedor: e.target.value ? Number(e.target.value) : undefined } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm bg-white"
                >
                  <option value="">Sin proveedor</option>
                  {proveedores.filter(p => p.activo).map(p => (
                    <option key={p.idProveedor} value={p.idProveedor}>{p.razonSocial}</option>
                  ))}
                </select>
              </div>
              <div className="md:col-span-2">
                <label className="block text-xs font-medium text-gray-700 mb-1">Descripción</label>
                <textarea
                  value={prodModal.data.descripcion || ''}
                  onChange={e => setProdModal(m => ({ ...m, data: { ...m.data, descripcion: e.target.value } }))}
                  rows={2}
                  className="w-full px-3 py-2 border rounded-lg text-sm resize-none" placeholder="Descripción opcional"
                />
              </div>
              <div className="flex flex-col gap-3">
                <label className="flex items-center gap-2 text-sm text-gray-700">
                  <input type="checkbox"
                    checked={prodModal.data.gestionaStock}
                    onChange={e => setProdModal(m => ({ ...m, data: { ...m.data, gestionaStock: e.target.checked } }))}
                  />
                  Gestiona stock
                </label>
                {prodModal.data.gestionaStock && (
                  <div>
                    <label className="block text-xs font-medium text-gray-700 mb-1">Stock mínimo</label>
                    <input
                      type="number" min={0}
                      value={prodModal.data.stockMinimo ?? ''}
                      onChange={e => setProdModal(m => ({ ...m, data: { ...m.data, stockMinimo: e.target.value ? Number(e.target.value) : undefined } }))}
                      className="w-full px-3 py-2 border rounded-lg text-sm"
                    />
                  </div>
                )}
              </div>
              <div className="flex items-start">
                <label className="flex items-center gap-2 text-sm text-gray-700 mt-1">
                  <input type="checkbox"
                    checked={prodModal.data.activo}
                    onChange={e => setProdModal(m => ({ ...m, data: { ...m.data, activo: e.target.checked } }))}
                  />
                  Activo
                </label>
              </div>
            </div>
            <div className="px-5 py-4 border-t flex justify-end gap-2 sticky bottom-0 bg-white">
              <button onClick={() => setProdModal({ open: false, data: prodDefault })} className="px-4 py-2 border rounded-lg text-sm">Cancelar</button>
              <button disabled={saving} onClick={guardarProducto}
                className="px-4 py-2 bg-emerald-600 text-white rounded-lg text-sm disabled:opacity-50">
                {saving ? 'Guardando...' : 'Guardar'}
              </button>
            </div>
          </div>
        </div>
      )}

      {/* ════════════════════════════════════════════════════════════════════
          MODAL CATEGORÍA
          ════════════════════════════════════════════════════════════════ */}
      {catModal.open && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-xl shadow-xl w-full max-w-lg">
            <div className="px-5 py-4 border-b flex items-center justify-between">
              <h3 className="text-lg font-semibold">{catModal.id ? 'Editar categoría' : 'Nueva categoría'}</h3>
              <button onClick={() => setCatModal({ open: false, data: catDefault })}><X size={18} /></button>
            </div>
            <div className="p-5 grid gap-4">
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">Nombre *</label>
                <input
                  value={catModal.data.nombre}
                  onChange={e => setCatModal(m => ({ ...m, data: { ...m.data, nombre: e.target.value } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm" autoFocus
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">Descripción</label>
                <input
                  value={catModal.data.descripcion || ''}
                  onChange={e => setCatModal(m => ({ ...m, data: { ...m.data, descripcion: e.target.value } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">Categoría padre (si es subcategoría)</label>
                <select
                  value={catModal.data.idCategoriaPadre ?? ''}
                  onChange={e => {
                    const val = e.target.value ? Number(e.target.value) : undefined
                    setCatModal(m => ({ ...m, data: { ...m.data, idCategoriaPadre: val, esSubcategoria: !!val } }))
                  }}
                  className="w-full px-3 py-2 border rounded-lg text-sm bg-white"
                >
                  <option value="">Sin padre (categoría principal)</option>
                  {categorias.filter(c => c.activo && !c.idCategoriaPadre).map(c => (
                    <option key={c.idCategoria} value={c.idCategoria}>{c.nombre}</option>
                  ))}
                </select>
              </div>
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-xs font-medium text-gray-700 mb-1">Orden</label>
                  <input
                    type="number" min={0}
                    value={catModal.data.orden}
                    onChange={e => setCatModal(m => ({ ...m, data: { ...m.data, orden: Number(e.target.value) } }))}
                    className="w-full px-3 py-2 border rounded-lg text-sm"
                  />
                </div>
                <div className="flex items-end pb-2">
                  <label className="flex items-center gap-2 text-sm text-gray-700">
                    <input type="checkbox"
                      checked={catModal.data.activo}
                      onChange={e => setCatModal(m => ({ ...m, data: { ...m.data, activo: e.target.checked } }))}
                    />
                    Activa
                  </label>
                </div>
              </div>
            </div>
            <div className="px-5 py-4 border-t flex justify-end gap-2">
              <button onClick={() => setCatModal({ open: false, data: catDefault })} className="px-4 py-2 border rounded-lg text-sm">Cancelar</button>
              <button disabled={saving} onClick={guardarCategoria}
                className="px-4 py-2 bg-emerald-600 text-white rounded-lg text-sm disabled:opacity-50">
                {saving ? 'Guardando...' : 'Guardar'}
              </button>
            </div>
          </div>
        </div>
      )}

      {/* ════════════════════════════════════════════════════════════════════
          MODAL PROVEEDOR
          ════════════════════════════════════════════════════════════════ */}
      {provModal.open && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-xl shadow-xl w-full max-w-lg">
            <div className="px-5 py-4 border-b flex items-center justify-between">
              <h3 className="text-lg font-semibold">{provModal.id ? 'Editar proveedor' : 'Nuevo proveedor'}</h3>
              <button onClick={() => setProvModal({ open: false, data: provDefault })}><X size={18} /></button>
            </div>
            <div className="p-5 grid grid-cols-2 gap-4">
              <div className="col-span-2">
                <label className="block text-xs font-medium text-gray-700 mb-1">Razón social *</label>
                <input
                  value={provModal.data.razonSocial}
                  onChange={e => setProvModal(m => ({ ...m, data: { ...m.data, razonSocial: e.target.value } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm" autoFocus
                />
              </div>
              <div className="col-span-2">
                <label className="block text-xs font-medium text-gray-700 mb-1">Nombre fantasía</label>
                <input
                  value={provModal.data.nombreFantasia || ''}
                  onChange={e => setProvModal(m => ({ ...m, data: { ...m.data, nombreFantasia: e.target.value } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">CUIT</label>
                <input
                  value={provModal.data.cuit || ''}
                  onChange={e => setProvModal(m => ({ ...m, data: { ...m.data, cuit: e.target.value } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm" placeholder="XX-XXXXXXXX-X"
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">Teléfono</label>
                <input
                  value={provModal.data.telefono || ''}
                  onChange={e => setProvModal(m => ({ ...m, data: { ...m.data, telefono: e.target.value } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">Email</label>
                <input
                  type="email"
                  value={provModal.data.email || ''}
                  onChange={e => setProvModal(m => ({ ...m, data: { ...m.data, email: e.target.value } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-gray-700 mb-1">Localidad</label>
                <input
                  value={provModal.data.localidad || ''}
                  onChange={e => setProvModal(m => ({ ...m, data: { ...m.data, localidad: e.target.value } }))}
                  className="w-full px-3 py-2 border rounded-lg text-sm"
                />
              </div>
              <div className="col-span-2">
                <label className="flex items-center gap-2 text-sm text-gray-700">
                  <input type="checkbox"
                    checked={provModal.data.activo}
                    onChange={e => setProvModal(m => ({ ...m, data: { ...m.data, activo: e.target.checked } }))}
                  />
                  Activo
                </label>
              </div>
            </div>
            <div className="px-5 py-4 border-t flex justify-end gap-2">
              <button onClick={() => setProvModal({ open: false, data: provDefault })} className="px-4 py-2 border rounded-lg text-sm">Cancelar</button>
              <button disabled={saving} onClick={guardarProveedor}
                className="px-4 py-2 bg-emerald-600 text-white rounded-lg text-sm disabled:opacity-50">
                {saving ? 'Guardando...' : 'Guardar'}
              </button>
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
        onCancel={() => setConfirm({ open: false, type: 'productos', id: 0, name: '' })}
        onConfirm={confirmarBaja}
      />
    </div>
  )
}

// ─── Componente de paginación reutilizable ────────────────────────────────────
function Paginacion({
  total, pagina, totalPaginas, pageSize, onChange,
}: {
  total: number
  pagina: number
  totalPaginas: number
  pageSize: number
  onChange: (n: number) => void
}) {
  return (
    <div className="px-4 py-3 border-t border-gray-200 flex flex-wrap items-center justify-between gap-3">
      <p className="text-xs text-gray-500">
        Mostrando {(pagina - 1) * pageSize + 1}–{Math.min(pagina * pageSize, total)} de {total}
      </p>
      <div className="flex items-center gap-2">
        <button
          onClick={() => onChange(Math.max(1, pagina - 1))}
          disabled={pagina === 1}
          className="px-3 py-1.5 border border-gray-300 rounded-md text-xs disabled:opacity-50"
        >Anterior</button>
        <span className="text-xs text-gray-600">Página {pagina} de {totalPaginas}</span>
        <button
          onClick={() => onChange(Math.min(totalPaginas, pagina + 1))}
          disabled={pagina === totalPaginas}
          className="px-3 py-1.5 border border-gray-300 rounded-md text-xs disabled:opacity-50"
        >Siguiente</button>
      </div>
    </div>
  )
}
