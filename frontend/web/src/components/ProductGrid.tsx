import { ShoppingBag, Star } from 'lucide-react'
import { Link } from 'react-router-dom'
import { assetUrl, formatMoney } from '../lib/api-client'
import type { ProductSummary } from '../types/api'

export function ProductGrid({ products, onAdd, addingId }: { products: ProductSummary[]; onAdd: (id: string) => void; addingId?: string }) {
  return (
    <div className="product-grid" aria-live="polite">
      {products.map((product) => (
        <article className="product-card" key={product.id}>
          <Link className="product-media" to={`/products/${product.id}`}>
            <img src={assetUrl(product.primaryImageUrl)} alt={product.title} />
            <span className="category-label">{product.categoryName}</span>
          </Link>
          <div className="product-card-body">
            <div className="rating-placeholder" aria-label="Resenas disponibles en el detalle"><Star size={14} fill="currentColor" /> Ver opiniones</div>
            <Link to={`/products/${product.id}`} className="product-title">{product.title}</Link>
            <div className="product-card-footer">
              <strong>{formatMoney(product.price, product.currency)}</strong>
              <button className="icon-button add-button" onClick={() => onAdd(product.id)} disabled={addingId === product.id} title="Agregar al carrito" aria-label={`Agregar ${product.title} al carrito`}>
                <ShoppingBag size={19} />
              </button>
            </div>
          </div>
        </article>
      ))}
    </div>
  )
}
