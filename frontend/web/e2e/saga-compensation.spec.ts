import { expect, test } from '@playwright/test'
import { api, createCustomer, eventually, login, rawApi, statusName } from './support/real-stack'

const password = 'ClienteSaga123!'

test.describe('compensaciones de la saga @stack @compensation', () => {
  test.describe.configure({ mode: 'serial' })
  test.skip(() => process.env.E2E_REAL_API !== 'true', 'Requiere el stack real y los datos demo.')

  test('cancela la orden cuando el inventario no tiene stock', async ({ request }) => {
    test.setTimeout(90_000)
    const admin = await login(request, 'admin@ecommerce.local', 'Admin12345!')
    const customer = (await createCustomer(request, `sin.stock.${Date.now()}@example.test`, password)).token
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
    const customer = (await createCustomer(request, `pago.rechazado.${Date.now()}@example.test`, password)).token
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
      }, eventually()).toBe(original.quantityReserved + 1)
      await waitForPayment(request, customer, order.id)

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
      expect(inventory).toMatchObject({
        quantityOnHand: 10,
        quantityReserved: original.quantityReserved,
        quantityAvailable: 10 - original.quantityReserved,
      })
    } finally {
      await api(request, 'PUT', `/api/inventory/products/${product.id}`, admin, {
        quantityOnHand: original.quantityOnHand,
      })
    }
  })
})

async function productBySku(request: Parameters<typeof api>[0], sku: string) {
  const result = await api(request, 'GET', `/api/catalog/products?page=1&pageSize=100&search=${encodeURIComponent(sku)}`)
  const product = result.items.find((item: { sku: string }) => item.sku === sku)
  expect(product, `No se encontro el producto demo ${sku}`).toBeDefined()
  return product
}

async function waitForOrderStatus(request: Parameters<typeof api>[0], token: string, orderId: string, expected: string) {
  let order: Record<string, unknown> = {}
  await expect.poll(async () => {
    order = await api(request, 'GET', `/api/orders/${orderId}`, token)
    return statusName(order.status, ['PendingStock', 'AwaitingPayment', 'PaymentConfirmed', 'Shipped', 'Delivered', 'Cancelled'])
  }, eventually()).toBe(expected)
  return order
}

async function waitForPayment(request: Parameters<typeof api>[0], token: string, orderId: string) {
  await expect.poll(async () => {
    const response = await rawApi(request, 'GET', `/api/payments/${orderId}`, token)
    return response.ok() ? 'ready' : response.status()
  }, eventually()).toBe('ready')
}
