import { expect, test } from '@playwright/test'
import { authenticate, installApiMocks, product } from './support/mock-api'

test('administra edicion y ciclo de vida del producto', async ({ page }) => {
  await authenticate(page, 'Admin')
  await installApiMocks(page)
  await page.goto('/admin')

  await page.getByRole('button', { name: `Editar ${product.title}` }).click()
  await expect(page.getByRole('region', { name: 'Editar producto' })).toBeVisible()
  await page.getByLabel('Titulo').last().fill('Audifonos de estudio Pro')
  await page.getByRole('button', { name: 'Guardar cambios' }).click()
  await expect(page.getByRole('cell', { name: 'Audifonos de estudio Pro', exact: true })).toBeVisible()

  await page.getByRole('button', { name: 'Archivar Audifonos de estudio Pro' }).click()
  await expect(page.getByText('Archived', { exact: true })).toBeVisible()
  await page.getByRole('button', { name: 'Restaurar Audifonos de estudio Pro' }).click()
  await expect(page.getByText('Draft', { exact: true })).toBeVisible()
  await page.getByRole('button', { name: 'Publicar Audifonos de estudio Pro' }).click()
  await expect(page.getByText('Published', { exact: true })).toBeVisible()
})

test('exige archivar y confirmar antes de eliminar permanentemente', async ({ page }) => {
  await authenticate(page, 'Admin')
  await installApiMocks(page)
  page.on('dialog', (dialog) => dialog.accept())
  await page.goto('/admin')

  await expect(page.getByRole('button', { name: `Eliminar permanentemente ${product.title}` })).toHaveCount(0)
  await page.getByRole('button', { name: `Archivar ${product.title}` }).click()
  await page.getByRole('button', { name: `Eliminar permanentemente ${product.title}` }).click()

  await expect(page.getByRole('cell', { name: product.title, exact: true })).toHaveCount(0)
  await expect(page.getByRole('heading', { name: 'Catalogo vacio' })).toBeVisible()
})
