import { useState, useEffect, useRef } from 'react'
import { X, DollarSign, Trash2, Tag, AlertCircle, CheckCircle, ChevronDown, ChevronUp, Receipt } from 'lucide-react'
import { ventasService } from '../../services/ventasService'
import { mediosPagoService } from '../../services/mediosPagoService'
import type {
  VentaCobranza,
  MedioPago,
  PlanPago,
  PagoCobranza,
  DescuentoCobranza,
} from '../../types'

interface CobranzaModalProps {
  isOpen: boolean
  idVenta: number | null
  onClose: () => void
  onCobrado: () => void
}

const TIPOS_DESCUENTO = [
  { value: 1, label: 'Invitación' },
  { value: 2, label: 'Empleados' },
  { value: 3, label: 'Propietarios' },
  { value: 4, label: 'Cupón' },
  { value: 5, label: 'Promoción' },
]

// Colores para los botones de medios de pago
const MEDIO_COLORS = [
  'bg-blue-500 hover:bg-blue-600',
  'bg-emerald-500 hover:bg-emerald-600',
  'bg-violet-500 hover:bg-violet-600',
  'bg-orange-500 hover:bg-orange-600',
  'bg-pink-500 hover:bg-pink-600',
  'bg-cyan-500 hover:bg-cyan-600',
]

export function CobranzaModal({ isOpen, idVenta, onClose, onCobrado }: CobranzaModalProps) {
  const [venta, setVenta] = useState<VentaCobranza | null>(null)
  const [mediosPago, setMediosPago] = useState<MedioPago[]>([])
  const [planesPago, setPlanesPago] = useState<PlanPago[]>([])
  const [pagos, setPagos] = useState<PagoCobranza[]>([])

  // Medio seleccionado para ingresar monto
  const [medioActivo, setMedioActivo] = useState<MedioPago | null>(null)
  const [idPlanSel, setIdPlanSel] = useState(0)
  const [montoPago, setMontoPago] = useState('')
  const [nroCupon, setNroCupon] = useState('')

  // Descuento
  const [mostrarDescuento, setMostrarDescuento] = useState(false)
  const [descuento, setDescuento] = useState<DescuentoCobranza | null>(null)
  const [opcionDto, setOpcionDto] = useState(1)
  const [tipoDto, setTipoDto] = useState(1)
  const [valorDto, setValorDto] = useState('')
  const [obsDto, setObsDto] = useState('')

  // Detalle expandido
  const [detalleExpanded, setDetalleExpanded] = useState(true)

  const [loading, setLoading] = useState(false)
  const [loadingData, setLoadingData] = useState(false)
  const [error, setError] = useState('')

  const montoInputRef = useRef<HTMLInputElement>(null)

  useEffect(() => {
    if (!isOpen || !idVenta) return
    setLoadingData(true)
    setError('')
    setPagos([])
    setDescuento(null)
    setMostrarDescuento(false)
    setMedioActivo(null)
    setDetalleExpanded(true)
    Promise.all([
      ventasService.getById(idVenta),
      mediosPagoService.getMediosPago(),
      mediosPagoService.getPlanesPago(),
    ])
      .then(([v, medios, planes]) => {
        setVenta(v)
        setMediosPago(medios)
        setPlanesPago(planes)
        if (planes.length > 0) setIdPlanSel(planes[0].id)
      })
      .catch(() => setError('Error al cargar los datos de la venta'))
      .finally(() => setLoadingData(false))
  }, [isOpen, idVenta])

  if (!isOpen || !idVenta) return null

  // ------ Cálculos ------
  const importeBase = venta?.importeTotal ?? 0
  const montoDescuento = descuento
    ? descuento.opcion === 1
      ? descuento.valor
      : Math.round((importeBase * descuento.valor) / 100 * 100) / 100
    : 0
  const montoFinal = importeBase - montoDescuento
  const acumulado = pagos.reduce((s, p) => s + p.monto, 0)
  const saldo = Math.max(0, montoFinal - acumulado)
  const vuelto = acumulado > montoFinal ? acumulado - montoFinal : 0
  const pagado = saldo === 0 && pagos.length > 0

  // ------ Seleccionar medio de pago ------
  const handleSeleccionarMedio = (medio: MedioPago) => {
    setError('')
    setMedioActivo(medio)
    setMontoPago(saldo.toFixed(2))
    setNroCupon('')
    setTimeout(() => montoInputRef.current?.select(), 50)
  }

  // ------ Confirmar pago ------
  const handleConfirmarPago = () => {
    if (!medioActivo) return
    setError('')
    const monto = parseFloat(montoPago)
    if (isNaN(monto) || monto <= 0) { setError('Ingresá un monto válido'); return }

    const plan = planesPago.find(p => p.id === idPlanSel) ?? planesPago[0]

    const nuevoPago: PagoCobranza = {
      idMedioPago: medioActivo.id,
      nombreMedioPago: medioActivo.nombre,
      idPlanPago: plan?.id ?? 1,
      nombrePlanPago: plan?.nombre ?? 'Contado',
      monto,
      nroCupon: medioActivo.requiereCupon ? nroCupon : undefined,
    }

    // Si ya existe el mismo medio, reemplazar
    const idx = pagos.findIndex(p => p.idMedioPago === medioActivo.id)
    if (idx >= 0) {
      const copia = [...pagos]
      copia[idx] = nuevoPago
      setPagos(copia)
    } else {
      setPagos([...pagos, nuevoPago])
    }

    setMedioActivo(null)
    setMontoPago('')
  }

  const handleKeyDownMonto = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter') handleConfirmarPago()
    if (e.key === 'Escape') setMedioActivo(null)
  }

  const handleEliminarPago = (idx: number) => {
    const copia = [...pagos]
    copia.splice(idx, 1)
    setPagos(copia)
  }

  // ------ Descuento ------
  const handleAplicarDescuento = () => {
    const val = parseFloat(valorDto)
    if (isNaN(val) || val <= 0) { setError('Valor de descuento inválido'); return }
    setDescuento({ opcion: opcionDto, tipo: tipoDto, valor: val, observaciones: obsDto })
    setPagos([])
    setMostrarDescuento(false)
    setError('')
  }

  const handleQuitarDescuento = () => {
    setDescuento(null)
    setPagos([])
    setMedioActivo(null)
  }

  // ------ Cobrar ------
  const handleCobrar = async () => {
    if (!venta || pagos.length === 0) { setError('Agregá al menos un pago'); return }
    if (saldo > 0) { setError('El monto acumulado no cubre el total'); return }
    setLoading(true)
    setError('')
    try {
      await ventasService.cobrar(venta.idVenta, pagos, descuento ?? undefined)
      onCobrado()
      onClose()
    } catch {
      setError('Error al procesar el cobro. Intentá de nuevo.')
    } finally {
      setLoading(false)
    }
  }

  // ------ Imprimir cuenta ------
  const handleImprimirCuenta = () => {
    if (!venta) return

    const abrirTicket = (
      empresaNombre: string, empresaCuit: string,
      empresaDirLine: string, tel: string
    ) => {
      const fecha = new Date(venta.fechaVenta).toLocaleString('es-AR', {
        day: '2-digit', month: '2-digit', year: 'numeric',
        hour: '2-digit', minute: '2-digit'
      })
      const itemsHtml = venta.detalles.map(d =>
        `<div class="item"><span class="qty">${d.cantidad}x</span><span class="desc">${d.nombreProducto}</span><span class="price">$${(d.cantidad * d.importe).toFixed(2)}</span></div>`
      ).join('')
      const descuentoHtml = montoDescuento > 0
        ? `<div class="dto"><span>Descuento</span><span>-$${montoDescuento.toFixed(2)}</span></div>`
        : ''
      const cuitLine = empresaCuit ? `<div class="s">CUIT: ${empresaCuit}</div>` : ''
      const dirLine = empresaDirLine ? `<div class="s">${empresaDirLine}</div>` : ''
      const telLine = tel ? `<div class="s">Tel: ${tel}</div>` : ''

      const html = `<!doctype html><html><head><meta charset="utf-8"><title>Cuenta #${venta.idVenta}</title><style>
*{margin:0;padding:0;box-sizing:border-box}
body{font-family:'Courier New',Courier,monospace;font-size:12px;background:#f0f0f0;display:flex;justify-content:center;padding:24px}
.t{background:#fff;width:300px;padding:16px 14px;box-shadow:0 2px 8px rgba(0,0,0,.15)}
.c{text-align:center}.n{font-size:16px;font-weight:700;letter-spacing:.5px}.s{font-size:10px;color:#555;margin-top:2px}
.sep{border:none;border-top:1px dashed #999;margin:8px 0}
.tit{text-align:center;font-size:13px;font-weight:700;letter-spacing:1px;margin:4px 0 2px}
.nf{text-align:center;font-size:10px;color:#888;margin-bottom:4px}
.meta{display:flex;justify-content:space-between;margin:2px 0;font-size:11px}.meta .v{font-weight:600}
.item{display:flex;margin:3px 0;font-size:11px}.item .qty{width:32px;font-weight:700}.item .desc{flex:1}.item .price{text-align:right;font-weight:600}
.dto{display:flex;justify-content:space-between;font-size:11px;color:#d32f2f;margin:2px 0}
.total{display:flex;justify-content:space-between;font-size:16px;font-weight:700;margin-top:6px}
.footer{text-align:center;font-size:10px;color:#777;margin-top:8px}
.btn{margin-top:20px;text-align:center}.btn button{padding:8px 28px;font-size:13px;background:#1d4ed8;color:#fff;border:none;border-radius:5px;cursor:pointer}
@media print{body{background:#fff;padding:0}.t{box-shadow:none;width:100%}.btn{display:none}}
</style></head><body><div class="t">
<div class="c"><div class="n">${empresaNombre || 'Restaurante'}</div>${cuitLine}${dirLine}${telLine}</div>
<hr class="sep"><div class="tit">CUENTA</div><div class="nf">No válido como factura</div><hr class="sep">
<div class="meta"><span>Mesa</span><span class="v">${venta.descripcionMesa || '-'}</span></div>
<div class="meta"><span>Fecha</span><span class="v">${fecha}</span></div>
<div class="meta"><span>Venta #</span><span class="v">${venta.idVenta}</span></div>
<hr class="sep">${itemsHtml}<hr class="sep">
${descuentoHtml}
<div class="total"><span>TOTAL</span><span>$${montoFinal.toFixed(2)}</span></div>
<hr class="sep"><div class="footer">¡Gracias por su visita!</div>
<div class="btn"><button onclick="window.print()">Imprimir</button></div>
</div></body></html>`

      const w = window.open('', '_blank', 'width=420,height=680')
      if (!w) return
      w.document.write(html)
      w.document.close()
      w.focus()
    }

    ventasService.getPrecuenta(venta.idVenta)
      .then(data => {
        const e = data.empresa
        const dirLine = [e.direccion, e.localidad].filter(Boolean).join(', ')
        const tel = data.sucursal.telefono || e.telefono
        abrirTicket(e.nombre, e.cuit, dirLine, tel)
      })
      .catch(() => {
        // Fallback sin datos de empresa
        abrirTicket('', '', '', '')
      })
  }

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="bg-white rounded-xl shadow-2xl w-full max-w-2xl flex flex-col" style={{ maxHeight: '95vh' }}>

        {/* Header */}
        <div className="flex items-center justify-between px-5 py-4 border-b flex-shrink-0">
          <div className="flex items-center gap-3">
            <div className="w-9 h-9 bg-green-100 rounded-full flex items-center justify-center">
              <DollarSign className="text-green-600" size={20} />
            </div>
            <div>
              <h2 className="text-2xl font-bold text-gray-900 leading-tight">Venta</h2>
              {venta && <p className="text-xs text-gray-500">Mesa {venta.descripcionMesa}</p>}
            </div>
          </div>
          <button onClick={onClose} className="text-gray-400 hover:text-gray-600 p-1" disabled={loading}>
            <X size={22} />
          </button>
        </div>

        {/* Body */}
        <div className="overflow-y-auto flex-1 px-5 py-4 space-y-4">
          {loadingData ? (
            <div className="flex items-center justify-center py-16">
              <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-green-600" />
              <span className="ml-3 text-gray-500">Cargando...</span>
            </div>
          ) : !venta ? (
            <p className="text-red-600 text-center py-8">{error || 'No se pudo cargar la venta'}</p>
          ) : (
            <>
              {error && (
                <div className="bg-red-50 border border-red-200 rounded-lg p-3 flex items-center gap-2 text-red-700 text-sm">
                  <AlertCircle size={15} />
                  {error}
                </div>
              )}

              {/* Detalle de la comanda colapsable */}
              <div className="rounded-xl border border-gray-200 overflow-hidden">
                <button
                  onClick={() => setDetalleExpanded(v => !v)}
                  className="w-full flex items-center justify-between px-4 py-3 bg-gray-50 hover:bg-gray-100 transition-colors"
                >
                  <div className="flex items-center gap-2">
                    {detalleExpanded ? <ChevronUp size={15} className="text-gray-400" /> : <ChevronDown size={15} className="text-gray-400" />}
                    <span className="text-sm font-semibold text-gray-700">
                      {venta.detalles.length} ítem{venta.detalles.length !== 1 ? 's' : ''}
                    </span>
                  </div>
                  <span className="text-sm font-bold text-gray-900">${importeBase.toFixed(2)}</span>
                </button>
                {detalleExpanded && (
                  <div className="divide-y divide-gray-100 bg-white">
                    {venta.detalles.map((d, i) => (
                      <div key={i} className="flex items-center justify-between px-4 py-2.5">
                        <div className="flex items-center gap-3 min-w-0">
                          <span className="inline-flex items-center justify-center w-6 h-6 rounded-full bg-gray-100 text-gray-600 text-xs font-bold flex-shrink-0">
                            {d.cantidad}
                          </span>
                          <span className="text-sm text-gray-800 truncate">{d.nombreProducto}</span>
                        </div>
                        <span className="text-sm font-semibold text-gray-900 ml-3 flex-shrink-0">
                          ${(d.cantidad * d.importe).toFixed(2)}
                        </span>
                      </div>
                    ))}
                  </div>
                )}
              </div>

              {/* Descuento aplicado */}
              {descuento && (
                <div className="flex items-center justify-between bg-purple-50 border border-purple-200 rounded-lg px-4 py-2 text-sm">
                  <span className="text-purple-700">
                    Descuento {descuento.opcion === 1 ? `$${descuento.valor}` : `${descuento.valor}%`}
                    {' · '}{TIPOS_DESCUENTO.find(t => t.value === descuento.tipo)?.label}
                    <span className="ml-2 text-red-600 font-semibold">-${montoDescuento.toFixed(2)}</span>
                  </span>
                  <button onClick={handleQuitarDescuento} className="text-red-400 hover:text-red-600 ml-2">
                    <Trash2 size={14} />
                  </button>
                </div>
              )}

              {/* Panel descuento */}
              {mostrarDescuento && !descuento && (
                <div className="border border-purple-200 bg-purple-50 rounded-xl p-4 space-y-3">
                  <p className="text-sm font-semibold text-purple-800">Aplicar descuento</p>
                  <div className="grid grid-cols-2 gap-3">
                    <div>
                      <label className="text-xs text-gray-600 mb-1 block">Tipo</label>
                      <select value={tipoDto} onChange={e => setTipoDto(Number(e.target.value))}
                        className="w-full border rounded-lg px-2 py-1.5 text-sm bg-white">
                        {TIPOS_DESCUENTO.map(t => <option key={t.value} value={t.value}>{t.label}</option>)}
                      </select>
                    </div>
                    <div>
                      <label className="text-xs text-gray-600 mb-1 block">Modalidad</label>
                      <select value={opcionDto} onChange={e => setOpcionDto(Number(e.target.value))}
                        className="w-full border rounded-lg px-2 py-1.5 text-sm bg-white">
                        <option value={1}>Monto fijo ($)</option>
                        <option value={2}>Porcentaje (%)</option>
                      </select>
                    </div>
                    <div>
                      <label className="text-xs text-gray-600 mb-1 block">{opcionDto === 1 ? 'Monto ($)' : 'Porcentaje (%)'}</label>
                      <input type="number" min="0" step="0.01" value={valorDto}
                        onChange={e => setValorDto(e.target.value)}
                        className="w-full border rounded-lg px-2 py-1.5 text-sm" placeholder="0" />
                    </div>
                    <div>
                      <label className="text-xs text-gray-600 mb-1 block">Observaciones</label>
                      <input type="text" value={obsDto} onChange={e => setObsDto(e.target.value)}
                        className="w-full border rounded-lg px-2 py-1.5 text-sm" placeholder="Opcional" />
                    </div>
                  </div>
                  <div className="flex gap-2">
                    <button onClick={() => setMostrarDescuento(false)}
                      className="flex-1 py-2 rounded-lg border text-sm text-gray-600 hover:bg-gray-100">
                      Cancelar
                    </button>
                    <button onClick={handleAplicarDescuento}
                      className="flex-1 py-2 rounded-lg bg-purple-600 text-white text-sm font-medium hover:bg-purple-700">
                      Aplicar
                    </button>
                  </div>
                </div>
              )}

              {/* Saldo y vuelto */}
              <div className={`rounded-xl px-5 py-4 text-center ${pagado ? 'bg-green-50 border border-green-200' : 'bg-blue-50 border border-blue-200'}`}>
                {pagado ? (
                  <>
                    <p className="text-xs text-green-600 font-medium uppercase tracking-wide mb-1">Cubierto</p>
                    {vuelto > 0 && (
                      <p className="text-2xl font-bold text-green-700">Vuelto: ${vuelto.toFixed(2)}</p>
                    )}
                    {vuelto === 0 && <p className="text-lg font-bold text-green-700">Monto exacto ✓</p>}
                  </>
                ) : (
                  <>
                    <p className="text-sm text-blue-600 font-medium uppercase tracking-wide mb-1">Saldo pendiente</p>
                    <p className="text-5xl font-bold text-black">${saldo.toFixed(2)}</p>
                    {acumulado > 0 && (
                      <p className="text-xs text-blue-500 mt-1">Acumulado: ${acumulado.toFixed(2)} de ${montoFinal.toFixed(2)}</p>
                    )}
                  </>
                )}
              </div>

              {/* Pagos ya agregados */}
              {pagos.length > 0 && (
                <div className="space-y-2">
                  {pagos.map((p, i) => (
                    <div key={i} className="flex items-center justify-between bg-gray-50 border rounded-lg px-4 py-2">
                      <span className="text-sm font-medium text-gray-800">{p.nombreMedioPago}</span>
                      <div className="flex items-center gap-3">
                        <span className="text-sm font-bold text-gray-900">${p.monto.toFixed(2)}</span>
                        {!pagado && (
                          <button onClick={() => handleEliminarPago(i)} className="text-red-400 hover:text-red-600">
                            <Trash2 size={14} />
                          </button>
                        )}
                      </div>
                    </div>
                  ))}
                </div>
              )}

              {/* Selección de medio activo + ingreso de monto */}
              {!pagado && (
                <>
                  {/* Link descuento */}
                  {!descuento && !mostrarDescuento && pagos.length === 0 && (
                    <button
                      onClick={() => setMostrarDescuento(true)}
                      className="flex items-center gap-1.5 text-xs text-purple-600 hover:text-purple-800"
                    >
                      <Tag size={13} />
                      Aplicar descuento
                    </button>
                  )}

                  {/* Botones de medios de pago */}
                  <div className="grid grid-cols-4 gap-3">
                    {mediosPago.map((m, i) => {
                      const color = MEDIO_COLORS[i % MEDIO_COLORS.length]
                      const isActive = medioActivo?.id === m.id
                      const tienePago = pagos.find(p => p.idMedioPago === m.id)
                      return (
                        <button
                          key={m.id}
                          onClick={() => handleSeleccionarMedio(m)}
                          className={`
                            relative h-14 flex items-center justify-center px-3 rounded-xl text-white text-sm font-semibold
                            transition-all shadow-sm truncate
                            ${color}
                            ${isActive ? 'ring-4 ring-offset-2 ring-blue-400 scale-105' : 'hover:scale-105 hover:shadow-md'}
                          `}
                        >
                          <span className="truncate">{m.nombre}</span>
                          {tienePago && (
                            <span className="absolute -top-1.5 -right-1.5 w-4 h-4 bg-white border-2 border-green-500 rounded-full" />
                          )}
                        </button>
                      )
                    })}
                  </div>

                  {/* Input de monto cuando hay un medio activo */}
                  {medioActivo && (
                    <div className="bg-white border-2 border-blue-400 rounded-xl p-4 space-y-3 shadow-sm">
                      <div className="flex items-center justify-between">
                        <span className="font-semibold text-gray-800">{medioActivo.nombre}</span>
                        <button onClick={() => setMedioActivo(null)} className="text-gray-400 hover:text-gray-600">
                          <X size={16} />
                        </button>
                      </div>

                      <div className="flex gap-2">
                        <div className="flex-1">
                          <div className="flex items-center border-2 border-blue-300 rounded-lg overflow-hidden focus-within:border-blue-500">
                            <span className="px-3 text-gray-500 font-medium text-lg bg-blue-50">$</span>
                            <input
                              ref={montoInputRef}
                              type="number"
                              min="0"
                              step="0.01"
                              value={montoPago}
                              onChange={e => setMontoPago(e.target.value)}
                              onKeyDown={handleKeyDownMonto}
                              className="flex-1 py-2.5 pr-3 text-xl font-bold text-gray-900 outline-none bg-white"
                              placeholder="0.00"
                              autoFocus
                            />
                          </div>
                        </div>
                        <button
                          onClick={handleConfirmarPago}
                          className="px-5 bg-blue-600 text-white rounded-lg font-semibold hover:bg-blue-700 transition-colors text-sm"
                        >
                          OK
                        </button>
                      </div>

                      {medioActivo.requiereCupon && (
                        <input
                          type="text"
                          value={nroCupon}
                          onChange={e => setNroCupon(e.target.value)}
                          placeholder="Nro. de cupón"
                          className="w-full border rounded-lg px-3 py-2 text-sm"
                        />
                      )}

<p className="text-xs text-gray-400 text-center">Enter para confirmar · Esc para cancelar</p>
                    </div>
                  )}
                </>
              )}

            </>
          )}
        </div>

        {/* Footer */}
        <div className="flex gap-3 px-5 py-4 border-t flex-shrink-0 bg-gray-50 rounded-b-xl">
          <button
            onClick={onClose}
            disabled={loading}
            className="flex-1 py-2.5 bg-red-50 border border-red-200 text-red-700 rounded-lg hover:bg-red-100 transition-colors disabled:opacity-50 text-sm font-medium"
          >
            Cancelar
          </button>
          <button
            onClick={handleImprimirCuenta}
            disabled={loading || loadingData || !venta}
            className="flex-1 py-2.5 bg-sky-50 border border-sky-200 text-sky-700 rounded-lg hover:bg-sky-100 transition-colors disabled:opacity-50 text-sm font-medium flex items-center justify-center gap-2"
            title="Imprimir cuenta (no fiscal)"
          >
            <Receipt size={16} />
            Imprimir cuenta
          </button>
          <button
            onClick={handleCobrar}
            disabled={loading || !pagado || loadingData}
            className="flex-1 py-2.5 bg-green-600 text-white rounded-lg hover:bg-green-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center justify-center gap-2 font-semibold"
          >
            {loading ? (
              <><div className="animate-spin rounded-full h-4 w-4 border-b-2 border-white" />Procesando...</>
            ) : (
              <><CheckCircle size={18} />Confirmar Venta</>
            )}
          </button>
        </div>
      </div>
    </div>
  )
}
