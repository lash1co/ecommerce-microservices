import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Filter, PackageSearch, Search, SlidersHorizontal, X } from 'lucide-react'
import { FormEvent, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { ProductGrid } from '../components/ProductGrid'
import { EmptyState, ErrorMessage, Loading } from '../components/ui'
import { api } from '../lib/api-client'
import { useAuthStore } from '../store/auth-store'

export function CatalogPage() {
  const [params, setParams] = useSearchParams()
  const [search, setSearch] = useState(params.get('search') ?? '')
  const [filtersOpen, setFiltersOpen] = useState(false)
  const session = useAuthStore((state) => state.session)
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const categories = useQuery({ queryKey: ['categories'], queryFn: api.categories })
  const products = useQuery({
    queryKey: ['products', params.toString()],
    queryFn: () => {
      const query = new URLSearchParams(params)
      query.set('pageSize', '12'); if (!query.has('page')) query.set('page', '1'); if (!query.has('sortBy')) query.set('sortBy', 'newest')
      return api.products(query)
    },
  })
  const add = useMutation({
    mutationFn: (id: string) => api.addBasketItem(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['basket'] }),
  })

  const update = (name: string, value: string) => {
    const next = new URLSearchParams(params)
    value ? next.set(name, value) : next.delete(name)
    next.set('page', '1'); setParams(next)
  }
  const submitSearch = (event: FormEvent) => { event.preventDefault(); update('search', search.trim()) }
  const clear = () => { setSearch(''); setParams({ sortBy: 'newest', page: '1' }) }
  const activeFilters = ['categoryId', 'minimumPrice', 'maximumPrice'].filter((key) => params.has(key)).length
  const handleAdd = (id: string) => session ? add.mutate(id) : navigate('/login', { state: { from: '/' } })

  return (
    <div className="catalog-page">
      <section className="catalog-heading">
        <div className="catalog-title-block">
          <p className="eyebrow">Seleccion curada</p>
          <h1>Productos para todos los dias</h1>
          <p>Compra con inventario verificado, pago seguro simulado y seguimiento claro.</p>
        </div>
        <form className="catalog-search" onSubmit={submitSearch} role="search">
          <Search size={20} /><input value={search} onChange={(event) => setSearch(event.target.value)} placeholder="Buscar por nombre o descripcion" aria-label="Buscar productos" />
          {search && <button type="button" className="icon-button small" onClick={() => { setSearch(''); update('search', '') }} aria-label="Limpiar busqueda"><X size={17} /></button>}
          <button className="button primary compact" type="submit">Buscar</button>
        </form>
      </section>

      <div className="catalog-toolbar">
        <button className="button secondary compact filter-toggle" onClick={() => setFiltersOpen((value) => !value)}><Filter size={18} /> Filtros {activeFilters > 0 && <span className="inline-count">{activeFilters}</span>}</button>
        <p><strong>{products.data?.totalCount ?? 0}</strong> resultados</p>
        <label className="select-control"><span>Ordenar</span><select value={params.get('sortBy') ?? 'newest'} onChange={(event) => update('sortBy', event.target.value)}><option value="newest">Mas recientes</option><option value="price-asc">Menor precio</option><option value="price-desc">Mayor precio</option><option value="title-asc">Nombre A-Z</option></select></label>
      </div>

      <div className="catalog-layout">
        <aside className={filtersOpen ? 'filters-panel is-open' : 'filters-panel'}>
          <div className="panel-heading"><div><SlidersHorizontal size={18} /><strong>Filtrar</strong></div>{activeFilters > 0 && <button className="text-button" onClick={clear}>Limpiar</button>}</div>
          <label>Categoria<select value={params.get('categoryId') ?? ''} onChange={(event) => update('categoryId', event.target.value)}><option value="">Todas</option>{categories.data?.map((category) => <option key={category.id} value={category.id}>{category.name}</option>)}</select></label>
          <div className="price-fields"><label>Precio minimo<input type="number" min="0" value={params.get('minimumPrice') ?? ''} onChange={(event) => update('minimumPrice', event.target.value)} placeholder="0" /></label><label>Precio maximo<input type="number" min="0" value={params.get('maximumPrice') ?? ''} onChange={(event) => update('maximumPrice', event.target.value)} placeholder="1000" /></label></div>
          <button className="button primary filter-apply" onClick={() => setFiltersOpen(false)}>Ver resultados</button>
        </aside>
        <section className="catalog-results">
          {add.error && <ErrorMessage error={add.error} />}
          {products.isLoading && <Loading label="Cargando productos" />}
          {products.error && <ErrorMessage error={products.error} />}
          {products.data && products.data.items.length > 0 && <ProductGrid products={products.data.items} onAdd={handleAdd} addingId={add.isPending ? add.variables : undefined} />}
          {products.data?.items.length === 0 && <EmptyState icon={<PackageSearch size={30} />} title="No encontramos productos" message="Prueba con otros filtros o una busqueda mas amplia." action={<button className="button secondary" onClick={clear}>Limpiar filtros</button>} />}
          {products.data && products.data.totalPages > 1 && <div className="pagination"><button className="button secondary compact" disabled={products.data.page <= 1} onClick={() => update('page', String(products.data!.page - 1))}>Anterior</button><span>Pagina {products.data.page} de {products.data.totalPages}</span><button className="button secondary compact" disabled={products.data.page >= products.data.totalPages} onClick={() => update('page', String(products.data!.page + 1))}>Siguiente</button></div>}
        </section>
      </div>
    </div>
  )
}
