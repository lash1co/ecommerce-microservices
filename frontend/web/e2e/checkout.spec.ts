import { expect, test } from '@playwright/test'
import { installApiMocks, product } from './support/mock-api'

test('retorna al carrito despues del login y crea una orden', async ({ page }) => {
  await installApiMocks(page)
  await page.goto('/basket')

  await expect(page).toHaveURL(/\/login$/)
  await page.getByLabel('Correo electronico').fill('cliente@mercadonorte.test')
  await page.getByLabel('Contrasena').fill('Cliente1234')
  await page.getByRole('button', { name: 'Ingresar', exact: true }).click()

  await expect(page).toHaveURL(/\/basket$/)
  await expect(page.getByRole('heading', { name: 'Tu carrito' })).toBeVisible()
  await expect(page.getByRole('link', { name: product.title })).toBeVisible()

  await page.getByRole('button', { name: 'Aumentar cantidad' }).click()
  await expect(page.getByLabel(`Cantidad de ${product.title}`)).toContainText('2')
  await page.getByRole('button', { name: 'Continuar al pago' }).click()

  await expect(page).toHaveURL(/\/orders$/)
  await expect(page.getByText('Orden creada. Estamos reservando tus productos.')).toBeVisible()
  await expect(page.getByText(`2 x ${product.title}`)).toBeVisible()
})
