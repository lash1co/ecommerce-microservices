import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Check, CheckCircle2, Circle, Clock3, CreditCard, Package, PackageCheck, Star, Truck } from 'lucide-react'
import { useState } from 'react'
import { Link, useLocation } from 'react-router-dom'
import { normalizedOrderStatus, normalizedPaymentStatus, StatusBadge } from '../components/StatusBadge'
import { EmptyState, ErrorMessage, Loading, PageHeader } from '../components/ui'
import { ApiError, api, formatMoney } from '../lib/api-client'
import type { Order, OrderItem, OrderStatus, Review } from '../types/api'

const steps: { status: OrderStatus; label: string; icon: typeof Circle }[] = [
  { status: 'PendingStock', label: 'Stock', icon: Clock3 },
  { status: 'AwaitingPayment', label: 'Pago', icon: CreditCard },
  { status: 'Shipped', label: 'Enviado', icon: Truck },
  { status: 'Delivered', label: 'Entregado', icon: PackageCheck },
]

export function OrdersPage() {
  const location = useLocation()
  const createdId = (location.state as { createdOrderId?: string } | null)?.createdOrderId
  const orders = useQuery({
    queryKey: ['orders'], queryFn: api.orders,
    refetchInterval: (query) => query.state.data?.some((order) => !['Delivered', 'Cancelled'].includes(normalizedOrderStatus(order.status))) ? 3000 : false,
  })
  const reviews = useQuery({ queryKey: ['my-reviews'], queryFn: api.myReviews })
  if (orders.isLoading) return <Loading label="Cargando compras" />
  if (orders.error) return <div className="page-container"><ErrorMessage error={orders.error} /></div>
  return <div className="page-container orders-page"><PageHeader eyebrow="Seguimiento" title="Mis compras" actions={<Link className="button secondary compact" to="/">Seguir comprando</Link>} />
    {createdId && <div className="success-banner"><CheckCircle2 size={20} /><span>Orden creada. Estamos reservando tus productos.</span></div>}
    {orders.data?.length === 0 && <EmptyState icon={<Package size={32} />} title="Aun no tienes compras" message="Cuando completes un carrito, veras el seguimiento aqui." action={<Link className="button primary" to="/">Explorar productos</Link>} />}
    <div className="orders-list">{orders.data?.map((order) => <OrderCard key={order.id} order={order} reviews={reviews.data ?? []} />)}</div>
  </div>
}

function OrderCard({ order, reviews }: { order: Order; reviews: Review[] }) {
  const client = useQueryClient()
  const status = normalizedOrderStatus(order.status)
  const confirm = useMutation({ mutationFn: () => api.confirmDelivery(order.id), onSuccess: () => { client.invalidateQueries({ queryKey: ['orders'] }); client.invalidateQueries({ queryKey: ['notifications'] }) } })
  const currentStep = status === 'PaymentConfirmed' ? 1 : steps.findIndex((step) => step.status === status)
  return <article className="order-card">
    <header className="order-header"><div><span>Orden #{order.id.slice(0, 8).toUpperCase()}</span><time>{new Date(order.createdOnUtc).toLocaleDateString('es-CO', { day: 'numeric', month: 'long', year: 'numeric' })}</time></div><div><strong>{formatMoney(order.total, order.currency)}</strong><StatusBadge status={status} /></div></header>
    {status !== 'Cancelled' && <div className="order-timeline">{steps.map((step, index) => { const Icon = step.icon; const done = index <= currentStep; return <div className={done ? 'timeline-step done' : 'timeline-step'} key={step.status}><span>{done ? <Check size={15} /> : <Icon size={15} />}</span><small>{step.label}</small></div> })}</div>}
    {status === 'Cancelled' && <div className="cancelled-note">{order.cancellationReason ?? 'La orden fue cancelada.'}</div>}
    <div className="order-lines">{order.items.map((item) => <div key={item.productId}><span>{item.quantity} x {item.title}</span><strong>{formatMoney(item.lineTotal, order.currency)}</strong></div>)}</div>
    {status === 'AwaitingPayment' && <PaymentActions order={order} />}
    {status === 'Shipped' && <div className="order-action-panel"><div><Truck size={21} /><span><strong>Tu pedido esta en camino</strong><small>Confirma cuando lo tengas contigo.</small></span></div><button className="button primary compact" onClick={() => confirm.mutate()} disabled={confirm.isPending}>Confirmar entrega</button></div>}
    {confirm.error && <ErrorMessage error={confirm.error} />}
    {status === 'Delivered' && <div className="delivered-products"><h3>Califica tus productos</h3>{order.items.map((item) => <ReviewEditor key={item.productId} order={order} item={item} existing={reviews.find((review) => review.orderId === order.id && review.productId === item.productId)} />)}</div>}
  </article>
}

function PaymentActions({ order }: { order: Order }) {
  const client = useQueryClient()
  const payment = useQuery({
    queryKey: ['payment', order.id], queryFn: () => api.payment(order.id), retry: (count, error) => error instanceof ApiError && error.status === 404 && count < 5, refetchInterval: (query) => query.state.data ? false : 1500,
  })
  const complete = useMutation({ mutationFn: () => api.completePayment(order.id), onSuccess: () => { client.invalidateQueries({ queryKey: ['payment', order.id] }); client.invalidateQueries({ queryKey: ['orders'] }) } })
  const fail = useMutation({ mutationFn: () => api.failPayment(order.id, 'Pago rechazado por el cliente en la simulacion.'), onSuccess: () => { client.invalidateQueries({ queryKey: ['orders'] }); client.invalidateQueries({ queryKey: ['payment', order.id] }) } })
  if (payment.isLoading) return <div className="payment-wait"><Loading label="Preparando pago" /></div>
  if (payment.error) return <ErrorMessage error={payment.error} />
  const status = payment.data ? normalizedPaymentStatus(payment.data.status) : 'Pending'
  return <div className="payment-panel"><div><CreditCard size={22} /><span><strong>Pago simulado</strong><small>No se cobrara dinero real.</small></span><StatusBadge status={status} /></div><div className="payment-actions"><button className="button secondary compact" onClick={() => fail.mutate()} disabled={complete.isPending || fail.isPending}>Simular rechazo</button><button className="button primary compact" onClick={() => complete.mutate()} disabled={complete.isPending || fail.isPending}>Confirmar pago</button></div>{(complete.error || fail.error) && <ErrorMessage error={complete.error ?? fail.error} />}</div>
}

function ReviewEditor({ order, item, existing }: { order: Order; item: OrderItem; existing?: Review }) {
  const [rating, setRating] = useState(5)
  const [comment, setComment] = useState('')
  const client = useQueryClient()
  const create = useMutation({
    mutationFn: () => api.createReview({ orderId: order.id, productId: item.productId, rating, comment }),
    retry: (failureCount, error) => error instanceof ApiError
      && error.message.includes('only be reviewed after its order is delivered')
      && failureCount < 10,
    retryDelay: (attempt) => Math.min(1000 * (attempt + 1), 3000),
    onSuccess: () => { client.invalidateQueries({ queryKey: ['my-reviews'] }); client.invalidateQueries({ queryKey: ['reviews', item.productId] }); setComment('') },
  })
  if (existing) return <div className="review-complete"><CheckCircle2 size={18} /><span><strong>{item.title}</strong><small>Calificaste con {existing.rating} estrellas.</small></span></div>
  return <div className="review-editor"><strong>{item.title}</strong><div className="rating-input" aria-label="Seleccionar calificacion">{[1, 2, 3, 4, 5].map((value) => <button key={value} onClick={() => setRating(value)} aria-label={`${value} estrellas`}><Star size={20} fill={value <= rating ? 'currentColor' : 'none'} /></button>)}</div><textarea value={comment} onChange={(event) => setComment(event.target.value)} maxLength={1000} placeholder="¿Como fue tu experiencia?" /><button className="button secondary compact" onClick={() => create.mutate()} disabled={comment.trim().length === 0 || create.isPending}>Publicar opinion</button>{create.error && <ErrorMessage error={create.error} />}</div>
}
