import { zodResolver } from '@hookform/resolvers/zod'
import { useMutation } from '@tanstack/react-query'
import { CheckCircle2, KeyRound, Mail, UserRound } from 'lucide-react'
import { useEffect } from 'react'
import { useForm } from 'react-hook-form'
import { Link, useLocation, useNavigate, useSearchParams } from 'react-router-dom'
import { z } from 'zod'
import { ErrorMessage, Loading } from '../components/ui'
import { api } from '../lib/api-client'
import { useAuthStore } from '../store/auth-store'

const loginSchema = z.object({ email: z.string().email('Escribe un correo valido'), password: z.string().min(8, 'Minimo 8 caracteres') })
type LoginValues = z.infer<typeof loginSchema>

export function AuthPage() {
  const navigate = useNavigate()
  const location = useLocation()
  const setSession = useAuthStore((state) => state.setSession)
  const form = useForm<LoginValues>({ resolver: zodResolver(loginSchema), defaultValues: { email: '', password: '' } })
  const login = useMutation({
    mutationFn: (value: LoginValues) => api.login(value.email, value.password),
    onSuccess: (session) => { setSession(session); const target = (location.state as { from?: string } | null)?.from; navigate(target ?? (session.roles.includes('Admin') ? '/admin' : '/')) },
  })
  return <AuthFrame title="Bienvenido de nuevo" copy="Ingresa para continuar con tu carrito y tus compras.">
    <form className="form-stack" onSubmit={form.handleSubmit((value) => login.mutate(value))}>
      <label>Correo electronico<div className="input-with-icon"><Mail size={18} /><input type="email" autoComplete="email" {...form.register('email')} /></div>{form.formState.errors.email && <small className="field-error">{form.formState.errors.email.message}</small>}</label>
      <label>Contrasena<div className="input-with-icon"><KeyRound size={18} /><input type="password" autoComplete="current-password" {...form.register('password')} /></div>{form.formState.errors.password && <small className="field-error">{form.formState.errors.password.message}</small>}</label>
      {login.error && <ErrorMessage error={login.error} />}
      <button className="button primary full" disabled={login.isPending}>{login.isPending ? 'Ingresando' : 'Ingresar'}</button>
    </form>
    <p className="auth-switch">¿Aun no tienes cuenta? <Link to="/register">Crear cuenta</Link></p>
  </AuthFrame>
}

const registerSchema = z.object({
  fullName: z.string().min(3, 'Escribe tu nombre completo'),
  email: z.string().email('Escribe un correo valido'),
  password: z.string().min(10, 'Usa al menos 10 caracteres').regex(/[A-Z]/, 'Incluye una mayuscula').regex(/[0-9]/, 'Incluye un numero'),
})
type RegisterValues = z.infer<typeof registerSchema>

export function RegisterPage() {
  const form = useForm<RegisterValues>({ resolver: zodResolver(registerSchema), defaultValues: { fullName: '', email: '', password: '' } })
  const register = useMutation({ mutationFn: (value: RegisterValues) => api.register(value.email, value.password, value.fullName) })
  if (register.isSuccess) return <AuthFrame title="Revisa tu correo" copy="Enviamos un enlace para activar tu cuenta antes de ingresar."><div className="success-panel"><CheckCircle2 size={34} /><p>El mensaje fue enviado a <strong>{register.data.email}</strong>.</p></div><Link className="button secondary full" to="/login">Ir a ingreso</Link></AuthFrame>
  return <AuthFrame title="Crea tu cuenta" copy="Guarda tu carrito, sigue tus pedidos y califica tus compras.">
    <form className="form-stack" onSubmit={form.handleSubmit((value) => register.mutate(value))}>
      <label>Nombre completo<div className="input-with-icon"><UserRound size={18} /><input autoComplete="name" {...form.register('fullName')} /></div>{form.formState.errors.fullName && <small className="field-error">{form.formState.errors.fullName.message}</small>}</label>
      <label>Correo electronico<div className="input-with-icon"><Mail size={18} /><input type="email" autoComplete="email" {...form.register('email')} /></div>{form.formState.errors.email && <small className="field-error">{form.formState.errors.email.message}</small>}</label>
      <label>Contrasena<div className="input-with-icon"><KeyRound size={18} /><input type="password" autoComplete="new-password" {...form.register('password')} /></div>{form.formState.errors.password && <small className="field-error">{form.formState.errors.password.message}</small>}</label>
      {register.error && <ErrorMessage error={register.error} />}
      <button className="button primary full" disabled={register.isPending}>{register.isPending ? 'Creando cuenta' : 'Crear cuenta'}</button>
    </form><p className="auth-switch">¿Ya tienes cuenta? <Link to="/login">Ingresar</Link></p>
  </AuthFrame>
}

export function ConfirmEmailPage() {
  const [params] = useSearchParams()
  const userId = params.get('userId') ?? ''
  const token = params.get('token') ?? ''
  const confirmation = useMutation({ mutationFn: () => api.confirmEmail(userId, token) })
  useEffect(() => { if (userId && token && confirmation.isIdle) confirmation.mutate() }, [userId, token, confirmation])
  return <AuthFrame title="Activando tu cuenta" copy="Estamos validando el enlace de confirmacion.">
    {confirmation.isPending && <Loading label="Confirmando correo" />}
    {confirmation.error && <ErrorMessage error={confirmation.error} />}
    {confirmation.isSuccess && <div className="success-panel"><CheckCircle2 size={34} /><p>Tu correo fue confirmado correctamente.</p><Link className="button primary full" to="/login">Ingresar</Link></div>}
    {(!userId || !token) && <ErrorMessage error={new Error('El enlace de confirmacion no es valido.')} />}
  </AuthFrame>
}

function AuthFrame({ title, copy, children }: { title: string; copy: string; children: React.ReactNode }) {
  return <div className="auth-page"><section className="auth-panel"><div className="auth-heading"><span className="brand-mark large"><UserRound size={23} /></span><h1>{title}</h1><p>{copy}</p></div>{children}</section><aside className="auth-visual"><img src="/assets/product-fallback.png" alt="Productos seleccionados de Mercado Norte" /><div><strong>Compra con claridad</strong><span>Stock, pago y entrega en un solo lugar.</span></div></aside></div>
}
