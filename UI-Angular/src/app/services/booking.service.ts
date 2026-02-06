import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { CreateBooking, Booking } from '../models/booking.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class BookingService {
  private base = `${environment.apiBaseUrl}/bookings`;
  constructor(private http: HttpClient) { }

  create(dto: CreateBooking) {

    return this.http.post<Booking>(this.base+"/Create", dto);
  }
  history() { 
    
    return this.http.get<Booking[]>(`${this.base}/history`); 
  }
  adminAll(cityId?: number) {
    const url = cityId ? `${this.base}?cityId=${cityId}` : this.base;
    return this.http.get<Booking[]>(url);
  }
}
