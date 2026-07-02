import { expect, test } from '@playwright/test'
import { authenticate, installApiMocks, product } from './support/mock-api'

test('impide que un cliente abra administracion', async ({ page }) => {
  await authenticate(page, 'Customer')
  await installApiMocks(page)
  await page.goto('/admin')
  await expect(page).toHaveURL(/\/$/)
  await expect(page.getByRole('link', { name: 'Administrar' })).toHaveCount(0)
})

test('muestra el catalogo operativo al administrador', async ({ page }) => {
  await authenticate(page, 'Admin')
  await installApiMocks(page)
  await page.goto('/admin')
  await expect(page.getByRole('heading', { name: 'Administrar tienda' })).toBeVisible()
  await expect(page.getByRole('link', { name: 'Administrar' })).toBeVisible()
  await expect(page.getByRole('cell', { name: product.title, exact: true })).toBeVisible()
})
