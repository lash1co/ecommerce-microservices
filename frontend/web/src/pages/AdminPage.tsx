import { zodResolver } from '@hookform/resolvers/zod'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Boxes, ImagePlus, PackagePlus, Plus, Save, Store } from 'lucide-react'
import { useEffect, useState } from 'react'
import { useForm } from 'react-hook-form'
import { z } from 'zod'
import { ErrorMessage, Loading, PageHeader } from '../components/ui'
import { api, assetUrl, formatMoney } from '../lib/api-client'
import type { ProductSummary } from '../types/api'

const productSchema = z.object({
  categoryId: z.string().uuid('Selecciona una categoria'), sku: z.string().min(3), title: z.string().min(3),
  description: z.string().min(10), price: z.coerce.number().positive(), currency: z.string().length(3),
  quantityOnHand: z.coerce.number().int().min(0), publish: z.boolean(), image: z.instanceof(FileList).optional(),
})
type ProductValues = z.infer<typeof productSchema>

export function AdminPage() {
  const [tab, setTab] = useState<'catalog' | 'create' | 'inventory'>('catalog')
  const client = useQueryClient()
  const categories = useQuery({ queryKey: ['categories'], queryFn: api.categories })
  const products = useQuery({ queryKey: ['admin-products'], queryFn: () => api.products(new URLSearchParams({ page: '1', pageSize: '50', sortBy: 'newest' })) })
  const [categoryName, setCategoryName] = useState('')
  const createCategory = useMutation({ mutationFn: () => api.createCategory(categoryName), onSuccess: () => { setCategoryName(''); client.invalidateQueries({ queryKey: ['categories'] }) } })
  return <div className="page-container admin-page"><PageHeader eyebrow="Operacion" title="Administrar tienda" />
    <div className="segmented-control" role="tablist"><button className={tab === 'catalog' ? 'active' : ''} onClick={() => setTab('catalog')}><Store size={17} /> Catalogo</button><button className={tab === 'create' ? 'active' : ''} onClick={() => setTab('create')}><PackagePlus size={17} /> Nuevo producto</button><button className={tab === 'inventory' ? 'active' : ''} onClick={() => setTab('inventory')}><Boxes size={17} /> Inventario</button></div>
    {tab === 'catalog' && <CatalogAdmin products={products.data?.items ?? []} loading={products.isLoading} />}
    {tab === 'create' && <div className="admin-two-column"><ProductForm categories={categories.data ?? []} onCreated={() => { client.invalidateQueries({ queryKey: ['admin-products'] }); client.invalidateQueries({ queryKey: ['products'] }); setTab('catalog') }} /><aside className="category-tool"><h2>Categorias</h2><p>Crea una categoria antes de registrar el producto.</p><div className="inline-form"><input value={categoryName} onChange={(event) => setCategoryName(event.target.value)} placeholder="Ej. Hogar" /><button className="icon-button add-button" onClick={() => createCategory.mutate()} disabled={categoryName.trim().length < 2 || createCategory.isPending} title="Crear categoria"><Plus size={19} /></button></div>{createCategory.error && <ErrorMessage error={createCategory.error} />}<ul>{categories.data?.map((category) => <li key={category.id}>{category.name}</li>)}</ul></aside></div>}
    {tab === 'inventory' && <InventoryTool products={products.data?.items ?? []} />}
  </div>
}

function CatalogAdmin({ products, loading }: { products: ProductSummary[]; loading: boolean }) {
  if (loading) return <Loading label="Cargando catalogo" />
  return <div className="admin-table-wrap"><table className="admin-table"><thead><tr><th>Producto</th><th>SKU</th><th>Categoria</th><th>Estado</th><th>Precio</th></tr></thead><tbody>{products.map((product) => <tr key={product.id}><td><div className="table-product"><img src={assetUrl(product.primaryImageUrl)} alt="" /><strong>{product.title}</strong></div></td><td>{product.sku}</td><td>{product.categoryName}</td><td><span className="status-badge">{statusLabel(product.status)}</span></td><td>{formatMoney(product.price, product.currency)}</td></tr>)}</tbody></table></div>
}

function ProductForm({ categories, onCreated }: { categories: { id: string; name: string }[]; onCreated: () => void }) {
  const form = useForm<ProductValues>({ resolver: zodResolver(productSchema), defaultValues: { categoryId: '', sku: '', title: '', description: '', price: 0, currency: 'USD', quantityOnHand: 0, publish: true } })
  const create = useMutation({
    mutationFn: async (value: ProductValues) => {
      let product = await api.createProduct({ categoryId: value.categoryId, sku: value.sku, title: value.title, description: value.description, price: value.price, currency: value.currency.toUpperCase() })
      const file = value.image?.item(0); if (file) await api.uploadProductImage(product.id, file, value.title)
      await api.setInventory(product.id, value.quantityOnHand)
      if (value.publish) product = await api.publishProduct(product.id)
      return product
    },
    onSuccess: () => { form.reset(); onCreated() },
  })
  return <form className="admin-form" onSubmit={form.handleSubmit((value) => create.mutate(value))}><div className="form-section-heading"><PackagePlus size={21} /><div><h2>Nuevo producto</h2><p>Descripcion comercial, imagen y stock inicial.</p></div></div>
    <div className="form-grid"><label>Titulo<input {...form.register('title')} />{form.formState.errors.title && <small className="field-error">{form.formState.errors.title.message}</small>}</label><label>SKU<input {...form.register('sku')} /></label><label>Categoria<select {...form.register('categoryId')}><option value="">Seleccionar</option>{categories.map((category) => <option key={category.id} value={category.id}>{category.name}</option>)}</select></label><label>Moneda<select {...form.register('currency')}><option value="USD">USD</option><option value="COP">COP</option><option value="EUR">EUR</option></select></label><label>Precio<input type="number" min="0.01" step="0.01" {...form.register('price')} /></label><label>Stock inicial<input type="number" min="0" {...form.register('quantityOnHand')} /></label></div>
    <label>Descripcion<textarea rows={5} {...form.register('description')} />{form.formState.errors.description && <small className="field-error">{form.formState.errors.description.message}</small>}</label>
    <label className="file-control"><ImagePlus size={20} /><span><strong>Fotografia</strong><small>PNG, JPG o WebP, maximo 5 MB</small></span><input type="file" accept="image/png,image/jpeg,image/webp" {...form.register('image')} /></label>
    <label className="checkbox-control"><input type="checkbox" {...form.register('publish')} /><span>Publicar al terminar</span></label>
    {create.error && <ErrorMessage error={create.error} />}<button className="button primary" disabled={create.isPending}><Save size={18} /> {create.isPending ? 'Guardando producto' : 'Guardar producto'}</button>
  </form>
}

function InventoryTool({ products }: { products: ProductSummary[] }) {
  const [productId, setProductId] = useState(products[0]?.id ?? '')
  const [quantity, setQuantity] = useState(0)
  useEffect(() => { if (!productId && products[0]) setProductId(products[0].id) }, [productId, products])
  const inventory = useQuery({ queryKey: ['inventory', productId], queryFn: () => api.inventory(productId), enabled: Boolean(productId) })
  const client = useQueryClient()
  const save = useMutation({ mutationFn: () => api.setInventory(productId, quantity), onSuccess: (value) => { client.setQueryData(['inventory', productId], value); setQuantity(value.quantityOnHand) } })
  return <section className="inventory-tool"><div className="form-section-heading"><Boxes size={21} /><div><h2>Ajustar inventario</h2><p>Inventario es la fuente de verdad para unidades disponibles.</p></div></div><label>Producto<select value={productId} onChange={(event) => setProductId(event.target.value)}>{products.map((product) => <option value={product.id} key={product.id}>{product.title} - {product.sku}</option>)}</select></label>{inventory.isLoading && <Loading label="Consultando stock" />}{inventory.data && <div className="stock-metrics"><div><span>En almacen</span><strong>{inventory.data.quantityOnHand}</strong></div><div><span>Reservado</span><strong>{inventory.data.quantityReserved}</strong></div><div><span>Disponible</span><strong>{inventory.data.quantityAvailable}</strong></div></div>}<div className="inline-form inventory-input"><label>Nueva cantidad<input type="number" min="0" value={quantity} onChange={(event) => setQuantity(Number(event.target.value))} /></label><button className="button primary compact" onClick={() => save.mutate()} disabled={!productId || save.isPending}>Actualizar</button></div>{(inventory.error || save.error) && <ErrorMessage error={inventory.error ?? save.error} />}</section>
}

function statusLabel(value: string | number) {
  if (typeof value === 'string') return value
  return ['Borrador', 'Publicado', 'Archivado'][value] ?? 'Desconocido'
}
