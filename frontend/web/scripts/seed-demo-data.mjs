import { readFile } from 'node:fs/promises'
import { fileURLToPath } from 'node:url'

const apiUrl = process.env.API_URL ?? 'http://localhost:5162'
const adminEmail = process.env.ADMIN_EMAIL ?? 'admin@ecommerce.local'
const adminPassword = process.env.ADMIN_PASSWORD ?? 'Admin12345!'

const demoProducts = [
  {
    category: 'Audio',
    sku: 'DEMO-AURORA-HEADPHONES',
    title: 'Audifonos Aurora',
    description: 'Audifonos inalambricos de diadema con ajuste comodo, sonido equilibrado y bateria para todo el dia.',
    price: 149.9,
    stock: 25,
    image: '../public/assets/demo/aurora-headphones.png',
  },
  {
    category: 'Hogar y oficina',
    sku: 'DEMO-TERRA-MUG',
    title: 'Taza termica Terra',
    description: 'Taza termica de doble pared con tapa segura y acabado suave para bebidas calientes o frias.',
    price: 34.9,
    stock: 40,
    image: '../public/assets/demo/terra-travel-mug.png',
  },
  {
    category: 'Hogar y oficina',
    sku: 'DEMO-LUMA-LAMP',
    title: 'Lampara de escritorio Luma',
    description: 'Lampara LED ajustable con base compacta y luz uniforme para estudiar o trabajar con comodidad.',
    price: 79.9,
    stock: 18,
    image: '../public/assets/demo/luma-desk-lamp.png',
  },
]

await waitForGateway()
const session = await request('/api/auth/login', {
  method: 'POST',
  body: JSON.stringify({ email: adminEmail, password: adminPassword }),
})
const authorization = { Authorization: `Bearer ${session.accessToken}` }

const categories = await request('/api/catalog/categories')
for (const categoryName of [...new Set(demoProducts.map((product) => product.category))]) {
  if (!categories.some((category) => category.name.toLowerCase() === categoryName.toLowerCase())) {
    const category = await request('/api/catalog/categories', {
      method: 'POST',
      headers: authorization,
      body: JSON.stringify({ name: categoryName }),
    })
    categories.push(category)
    console.log(`Created category: ${category.name}`)
  }
}

const page = await request('/api/catalog/products?page=1&pageSize=100&sortBy=newest', { headers: authorization })
for (const definition of demoProducts) {
  const category = categories.find((item) => item.name.toLowerCase() === definition.category.toLowerCase())
  let product = page.items.find((item) => item.sku === definition.sku)

  if (!product) {
    product = await request('/api/catalog/products', {
      method: 'POST',
      headers: authorization,
      body: JSON.stringify({
        categoryId: category.id,
        sku: definition.sku,
        title: definition.title,
        description: definition.description,
        price: definition.price,
        currency: 'USD',
      }),
    })
    console.log(`Created product: ${definition.title}`)
  }

  let detail = await request(`/api/catalog/products/${product.id}`, { headers: authorization })
  if (detail.images.length === 0) {
    const bytes = await readFile(fileURLToPath(new URL(definition.image, import.meta.url)))
    const form = new FormData()
    form.append('file', new Blob([bytes], { type: 'image/png' }), `${definition.sku.toLowerCase()}.png`)
    form.append('altText', definition.title)
    await request(`/api/catalog/products/${product.id}/images`, {
      method: 'POST',
      headers: authorization,
      body: form,
    })
    console.log(`Uploaded image: ${definition.title}`)
  }

  detail = await request(`/api/catalog/products/${product.id}`, { headers: authorization })
  if (!isPublished(detail.status)) {
    await request(`/api/catalog/products/${product.id}/publish`, { method: 'POST', headers: authorization })
    console.log(`Published product: ${definition.title}`)
  }

  await request(`/api/inventory/products/${product.id}`, {
    method: 'PUT',
    headers: authorization,
    body: JSON.stringify({ quantityOnHand: definition.stock }),
  })
  console.log(`Stock ready: ${definition.title} (${definition.stock})`)
}

console.log(`Demo catalog is ready at ${apiUrl}.`)

function isPublished(status) {
  return status === 'Published' || status === 1
}

async function waitForGateway() {
  for (let attempt = 1; attempt <= 60; attempt += 1) {
    try {
      const response = await fetch(`${apiUrl}/health/ready`)
      if (response.ok && (await response.json()).isHealthy) return
    } catch {
      // The next attempt handles services that are still starting.
    }
    await new Promise((resolve) => setTimeout(resolve, 2000))
  }
  throw new Error(`Gateway was not ready at ${apiUrl}.`)
}

async function request(path, init = {}) {
  const headers = new Headers(init.headers)
  if (init.body && !(init.body instanceof FormData)) headers.set('Content-Type', 'application/json')
  const response = await fetch(`${apiUrl}${path}`, { ...init, headers })
  if (!response.ok) {
    const problem = await response.text()
    throw new Error(`${init.method ?? 'GET'} ${path} failed with ${response.status}: ${problem}`)
  }
  if (response.status === 204) return undefined
  return response.json()
}
