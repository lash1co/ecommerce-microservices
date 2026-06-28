import { Bell, Menu, Package, Search, ShoppingBag, Store, UserRound, X } from 'lucide-react'
import { useQuery } from '@tanstack/react-query'
import { useState } from 'react'
import { Link, NavLink, Outlet, useLocation, useNavigate } from 'react-router-dom'
import { api } from '../lib/api-client'
import { useAuthStore } from '../store/auth-store'

export function Layout() {
  const [open, setOpen] = useState(false)
  const session = useAuthStore((state) => state.session)
  const logout = useAuthStore((state) => state.logout)
  const navigate = useNavigate()
  const location = useLocation()
  const basket = useQuery({ queryKey: ['basket'], queryFn: api.basket, enabled: Boolean(session) })
  const notifications = useQuery({ queryKey: ['notifications'], queryFn: api.notifications, enabled: Boolean(session) })
  const unread = notifications.data?.filter((item) => !item.readOnUtc).length ?? 0
  const close = () => setOpen(false)

  return (
    <div className="app-shell">
      <header className="site-header">
        <div className="header-inner">
          <Link className="brand" to="/" onClick={close} aria-label="Mercado Norte, inicio">
            <span className="brand-mark"><Store size={20} /></span>
            <span>Mercado Norte</span>
          </Link>
          <nav className={open ? 'main-nav is-open' : 'main-nav'} aria-label="Navegacion principal">
            <NavLink to="/" onClick={close}><Search size={18} /> Productos</NavLink>
            {session && <NavLink to="/orders" onClick={close}><Package size={18} /> Mis compras</NavLink>}
            {session?.roles.includes('Admin') && <NavLink to="/admin" onClick={close}><Store size={18} /> Administrar</NavLink>}
          </nav>
          <div className="header-actions">
            {session ? (
              <>
                <Link className="icon-button badge-anchor" to="/notifications" title="Notificaciones" aria-label={`Notificaciones, ${unread} sin leer`}>
                  <Bell size={20} />{unread > 0 && <span className="count-badge">{unread}</span>}
                </Link>
                <Link className="icon-button badge-anchor" to="/basket" title="Carrito" aria-label={`Carrito, ${basket.data?.totalItems ?? 0} productos`}>
                  <ShoppingBag size={20} />{(basket.data?.totalItems ?? 0) > 0 && <span className="count-badge">{basket.data?.totalItems}</span>}
                </Link>
                <button className="account-button" onClick={() => { logout(); navigate('/'); }} title="Cerrar sesion">
                  <span className="avatar">{session.fullName.charAt(0).toUpperCase()}</span>
                  <span className="account-copy"><strong>{session.fullName.split(' ')[0]}</strong><small>Cerrar sesion</small></span>
                </button>
              </>
            ) : (
              <Link className="button secondary compact" to="/login"><UserRound size={18} /> Ingresar</Link>
            )}
            <button className="icon-button menu-button" onClick={() => setOpen((value) => !value)} aria-label="Abrir menu">
              {open ? <X size={22} /> : <Menu size={22} />}
            </button>
          </div>
        </div>
      </header>
      <main key={location.pathname}><Outlet /></main>
      <footer className="site-footer"><span>Mercado Norte</span><span>Comercio distribuido, compras sencillas.</span></footer>
    </div>
  )
}
