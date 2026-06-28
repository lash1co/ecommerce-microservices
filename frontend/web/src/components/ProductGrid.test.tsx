import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import { ProductGrid } from './ProductGrid'

const product = {
  id: '11111111-1111-1111-1111-111111111111', sku: 'SKU-1', title: 'Audifonos Norte', price: 59.9,
  currency: 'USD', status: 1, categoryId: 'category', categoryName: 'Audio', primaryImageUrl: null,
}

test('renders reusable product data and adds the selected product', async () => {
  const onAdd = vi.fn()
  render(<MemoryRouter future={{ v7_startTransition: true, v7_relativeSplatPath: true }}><ProductGrid products={[product]} onAdd={onAdd} /></MemoryRouter>)
  expect(screen.getByText('Audifonos Norte')).toBeInTheDocument()
  await userEvent.click(screen.getByRole('button', { name: /agregar audifonos norte/i }))
  expect(onAdd).toHaveBeenCalledWith(product.id)
})
