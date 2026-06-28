export type Role = 'Admin' | 'Customer'

export interface AuthSession {
  userId: string
  email: string
  fullName: string
  roles: Role[]
  accessToken: string
  expiresOnUtc: string
}

export interface Category { id: string; name: string; slug: string }
export interface ProductImage { id: string; url: string; altText: string; displayOrder: number }
export interface ProductSummary {
  id: string; sku: string; title: string; price: number; currency: string
  status: string | number; categoryId: string; categoryName: string; primaryImageUrl?: string | null
}
export interface Product extends Omit<ProductSummary, 'categoryId' | 'categoryName' | 'primaryImageUrl'> {
  description: string; category: Category; images: ProductImage[]; createdOnUtc: string; updatedOnUtc: string
}
export interface PagedResult<T> { items: T[]; page: number; pageSize: number; totalCount: number; totalPages: number }

export interface BasketItem { productId: string; title: string; unitPrice: number; currency: string; imageUrl?: string | null; quantity: number; lineTotal: number }
export interface Basket { customerId: string; items: BasketItem[]; totalItems: number; total: number; currency?: string | null; updatedOnUtc: string }

export type OrderStatus = 'PendingStock' | 'AwaitingPayment' | 'PaymentConfirmed' | 'Shipped' | 'Delivered' | 'Cancelled'
export interface OrderItem { productId: string; title: string; unitPrice: number; quantity: number; lineTotal: number }
export interface Order {
  id: string; customerId: string; currency: string; total: number; status: OrderStatus | number
  cancellationReason?: string | null; createdOnUtc: string; updatedOnUtc: string; deliveredOnUtc?: string | null; items: OrderItem[]
}
export type PaymentStatus = 'Pending' | 'Succeeded' | 'Failed'
export interface Payment { id: string; orderId: string; customerId: string; amount: number; currency: string; status: PaymentStatus | number; failureReason?: string | null; updatedOnUtc: string }

export interface Review { id: string; orderId: string; productId: string; customerId: string; rating: number; comment: string; createdOnUtc: string }
export interface ProductReviews { productId: string; averageRating: number; totalCount: number; page: number; pageSize: number; items: Review[] }
export interface CustomerNotification { id: string; orderId: string; type: string; title: string; message: string; createdOnUtc: string; readOnUtc?: string | null }
export interface InventoryItem { productId: string; quantityOnHand: number; quantityReserved: number; quantityAvailable: number; updatedOnUtc: string }

export interface ProblemDetails { title?: string; detail?: string; status?: number; errors?: Record<string, string[]> }
