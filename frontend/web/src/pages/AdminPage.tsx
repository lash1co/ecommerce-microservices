import { zodResolver } from '@hookform/resolvers/zod'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import {
  Archive, Boxes, Edit3, ImagePlus, PackagePlus, Plus, RotateCcw, Save, Send,
  Store, Trash2, Upload, X,
} from 'lucide-react'
import { useEffect, useState } from 'react'
import { useForm } from 'react-hook-form'
import { z } from 'zod'
import { EmptyState, ErrorMessage, Loading, PageHeader } from '../components/ui'
import { api, assetUrl, formatMoney } from '../lib/api-client'
import type { Category, Product, ProductSummary } from '../types/api'

const productSchema = z.object({
  categoryId: z.string().uuid('Selecciona una categoria'),
  sku: z.string().min(3),
  title: z.string().min(3),
  description: z.string().min(10),
  price: z.coerce.number().positive(),
  currency: z.string().length(3),
  quantityOnHand: z.coerce.number().int().min(0),
  publish: z.boolean(),
  image: z.instanceof(FileList).optional(),
})

const editSchema = productSchema.pick({
  categoryId: true,
  title: true,
  description: true,
  price: true,
  currency: true,
})

type ProductValues = z.infer<typeof productSchema>
type EditValues = z.infer<typeof editSchema>
type AdminTab = 'catalog' | 'create' | 'inventory'

export function AdminPage() {
  const [tab, setTab] = useState<AdminTab>('catalog')
  const [editingId, setEditingId] = useState<string>()
  const client = useQueryClient()
  const categories = useQuery({ queryKey: ['categories'], queryFn: api.categories })
  const products = useQuery({
    queryKey: ['admin-products'],
    queryFn: () => api.products(new URLSearchParams({ page: '1', pageSize: '50', sortBy: 'newest' })),
  })
  const [categoryName, setCategoryName] = useState('')
  const createCategory = useMutation({
    mutationFn: () => api.createCategory(categoryName),
    onSuccess: () => {
      setCategoryName('')
      client.invalidateQueries({ queryKey: ['categories'] })
    },
  })
  const refreshCatalog = () => {
    client.invalidateQueries({ queryKey: ['admin-products'] })
    client.invalidateQueries({ queryKey: ['products'] })
  }

  return <div className="page-container admin-page">
    <PageHeader eyebrow="Operacion" title="Administrar tienda" />
    <div className="segmented-control" role="tablist">
      <button className={tab === 'catalog' ? 'active' : ''} onClick={() => setTab('catalog')}><Store size={17} /> Catalogo</button>
      <button className={tab === 'create' ? 'active' : ''} onClick={() => setTab('create')}><PackagePlus size={17} /> Nuevo producto</button>
      <button className={tab === 'inventory' ? 'active' : ''} onClick={() => setTab('inventory')}><Boxes size={17} /> Inventario</button>
    </div>

    {tab === 'catalog' && <>
      <CatalogAdmin
        products={products.data?.items ?? []}
        loading={products.isLoading}
        onEdit={setEditingId}
        onChanged={refreshCatalog}
      />
      {editingId && <ProductEditor
        productId={editingId}
        categories={categories.data ?? []}
        onClose={() => setEditingId(undefined)}
        onChanged={refreshCatalog}
      />}
    </>}

    {tab === 'create' && <div className="admin-two-column">
      <ProductForm categories={categories.data ?? []} onCreated={() => {
        refreshCatalog()
        setTab('catalog')
      }} />
      <aside className="category-tool">
        <h2>Categorias</h2>
        <p>Crea una categoria antes de registrar el producto.</p>
        <div className="inline-form">
          <input value={categoryName} onChange={(event) => setCategoryName(event.target.value)} placeholder="Ej. Hogar" />
          <button className="icon-button add-button" onClick={() => createCategory.mutate()} disabled={categoryName.trim().length < 2 || createCategory.isPending} title="Crear categoria"><Plus size={19} /></button>
        </div>
        {createCategory.error && <ErrorMessage error={createCategory.error} />}
        <ul>{categories.data?.map((category) => <li key={category.id}>{category.name}</li>)}</ul>
      </aside>
    </div>}

    {tab === 'inventory' && <InventoryTool products={products.data?.items ?? []} />}
  </div>
}

function CatalogAdmin({ products, loading, onEdit, onChanged }: {
  products: ProductSummary[]
  loading: boolean
  onEdit: (id: string) => void
  onChanged: () => void
}) {
  const lifecycle = useMutation<unknown, Error, { product: ProductSummary; action: 'publish' | 'archive' | 'restore' | 'delete' }>({
    mutationFn: ({ product, action }: { product: ProductSummary; action: 'publish' | 'archive' | 'restore' | 'delete' }) => {
      if (action === 'delete') {
        const confirmed = window.confirm(`Eliminar permanentemente "${product.title}"? Sus imagenes tambien se borraran y esta accion no se puede deshacer.`)
        if (!confirmed) return Promise.reject(new CancelledAction())
      }
      return {
        publish: api.publishProduct,
        archive: api.archiveProduct,
        restore: api.restoreProduct,
        delete: api.deleteProduct,
      }[action](product.id)
    },
    onSuccess: onChanged,
  })

  if (loading) return <Loading label="Cargando catalogo" />
  if (products.length === 0) return <EmptyState icon={<PackagePlus size={30} />} title="Catalogo vacio" message="Crea el primer producto para comenzar." />

  return <div className="admin-table-wrap"><table className="admin-table">
    <thead><tr><th>Producto</th><th>SKU</th><th>Categoria</th><th>Estado</th><th>Precio</th><th><span className="sr-only">Acciones</span></th></tr></thead>
    <tbody>{products.map((product) => {
      const status = statusLabel(product.status)
      return <tr key={product.id}>
        <td><div className="table-product"><img src={assetUrl(product.primaryImageUrl)} alt="" /><strong>{product.title}</strong></div></td>
        <td>{product.sku}</td><td>{product.categoryName}</td>
        <td><span className={`status-badge status-${status.toLowerCase()}`}>{status}</span></td>
        <td>{formatMoney(product.price, product.currency)}</td>
        <td><div className="table-actions">
          {status !== 'Archived' && <button className="icon-button small" onClick={() => onEdit(product.id)} title="Editar producto" aria-label={`Editar ${product.title}`}><Edit3 size={16} /></button>}
          {status === 'Draft' && <button className="icon-button small" onClick={() => lifecycle.mutate({ product, action: 'publish' })} title="Publicar producto" aria-label={`Publicar ${product.title}`}><Send size={16} /></button>}
          {status !== 'Archived' && <button className="icon-button small" onClick={() => lifecycle.mutate({ product, action: 'archive' })} title="Archivar producto" aria-label={`Archivar ${product.title}`}><Archive size={16} /></button>}
          {status === 'Archived' && <button className="icon-button small" onClick={() => lifecycle.mutate({ product, action: 'restore' })} title="Restaurar como borrador" aria-label={`Restaurar ${product.title}`}><RotateCcw size={16} /></button>}
          {status === 'Archived' && <button className="icon-button small danger-icon" onClick={() => lifecycle.mutate({ product, action: 'delete' })} title="Eliminar permanentemente" aria-label={`Eliminar permanentemente ${product.title}`}><Trash2 size={16} /></button>}
        </div></td>
      </tr>
    })}</tbody>
  </table>{lifecycle.error && !(lifecycle.error instanceof CancelledAction) && <ErrorMessage error={lifecycle.error} />}</div>
}

function ProductEditor({ productId, categories, onClose, onChanged }: {
  productId: string
  categories: Category[]
  onClose: () => void
  onChanged: () => void
}) {
  const client = useQueryClient()
  const product = useQuery({ queryKey: ['admin-product', productId], queryFn: () => api.product(productId) })
  const form = useForm<EditValues>({ resolver: zodResolver(editSchema) })
  const [newImage, setNewImage] = useState<File>()
  useEffect(() => {
    if (!product.data) return
    form.reset({
      categoryId: product.data.category.id,
      title: product.data.title,
      description: product.data.description,
      price: product.data.price,
      currency: product.data.currency,
    })
  }, [form, product.data])

  const refresh = async () => {
    await client.invalidateQueries({ queryKey: ['admin-product', productId] })
    onChanged()
  }
  const save = useMutation({
    mutationFn: (value: EditValues) => api.updateProduct(productId, { ...value, currency: value.currency.toUpperCase() }),
    onSuccess: refresh,
  })
  const upload = useMutation({
    mutationFn: () => {
      if (!newImage) throw new Error('Selecciona una imagen.')
      return api.uploadProductImage(productId, newImage, form.getValues('title'))
    },
    onSuccess: async () => { setNewImage(undefined); await refresh() },
  })
  const removeImage = useMutation({
    mutationFn: (imageId: string) => api.deleteProductImage(productId, imageId),
    onSuccess: refresh,
  })

  return <section className="product-editor" aria-label="Editar producto">
    <div className="editor-heading"><div><p className="eyebrow">Producto seleccionado</p><h2>Editar producto</h2></div><button className="icon-button" onClick={onClose} aria-label="Cerrar editor"><X size={19} /></button></div>
    {product.isLoading && <Loading label="Cargando producto" />}
    {product.error && <ErrorMessage error={product.error} />}
    {product.data && <div className="editor-layout">
      <form className="admin-form editor-form" onSubmit={form.handleSubmit((value) => save.mutate(value))}>
        <div className="form-grid">
          <label>Titulo<input {...form.register('title')} /></label>
          <label>SKU<input value={product.data.sku} disabled /></label>
          <label>Categoria<select {...form.register('categoryId')}>{categories.map((category) => <option key={category.id} value={category.id}>{category.name}</option>)}</select></label>
          <label>Moneda<select {...form.register('currency')}><option value="USD">USD</option><option value="COP">COP</option><option value="EUR">EUR</option></select></label>
          <label>Precio<input type="number" min="0.01" step="0.01" {...form.register('price')} /></label>
        </div>
        <label>Descripcion<textarea rows={5} {...form.register('description')} /></label>
        {(save.error || form.formState.errors.root) && <ErrorMessage error={save.error ?? form.formState.errors.root} />}
        <button className="button primary" disabled={save.isPending}><Save size={18} /> Guardar cambios</button>
      </form>
      <div className="image-manager">
        <h3>Imagenes</h3>
        <div className="image-list">{product.data.images.map((image) => <div className="managed-image" key={image.id}>
          <img src={assetUrl(image.url)} alt={image.altText} />
          <button className="icon-button small danger-icon" onClick={() => removeImage.mutate(image.id)} title="Eliminar imagen" aria-label={`Eliminar imagen ${image.altText}`}><Trash2 size={16} /></button>
        </div>)}</div>
        <label className="file-control"><ImagePlus size={20} /><span><strong>Nueva imagen</strong><small>PNG, JPG o WebP</small></span><input type="file" accept="image/png,image/jpeg,image/webp" onChange={(event) => setNewImage(event.target.files?.[0])} /></label>
        <button className="button secondary compact" onClick={() => upload.mutate()} disabled={!newImage || upload.isPending}><Upload size={17} /> Subir imagen</button>
        {(upload.error || removeImage.error) && <ErrorMessage error={upload.error ?? removeImage.error} />}
      </div>
    </div>}
  </section>
}

function ProductForm({ categories, onCreated }: { categories: Category[]; onCreated: () => void }) {
  const form = useForm<ProductValues>({ resolver: zodResolver(productSchema), defaultValues: { categoryId: '', sku: '', title: '', description: '', price: 0, currency: 'USD', quantityOnHand: 0, publish: true } })
  const create = useMutation({
    mutationFn: async (value: ProductValues) => {
      let product = await api.createProduct({ categoryId: value.categoryId, sku: value.sku, title: value.title, description: value.description, price: value.price, currency: value.currency.toUpperCase() })
      const file = value.image?.item(0)
      if (file) await api.uploadProductImage(product.id, file, value.title)
      await api.setInventory(product.id, value.quantityOnHand)
      if (value.publish) product = await api.publishProduct(product.id)
      return product
    },
    onSuccess: () => { form.reset(); onCreated() },
  })
  return <form className="admin-form" onSubmit={form.handleSubmit((value) => create.mutate(value))}>
    <div className="form-section-heading"><PackagePlus size={21} /><div><h2>Nuevo producto</h2><p>Descripcion comercial, imagen y stock inicial.</p></div></div>
    <div className="form-grid"><label>Titulo<input {...form.register('title')} />{form.formState.errors.title && <small className="field-error">{form.formState.errors.title.message}</small>}</label><label>SKU<input {...form.register('sku')} /></label><label>Categoria<select {...form.register('categoryId')}><option value="">Seleccionar</option>{categories.map((category) => <option key={category.id} value={category.id}>{category.name}</option>)}</select></label><label>Moneda<select {...form.register('currency')}><option value="USD">USD</option><option value="COP">COP</option><option value="EUR">EUR</option></select></label><label>Precio<input type="number" min="0.01" step="0.01" {...form.register('price')} /></label><label>Stock inicial<input type="number" min="0" {...form.register('quantityOnHand')} /></label></div>
    <label>Descripcion<textarea rows={5} {...form.register('description')} />{form.formState.errors.description && <small className="field-error">{form.formState.errors.description.message}</small>}</label>
    <label className="file-control"><ImagePlus size={20} /><span><strong>Fotografia</strong><small>PNG, JPG o WebP, maximo 5 MB</small></span><input type="file" accept="image/png,image/jpeg,image/webp" {...form.register('image')} /></label>
    <label className="checkbox-control"><input type="checkbox" {...form.register('publish')} /><span>Publicar al terminar</span></label>
    {create.error && <ErrorMessage error={create.error} />}<button className="button primary" disabled={create.isPending}><Save size={18} /> {create.isPending ? 'Guardando producto' : 'Guardar producto'}</button>
  </form>
}

function InventoryTool({ products }: { products: ProductSummary[] }) {
  const activeProducts = products.filter((product) => statusLabel(product.status) !== 'Archived')
  const [productId, setProductId] = useState(activeProducts[0]?.id ?? '')
  const [quantity, setQuantity] = useState(0)
  useEffect(() => { if (!productId && activeProducts[0]) setProductId(activeProducts[0].id) }, [productId, activeProducts])
  const inventory = useQuery({ queryKey: ['inventory', productId], queryFn: () => api.inventory(productId), enabled: Boolean(productId) })
  const client = useQueryClient()
  const save = useMutation({ mutationFn: () => api.setInventory(productId, quantity), onSuccess: (value) => { client.setQueryData(['inventory', productId], value); setQuantity(value.quantityOnHand) } })
  return <section className="inventory-tool"><div className="form-section-heading"><Boxes size={21} /><div><h2>Ajustar inventario</h2><p>Inventario es la fuente de verdad para unidades disponibles.</p></div></div><label>Producto<select value={productId} onChange={(event) => setProductId(event.target.value)}>{activeProducts.map((product) => <option value={product.id} key={product.id}>{product.title} - {product.sku}</option>)}</select></label>{inventory.isLoading && <Loading label="Consultando stock" />}{inventory.data && <div className="stock-metrics"><div><span>En almacen</span><strong>{inventory.data.quantityOnHand}</strong></div><div><span>Reservado</span><strong>{inventory.data.quantityReserved}</strong></div><div><span>Disponible</span><strong>{inventory.data.quantityAvailable}</strong></div></div>}<div className="inline-form inventory-input"><label>Nueva cantidad<input type="number" min="0" value={quantity} onChange={(event) => setQuantity(Number(event.target.value))} /></label><button className="button primary compact" onClick={() => save.mutate()} disabled={!productId || save.isPending}>Actualizar</button></div>{(inventory.error || save.error) && <ErrorMessage error={inventory.error ?? save.error} />}</section>
}

function statusLabel(value: string | number) {
  if (typeof value === 'string') return value
  return ({ 1: 'Draft', 2: 'Published', 3: 'Archived' } as Record<number, string>)[value] ?? 'Unknown'
}

class CancelledAction extends Error {}
