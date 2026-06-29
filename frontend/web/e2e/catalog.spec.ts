import { expect, test } from '@playwright/test'
import { installApiMocks, product } from './support/mock-api'

test.beforeEach(async ({ page }) => installApiMocks(page))

test('permite descubrir y buscar productos', async ({ page }) => {
  await page.goto('/')
  await expect(page.getByRole('heading', { name: 'Productos para todos los dias' })).toBeVisible()
  await expect(page.locator('.product-title')).toHaveText(product.title)

  const request = page.waitForRequest((candidate) => {
    const url = new URL(candidate.url())
    return url.pathname === '/api/catalog/products' && url.searchParams.get('search') === 'audifonos'
  })
  await page.getByLabel('Buscar productos').fill('audifonos')
  await page.getByRole('button', { name: 'Buscar', exact: true }).click()

  await request
  await expect(page).toHaveURL(/search=audifonos/)
  await expect(page.locator('.product-title')).toHaveText(product.title)
})

test('envia al login al intentar comprar sin sesion', async ({ page }) => {
  await page.goto('/')
  await page.getByRole('button', { name: `Agregar ${product.title} al carrito` }).click()
  await expect(page).toHaveURL(/\/login$/)
  await expect(page.getByRole('heading', { name: 'Bienvenido de nuevo' })).toBeVisible()
})

test('abre la navegacion en un viewport movil', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 })
  await page.goto('/')
  await page.getByRole('button', { name: 'Abrir menu' }).click()
  await expect(page.getByRole('navigation', { name: 'Navegacion principal' })).toBeVisible()
  await expect(page.getByRole('link', { name: 'Productos' })).toBeVisible()
})
