export type RoleId = number

export const Roles = {
  ADMIN: 1,
  CAJA: 2,
  MOZO: 3,
  COCINA: 4,
  CONSULTA: 5
} as const

export function canAccessPath(roleId: RoleId | undefined, path: string): boolean {
  const role = roleId ?? Roles.CONSULTA

  if (path === '/') return true

  const normalized = path.startsWith('/') ? path : `/${path}`

  if (normalized.startsWith('/usuarios')) return role === Roles.ADMIN
  if (normalized.startsWith('/organizacion')) return role === Roles.ADMIN
  if (normalized.startsWith('/ventas')) return role === Roles.ADMIN || role === Roles.CAJA || role === Roles.CONSULTA
  if (normalized.startsWith('/mesas/configuracion')) return role === Roles.ADMIN
  if (normalized.startsWith('/diagnostico-mesas')) return role === Roles.ADMIN
  if (normalized.startsWith('/mesas')) return role === Roles.ADMIN || role === Roles.MOZO || role === Roles.CONSULTA
  if (normalized.startsWith('/comandas')) return role === Roles.ADMIN || role === Roles.MOZO || role === Roles.COCINA || role === Roles.CONSULTA
  if (normalized.startsWith('/productos')) return role === Roles.ADMIN || role === Roles.CONSULTA

  return role === Roles.ADMIN
}

export function canWritePath(roleId: RoleId | undefined, path: string): boolean {
  const role = roleId ?? Roles.CONSULTA
  const normalized = path.startsWith('/') ? path : `/${path}`

  if (normalized.startsWith('/usuarios')) return role === Roles.ADMIN
  if (normalized.startsWith('/organizacion')) return role === Roles.ADMIN
  if (normalized.startsWith('/ventas')) return role === Roles.ADMIN || role === Roles.CAJA
  if (normalized.startsWith('/mesas/configuracion')) return role === Roles.ADMIN
  if (normalized.startsWith('/diagnostico-mesas')) return role === Roles.ADMIN
  if (normalized.startsWith('/mesas')) return role === Roles.ADMIN || role === Roles.MOZO
  if (normalized.startsWith('/comandas')) return role === Roles.ADMIN || role === Roles.MOZO || role === Roles.COCINA
  if (normalized.startsWith('/productos')) return role === Roles.ADMIN

  return false
}
