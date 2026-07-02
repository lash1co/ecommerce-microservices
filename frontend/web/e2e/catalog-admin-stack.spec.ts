import { expect, test } from '@playwright/test'
import { api, eventually, login, rawApi, statusName } from './support/real-stack'

const gatewayUrl = 'http://127.0.0.1:5162'

test('gestiona el ciclo completo y elimina imagenes fisicas @stack @catalog-admin', async ({ request }) => {
  test.skip(process.env.E2E_REAL_API !== 'true', 'Requiere el stack real.')
  test.setTimeout(120_000)

  const token = await login(request, 'admin@ecommerce.local', 'Admin12345!')
  const suffix = Date.now()
  const category = await api(request, 'POST', '/api/catalog/categories', token, { name: `Temporal ${suffix}` }) as { id: string }
  let product = await api(request, 'POST', '/api/catalog/products', token, {
    categoryId: category.id,
    sku: `TMP-${suffix}`,
    title: 'Producto temporal',
    description: 'Producto temporal para validar el ciclo administrativo completo.',
    price: 15.5,
    currency: 'USD',
  }) as { id: string; status: unknown }

  const imageResponse = await request.post(`${gatewayUrl}/api/catalog/products/${product.id}/images`, {
    headers: { Authorization: `Bearer ${token}` },
    multipart: {
      altText: 'Imagen temporal',
      file: { name: 'temporary.png', mimeType: 'image/png', buffer: tinyPng() },
    },
  })
  expect(imageResponse.ok()).toBe(true)
  const image = await imageResponse.json() as { id: string; url: string }
  expect((await request.get(`${gatewayUrl}${image.url}`)).ok()).toBe(true)

  product = await api(request, 'POST', `/api/catalog/products/${product.id}/publish`, token) as typeof product
  expect(statusName(product.status, ['', 'Draft', 'Published', 'Archived'])).toBe('Published')
  const removeLastImage = await rawApi(request, 'DELETE', `/api/catalog/products/${product.id}/images/${image.id}`, token)
  expect(removeLastImage.status()).toBe(400)
  expect((await request.get(`${gatewayUrl}${image.url}`)).ok()).toBe(true)
  product = await api(request, 'PUT', `/api/catalog/products/${product.id}`, token, {
    categoryId: category.id,
    title: 'Producto temporal actualizado',
    description: 'Descripcion actualizada antes de comprobar el archivado.',
    price: 18.75,
    currency: 'USD',
  }) as typeof product
  product = await api(request, 'POST', `/api/catalog/products/${product.id}/archive`, token) as typeof product
  expect(statusName(product.status, ['', 'Draft', 'Published', 'Archived'])).toBe('Archived')
  product = await api(request, 'POST', `/api/catalog/products/${product.id}/restore`, token) as typeof product
  expect(statusName(product.status, ['', 'Draft', 'Published', 'Archived'])).toBe('Draft')
  await api(request, 'POST', `/api/catalog/products/${product.id}/archive`, token)

  const deletion = await rawApi(request, 'DELETE', `/api/catalog/products/${product.id}`, token)
  expect(deletion.status()).toBe(204)
  await expect.poll(async () => (await request.get(`${gatewayUrl}${image.url}`)).status(), eventually()).toBe(404)
  expect((await rawApi(request, 'GET', `/api/catalog/products/${product.id}`, token)).status()).toBe(404)
})

function tinyPng() {
  return Buffer.from('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=', 'base64')
}
