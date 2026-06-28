import { create } from 'zustand'
import { persist } from 'zustand/middleware'
import type { AuthSession, Role } from '../types/api'

interface AuthState {
  session: AuthSession | null
  setSession: (session: AuthSession) => void
  logout: () => void
  hasRole: (role: Role) => boolean
}

export const useAuthStore = create<AuthState>()(
  persist(
    (set, get) => ({
      session: null,
      setSession: (session) => set({ session }),
      logout: () => set({ session: null }),
      hasRole: (role) => get().session?.roles.includes(role) ?? false,
    }),
    {
      name: 'ecommerce-auth',
      partialize: (state) => ({ session: state.session }),
    },
  ),
)
