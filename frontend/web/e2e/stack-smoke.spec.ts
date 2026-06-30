import { expect, test } from '@playwright/test'

test('carga el catalogo a traves del API Gateway @stack @happy', async ({ page }) => {
  test.skip(process.env.E2E_REAL_API !== 'true', 'Requiere infraestructura, Catalog Service y API Gateway activos.')

  const catalogResponse = page.waitForResponse((response) => {
    const url = new URL(response.url())
    return url.pathname === '/api/catalog/products' && response.request().method() === 'GET'
  })

  await page.goto('/')

  await expect(page.getByRole('heading', { name: 'Productos para todos los dias' })).toBeVisible()
  const response = await catalogResponse
  expect(response.ok()).toBe(true)
  const catalog = await response.json() as { items: { primaryImageUrl?: string | null }[] }
  if (catalog.items[0]?.primaryImageUrl) {
    const imageUrl = `http://localhost:5162${catalog.items[0].primaryImageUrl}`
    const images = page.locator(`.product-card img[src="${imageUrl}"]`)
    expect(await images.count()).toBeGreaterThan(0)
    const image = images.first()
    await expect.poll(() => image.evaluate((element) => (element as HTMLImageElement).naturalWidth)).toBeGreaterThan(100)
  }
  await expect(page.getByRole('alert')).toHaveCount(0)
})
