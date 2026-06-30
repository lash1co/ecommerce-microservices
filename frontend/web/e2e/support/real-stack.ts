import { expect, type APIRequestContext } from '@playwright/test'

const gatewayUrl = 'http://127.0.0.1:5162'
const mailHogUrl = 'http://127.0.0.1:8025'
const rabbitUrl = 'http://127.0.0.1:15672'

export async function createCustomer(request: APIRequestContext, email: string, password: string) {
  const registration = await api(request, 'POST', '/api/auth/register', undefined, {
    email,
    password,
    fullName: 'Cliente Integracion',
    confirmationBaseUrl: 'http://127.0.0.1:4173/confirm-email',
  })
  const confirmationUrl = await waitForConfirmationUrl(request, email)
  const confirmation = new URL(confirmationUrl)
  await api(request, 'GET', `/api/auth/confirm-email${confirmation.search}`)
  const token = await login(request, email, password)
  return { userId: registration.userId as string, token }
}

export async function login(request: APIRequestContext, email: string, password: string) {
  const session = await api(request, 'POST', '/api/auth/login', undefined, { email, password })
  return session.accessToken as string
}

export async function waitForConfirmationUrl(request: APIRequestContext, email: string) {
  let confirmationUrl = ''
  await expect.poll(async () => {
    const response = await request.get(`${mailHogUrl}/api/v2/search?kind=to&query=${encodeURIComponent(email)}&limit=10`)
    if (!response.ok()) return ''
    const result = await response.json() as { items?: { Content?: { Body?: string } }[] }
    const body = decodeQuotedPrintable(result.items?.[0]?.Content?.Body ?? '')
    confirmationUrl = body.match(/href="([^"]+)"/i)?.[1]?.replaceAll('&amp;', '&') ?? ''
    return confirmationUrl
  }, eventually(60_000)).not.toBe('')
  return confirmationUrl
}

export async function publishRabbitEvent(
  request: APIRequestContext,
  eventType: string,
  eventId: string,
  payload: Record<string, unknown>,
) {
  const response = await request.post(`${rabbitUrl}/api/exchanges/%2F/ecommerce.events/publish`, {
    headers: { Authorization: `Basic ${btoa('ecommerce:ecommerce')}` },
    data: {
      properties: { content_type: 'application/json', message_id: eventId, type: eventType },
      routing_key: eventType,
      payload: JSON.stringify(payload),
      payload_encoding: 'string',
    },
  })
  if (!response.ok()) throw new Error(`RabbitMQ publish failed with ${response.status()}: ${await response.text()}`)
  const result = await response.json() as { routed: boolean }
  expect(result.routed).toBe(true)
}

export async function api(request: APIRequestContext, method: string, path: string, token?: string, data?: unknown) {
  const response = await rawApi(request, method, path, token, data)
  if (!response.ok()) throw new Error(`${method} ${path} failed with ${response.status()}: ${await response.text()}`)
  return response.json()
}

export function rawApi(request: APIRequestContext, method: string, path: string, token?: string, data?: unknown) {
  return request.fetch(`${gatewayUrl}${path}`, {
    method,
    data,
    headers: token ? { Authorization: `Bearer ${token}` } : undefined,
  })
}

export function statusName(value: unknown, names: string[]) {
  return typeof value === 'number' ? names[value] : value
}

export function eventually(timeout = 45_000) {
  return { timeout, intervals: [250, 500, 1000, 2000] }
}

function decodeQuotedPrintable(value: string) {
  return value
    .replace(/=\r?\n/g, '')
    .replace(/=([0-9a-f]{2})/gi, (_, hex: string) => String.fromCharCode(Number.parseInt(hex, 16)))
}
