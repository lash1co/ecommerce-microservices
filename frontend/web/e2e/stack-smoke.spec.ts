import { expect, test } from '@playwright/test'

test('carga el catalogo a traves del API Gateway @stack', async ({ page }) => {
  test.skip(process.env.E2E_REAL_API !== 'true', 'Requiere infraestructura, Catalog Service y API Gateway activos.')

  const catalogResponse = page.waitForResponse((response) => {
    const url = new URL(response.url())
    return url.pathname === '/api/catalog/products' && response.request().method() === 'GET'
  })

  await page.goto('/')

  await expect(page.getByRole('heading', { name: 'Productos para todos los dias' })).toBeVisible()
  expect((await catalogResponse).ok()).toBe(true)
  await expect(page.getByRole('alert')).toHaveCount(0)
})
