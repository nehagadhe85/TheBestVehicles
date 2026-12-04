import type { Vehicle, VehicleInput } from './types'

const baseUrl = '/api/vehicles'

async function request<T>(path = '', options?: RequestInit): Promise<T> {
  const response = await fetch(`${baseUrl}${path}`, {
    ...options,
    headers: { 'Content-Type': 'application/json', ...options?.headers },
  })
  if (!response.ok) {
    const message = response.status === 404 ? 'Vehicle not found.' : `Request failed (${response.status}).`
    throw new Error(message)
  }
  if (response.status === 204) return undefined as T
  return response.json() as Promise<T>
}

export const vehiclesApi = {
  list: () => request<Vehicle[]>(),
  create: (vehicle: VehicleInput) => request<Vehicle>('', { method: 'POST', body: JSON.stringify(vehicle) }),
  update: (id: string, vehicle: VehicleInput) => request<Vehicle>(`/${id}`, { method: 'PUT', body: JSON.stringify(vehicle) }),
  delete: (id: string) => request<void>(`/${id}`, { method: 'DELETE' }),
}