import { useAuthStore } from '../store/auth-store'
import type {
  AuthSession, Basket, Category, CustomerNotification, InventoryItem, Order, PagedResult,
  Payment, ProblemDetails, Product, ProductReviews, ProductSummary, Review,
} from '../types/api'

export const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5162'

export class ApiError extends Error {
  constructor(public status: number, message: string, public problem?: ProblemDetails) {
    super(message)
  }
}

async function request<T>(path: string, init: RequestInit = {}): Promise<T> {
  const token = useAuthStore.getState().session?.accessToken
  const headers = new Headers(init.headers)
  if (token) headers.set('Authorization', `Bearer ${token}`)
  if (init.body && !(init.body instanceof FormData)) headers.set('Content-Type', 'application/json')
  const response = await fetch(`${API_URL}${path}`, { ...init, headers })
  if (!response.ok) {
    const problem = await response.json().catch(() => undefined) as ProblemDetails | undefined
    throw new ApiError(response.status, problem?.title ?? `Request failed (${response.status})`, problem)
  }
  if (response.status === 204) return undefined as T
  return response.json() as Promise<T>
}

const json = (value: unknown) => JSON.stringify(value)

export const api = {
  login: (email: string, password: string) => request<AuthSession>('/api/auth/login', { method: 'POST', body: json({ email, password }) }),
  register: (email: string, password: string, fullName: string) => request<{ userId: string; email: string }>('/api/auth/register', {
    method: 'POST', body: json({ email, password, fullName, confirmationBaseUrl: `${window.location.origin}/confirm-email` }),
  }),
  confirmEmail: (userId: string, token: string) => request<{ emailConfirmedMessage: string }>(`/api/auth/confirm-email?userId=${encodeURIComponent(userId)}&token=${encodeURIComponent(token)}`),
  categories: () => request<Category[]>('/api/catalog/categories'),
  products: (params: URLSearchParams) => request<PagedResult<ProductSummary>>(`/api/catalog/products?${params}`),
  product: (id: string) => request<Product>(`/api/catalog/products/${id}`),
  createCategory: (name: string) => request<Category>('/api/catalog/categories', { method: 'POST', body: json({ name }) }),
  createProduct: (value: { categoryId: string; sku: string; title: string; description: string; price: number; currency: string }) => request<Product>('/api/catalog/products', { method: 'POST', body: json(value) }),
  updateProduct: (id: string, value: { categoryId: string; title: string; description: string; price: number; currency: string }) => request<Product>(`/api/catalog/products/${id}`, { method: 'PUT', body: json(value) }),
  publishProduct: (id: string) => request<Product>(`/api/catalog/products/${id}/publish`, { method: 'POST' }),
  archiveProduct: (id: string) => request<Product>(`/api/catalog/products/${id}/archive`, { method: 'POST' }),
  restoreProduct: (id: string) => request<Product>(`/api/catalog/products/${id}/restore`, { method: 'POST' }),
  deleteProduct: (id: string) => request<void>(`/api/catalog/products/${id}`, { method: 'DELETE' }),
  uploadProductImage: (id: string, file: File, altText: string) => {
    const form = new FormData(); form.append('file', file); form.append('altText', altText)
    return request(`/api/catalog/products/${id}/images`, { method: 'POST', body: form })
  },
  deleteProductImage: (productId: string, imageId: string) => request<void>(`/api/catalog/products/${productId}/images/${imageId}`, { method: 'DELETE' }),
  basket: () => request<Basket>('/api/basket'),
  addBasketItem: (productId: string, quantity = 1) => request<Basket>('/api/basket/items', { method: 'POST', body: json({ productId, quantity }) }),
  updateBasketItem: (productId: string, quantity: number) => request<Basket>(`/api/basket/items/${productId}`, { method: 'PUT', body: json({ quantity }) }),
  removeBasketItem: (productId: string) => request<Basket>(`/api/basket/items/${productId}`, { method: 'DELETE' }),
  clearBasket: () => request<void>('/api/basket', { method: 'DELETE' }),
  orders: () => request<Order[]>('/api/orders'),
  createOrder: (items: { productId: string; quantity: number }[]) => request<Order>('/api/orders', { method: 'POST', body: json({ items }) }),
  confirmDelivery: (id: string) => request<Order>(`/api/orders/${id}/confirm-delivery`, { method: 'POST' }),
  payment: (orderId: string) => request<Payment>(`/api/payments/${orderId}`),
  completePayment: (orderId: string) => request<Payment>(`/api/payments/${orderId}/complete`, { method: 'POST' }),
  failPayment: (orderId: string, reason: string) => request<Payment>(`/api/payments/${orderId}/fail`, { method: 'POST', body: json({ reason }) }),
  productReviews: (productId: string) => request<ProductReviews>(`/api/reviews/products/${productId}?page=1&pageSize=20`),
  myReviews: () => request<Review[]>('/api/reviews/me'),
  createReview: (value: { orderId: string; productId: string; rating: number; comment: string }) => request<Review>('/api/reviews', { method: 'POST', body: json(value) }),
  notifications: () => request<CustomerNotification[]>('/api/notifications'),
  markNotificationRead: (id: string) => request<CustomerNotification>(`/api/notifications/${id}/read`, { method: 'POST' }),
  inventory: (productId: string) => request<InventoryItem>(`/api/inventory/products/${productId}`),
  setInventory: (productId: string, quantityOnHand: number) => request<InventoryItem>(`/api/inventory/products/${productId}`, { method: 'PUT', body: json({ quantityOnHand }) }),
}

export function assetUrl(path?: string | null) {
  if (!path) return '/assets/product-fallback.png'
  return path.startsWith('http') ? path : `${API_URL}${path}`
}

export function formatMoney(value: number, currency = 'USD') {
  return new Intl.NumberFormat('es-CO', { style: 'currency', currency }).format(value)
}
