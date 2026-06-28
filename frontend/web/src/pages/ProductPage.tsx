import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ArrowLeft, MessageSquareText, ShoppingBag, Star } from 'lucide-react'
import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { ErrorMessage, Loading } from '../components/ui'
import { api, assetUrl, formatMoney } from '../lib/api-client'
import { useAuthStore } from '../store/auth-store'

export function ProductPage() {
  const { productId = '' } = useParams()
  const session = useAuthStore((state) => state.session)
  const navigate = useNavigate()
  const client = useQueryClient()
  const [selectedImage, setSelectedImage] = useState(0)
  const product = useQuery({ queryKey: ['product', productId], queryFn: () => api.product(productId), enabled: Boolean(productId) })
  const reviews = useQuery({ queryKey: ['reviews', productId], queryFn: () => api.productReviews(productId), enabled: Boolean(productId) })
  const add = useMutation({ mutationFn: () => api.addBasketItem(productId), onSuccess: () => { client.invalidateQueries({ queryKey: ['basket'] }); navigate('/basket') } })
  if (product.isLoading) return <Loading label="Cargando detalle" />
  if (product.error || !product.data) return <div className="page-container"><ErrorMessage error={product.error} /></div>
  const value = product.data
  const images = value.images.length > 0 ? value.images : [{ id: 'fallback', url: '/assets/product-fallback.png', altText: value.title, displayOrder: 0 }]
  const buy = () => session ? add.mutate() : navigate('/login', { state: { from: `/products/${productId}` } })

  return (
    <div className="page-container product-detail-page">
      <Link to="/" className="back-link"><ArrowLeft size={18} /> Volver al catalogo</Link>
      <div className="product-detail">
        <section className="product-gallery">
          <div className="main-product-image"><img src={assetUrl(images[selectedImage]?.url)} alt={images[selectedImage]?.altText || value.title} /></div>
          {images.length > 1 && <div className="image-thumbnails">{images.map((image, index) => <button key={image.id} className={index === selectedImage ? 'active' : ''} onClick={() => setSelectedImage(index)}><img src={assetUrl(image.url)} alt="" /></button>)}</div>}
        </section>
        <section className="product-info">
          <p className="eyebrow">{value.category.name}</p><h1>{value.title}</h1>
          <div className="product-rating"><Star size={17} fill="currentColor" /><strong>{reviews.data?.averageRating.toFixed(1) ?? '0.0'}</strong><span>{reviews.data?.totalCount ?? 0} opiniones</span></div>
          <p className="product-description">{value.description}</p>
          <div className="purchase-panel"><div><span>Precio</span><strong>{formatMoney(value.price, value.currency)}</strong></div><button className="button primary" onClick={buy} disabled={add.isPending}><ShoppingBag size={19} /> {add.isPending ? 'Agregando' : 'Agregar al carrito'}</button></div>
          {add.error && <ErrorMessage error={add.error} />}
          <dl className="product-metadata"><div><dt>SKU</dt><dd>{value.sku}</dd></div><div><dt>Entrega</dt><dd>Confirmacion desde tu cuenta</dd></div><div><dt>Compra protegida</dt><dd>Stock reservado antes del pago</dd></div></dl>
        </section>
      </div>
      <section className="reviews-section"><div className="section-heading"><div><p className="eyebrow">Compra verificada</p><h2>Opiniones de clientes</h2></div><MessageSquareText size={24} /></div>
        {reviews.isLoading && <Loading label="Cargando opiniones" />}
        {reviews.data?.items.length === 0 && <p className="muted-copy">Este producto aun no tiene opiniones.</p>}
        <div className="review-list">{reviews.data?.items.map((review) => <article className="review-item" key={review.id}><div className="review-stars" aria-label={`${review.rating} de 5 estrellas`}>{Array.from({ length: 5 }, (_, index) => <Star key={index} size={15} fill={index < review.rating ? 'currentColor' : 'none'} />)}</div><p>{review.comment}</p><time>{new Date(review.createdOnUtc).toLocaleDateString('es-CO')}</time></article>)}</div>
      </section>
    </div>
  )
}
