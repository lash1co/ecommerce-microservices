import { expect, test } from '@playwright/test'
import { eventually, publishRabbitEvent, rabbitQueue } from './support/real-stack'

test('limita reintentos y mueve el mensaje imposible a DLQ @stack @resilience', async ({ request }) => {
  test.skip(process.env.E2E_REAL_API !== 'true', 'Requiere el stack real.')
  test.setTimeout(90_000)

  const queueName = 'notification.purchase-status'
  const deadLetterQueue = `${queueName}.dlq`
  const before = await rabbitQueue(request, deadLetterQueue)
  const eventType = 'ordering.order-cancelled.v1'
  const eventId = crypto.randomUUID()

  await publishRabbitEvent(request, eventType, eventId, {
    id: eventId,
    occurredOnUtc: new Date().toISOString(),
    eventType,
    orderId: crypto.randomUUID(),
    customerId: crypto.randomUUID(),
    reason: 'Cliente inexistente para validar la DLQ.',
  })

  await expect.poll(async () => {
    const queue = await rabbitQueue(request, deadLetterQueue)
    return queue.messages
  }, eventually(45_000)).toBeGreaterThan(before.messages)

  await expect.poll(async () => {
    const queue = await rabbitQueue(request, queueName)
    return queue.messages_ready + queue.messages_unacknowledged
  }, eventually()).toBe(0)
})
