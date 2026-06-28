import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Bell, Check, CheckCheck, Package } from 'lucide-react'
import { EmptyState, ErrorMessage, Loading, PageHeader } from '../components/ui'
import { api } from '../lib/api-client'

export function NotificationsPage() {
  const client = useQueryClient()
  const notifications = useQuery({ queryKey: ['notifications'], queryFn: api.notifications })
  const read = useMutation({ mutationFn: api.markNotificationRead, onSuccess: (value) => client.setQueryData(['notifications'], (current: typeof notifications.data) => current?.map((item) => item.id === value.id ? value : item)) })
  if (notifications.isLoading) return <Loading label="Cargando notificaciones" />
  if (notifications.error) return <div className="page-container"><ErrorMessage error={notifications.error} /></div>
  const unread = notifications.data?.filter((item) => !item.readOnUtc) ?? []
  const markAll = async () => { for (const item of unread) await read.mutateAsync(item.id) }
  return <div className="page-container notifications-page"><PageHeader eyebrow={`${unread.length} sin leer`} title="Notificaciones" actions={unread.length > 0 && <button className="button secondary compact" onClick={markAll} disabled={read.isPending}><CheckCheck size={17} /> Marcar todas</button>} />
    {notifications.data?.length === 0 && <EmptyState icon={<Bell size={31} />} title="Todo al dia" message="Aqui apareceran los cambios de tus compras." />}
    <div className="notification-list">{notifications.data?.map((item) => <article className={item.readOnUtc ? 'notification-item' : 'notification-item unread'} key={item.id}><div className="notification-icon"><Package size={20} /></div><div><header><strong>{item.title}</strong><time>{new Date(item.createdOnUtc).toLocaleString('es-CO', { dateStyle: 'medium', timeStyle: 'short' })}</time></header><p>{item.message}</p><small>Orden #{item.orderId.slice(0, 8).toUpperCase()}</small></div>{!item.readOnUtc && <button className="icon-button" title="Marcar como leida" aria-label="Marcar como leida" onClick={() => read.mutate(item.id)}><Check size={18} /></button>}</article>)}</div>
  </div>
}
