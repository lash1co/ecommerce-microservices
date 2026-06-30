import { expect, test } from '@playwright/test'
import { api, createCustomer, eventually, publishRabbitEvent } from './support/real-stack'

test('publica por RabbitMQ y deduplica entregas mediante Inbox @stack @messaging', async ({ request }) => {
  test.skip(process.env.E2E_REAL_API !== 'true', 'Requiere el stack real y los datos demo.')
  test.setTimeout(90_000)

  const email = `mensajeria.${Date.now()}@example.test`
  const customer = await createCustomer(request, email, 'ClienteMensajeria123!')
  const eventId = crypto.randomUUID()
  const orderId = crypto.randomUUID()
  const eventType = 'ordering.order-cancelled.v1'
  const payload = {
    id: eventId,
    occurredOnUtc: new Date().toISOString(),
    eventType,
    orderId,
    customerId: customer.userId,
    reason: 'Prueba de entrega duplicada.',
  }

  await publishRabbitEvent(request, eventType, eventId, payload)
  await publishRabbitEvent(request, eventType, eventId, payload)

  await expect.poll(async () => {
    const notifications = await api(request, 'GET', '/api/notifications', customer.token)
    return notifications.filter((item: { id: string }) => item.id === eventId).length
  }, eventually()).toBe(1)

  await expect.poll(async () => {
    const response = await request.get(`http://127.0.0.1:8025/api/v2/search?kind=to&query=${encodeURIComponent(email)}&limit=20`)
    if (!response.ok()) return -1
    const result = await response.json() as { items?: { Content?: { Headers?: Record<string, string[]> } }[] }
    return (result.items ?? []).filter((message) =>
      message.Content?.Headers?.Subject?.some((subject) => subject === 'Orden cancelada')).length
  }, eventually()).toBe(1)
})
