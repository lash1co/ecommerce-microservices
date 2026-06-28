import { normalizedOrderStatus, normalizedPaymentStatus } from './StatusBadge'

test('normalizes numeric statuses returned by services', () => {
  expect(normalizedOrderStatus(3)).toBe('Shipped')
  expect(normalizedPaymentStatus(1)).toBe('Succeeded')
})
