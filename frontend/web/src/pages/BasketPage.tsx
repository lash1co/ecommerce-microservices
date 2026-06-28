import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ArrowLeft, Minus, PackageOpen, Plus, ShieldCheck, ShoppingBag, Trash2 } from 'lucide-react'
import { Link, useNavigate } from 'react-router-dom'
import { EmptyState, ErrorMessage, Loading, PageHeader } from '../components/ui'
import { api, assetUrl, formatMoney } from '../lib/api-client'
import type { Basket } from '../types/api'

export function BasketPage() {
  const client = useQueryClient()
  const navigate = useNavigate()
  const basket = useQuery({ queryKey: ['basket'], queryFn: api.basket })
  const refresh = (value: Basket) => client.setQueryData(['basket'], value)
  const update = useMutation({ mutationFn: ({ id, quantity }: { id: string; quantity: number }) => api.updateBasketItem(id, quantity), onSuccess: refresh })
  const remove = useMutation({ mutationFn: api.removeBasketItem, onSuccess: refresh })
  const checkout = useMutation({
    mutationFn: async (value: Basket) => {
      const order = await api.createOrder(value.items.map((item) => ({ productId: item.productId, quantity: item.quantity })))
      await api.clearBasket(); return order
    },
    onSuccess: (order) => { client.invalidateQueries({ queryKey: ['basket'] }); client.invalidateQueries({ queryKey: ['orders'] }); navigate('/orders', { state: { createdOrderId: order.id } }) },
  })
  if (basket.isLoading) return <Loading label="Cargando carrito" />
  if (basket.error) return <div className="page-container"><ErrorMessage error={basket.error} /></div>
  if (!basket.data || basket.data.items.length === 0) return <div className="page-container"><PageHeader eyebrow="Tu seleccion" title="Carrito" /><EmptyState icon={<PackageOpen size={32} />} title="Tu carrito esta vacio" message="Explora el catalogo y agrega algo que te guste." action={<Link className="button primary" to="/">Ver productos</Link>} /></div>
  const value = basket.data
  return (
    <div className="page-container basket-page">
      <Link className="back-link" to="/"><ArrowLeft size={18} /> Seguir comprando</Link>
      <PageHeader eyebrow={`${value.totalItems} productos`} title="Tu carrito" />
      <div className="basket-layout">
        <section className="basket-items">
          {value.items.map((item) => <article className="basket-item" key={item.productId}>
            <img src={assetUrl(item.imageUrl)} alt={item.title} />
            <div className="basket-item-copy"><Link to={`/products/${item.productId}`}>{item.title}</Link><span>{formatMoney(item.unitPrice, item.currency)} por unidad</span><button className="text-button danger" onClick={() => remove.mutate(item.productId)} disabled={remove.isPending}><Trash2 size={16} /> Eliminar</button></div>
            <div className="quantity-stepper" aria-label={`Cantidad de ${item.title}`}><button onClick={() => item.quantity === 1 ? remove.mutate(item.productId) : update.mutate({ id: item.productId, quantity: item.quantity - 1 })} aria-label="Reducir cantidad"><Minus size={16} /></button><span>{item.quantity}</span><button onClick={() => update.mutate({ id: item.productId, quantity: item.quantity + 1 })} disabled={item.quantity >= 99} aria-label="Aumentar cantidad"><Plus size={16} /></button></div>
            <strong className="line-total">{formatMoney(item.lineTotal, item.currency)}</strong>
          </article>)}
          {(update.error || remove.error) && <ErrorMessage error={update.error ?? remove.error} />}
        </section>
        <aside className="order-summary">
          <h2>Resumen</h2><dl><div><dt>Productos</dt><dd>{value.totalItems}</dd></div><div><dt>Envio</dt><dd>Incluido</dd></div><div className="summary-total"><dt>Total</dt><dd>{formatMoney(value.total, value.currency ?? 'USD')}</dd></div></dl>
          <p className="summary-note"><ShieldCheck size={18} /> El precio y el stock se validan nuevamente al crear la orden.</p>
          {checkout.error && <ErrorMessage error={checkout.error} />}
          <button className="button primary full" onClick={() => checkout.mutate(value)} disabled={checkout.isPending}><ShoppingBag size={19} /> {checkout.isPending ? 'Creando orden' : 'Continuar al pago'}</button>
        </aside>
      </div>
    </div>
  )
}
