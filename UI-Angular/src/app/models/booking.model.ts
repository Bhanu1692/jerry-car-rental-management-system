export interface CreateBooking {
  carId: number;
  startDate: string; // ISO date
  endDate: string;
}
export interface Booking {
  id: number;
  carId: number;
  carModel: string;
  customerId: number;
  customerName: string;
  startDate: string;
  endDate: string;
  totalPrice: number;
  cityId: number;
}
