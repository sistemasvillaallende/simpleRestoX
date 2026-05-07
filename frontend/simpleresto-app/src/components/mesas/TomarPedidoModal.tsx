import { useState, useEffect } from 'react'
import { X, Plus, Minus, ShoppingCart, Search, Tag } from 'lucide-react'
import { productosService, type Producto } from '../../services/productosService'
import { comandasService } from '../../services/comandasService'
import { categoriasService, type Categoria } from '../../services/categoriasService'

interface TomarPedidoModalProps {
  isOpen: boolean
  onClose: () => void
  onSuccess?: () => void
  idComanda: number
  numeroMesa: number | string
}

interface ItemCarrito {
  producto: Producto
  cantidad: number
  observaciones?: string
  esNuevo?: boolean
}

export function TomarPedidoModal({ isOpen, onClose, onSuccess, idComanda, numeroMesa }: TomarPedidoModalProps) {
  const [productos, setProductos] = useState<Producto[]>([])
  const [categorias, setCategorias] = useState<Categoria[]>([])
  const [categoriaSeleccionada, setCategoriaSeleccionada] = useState<number | null>(null)
  const [loading, setLoading] = useState(false)
  const [loadingCategorias, setLoadingCategorias] = useState(false)
  const [carrito, setCarrito] = useState<ItemCarrito[]>([])
  // states for tracking originals removed (not used currently)
  const [busqueda, setBusqueda] = useState('')
  const [enviando, setEnviando] = useState(false)
  const [pedidoIniciado, setPedidoIniciado] = useState(false)

  useEffect(() => {
    const prefillCarrito = async () => {
      if (isOpen) {
        loadProductos().then(prods => loadCategorias(prods))
        setCategoriaSeleccionada(null)
        setBusqueda('')
        setPedidoIniciado(false)
        if (idComanda) {
          try {
            const comanda = await comandasService.getById(idComanda)
            // Map DetalleComanda[] to ItemCarrito[]
              const items = comanda.detalles.map(det => ({
                producto: {
                  idProducto: det.idProducto,
                  codigo: '',
                  nombre: det.nombreProducto,
                  precio: det.precio,
                  controlaStock: false,
                  activo: true
                },
                cantidad: det.cantidad,
                esNuevo: false // Siempre false al cargar productos existentes de la comanda
              }))
            setCarrito(items)
          } catch (e) {
            setCarrito([])
          }
        } else {
          setCarrito([])
        }
      }
    }
    prefillCarrito()
  }, [isOpen, idComanda])

  const loadProductos = async (): Promise<Producto[]> => {
    setLoading(true)
    try {
      const data = await productosService.getAll()
      const activos = data.filter(p => p.activo)
      setProductos(activos)
      return activos
    } catch (error) {
      console.error('Error al cargar productos:', error)
      return []
    } finally {
      setLoading(false)
    }
  }

  const buildCategorias = (data: Categoria[], prods: Producto[]) => {
    const principales = data.filter(c => c.esCategoriaPrincipal)
    const subcats     = data.filter(c => !c.esCategoriaPrincipal)

    return principales.map(cat => {
      const subs = subcats
        .filter(s => s.idCategoriaPadre === cat.idCategoria)
        .map(s => ({
          ...s,
          cantidadProductos: prods.filter(p => p.idCategoria === s.idCategoria).length
        }))
      const subIds = subs.map(s => s.idCategoria)
      return {
        ...cat,
        subcategorias: subs,
        cantidadProductos: prods.filter(
          p => p.idCategoria === cat.idCategoria || (p.idCategoria != null && subIds.includes(p.idCategoria))
        ).length
      }
    })
  }

  const loadCategorias = async (prods?: Producto[]) => {
    setLoadingCategorias(true)
    try {
      const data = await categoriasService.getArbol()
      setCategorias(buildCategorias(data, prods ?? productos))
    } catch (error) {
      console.error('Error al cargar categorías:', error)
    } finally {
      setLoadingCategorias(false)
    }
  }

  const handleCategoriaClick = (idCategoria: number | null) => {
    setCategoriaSeleccionada(idCategoria)
    setBusqueda('') // Limpiar búsqueda al cambiar de categoría
  }

  const productosFiltrados = productos.filter(p => {
    // Filtro por búsqueda
    const coincideBusqueda = busqueda === '' || 
      p.nombre.toLowerCase().includes(busqueda.toLowerCase()) ||
      p.codigo.toLowerCase().includes(busqueda.toLowerCase()) ||
      p.nombreCategoria?.toLowerCase().includes(busqueda.toLowerCase())
    
    // Filtro por categoría mejorado
    let coincideCategoria = categoriaSeleccionada === null
    
    if (!coincideCategoria && categoriaSeleccionada !== null) {
      // Verificar si el producto pertenece a la categoría seleccionada
      if (p.idCategoria === categoriaSeleccionada) {
        coincideCategoria = true
      } else {
        // Si la categoría seleccionada es una principal, incluir productos de subcategorías
        const categoriaActual = categorias.find(cat => cat.idCategoria === categoriaSeleccionada)
        if (categoriaActual?.esCategoriaPrincipal) {
          // Verificar si el producto pertenece a alguna subcategoría de la categoría principal
          const esDeSubcategoria = categoriaActual.subcategorias?.some(
            sub => sub.idCategoria === p.idCategoria
          )
          if (esDeSubcategoria) {
            coincideCategoria = true
          }
        }
      }
    }
    
    return coincideBusqueda && coincideCategoria
  })

  const agregarAlCarrito = (producto: Producto) => {
    const existe = carrito.find(item => item.producto.idProducto === producto.idProducto)
    if (existe) {
      setCarrito(carrito.map(item =>
        item.producto.idProducto === producto.idProducto
          ? { ...item, cantidad: item.cantidad + 1 }
          : item
      ))
    } else {
      setCarrito([...carrito, { producto, cantidad: 1, esNuevo: true }])
    }
  }

  const modificarCantidad = (idProducto: number, delta: number) => {
    setCarrito(carrito.map(item => {
      if (item.producto.idProducto === idProducto) {
        const nuevaCantidad = item.cantidad + delta
        return nuevaCantidad > 0 ? { ...item, cantidad: nuevaCantidad } : item
      }
      return item
    }).filter(item => item.cantidad > 0))
  }

  const eliminarDelCarrito = (idProducto: number) => {
    setCarrito(carrito.filter(item => item.producto.idProducto !== idProducto))
  }

  const totalCarrito = carrito.reduce((sum, item) => sum + (item.producto.precio * item.cantidad), 0)

  const handleEnviarPedido = async () => {
    if (carrito.length === 0) {
      alert('Debe agregar al menos un producto')
      return
    }

    // Solo enviar productos nuevos (esNuevo === true)
    const itemsParaEnviar = carrito.filter(item => item.esNuevo)
    if (itemsParaEnviar.length === 0) {
      alert('No hay productos nuevos para agregar')
      return
    }

    setEnviando(true)
    try {
      // Enviar todos los productos nuevos en un solo request como array Items
      await comandasService.agregarItem({
        idComanda,
        Items: itemsParaEnviar.map(item => ({
          IdProducto: item.producto.idProducto,
          Cantidad: item.cantidad,
          Observaciones: item.observaciones,
          EsNuevo: true
        }))
      })
      setPedidoIniciado(true)
      if (onSuccess) {
        onSuccess()
      }
      onClose()
    } catch (error: any) {
      console.error('Error al enviar pedido:', error)
      alert(error.response?.data?.error || 'Error al enviar pedido')
    } finally {
      setEnviando(false)
    }
  }

  const handleCancelar = async () => {
    // Si no se agregó ningún item, cancelar la comanda
    if (!pedidoIniciado && carrito.length === 0) {
      try {
        // Cancelar comanda vacía
        await comandasService.cancelarComanda(idComanda)
      } catch (error) {
        console.error('Error al cancelar comanda:', error)
      }
    }
    onClose()
  }

  if (!isOpen) return null

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-lg shadow-xl w-full max-w-6xl max-h-[90vh] flex flex-col">
        {/* Header */}
        <div className="flex items-center justify-between p-6 border-b">
          <div>
            <h2 className="text-2xl font-bold text-gray-900">Tomar Pedido</h2>
            <p className="text-sm text-gray-600 mt-1">
              Mesa {numeroMesa} - Comanda #{idComanda}
            </p>
          </div>
          <button
            onClick={handleCancelar}
            className="text-gray-400 hover:text-gray-600 transition-colors"
          >
            <X size={28} />
          </button>
        </div>

        {/* Body */}
        <div className="flex-1 flex overflow-hidden">
          {/* Lista de productos */}
          <div className="flex-1 p-6 overflow-y-auto">
            {/* Filtro de categorías - Tarjetas compactas */}
            {loadingCategorias ? (
              <div className="mb-3">
                <div className="grid grid-cols-4 md:grid-cols-6 lg:grid-cols-8 gap-2">
                  <div className="animate-pulse bg-gray-200 h-20 rounded-lg"></div>
                  <div className="animate-pulse bg-gray-200 h-20 rounded-lg"></div>
                  <div className="animate-pulse bg-gray-200 h-20 rounded-lg"></div>
                  <div className="animate-pulse bg-gray-200 h-20 rounded-lg"></div>
                </div>
              </div>
            ) : categorias.length > 0 && (
              <div className="mb-3">
                <div className="grid grid-cols-4 md:grid-cols-6 lg:grid-cols-8 gap-2">
                  {/* Tarjeta "Todas" */}
                  <button
                    onClick={() => handleCategoriaClick(null)}
                    className={`
                      relative p-2 rounded-lg text-center cursor-pointer
                      transition-all duration-200 border-2
                      ${categoriaSeleccionada === null
                        ? 'bg-gradient-to-br from-blue-600 to-blue-700 text-white border-blue-600 shadow-lg scale-105'
                        : 'bg-white text-gray-700 border-gray-300 hover:border-blue-400 hover:shadow-md'
                      }
                    `}
                  >
                    <div className="flex flex-col items-center gap-1">
                      <Tag size={20} className={categoriaSeleccionada === null ? 'text-white' : 'text-blue-600'} />
                      <span className="font-bold text-xs leading-tight">Todas</span>
                      <span className={`px-2 py-0.5 rounded-full text-xs font-bold ${
                        categoriaSeleccionada === null ? 'bg-blue-500 text-white' : 'bg-gray-200 text-gray-900'
                      }`}>
                        {productos.length}
                      </span>
                    </div>
                  </button>

                  {/* Tarjetas de categorías principales */}
                  {categorias.map((categoria) => (
                    <button
                      key={categoria.idCategoria}
                      onClick={() => handleCategoriaClick(categoria.idCategoria)}
                      className={`
                        relative p-2 rounded-lg text-center cursor-pointer
                        transition-all duration-200 border-2
                        ${categoriaSeleccionada === categoria.idCategoria
                          ? 'bg-gradient-to-br from-blue-600 to-blue-700 text-white border-blue-600 shadow-lg scale-105'
                          : 'bg-white text-gray-700 border-gray-300 hover:border-blue-400 hover:shadow-md'
                        }
                      `}
                    >
                      <div className="flex flex-col items-center gap-1">
                        <Tag size={20} className={categoriaSeleccionada === categoria.idCategoria ? 'text-white' : 'text-blue-600'} />
                        <span className="font-bold text-xs leading-tight line-clamp-2" title={categoria.nombre}>
                          {categoria.nombre}
                        </span>
                        <span className={`px-2 py-0.5 rounded-full text-xs font-bold ${
                          categoriaSeleccionada === categoria.idCategoria ? 'bg-blue-500 text-white' : 'bg-gray-200 text-gray-900'
                        }`}>
                          {categoria.cantidadProductos}
                        </span>
                      </div>
                    </button>
                  ))}
                </div>

                {/* Subcategorías - mostrar si hay una categoría principal seleccionada o si está seleccionada una subcategoría */}
                {(() => {
                  // Buscar si la categoría seleccionada es una subcategoría
                  let catPrincipal = categorias.find(c => c.idCategoria === categoriaSeleccionada)
                  
                  // Si no es principal, buscar su categoría padre
                  if (!catPrincipal?.esCategoriaPrincipal && categoriaSeleccionada !== null) {
                    const todasCategorias = categorias.flatMap(c => [c, ...(c.subcategorias || [])])
                    const subcat = todasCategorias.find(c => c.idCategoria === categoriaSeleccionada)
                    if (subcat?.idCategoriaPadre) {
                      catPrincipal = categorias.find(c => c.idCategoria === subcat.idCategoriaPadre)
                    }
                  }
                  
                  if (!catPrincipal?.subcategorias || catPrincipal.subcategorias.length === 0) return null
                  
                  return (
                    <div className="mt-2 p-2 bg-green-50 rounded-lg border border-green-200">
                      <div className="grid grid-cols-5 md:grid-cols-7 lg:grid-cols-10 gap-1.5">
                        {catPrincipal.subcategorias.map((sub) => (
                          <button
                            key={sub.idCategoria}
                            onClick={() => handleCategoriaClick(sub.idCategoria)}
                            className={`
                              p-1.5 rounded-md text-center cursor-pointer
                              transition-all duration-200 border
                              ${categoriaSeleccionada === sub.idCategoria
                                ? 'bg-gradient-to-br from-green-600 to-green-700 text-white border-green-600 shadow-md scale-105'
                                : 'bg-white text-gray-700 border-green-300 hover:border-green-500 hover:shadow-sm'
                              }
                            `}
                          >
                            <div className="flex flex-col items-center gap-0.5">
                              <span className="font-semibold text-[10px] leading-tight line-clamp-2" title={sub.nombre}>
                                {sub.nombre}
                              </span>
                              <span className={`px-1.5 py-0.5 rounded-full text-[9px] font-bold ${
                                categoriaSeleccionada === sub.idCategoria ? 'bg-green-500 text-white' : 'bg-green-200 text-gray-900'
                              }`}>
                                {sub.cantidadProductos}
                              </span>
                            </div>
                          </button>
                        ))}
                      </div>
                    </div>
                  )
                })()}
              </div>
            )}

            {/* Búsqueda */}
            <div className="mb-2">
              <div className="relative">
                <Search className="absolute left-2 top-1/2 transform -translate-y-1/2 text-gray-400" size={14} />
                <input
                  type="text"
                  value={busqueda}
                  onChange={(e) => setBusqueda(e.target.value)}
                  placeholder="Buscar productos..."
                  className="w-full pl-9 pr-3 py-2 text-sm border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                />
              </div>
            </div>

            {/* Grid de productos */}
            {loading ? (
              <div className="flex items-center justify-center py-12">
                <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
              </div>
            ) : productosFiltrados.length === 0 ? (
              <div className="text-center py-12">
                <Tag size={48} className="mx-auto mb-3 text-gray-400" />
                <p className="text-gray-500 text-lg">
                  {busqueda || categoriaSeleccionada !== null
                    ? 'No se encontraron productos con los filtros seleccionados'
                    : 'No hay productos disponibles'
                  }
                </p>
              </div>
            ) : (
              <>
                <div className="mb-4">
                  <h3 className="text-sm font-semibold text-gray-700 flex items-center gap-2">
                    <ShoppingCart size={18} />
                    Productos disponibles
                    <span className="ml-1 px-2 py-0.5 bg-gray-200 text-gray-700 rounded-full text-xs font-semibold">
                      {productosFiltrados.length}
                    </span>
                  </h3>
                </div>
                <div className="grid grid-cols-3 md:grid-cols-5 lg:grid-cols-6 gap-1.5">
                  {productosFiltrados.map((producto) => (
                    <button
                      key={producto.idProducto}
                      onClick={() => agregarAlCarrito(producto)}
                      className="bg-white border-2 border-gray-300 rounded-md p-1.5 hover:border-blue-500 hover:shadow-md transition-all text-left"
                    >
                      <div className="font-semibold text-gray-900 mb-0.5 text-xs line-clamp-2">
                        {producto.nombre}
                      </div>
                      {producto.nombreCategoria && (
                        <div className="text-[9px] text-gray-500 mb-0.5">
                          {producto.nombreCategoria}
                        </div>
                      )}
                      <div className="text-sm font-bold text-blue-600">
                        ${producto.precio.toFixed(2)}
                      </div>
                      {producto.controlaStock && producto.stock !== undefined && (
                        <div className={`text-[9px] mt-0.5 font-medium ${
                          producto.stock > 10 ? 'text-green-600' : 
                          producto.stock > 0 ? 'text-orange-600' : 
                          'text-red-600'
                        }`}>
                          Stock: {producto.stock}
                        </div>
                      )}
                    </button>
                  ))}
                </div>
              </>
            )}
          </div>

          {/* Carrito */}
          <div className="w-96 border-l bg-gray-50 flex flex-col">
            <div className="p-4 border-b bg-white">
              <div className="flex items-center gap-2">
                <ShoppingCart size={24} className="text-blue-600" />
                <h3 className="text-lg font-bold text-gray-900">
                  Pedido ({carrito.length})
                </h3>
              </div>
            </div>

            <div className="flex-1 overflow-y-auto p-4 space-y-3">
              {carrito.length === 0 ? (
                <div className="text-center text-gray-500 py-12">
                  <ShoppingCart size={48} className="mx-auto mb-3 opacity-30" />
                  <p>Agregue productos al pedido</p>
                </div>
              ) : (
                carrito.map((item) => (
                  <div
                    key={item.producto.idProducto}
                    className="bg-white border border-gray-300 rounded-lg p-3"
                  >
                    <div className="flex items-start justify-between mb-2">
                      <div className="flex-1">
                        <div className="font-semibold text-gray-900 text-sm">
                          {item.producto.nombre}
                        </div>
                        <div className="text-sm text-gray-600">
                          ${item.producto.precio.toFixed(2)} c/u
                        </div>
                      </div>
                      <button
                        onClick={() => eliminarDelCarrito(item.producto.idProducto)}
                        className="text-red-500 hover:text-red-700"
                      >
                        <X size={18} />
                      </button>
                    </div>

                    <div className="flex items-center justify-between">
                      <div className="flex items-center gap-2">
                        <button
                          onClick={() => modificarCantidad(item.producto.idProducto, -1)}
                          className="w-8 h-8 bg-gray-200 rounded hover:bg-gray-300 flex items-center justify-center"
                        >
                          <Minus size={16} />
                        </button>
                        <span className="w-8 text-center font-semibold">
                          {item.cantidad}
                        </span>
                        <button
                          onClick={() => modificarCantidad(item.producto.idProducto, 1)}
                          className="w-8 h-8 bg-gray-200 rounded hover:bg-gray-300 flex items-center justify-center"
                        >
                          <Plus size={16} />
                        </button>
                      </div>
                      <div className="font-bold text-gray-900">
                        ${(item.producto.precio * item.cantidad).toFixed(2)}
                      </div>
                    </div>
                  </div>
                ))
              )}
            </div>

            <div className="border-t bg-white p-4 space-y-3">
              <div className="flex items-center justify-between text-xl font-bold">
                <span>Total:</span>
                <span className="text-blue-600">${totalCarrito.toFixed(2)}</span>
              </div>
              <button
                onClick={handleEnviarPedido}
                disabled={carrito.length === 0 || enviando}
                className="w-full py-3 bg-blue-600 text-white rounded-lg font-semibold hover:bg-blue-700 disabled:bg-gray-300 disabled:cursor-not-allowed transition-colors"
              >
                {enviando ? 'Enviando...' : 'Enviar Pedido'}
              </button>
              <button
                onClick={handleCancelar}
                className="w-full py-3 bg-gray-200 text-gray-700 rounded-lg font-semibold hover:bg-gray-300 transition-colors"
              >
                Cancelar
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  )
}
