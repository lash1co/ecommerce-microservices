import type { Page, Route } from '@playwright/test'

const apiOrigin = 'http://localhost:5162'
const now = '2026-06-29T12:00:00Z'

export const category = {
  id: 'aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa',
  name: 'Tecnologia',
  slug: 'tecnologia',
}

export const product = {
  id: '11111111-1111-4111-8111-111111111111',
  sku: 'AUD-100',
  title: 'Audifonos de estudio',
  description: 'Audifonos comodos para trabajo, musica y llamadas diarias.',
  price: 129.9,
  currency: 'USD',
  status: 'Published',
  categoryId: category.id,
  categoryName: category.name,
  primaryImageUrl: null,
}

export function session(role: 'Customer' | 'Admin' = 'Customer') {
  return {
    userId: role === 'Admin' ? 'admin-user' : 'customer-user',
    email: role === 'Admin' ? 'admin@mercadonorte.test' : 'cliente@mercadonorte.test',
    fullName: role === 'Admin' ? 'Ana Administradora' : 'Camila Cliente',
    roles: [role],
    accessToken: `e2e-${role.toLowerCase()}-token`,
    expiresOnUtc: '2027-06-29T12:00:00Z',
  }
}

export async function authenticate(page: Page, role: 'Customer' | 'Admin' = 'Customer') {
  const value = JSON.stringify({ state: { session: session(role) }, version: 0 })
  await page.addInitScript((storedSession) => localStorage.setItem('ecommerce-auth', storedSession), value)
}

export async function installApiMocks(page: Page) {
  let basket = createBasket(1)
  const orders: unknown[] = []
  let catalogProduct = { ...product, category, images: [] as { id: string; url: string; altText: string; displayOrder: number }[], createdOnUtc: now, updatedOnUtc: now }
  let productDeleted = false

  await page.route(`${apiOrigin}/api/**`, async (route) => {
    const request = route.request()
    const url = new URL(request.url())
    const path = url.pathname
    const method = request.method()

    if (method === 'GET' && path === '/api/catalog/categories') return respond(route, [category])
    if (method === 'GET' && path === '/api/catalog/products') {
      const items = url.searchParams.get('search') === 'sin-resultados' || productDeleted ? [] : [{ ...catalogProduct, primaryImageUrl: catalogProduct.images[0]?.url ?? null }]
      return respond(route, { items, page: 1, pageSize: 12, totalCount: items.length, totalPages: 1 })
    }
    if (method === 'GET' && path === `/api/catalog/products/${product.id}`) {
      return productDeleted ? respond(route, { title: 'Resource not found', status: 404 }, 404) : respond(route, catalogProduct)
    }
    if (method === 'PUT' && path === `/api/catalog/products/${product.id}`) {
      catalogProduct = { ...catalogProduct, ...(request.postDataJSON() as object), updatedOnUtc: now }
      return respond(route, catalogProduct)
    }
    if (method === 'POST' && path === `/api/catalog/products/${product.id}/publish`) {
      catalogProduct = { ...catalogProduct, status: 'Published' }
      return respond(route, catalogProduct)
    }
    if (method === 'POST' && path === `/api/catalog/products/${product.id}/archive`) {
      catalogProduct = { ...catalogProduct, status: 'Archived' }
      return respond(route, catalogProduct)
    }
    if (method === 'POST' && path === `/api/catalog/products/${product.id}/restore`) {
      catalogProduct = { ...catalogProduct, status: 'Draft' }
      return respond(route, catalogProduct)
    }
    if (method === 'DELETE' && path === `/api/catalog/products/${product.id}`) {
      productDeleted = true
      return respond(route, undefined, 204)
    }
    if (method === 'DELETE' && path.startsWith(`/api/catalog/products/${product.id}/images/`)) {
      catalogProduct = { ...catalogProduct, images: [] }
      return respond(route, undefined, 204)
    }
    if (method === 'POST' && path === '/api/auth/login') return respond(route, session())
    if (method === 'GET' && path === '/api/basket') return respond(route, basket)
    if (method === 'POST' && path === '/api/basket/items') {
      basket = createBasket(basket.items[0]?.quantity ? basket.items[0].quantity + 1 : 1)
      return respond(route, basket)
    }
    if (method === 'PUT' && path === `/api/basket/items/${product.id}`) {
      const body = request.postDataJSON() as { quantity: number }
      basket = createBasket(body.quantity)
      return respond(route, basket)
    }
    if (method === 'DELETE' && path === `/api/basket/items/${product.id}`) {
      basket = createBasket(0)
      return respond(route, basket)
    }
    if (method === 'DELETE' && path === '/api/basket') {
      basket = createBasket(0)
      return respond(route, undefined, 204)
    }
    if (method === 'POST' && path === '/api/orders') {
      const order = {
        id: '22222222-2222-4222-8222-222222222222', customerId: 'customer-user', currency: 'USD',
        total: basket.total, status: 'PendingStock', cancellationReason: null, createdOnUtc: now,
        updatedOnUtc: now, deliveredOnUtc: null,
        items: basket.items.map((item) => ({ productId: item.productId, title: item.title, unitPrice: item.unitPrice, quantity: item.quantity, lineTotal: item.lineTotal })),
      }
      orders.push(order)
      return respond(route, order, 201)
    }
    if (method === 'GET' && path === '/api/orders') return respond(route, orders)
    if (method === 'GET' && path === '/api/reviews/me') return respond(route, [])
    if (method === 'GET' && path.startsWith('/api/reviews/products/')) {
      return respond(route, { productId: product.id, averageRating: 0, totalCount: 0, page: 1, pageSize: 20, items: [] })
    }
    if (method === 'GET' && path === '/api/notifications') return respond(route, [])
    if (method === 'GET' && path === `/api/inventory/products/${product.id}`) {
      return respond(route, { productId: product.id, quantityOnHand: 12, quantityReserved: 2, quantityAvailable: 10, updatedOnUtc: now })
    }

    return respond(route, { title: `E2E mock missing for ${method} ${path}`, status: 404 }, 404)
  })
}

function createBasket(quantity: number) {
  const items = quantity > 0 ? [{
    productId: product.id, title: product.title, unitPrice: product.price, currency: product.currency,
    imageUrl: null, quantity, lineTotal: product.price * quantity,
  }] : []
  return {
    customerId: 'customer-user', items, totalItems: quantity, total: product.price * quantity,
    currency: quantity > 0 ? product.currency : null, updatedOnUtc: now,
  }
}

async function respond(route: Route, body: unknown, status = 200) {
  await route.fulfill({ status, contentType: 'application/json', body: status === 204 ? '' : JSON.stringify(body) })
}
