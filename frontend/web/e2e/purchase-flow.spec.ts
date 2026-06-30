import { expect, test, type APIRequestContext } from '@playwright/test'

test('completa una compra distribuida desde registro hasta resena @stack @purchase @happy', async ({ page, request }) => {
  test.skip(process.env.E2E_REAL_API !== 'true', 'Requiere el stack real y los datos demo.')
  test.setTimeout(120_000)

  const email = `comprador.${Date.now()}@example.test`
  const password = 'ClienteDemo123!'

  await page.goto('/register')
  await page.getByLabel('Nombre completo').fill('Cliente Demostracion')
  await page.getByLabel('Correo electronico').fill(email)
  await page.getByLabel('Contrasena').fill(password)
  await page.getByRole('button', { name: 'Crear cuenta' }).click()
  await expect(page.getByRole('heading', { name: 'Revisa tu correo' })).toBeVisible()

  const confirmationUrl = await waitForConfirmationUrl(request, email)
  await page.goto(confirmationUrl)
  await expect(page.getByText('Tu correo fue confirmado correctamente.')).toBeVisible({ timeout: 30_000 })

  await page.getByRole('main').getByRole('link', { name: 'Ingresar' }).click()
  await page.getByLabel('Correo electronico').fill(email)
  await page.getByLabel('Contrasena').fill(password)
  await page.getByRole('button', { name: 'Ingresar', exact: true }).click()
  await expect(page).toHaveURL(/\/$/)

  const basketUpdate = page.waitForResponse((response) =>
    response.url().endsWith('/api/basket/items') && response.request().method() === 'POST')
  await page.getByRole('button', { name: 'Agregar Audifonos Aurora al carrito' }).click()
  expect((await basketUpdate).ok()).toBe(true)
  await page.goto('/basket')
  await expect(page.getByRole('link', { name: 'Audifonos Aurora' })).toBeVisible()
  await page.getByRole('button', { name: 'Continuar al pago' }).click()

  await expect(page.getByText('Orden creada. Estamos reservando tus productos.')).toBeVisible()
  const completePayment = page.getByRole('button', { name: 'Confirmar pago' })
  await expect(completePayment).toBeVisible({ timeout: 45_000 })
  await completePayment.click()

  const confirmDelivery = page.getByRole('button', { name: 'Confirmar entrega' })
  await expect(confirmDelivery).toBeVisible({ timeout: 45_000 })
  await confirmDelivery.click()

  await expect(page.getByRole('heading', { name: 'Califica tus productos' })).toBeVisible({ timeout: 30_000 })
  await page.getByRole('button', { name: '4 estrellas' }).click()
  await page.getByPlaceholder('¿Como fue tu experiencia?').fill('Excelente calidad y entrega confirmada correctamente.')
  await page.getByRole('button', { name: 'Publicar opinion' }).click()

  await expect(page.getByText('Calificaste con 4 estrellas.')).toBeVisible({ timeout: 30_000 })
})

async function waitForConfirmationUrl(request: APIRequestContext, email: string) {
  let confirmationUrl = ''
  await expect.poll(async () => {
    const response = await request.get(`http://localhost:8025/api/v2/search?kind=to&query=${encodeURIComponent(email)}&limit=10`)
    if (!response.ok()) return ''
    const result = await response.json() as { items?: { Content?: { Body?: string } }[] }
    const body = decodeQuotedPrintable(result.items?.[0]?.Content?.Body ?? '')
    const match = body.match(/href="([^"]+)"/i)
    confirmationUrl = match?.[1]?.replaceAll('&amp;', '&') ?? ''
    return confirmationUrl
  }, { timeout: 60_000, intervals: [500, 1000, 2000] }).not.toBe('')
  return confirmationUrl
}

function decodeQuotedPrintable(value: string) {
  return value
    .replace(/=\r?\n/g, '')
    .replace(/=([0-9a-f]{2})/gi, (_, hex: string) => String.fromCharCode(Number.parseInt(hex, 16)))
}
