import { render, screen } from '@testing-library/react'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { useAuthStore } from '../store/auth-store'
import { ProtectedRoute } from './ProtectedRoute'

beforeEach(() => useAuthStore.getState().logout())

test('redirects an anonymous customer to login', () => {
  render(<MemoryRouter future={{ v7_startTransition: true, v7_relativeSplatPath: true }} initialEntries={['/orders']}><Routes><Route element={<ProtectedRoute />}><Route path="/orders" element={<div>Ordenes privadas</div>} /></Route><Route path="/login" element={<div>Ingreso</div>} /></Routes></MemoryRouter>)
  expect(screen.getByText('Ingreso')).toBeInTheDocument()
})

test('allows an authenticated customer', () => {
  useAuthStore.getState().setSession({ userId: 'id', email: 'a@b.com', fullName: 'Ana Norte', roles: ['Customer'], accessToken: 'token', expiresOnUtc: new Date(Date.now() + 60_000).toISOString() })
  render(<MemoryRouter future={{ v7_startTransition: true, v7_relativeSplatPath: true }} initialEntries={['/orders']}><Routes><Route element={<ProtectedRoute />}><Route path="/orders" element={<div>Ordenes privadas</div>} /></Route></Routes></MemoryRouter>)
  expect(screen.getByText('Ordenes privadas')).toBeInTheDocument()
})
