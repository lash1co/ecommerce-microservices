import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useAuthStore } from '../store/auth-store'
import type { Role } from '../types/api'

export function ProtectedRoute({ role }: { role?: Role }) {
  const session = useAuthStore((state) => state.session)
  const location = useLocation()
  if (!session) return <Navigate to="/login" replace state={{ from: location.pathname }} />
  if (role && !session.roles.includes(role)) return <Navigate to="/" replace />
  return <Outlet />
}
