import { useAuthStore } from './auth-store'

test('detects roles from the active session', () => {
  useAuthStore.getState().setSession({ userId: 'admin', email: 'admin@example.com', fullName: 'Admin', roles: ['Admin'], accessToken: 'token', expiresOnUtc: new Date(Date.now() + 60_000).toISOString() })
  expect(useAuthStore.getState().hasRole('Admin')).toBe(true)
  expect(useAuthStore.getState().hasRole('Customer')).toBe(false)
})
