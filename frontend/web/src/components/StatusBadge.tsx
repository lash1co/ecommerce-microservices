import clsx from 'clsx'
import type { OrderStatus, PaymentStatus } from '../types/api'

const orderByNumber: OrderStatus[] = ['PendingStock', 'AwaitingPayment', 'PaymentConfirmed', 'Shipped', 'Delivered', 'Cancelled']
const paymentByNumber: PaymentStatus[] = ['Pending', 'Succeeded', 'Failed']
const labels: Record<string, string> = {
  PendingStock: 'Reservando stock', AwaitingPayment: 'Pago pendiente', PaymentConfirmed: 'Pago confirmado',
  Shipped: 'Enviado', Delivered: 'Entregado', Cancelled: 'Cancelado', Pending: 'Pendiente', Succeeded: 'Aprobado', Failed: 'Rechazado',
}

export function normalizedOrderStatus(value: OrderStatus | number): OrderStatus {
  return typeof value === 'number' ? orderByNumber[value] : value
}
export function normalizedPaymentStatus(value: PaymentStatus | number): PaymentStatus {
  return typeof value === 'number' ? paymentByNumber[value] : value
}
export function StatusBadge({ status }: { status: OrderStatus | PaymentStatus | number }) {
  const normalized = typeof status === 'number'
    ? (status <= 2 ? paymentByNumber[status] : orderByNumber[status])
    : status
  return <span className={clsx('status-badge', `status-${normalized.toLowerCase()}`)}>{labels[normalized] ?? normalized}</span>
}
