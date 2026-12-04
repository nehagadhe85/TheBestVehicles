export type VehicleStatus = 'Available' | 'Reserved' | 'Sold'

export type Vehicle = {
  id: string
  make: string
  model: string
  trim: string
  year: number
  bodyStyle: string
  fuelType: string
  mileage: number
  price: number
  status: VehicleStatus
  imageUrl: string
  createdAtUtc: string
  updatedAtUtc: string
}

export type VehicleInput = Omit<Vehicle, 'id' | 'createdAtUtc' | 'updatedAtUtc'>