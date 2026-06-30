import { expect, test, type APIRequestContext } from '@playwright/test'

const gatewayUrl = 'http://127.0.0.1:5162'
const password = 'ClienteSaga123!'

test.describe('compensaciones de la saga @stack @compensation', () => {
  test.describe.configure({ mode: 'serial' })
  test.skip(() => process.env.E2E_REAL_API !== 'true', 'Requiere el stack real y los datos demo.')

  test('cancela la orden cuando el inventario no tiene stock', async ({ request }) => {
    test.setTimeout(90_000)
    const admin = await login(request, 'admin@ecommerce.local', 'Admin12345!')
    const customer = await createCustomer(request, `sin.stock.${Date.now()}@example.test`)
    const product = await productBySku(request, 'DEMO-TERRA-MUG')
    const original = await api(request, 'GET', `/api/inventory/products/${product.id}`)

    try {
      await api(request, 'PUT', `/api/inventory/products/${product.id}`, admin, { quantityOnHand: 0 })
      const order = await api(request, 'POST', '/api/orders', customer, {
        items: [{ productId: product.id, quantity: 1 }],
      })

      const cancelled = await waitForOrderStatus(request, customer, order.id, 'Cancelled')
      expect(cancelled.cancellationReason).toMatch(/stock|inventario|disponible/i)

      const inventory = await api(request, 'GET', `/api/inventory/products/${product.id}`)
      expect(inventory).toMatchObject({ quantityOnHand: 0, quantityReserved: 0, quantityAvailable: 0 })

      const reservation = await rawApi(request, 'GET', `/api/inventory/reservations/${order.id}`, admin)
      expect(reservation.status()).toBe(404)
    } finally {
      await api(request, 'PUT', `/api/inventory/products/${product.id}`, admin, {
        quantityOnHand: original.quantityOnHand,
      })
    }
  })

  test('libera la reserva cuando el pago es rechazado', async ({ request }) => {
    test.setTimeout(90_000)
    const admin = await login(request, 'admin@ecommerce.local', 'Admin12345!')
    const customer = await createCustomer(request, `pago.rechazado.${Date.now()}@example.test`)
    const product = await productBySku(request, 'DEMO-LUMA-LAMP')
    const original = await api(request, 'GET', `/api/inventory/products/${product.id}`)

    try {
      await api(request, 'PUT', `/api/inventory/products/${product.id}`, admin, { quantityOnHand: 10 })
      const order = await api(request, 'POST', '/api/orders', customer, {
        items: [{ productId: product.id, quantity: 1 }],
      })

      await waitForOrderStatus(request, customer, order.id, 'AwaitingPayment')
      await expect.poll(async () => {
        const inventory = await api(request, 'GET', `/api/inventory/products/${product.id}`)
        return inventory.quantityReserved
      }, eventually()).toBe(1)

      const payment = await api(request, 'POST', `/api/payments/${order.id}/fail`, customer, {
        reason: 'Pago rechazado por prueba de compensacion.',
      })
      expect(statusName(payment.status, ['Pending', 'Succeeded', 'Failed'])).toBe('Failed')

      const cancelled = await waitForOrderStatus(request, customer, order.id, 'Cancelled')
      expect(cancelled.cancellationReason).toContain('Pago rechazado por prueba de compensacion.')

      await expect.poll(async () => {
        const reservation = await api(request, 'GET', `/api/inventory/reservations/${order.id}`, admin)
        return statusName(reservation.status, ['Active', 'Committed', 'Released'])
      }, eventually()).toBe('Released')

      const inventory = await api(request, 'GET', `/api/inventory/products/${product.id}`)
      expect(inventory).toMatchObject({ quantityOnHand: 10, quantityReserved: 0, quantityAvailable: 10 })
    } finally {
      await api(request, 'PUT', `/api/inventory/products/${product.id}`, admin, {
        quantityOnHand: original.quantityOnHand,
      })
    }
  })
})

async function createCustomer(request: APIRequestContext, email: string) {
  await api(request, 'POST', '/api/auth/register', undefined, {
    email,
    password,
    fullName: 'Cliente Saga',
    confirmationBaseUrl: 'http://127.0.0.1:4173/confirm-email',
  })
  const confirmationUrl = await waitForConfirmationUrl(request, email)
  const confirmation = new URL(confirmationUrl)
  await api(request, 'GET', `${confirmation.pathname}${confirmation.search}`)
  return login(request, email, password)
}

async function login(request: APIRequestContext, email: string, loginPassword: string) {
  const session = await api(request, 'POST', '/api/auth/login', undefined, { email, password: loginPassword })
  return session.accessToken as string
}

async function productBySku(request: APIRequestContext, sku: string) {
  const result = await api(request, 'GET', `/api/catalog/products?page=1&pageSize=100&search=${encodeURIComponent(sku)}`)
  const product = result.items.find((item: { sku: string }) => item.sku === sku)
  expect(product, `No se encontro el producto demo ${sku}`).toBeDefined()
  return product
}

async function waitForOrderStatus(request: APIRequestContext, token: string, orderId: string, expected: string) {
  let order: Record<string, unknown> = {}
  await expect.poll(async () => {
    order = await api(request, 'GET', `/api/orders/${orderId}`, token)
    return statusName(order.status, ['PendingStock', 'AwaitingPayment', 'PaymentConfirmed', 'Shipped', 'Delivered', 'Cancelled'])
  }, eventually()).toBe(expected)
  return order
}

async function waitForConfirmationUrl(request: APIRequestContext, email: string) {
  let confirmationUrl = ''
  await expect.poll(async () => {
    const response = await request.get(`http://127.0.0.1:8025/api/v2/search?kind=to&query=${encodeURIComponent(email)}&limit=10`)
    if (!response.ok()) return ''
    const result = await response.json() as { items?: { Content?: { Body?: string } }[] }
    const body = decodeQuotedPrintable(result.items?.[0]?.Content?.Body ?? '')
    confirmationUrl = body.match(/href="([^"]+)"/i)?.[1]?.replaceAll('&amp;', '&') ?? ''
    return confirmationUrl
  }, eventually(60_000)).not.toBe('')
  return confirmationUrl
}

async function api(request: APIRequestContext, method: string, path: string, token?: string, data?: unknown) {
  const response = await rawApi(request, method, path, token, data)
  if (!response.ok()) {
    throw new Error(`${method} ${path} failed with ${response.status()}: ${await response.text()}`)
  }
  return response.json()
}

function rawApi(request: APIRequestContext, method: string, path: string, token?: string, data?: unknown) {
  return request.fetch(`${gatewayUrl}${path}`, {
    method,
    data,
    headers: token ? { Authorization: `Bearer ${token}` } : undefined,
  })
}

function statusName(value: unknown, names: string[]) {
  return typeof value === 'number' ? names[value] : value
}

function eventually(timeout = 45_000) {
  return { timeout, intervals: [250, 500, 1000, 2000] }
}

function decodeQuotedPrintable(value: string) {
  return value
    .replace(/=\r?\n/g, '')
    .replace(/=([0-9a-f]{2})/gi, (_, hex: string) => String.fromCharCode(Number.parseInt(hex, 16)))
}
